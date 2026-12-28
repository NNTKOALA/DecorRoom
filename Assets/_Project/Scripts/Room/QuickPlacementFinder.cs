using System;
using System.Collections.Generic;
using UnityEngine;

namespace RoomDecor2D.Room
{
    /// <summary>
    /// Finds where the center of a quickly tapped sticker goes. The room outline must be convex, all in world units.
    /// </summary>
    public class QuickPlacementFinder
    {
        private readonly Func<float> RANDOM_SOURCE;
        private readonly List<Vector2> VISIBLE_ROOM_CORNERS = new List<Vector2>();

        private List<Vector2> visibleCorners = new List<Vector2>();
        private List<Vector2> clippedCorners = new List<Vector2>();

        /// <param name="randomSource">Gives an evenly distributed number from 0 to 1 at each call.</param>
        public QuickPlacementFinder(Func<float> randomSource)
        {
            RANDOM_SOURCE = randomSource;
        }

        /// <summary>
        /// Uses the middle of the visible room part (P-18), or a random place in that part when a sticker already has
        /// the same center (P-20). A random place holds the whole sticker when it fits (P-21), the middle does not have to.
        /// </summary>
        /// <param name="roomCorners">Corners of the room outline, without the sky.</param>
        /// <param name="visibleArea">Area of the world on screen that the tray does not cover.</param>
        /// <param name="stickerSize">Size of the frame around the visible part, white outline included.</param>
        /// <param name="occupiedCenters">Centers of the stickers already in the room.</param>
        /// <param name="minimumSpacing">Wanted distance from a random place to every other center.</param>
        /// <returns>Center for the new sticker.</returns>
        public Vector2 FindCenter(
            IReadOnlyList<Vector2> roomCorners,
            Rect visibleArea,
            Vector2 stickerSize,
            IReadOnlyList<Vector2> occupiedCenters,
            float minimumSpacing)
        {
            FindVisibleCorners(roomCorners, visibleArea);
            Vector2 middle = FindMiddle();

            if (FindNearestDistance(middle, occupiedCenters) >= GameStat.STICKER_SAME_PLACE_DISTANCE)
            {
                return middle;
            }

            // In a crowded room the whole sticker comes before the spacing (P-22).
            KeepCentersOfWholeSticker(stickerSize);
            return FindRandomPlace(occupiedCenters, minimumSpacing);
        }

        /// <summary>
        /// Narrows the visible corners to the centers that keep the whole sticker frame inside, by moving every border
        /// inward by the reach of the frame toward it. Changes nothing when the sticker is too large for the part.
        /// </summary>
        private void KeepCentersOfWholeSticker(Vector2 stickerSize)
        {
            VISIBLE_ROOM_CORNERS.Clear();
            VISIBLE_ROOM_CORNERS.AddRange(visibleCorners);
            Vector2 innerPoint = FindAverageCorner();

            for (int i = 0; i < VISIBLE_ROOM_CORNERS.Count; i++)
            {
                Vector2 corner = VISIBLE_ROOM_CORNERS[i];
                Vector2 side = VISIBLE_ROOM_CORNERS[(i + 1) % VISIBLE_ROOM_CORNERS.Count] - corner;
                Vector2 inwardNormal = Vector2.Perpendicular(side).normalized;

                if (Vector2.Dot(innerPoint - corner, inwardNormal) < 0f)
                {
                    inwardNormal = -inwardNormal;
                }

                float frameReach = (Mathf.Abs(inwardNormal.x) * stickerSize.x + Mathf.Abs(inwardNormal.y) * stickerSize.y) * 0.5f;
                ClipVisibleCorners(inwardNormal, Vector2.Dot(corner, inwardNormal) + frameReach);
            }

            if (visibleCorners.Count < Constant.MINIMUM_POLYGON_CORNERS)
            {
                visibleCorners.Clear();
                visibleCorners.AddRange(VISIBLE_ROOM_CORNERS);
            }
        }

        private Vector2 FindAverageCorner()
        {
            Vector2 total = Vector2.zero;

            for (int i = 0; i < visibleCorners.Count; i++)
            {
                total += visibleCorners[i];
            }

            return total / visibleCorners.Count;
        }

        private void FindVisibleCorners(IReadOnlyList<Vector2> roomCorners, Rect visibleArea)
        {
            visibleCorners.Clear();
            visibleCorners.AddRange(roomCorners);

            ClipVisibleCorners(Vector2.right, visibleArea.xMin);
            ClipVisibleCorners(Vector2.left, -visibleArea.xMax);
            ClipVisibleCorners(Vector2.up, visibleArea.yMin);
            ClipVisibleCorners(Vector2.down, -visibleArea.yMax);

            if (visibleCorners.Count < Constant.MINIMUM_POLYGON_CORNERS)
            {
                //TODO: F-01 is not decided (no part of the room is visible). It needs zoom-pan to happen; use the whole room.
                visibleCorners.Clear();
                visibleCorners.AddRange(roomCorners);
            }
        }

        /// <summary>Keeps the part of the visible corners on the inner side of one border line.</summary>
        /// <param name="inwardNormal">Direction from the border to the kept side.</param>
        /// <param name="borderDistance">Position of the border along the normal.</param>
        private void ClipVisibleCorners(Vector2 inwardNormal, float borderDistance)
        {
            clippedCorners.Clear();

            for (int i = 0; i < visibleCorners.Count; i++)
            {
                Vector2 corner = visibleCorners[i];
                Vector2 nextCorner = visibleCorners[(i + 1) % visibleCorners.Count];
                float depth = Vector2.Dot(corner, inwardNormal) - borderDistance;
                float nextDepth = Vector2.Dot(nextCorner, inwardNormal) - borderDistance;

                if (depth >= 0f)
                {
                    clippedCorners.Add(corner);
                }

                if (depth * nextDepth < 0f)
                {
                    clippedCorners.Add(Vector2.Lerp(corner, nextCorner, depth / (depth - nextDepth)));
                }
            }

            (visibleCorners, clippedCorners) = (clippedCorners, visibleCorners);
        }

