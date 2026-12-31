using System;
using System.Collections.Generic;
using UnityEngine;

namespace RoomDecor2D.Room
{
    /// <summary>
    /// Builds the mesh of the ring around a sticker: a dark band against the outline and a light band outside it. A dashed
    /// ring paints the gaps of the dark band in the light color. Colors are stored in the vertices.
    /// </summary>
    [Serializable]
    public class SelectionRingBuilder
    {
        /// <summary>Lines of vertices along the outline. Neighbors one pixel apart blend, which keeps the edges smooth.</summary>
        private const int ROW_COUNT = 6;

        /// <summary>From this row on, the ring has the color of the outer band.</summary>
        private const int FIRST_OUTER_ROW = 3;

        [SerializeField] private Color innerColor = new Color32(0x1B, 0x64, 0x80, 0xFF);
        [SerializeField] private Color outerColor = new Color32(0xFF, 0xF4, 0xE2, 0xFF);
        [SerializeField, Min(0.5f)] private float innerWidthDp = 2.5f;
        [SerializeField, Min(0.5f)] private float outerWidthDp = 1.5f;
        [SerializeField, Min(1f)] private float dashDp = 8f;
        [SerializeField, Min(1f)] private float gapDp = 5f;

        private readonly List<Vector3> VERTICES = new List<Vector3>();
        private readonly List<Color> COLORS = new List<Color>();
        private readonly List<int> TRIANGLES = new List<int>();
        private readonly float[] ROW_OFFSETS = new float[ROW_COUNT];

        private Vector2[] outline;
        private bool isDashed;
        private float halfPixel;
        private float dashLength;

        /// <summary>One dash and one gap.</summary>
        private float dashPeriod;

        private float pathPosition;

        /// <param name="mesh">Its previous content is replaced.</param>
        /// <param name="newOutline">Outer edge of the sticker, counterclockwise.</param>
        /// <param name="unitsPerDp">World size of 1 dp.</param>
        /// <param name="unitsPerPixel">World size of one screen pixel.</param>
        /// <param name="shouldDash">True when another sticker covers this one.</param>
        public void Build(Mesh mesh, Vector2[] newOutline, float unitsPerDp, float unitsPerPixel, bool shouldDash)
        {
            outline = newOutline;
            isDashed = shouldDash;
            halfPixel = unitsPerPixel * 0.5f;
            pathPosition = 0f;
            VERTICES.Clear();
            COLORS.Clear();
            TRIANGLES.Clear();

            float innerWidth = innerWidthDp * unitsPerDp;
            SetRowOffsets(innerWidth, innerWidth + outerWidthDp * unitsPerDp);
            FitDashes(FindPathLength(innerWidth * 0.5f), unitsPerDp);
            AddOutline(innerWidth * 0.5f, GameStat.SELECTION_RING_SAMPLE_DP * unitsPerDp);
            AddTriangles();

            mesh.Clear();
            mesh.SetVertices(VERTICES);
            mesh.SetColors(COLORS);
            mesh.SetTriangles(TRIANGLES, 0);
        }

        private void SetRowOffsets(float innerWidth, float totalWidth)
        {
            ROW_OFFSETS[0] = 0f;
            ROW_OFFSETS[1] = halfPixel;
            ROW_OFFSETS[2] = innerWidth - halfPixel;
            ROW_OFFSETS[3] = innerWidth + halfPixel;
            ROW_OFFSETS[4] = totalWidth - halfPixel;
            ROW_OFFSETS[5] = totalWidth + halfPixel;
        }

        /// <summary>Stretches dashes and gaps a little so that a whole number of them fits around the sticker.</summary>
        private void FitDashes(float pathLength, float unitsPerDp)
        {
            float wantedPeriod = (dashDp + gapDp) * unitsPerDp;
            dashPeriod = pathLength / Mathf.Max(1, Mathf.RoundToInt(pathLength / wantedPeriod));
            dashLength = dashPeriod * dashDp / (dashDp + gapDp);
        }

        /// <param name="cornerRadius">Lengths around a corner are measured at this distance from it.</param>
        private float FindPathLength(float cornerRadius)
        {
            float length = 0f;

            for (int i = 0; i < outline.Length; i++)
            {
                length += (FindCorner(i + 1) - FindCorner(i)).magnitude + FindTurn(i) * cornerRadius;
            }

            return length;
        }

