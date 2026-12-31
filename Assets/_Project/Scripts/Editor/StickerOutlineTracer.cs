using System.Collections.Generic;
using UnityEngine;

namespace RoomDecor2D.Editor
{
    /// <summary>Follows the outer edge of the visible part of an image. Positions are in pixels from the lower left corner.</summary>
    public class StickerOutlineTracer
    {
        /// <summary>Largest gap between the simplified outline and the real edge.</summary>
        private const float SIMPLIFY_TOLERANCE = 1.5f;

        private readonly Vector2Int[] NEIGHBORS = { Vector2Int.right, Vector2Int.up, Vector2Int.left, Vector2Int.down };

        private bool[] visiblePixels;
        private int width;
        private int height;

        /// <summary>Traces around the part that holds the lowest visible pixel.</summary>
        /// <param name="newVisiblePixels">Row by row from the bottom. Must contain a visible pixel.</param>
        /// <param name="newWidth">Pixels per row.</param>
        /// <param name="newHeight">Number of rows.</param>
        /// <returns>The outer edge, counterclockwise, without repeating the first point.</returns>
        public Vector2[] Trace(bool[] newVisiblePixels, int newWidth, int newHeight)
        {
            visiblePixels = newVisiblePixels;
            width = newWidth;
            height = newHeight;
            return Simplify(FollowEdge(FindFirstVisiblePixel()));
        }

        /// <summary>Counts the visible parts that do not touch each other. Pixels that share only a corner do not touch.</summary>
        public int CountParts(bool[] pixels, int pixelWidth, int pixelHeight)
        {
            bool[] remainingPixels = (bool[])pixels.Clone();
            int partCount = 0;

            for (int i = 0; i < remainingPixels.Length; i++)
            {
                if (remainingPixels[i])
                {
                    ErasePart(remainingPixels, new Vector2Int(i % pixelWidth, i / pixelWidth), pixelWidth, pixelHeight);
                    partCount++;
                }
            }

            return partCount;
        }

        private void ErasePart(bool[] remainingPixels, Vector2Int start, int pixelWidth, int pixelHeight)
        {
            RectInt image = new RectInt(0, 0, pixelWidth, pixelHeight);
            Stack<Vector2Int> openPixels = new Stack<Vector2Int>();
            openPixels.Push(start);

            while (openPixels.Count > 0)
            {
                Vector2Int pixel = openPixels.Pop();

                if (!image.Contains(pixel) || !remainingPixels[pixel.y * pixelWidth + pixel.x])
                {
                    continue;
                }

                remainingPixels[pixel.y * pixelWidth + pixel.x] = false;

                for (int i = 0; i < NEIGHBORS.Length; i++)
                {
                    openPixels.Push(pixel + NEIGHBORS[i]);
                }
            }
        }

        private Vector2Int FindFirstVisiblePixel()
        {
            int index = System.Array.IndexOf(visiblePixels, true);
            return new Vector2Int(index % width, index / width);
        }

        /// <summary>
        /// Walks along pixel borders with the visible part on the left. Starts under the lowest visible pixel, whose lower
        /// border is always on the outer edge.
        /// </summary>
        private List<Vector2> FollowEdge(Vector2Int start)
        {
            List<Vector2> corners = new List<Vector2>();
            Vector2Int position = start;
            Vector2Int direction = Vector2Int.right;

            do
            {
                position += direction;
                Vector2Int left = new Vector2Int(-direction.y, direction.x);
                Vector2Int newDirection = direction;

                if (!IsVisibleAhead(position, direction, left))
                {
                    newDirection = left;
                }
                else if (IsVisibleAhead(position, direction, -left))
                {
                    newDirection = -left;
                }

                if (newDirection != direction)
                {
                    corners.Add(position);
                    direction = newDirection;
                }
            }
            while (position != start || direction != Vector2Int.right);

            return corners;
        }

        /// <summary>Looks at the pixel ahead of a pixel corner, on one side of the walking direction.</summary>
        private bool IsVisibleAhead(Vector2Int corner, Vector2Int direction, Vector2Int side)
        {
            Vector2Int offset = direction + side;
            int x = corner.x + (offset.x - 1) / 2;
            int y = corner.y + (offset.y - 1) / 2;
            return x >= 0 && x < width && y >= 0 && y < height && visiblePixels[y * width + x];
        }

        /// <summary>Douglas-Peucker on a closed line, split at the first corner and the corner farthest from it.</summary>
        private Vector2[] Simplify(List<Vector2> corners)
        {
            int farthestIndex = 0;

            for (int i = 1; i < corners.Count; i++)
            {
                if ((corners[i] - corners[0]).sqrMagnitude > (corners[farthestIndex] - corners[0]).sqrMagnitude)
                {
                    farthestIndex = i;
                }
            }

            corners.Add(corners[0]);
            List<Vector2> keptCorners = new List<Vector2>();
            KeepCorners(corners, 0, farthestIndex, keptCorners);
            KeepCorners(corners, farthestIndex, corners.Count - 1, keptCorners);
            return keptCorners.ToArray();
        }

        /// <summary>Keeps the first corner of a stretch and the ones needed in between, not the last one.</summary>
        private void KeepCorners(List<Vector2> corners, int first, int last, List<Vector2> keptCorners)
        {
            int farthestIndex = first;
            float farthestDistance = 0f;

            for (int i = first + 1; i < last; i++)
            {
                float distance = FindDistanceToSegment(corners[i], corners[first], corners[last]);

                if (distance > farthestDistance)
                {
                    farthestIndex = i;
                    farthestDistance = distance;
                }
            }

            if (farthestDistance <= SIMPLIFY_TOLERANCE)
            {
                keptCorners.Add(corners[first]);
                return;
            }

            KeepCorners(corners, first, farthestIndex, keptCorners);
            KeepCorners(corners, farthestIndex, last, keptCorners);
        }

        private float FindDistanceToSegment(Vector2 point, Vector2 start, Vector2 end)
        {
            Vector2 segment = end - start;
            float progress = Mathf.Clamp01(Vector2.Dot(point - start, segment) / segment.sqrMagnitude);
            return Vector2.Distance(point, start + segment * progress);
        }
    }
}