        private Vector2 FindMiddle()
        {
            Vector2 minimum = visibleCorners[0];
            Vector2 maximum = visibleCorners[0];

            for (int i = 1; i < visibleCorners.Count; i++)
            {
                minimum = Vector2.Min(minimum, visibleCorners[i]);
                maximum = Vector2.Max(maximum, visibleCorners[i]);
            }

            Vector2 frameCenter = (minimum + maximum) * 0.5f;

            if (IsVisibleRoom(frameCenter))
            {
                return frameCenter;
            }

            return FindNearestBorderPoint(frameCenter);
        }

        private Vector2 FindNearestBorderPoint(Vector2 point)
        {
            Vector2 nearestPoint = visibleCorners[0];

            for (int i = 0; i < visibleCorners.Count; i++)
            {
                Vector2 borderPoint = FindNearestPointOnSide(point, i);

                if ((borderPoint - point).sqrMagnitude < (nearestPoint - point).sqrMagnitude)
                {
                    nearestPoint = borderPoint;
                }
            }

            return nearestPoint;
        }

        private Vector2 FindNearestPointOnSide(Vector2 point, int sideIndex)
        {
            Vector2 sideStart = visibleCorners[sideIndex];
            Vector2 side = visibleCorners[(sideIndex + 1) % visibleCorners.Count] - sideStart;

            if (side.sqrMagnitude <= Mathf.Epsilon)
            {
                return sideStart;
            }

            float ratio = Mathf.Clamp01(Vector2.Dot(point - sideStart, side) / side.sqrMagnitude);
            return sideStart + side * ratio;
        }

        /// <summary>A point is inside a convex outline when it is on the same side of every border.</summary>
        private bool IsVisibleRoom(Vector2 point)
        {
            bool hasLeftSide = false;
            bool hasRightSide = false;

            for (int i = 0; i < visibleCorners.Count; i++)
            {
                Vector2 corner = visibleCorners[i];
                Vector2 side = visibleCorners[(i + 1) % visibleCorners.Count] - corner;
                Vector2 toPoint = point - corner;
                float cross = side.x * toPoint.y - side.y * toPoint.x;
                hasLeftSide |= cross > 0f;
                hasRightSide |= cross < 0f;
            }

            return !(hasLeftSide && hasRightSide);
        }

        /// <summary>Takes the first random place with enough spacing, or the emptiest one tried in a crowded room.</summary>
        private Vector2 FindRandomPlace(IReadOnlyList<Vector2> occupiedCenters, float minimumSpacing)
        {
            float totalArea = FindVisibleRoomSize();
            Vector2 emptiestPlace = visibleCorners[0];
            float largestDistance = -1f;

            for (int i = 0; i < GameStat.STICKER_RANDOM_PLACE_ATTEMPTS && largestDistance < minimumSpacing; i++)
            {
                Vector2 place = PickRandomPoint(totalArea);
                float distance = FindNearestDistance(place, occupiedCenters);

                if (distance > largestDistance)
                {
                    emptiestPlace = place;
                    largestDistance = distance;
                }
            }

            return emptiestPlace;
        }

        /// <summary>
        /// Splits the visible part into triangles around its first corner and picks one by its size, so every point of
        /// the part is equally likely.
        /// </summary>
        private Vector2 PickRandomPoint(float totalArea)
        {
            float remainingArea = RANDOM_SOURCE() * totalArea;
            int triangleIndex = 1;

            while (triangleIndex < visibleCorners.Count - 2 && remainingArea > FindTriangleSize(triangleIndex))
            {
                remainingArea -= FindTriangleSize(triangleIndex);
                triangleIndex++;
            }

            // The square root evens out the density, which otherwise grows toward the first corner.
            float distanceRatio = Mathf.Sqrt(RANDOM_SOURCE());
            Vector2 farPoint = Vector2.Lerp(
                visibleCorners[triangleIndex],
                visibleCorners[triangleIndex + 1],
                RANDOM_SOURCE());
            return Vector2.Lerp(visibleCorners[0], farPoint, distanceRatio);
        }

        private float FindVisibleRoomSize()
        {
            float totalArea = 0f;

            for (int i = 1; i < visibleCorners.Count - 1; i++)
            {
                totalArea += FindTriangleSize(i);
            }

            return totalArea;
        }

        private float FindTriangleSize(int triangleIndex)
        {
            Vector2 firstSide = visibleCorners[triangleIndex] - visibleCorners[0];
            Vector2 secondSide = visibleCorners[triangleIndex + 1] - visibleCorners[0];
            return Mathf.Abs(firstSide.x * secondSide.y - firstSide.y * secondSide.x) * 0.5f;
        }

        private float FindNearestDistance(Vector2 point, IReadOnlyList<Vector2> occupiedCenters)
        {
            float nearestDistance = float.PositiveInfinity;

            for (int i = 0; i < occupiedCenters.Count; i++)
            {
                nearestDistance = Mathf.Min(nearestDistance, Vector2.Distance(point, occupiedCenters[i]));
            }

            return nearestDistance;
        }
    }
}