        private void AddOutline(float cornerRadius, float sampleLength)
        {
            float cornerStep = GameStat.SELECTION_RING_CORNER_STEP * Mathf.Deg2Rad * cornerRadius;

            for (int i = 0; i < outline.Length; i++)
            {
                Vector2 start = FindCorner(i);
                Vector2 end = FindCorner(i + 1);
                Vector2 normal = FindNormal(i);
                AddSpan(start, end, normal, normal, (end - start).magnitude, sampleLength);

                float turn = FindTurn(i);

                if (turn > 0f)
                {
                    AddSpan(end, end, normal, FindNormal(i + 1), turn * cornerRadius, cornerStep);
                }
            }
        }

        /// <summary>Adds samples along one edge, or around one corner when start and end are the same point.</summary>
        private void AddSpan(
            Vector2 start,
            Vector2 end,
            Vector2 startNormal,
            Vector2 endNormal,
            float length,
            float maximumStep)
        {
            float position = 0f;
            float reach = FindReach(start, startNormal);
            AddSample(start, startNormal, reach, pathPosition);

            while (length - position > GameStat.SELECTION_RING_TOLERANCE)
            {
                float step = Mathf.Min(FindStep(pathPosition + position, maximumStep), length - position);
                float previousReach = reach;
                Vector2 point;
                Vector2 normal;

                // Next to an inner corner the reach changes quickly. Long pieces would leave gaps there.
                while (true)
                {
                    float progress = (position + step) / length;
                    point = Vector2.Lerp(start, end, progress);
                    normal = Vector3.Slerp(startNormal, endNormal, progress);
                    reach = FindReach(point, normal);

                    if (Mathf.Abs(reach - previousReach) <= halfPixel || step <= halfPixel * 0.5f)
                    {
                        break;
                    }

                    step *= 0.5f;
                }

                position += step;
                AddSample(point, normal, reach, pathPosition + position);
            }

            pathPosition += length;
        }

        /// <summary>Stops at both sides of every dash end, so that the color changes within one pixel.</summary>
        private float FindStep(float position, float maximumStep)
        {
            if (!isDashed)
            {
                return maximumStep;
            }

            float toDashStart = Mathf.Repeat(halfPixel - position, dashPeriod);
            float toDashEnd = Mathf.Repeat(dashLength - halfPixel - position, dashPeriod);
            float toGapStart = Mathf.Repeat(dashLength + halfPixel - position, dashPeriod);
            float toGapEnd = Mathf.Repeat(-halfPixel - position, dashPeriod);
            float toStop = Mathf.Min(Mathf.Min(toDashStart, toDashEnd), Mathf.Min(toGapStart, toGapEnd));

            // The lower limit keeps rounding from producing endless tiny steps right before a stop.
            return Mathf.Clamp(toStop, halfPixel * 0.5f, maximumStep);
        }

        private void AddSample(Vector2 point, Vector2 normal, float reach, float position)
        {
            // Vertex colors are not converted by Unity, and the project renders in linear space.
            Color outer = outerColor.linear;
            Color inner = Color.Lerp(innerColor.linear, outer, FindGapAmount(position));

            for (int i = 0; i < ROW_COUNT; i++)
            {
                Color color = inner;

                if (i >= FIRST_OUTER_ROW)
                {
                    color = outer;
                }

                color.a = FindEdgeOpacity(i);

                VERTICES.Add(point + normal * Mathf.Min(ROW_OFFSETS[i], reach));
                COLORS.Add(color);
            }
        }

        /// <summary>
        /// Softens both edges. The inner one starts at the outline at half opacity instead of half a pixel inside it, where
        /// the pieces around a corner would overlap.
        /// </summary>
        private float FindEdgeOpacity(int row)
        {
            if (row == 0)
            {
                return 0.5f;
            }

            if (row == ROW_COUNT - 1)
            {
                return 0f;
            }

            return 1f;
        }

        /// <returns>0 inside a dash, 1 inside a gap, in between within half a pixel of a dash end.</returns>
        private float FindGapAmount(float position)
        {
            if (!isDashed)
            {
                return 0f;
            }

            float halfPeriod = dashPeriod * 0.5f;
            float halfDash = dashLength * 0.5f;
            float distanceToDashCenter = Mathf.Abs(Mathf.Repeat(position - halfDash + halfPeriod, dashPeriod) - halfPeriod);
            return Mathf.Clamp01((distanceToDashCenter - halfDash) / (halfPixel * 2f) + 0.5f);
        }

