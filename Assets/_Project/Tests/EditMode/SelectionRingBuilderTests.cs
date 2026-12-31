using System.Collections.Generic;
using NUnit.Framework;
using RoomDecor2D.Data;
using RoomDecor2D.Room;
using UnityEditor;
using UnityEngine;

namespace RoomDecor2D.Tests
{
    /// <summary>Uses the scale of the room on a screen 1080 pixels wide: 3 pixels per dp.</summary>
    public class SelectionRingBuilderTests
    {
        private const string STICKER_FOLDER = "Assets/_Project/Data/Stickers";
        private const float UNITS_PER_PIXEL = 0.0185f;
        private const float UNITS_PER_DP = UNITS_PER_PIXEL * 3f;
        private const float RING_WIDTH = UNITS_PER_DP * 4f;
        private const float DASH_PERIOD = UNITS_PER_DP * 13f;
        private const float PROBE_STEP = 0.0237f;
        private const int ROW_COUNT = 6;

        private Mesh mesh;
        private SelectionRingBuilder builder;

        [SetUp]
        public void SetUp()
        {
            mesh = new Mesh();
            builder = new SelectionRingBuilder();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(mesh);
        }

        /// <summary>
        /// Every point of the ring must be painted once. Twice shows as a dark spot when the ring fades, never is a hole.
        /// </summary>
        [Test]
        public void RingCoversItsWidthOnceAroundEverySticker_AC15_AC51()
        {
            string[] guids = AssetDatabase.FindAssets("t:StickerDefinition", new[] { STICKER_FOLDER });
            Assert.AreEqual(10, guids.Length);

            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                AssertPaintedOnce(AssetDatabase.LoadAssetAtPath<StickerDefinition>(path));
            }
        }

        [Test]
        public void SolidRingHasTwoColorsAndDashedRingHasGaps_AC15()
        {
            Vector2[] square = CreateSquare(2f);
            builder.Build(mesh, square, UNITS_PER_DP, UNITS_PER_PIXEL, false);
            Assert.AreEqual(0, CountDashes());
            AssertOuterBandIsUnbroken();

            builder.Build(mesh, square, UNITS_PER_DP, UNITS_PER_PIXEL, true);
            Assert.AreEqual(Mathf.RoundToInt(8f / DASH_PERIOD), CountDashes(), 1f);
            AssertOuterBandIsUnbroken();
        }

        [Test]
        public void DashesHaveTheSameLengthAllAround()
        {
            builder.Build(mesh, CreateSquare(2f), UNITS_PER_DP, UNITS_PER_PIXEL, true);
            List<float> dashLengths = FindDashLengths();
            Assert.Greater(dashLengths.Count, 4);

            for (int i = 0; i < dashLengths.Count; i++)
            {
                Assert.AreEqual(8f * UNITS_PER_DP, dashLengths[i], 1.5f * UNITS_PER_DP, $"Dash {i}");
            }
        }

        [Test]
        public void WidthFollowsTheZoom()
        {
            builder.Build(mesh, CreateSquare(2f), UNITS_PER_DP, UNITS_PER_PIXEL, false);
            mesh.RecalculateBounds();
            Assert.AreEqual(1f + RING_WIDTH, mesh.bounds.extents.x, UNITS_PER_PIXEL);

            builder.Build(mesh, CreateSquare(2f), UNITS_PER_DP * 0.5f, UNITS_PER_PIXEL * 0.5f, false);
            mesh.RecalculateBounds();
            Assert.AreEqual(1f + RING_WIDTH * 0.5f, mesh.bounds.extents.x, UNITS_PER_PIXEL);
        }

        private void AssertPaintedOnce(StickerDefinition definition)
        {
            Vector2[] outline = definition.Mask.Outline;
            builder.Build(mesh, outline, UNITS_PER_DP, UNITS_PER_PIXEL, true);
            Vector3[] vertices = mesh.vertices;
            int[] triangles = mesh.triangles;
            Rect frame = definition.Mask.VisibleBounds;
            int probeCount = 0;
            int holeCount = 0;
            int doubleCount = 0;

            for (float x = frame.xMin - RING_WIDTH; x < frame.xMax + RING_WIDTH; x += PROBE_STEP)
            {
                for (float y = frame.yMin - RING_WIDTH; y < frame.yMax + RING_WIDTH; y += PROBE_STEP)
                {
                    Vector2 point = new Vector2(x, y);
                    float distance = FindDistance(outline, point);

                    if (distance < UNITS_PER_PIXEL || distance > RING_WIDTH - UNITS_PER_PIXEL || IsInside(outline, point))
                    {
                        continue;
                    }

                    int paintCount = CountTrianglesAt(vertices, triangles, point);
                    probeCount++;

                    if (paintCount == 0)
                    {
                        holeCount++;
                    }

                    if (paintCount > 1)
                    {
                        doubleCount++;
                    }
                }
            }

            string message = $"{definition.name}: {probeCount} points, {holeCount} holes, {doubleCount} painted twice, "
                + $"{vertices.Length} vertices";
            TestContext.WriteLine(message);
            Assert.Greater(probeCount, 500, message);
            Assert.LessOrEqual(holeCount, probeCount * 0.002f, message);
            Assert.LessOrEqual(doubleCount, probeCount * 0.002f, message);
        }