        /// <summary>
        /// How far the ring can grow from a point before another part of the outline is nearer. Stopping there keeps the two
        /// sides of an inner corner or a narrow gap from overlapping, which would show as dark spots on a faded ring.
        /// </summary>
        private float FindReach(Vector2 point, Vector2 normal)
        {
            float reach = ROW_OFFSETS[ROW_COUNT - 1];
            Vector2 toStart = outline[outline.Length - 1] - point;

            for (int i = 0; i < outline.Length; i++)
            {
                Vector2 toEnd = outline[i] - point;
                reach = Mathf.Min(reach, FindReachToEdge(toStart, toEnd, normal));
                toStart = toEnd;
            }

            return reach;
        }

        /// <summary>
        /// Radius of the circle that touches the outline at the point, grows along the normal and just reaches an edge.
        /// The center of that circle is as far from the edge as from the point.
        /// </summary>
        /// <param name="toStart">From the point to the start of the edge.</param>
        /// <param name="toEnd">From the point to the end of the edge.</param>
        /// <param name="normal">Direction in which the ring grows.</param>
        /// <returns>Infinity when the edge lies behind the point and can never be reached.</returns>
        private float FindReachToEdge(Vector2 toStart, Vector2 toEnd, Vector2 normal)
        {
            float startHeight = Vector2.Dot(toStart, normal);
            float endHeight = Vector2.Dot(toEnd, normal);

            if (startHeight < GameStat.SELECTION_RING_TOLERANCE && endHeight < GameStat.SELECTION_RING_TOLERANCE)
            {
                return float.PositiveInfinity;
            }

            float reach = float.PositiveInfinity;

            if (startHeight >= GameStat.SELECTION_RING_TOLERANCE)
            {
                reach = toStart.sqrMagnitude / (startHeight * 2f);
            }

            if (endHeight >= GameStat.SELECTION_RING_TOLERANCE)
            {
                reach = Mathf.Min(reach, toEnd.sqrMagnitude / (endHeight * 2f));
            }

            Vector2 edge = toEnd - toStart;
            float length = edge.magnitude;
            Vector2 direction = edge / length;
            Vector2 towardEdge = new Vector2(-direction.y, direction.x);
            float distance = Vector2.Dot(toStart, towardEdge);

            if (distance < 0f)
            {
                distance = -distance;
                towardEdge = -towardEdge;
            }

            float middleReach = distance / (1f + Vector2.Dot(normal, towardEdge));
            float touchPosition = Vector2.Dot(normal * middleReach - toStart, direction);

            if (touchPosition > -GameStat.SELECTION_RING_TOLERANCE
                && touchPosition < length + GameStat.SELECTION_RING_TOLERANCE)
            {
                reach = Mathf.Min(reach, middleReach);
            }

            return reach;
        }

        private void AddTriangles()
        {
            for (int i = 0; i < VERTICES.Count; i += ROW_COUNT)
            {
                int next = (i + ROW_COUNT) % VERTICES.Count;

                for (int row = 0; row < ROW_COUNT - 1; row++)
                {
                    TRIANGLES.Add(i + row);
                    TRIANGLES.Add(next + row);
                    TRIANGLES.Add(next + row + 1);
                    TRIANGLES.Add(i + row);
                    TRIANGLES.Add(next + row + 1);
                    TRIANGLES.Add(i + row + 1);
                }
            }
        }

        private Vector2 FindCorner(int index)
        {
            return outline[index % outline.Length];
        }

        /// <summary>Points away from the sticker, because the outline is counterclockwise.</summary>
        private Vector2 FindNormal(int edgeIndex)
        {
            Vector2 edge = FindCorner(edgeIndex + 1) - FindCorner(edgeIndex);
            return new Vector2(edge.y, -edge.x).normalized;
        }

        /// <summary>Angle in radians at the end of an edge. 0 when the corner points into the sticker.</summary>
        private float FindTurn(int edgeIndex)
        {
            float angle = Vector2.SignedAngle(FindNormal(edgeIndex), FindNormal(edgeIndex + 1));
            return Mathf.Max(0f, angle) * Mathf.Deg2Rad;
        }
    }
}