        private int CountTrianglesAt(Vector3[] vertices, int[] triangles, Vector2 point)
        {
            int count = 0;

            for (int i = 0; i < triangles.Length; i += 3)
            {
                float first = FindSide(vertices[triangles[i]], vertices[triangles[i + 1]], point);
                float second = FindSide(vertices[triangles[i + 1]], vertices[triangles[i + 2]], point);
                float third = FindSide(vertices[triangles[i + 2]], vertices[triangles[i]], point);

                if ((first > 0f && second > 0f && third > 0f) || (first < 0f && second < 0f && third < 0f))
                {
                    count++;
                }
            }

            return count;
        }

        private float FindSide(Vector2 start, Vector2 end, Vector2 point)
        {
            return (end.x - start.x) * (point.y - start.y) - (end.y - start.y) * (point.x - start.x);
        }

        private float FindDistance(Vector2[] outline, Vector2 point)
        {
            float distance = float.PositiveInfinity;

            for (int i = 0; i < outline.Length; i++)
            {
                Vector2 edge = outline[(i + 1) % outline.Length] - outline[i];
                float progress = Mathf.Clamp01(Vector2.Dot(point - outline[i], edge) / edge.sqrMagnitude);
                distance = Mathf.Min(distance, (outline[i] + edge * progress - point).magnitude);
            }

            return distance;
        }

        private bool IsInside(Vector2[] outline, Vector2 point)
        {
            bool isInside = false;

            for (int i = 0; i < outline.Length; i++)
            {
                Vector2 start = outline[i];
                Vector2 end = outline[(i + 1) % outline.Length];

                if (start.y > point.y != end.y > point.y
                    && point.x < (end.x - start.x) * (point.y - start.y) / (end.y - start.y) + start.x)
                {
                    isInside = !isInside;
                }
            }

            return isInside;
        }

        private int CountDashes()
        {
            return FindDashLengths().Count;
        }

        /// <summary>Measured in the middle of the dark band, where the builder measures them too.</summary>
        private List<float> FindDashLengths()
        {
            Vector3[] vertices = mesh.vertices;
            Color[] colors = mesh.colors;
            List<float> lengths = new List<float>();
            int sampleCount = vertices.Length / ROW_COUNT;
            float length = 0f;

            // Starts in the first gap so that no dash is cut in two.
            int firstGap = 0;

            while (firstGap < sampleCount && IsDark(colors, firstGap))
            {
                firstGap++;
            }

            if (firstGap == sampleCount)
            {
                return lengths;
            }

            for (int i = firstGap; i < firstGap + sampleCount; i++)
            {
                int sample = i % sampleCount;
                int next = (i + 1) % sampleCount;

                if (IsDark(colors, sample) && IsDark(colors, next))
                {
                    length += (FindBandCenter(vertices, next) - FindBandCenter(vertices, sample)).magnitude;
                }
                else if (length > 0f)
                {
                    lengths.Add(length);
                    length = 0f;
                }
            }

            return lengths;
        }

        private Vector3 FindBandCenter(Vector3[] vertices, int sample)
        {
            return (vertices[sample * ROW_COUNT + 1] + vertices[sample * ROW_COUNT + 2]) * 0.5f;
        }

        private bool IsDark(Color[] colors, int sample)
        {
            return colors[sample * ROW_COUNT + 1].r < 0.4f;
        }

        private void AssertOuterBandIsUnbroken()
        {
            Color[] colors = mesh.colors;

            for (int i = 3; i < colors.Length; i += ROW_COUNT)
            {
                Assert.Greater(colors[i].r, 0.9f);
            }
        }

        private Vector2[] CreateSquare(float size)
        {
            float half = size * 0.5f;
            return new[]
            {
                new Vector2(-half, -half),
                new Vector2(half, -half),
                new Vector2(half, half),
                new Vector2(-half, half)
            };
        }
    }
}
