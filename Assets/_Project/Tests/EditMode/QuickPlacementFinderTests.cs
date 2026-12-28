using System.Collections.Generic;
using NUnit.Framework;
using RoomDecor2D.Room;
using UnityEngine;

namespace RoomDecor2D.Tests
{
    public class QuickPlacementFinderTests
    {
        private const float SPACING = 1f;
        private const int RANDOM_SEED = 12345;
        private const float TOLERANCE = 0.0001f;

        /// <summary>Outline from docs/drag-sticker/art.md section 2.2, centered on zero.</summary>
        private readonly Vector2[] ROOM =
        {
            new Vector2(0f, 8.32f),
            new Vector2(9.6f, 3.52f),
            new Vector2(9.6f, -3.53f),
            new Vector2(0f, -8.33f),
            new Vector2(-9.6f, -3.53f),
            new Vector2(-9.6f, 3.52f)
        };

        /// <summary>Visible size of the cat.</summary>
        private readonly Vector2 SMALL_STICKER = new Vector2(1.9f, 2.46f);

        private readonly Rect WHOLE_ROOM_AREA = Rect.MinMaxRect(-20f, -15f, 20f, 25f);

        private QuickPlacementFinder finder;

        [SetUp]
        public void SetUp()
        {
            finder = CreateSeededFinder();
        }

        [Test]
        public void EmptyRoomUsesRoomMiddleAndIgnoresSky_AC09_AC90()
        {
            AssertPlace(new Vector2(0f, -0.005f), Find(WHOLE_ROOM_AREA));
        }

        [Test]
        public void ZoomedInsideRoomUsesVisibleMiddle_AC10()
        {
            AssertPlace(new Vector2(2f, 1f), Find(Rect.MinMaxRect(1f, 0f, 3f, 2f)));
        }

        [Test]
        public void MiddleOfNonRectangularPartIsTheFrameCenter_AC92()
        {
            // Visible part: x 4 to 9.6, y -6.33 to 6.32, cut by a slope above and below.
            AssertPlace(new Vector2(6.8f, -0.005f), Find(Rect.MinMaxRect(4f, -20f, 20f, 20f)));
        }

        /// <summary>
        /// The frame center of a convex part is never in the sky, at worst it is on the border, as for this triangle.
        /// AC-93 therefore cannot happen in the current room. This guards the border case against rounding.
        /// </summary>
        [Test]
        public void FrameCenterOnTheSkyBorderStaysInVisibleRoom_AC93()
        {
            Rect area = Rect.MinMaxRect(4f, 4f, 20f, 20f);
            Vector2 place = Find(area);

            AssertPlace(new Vector2(6.32f, 5.16f), place);
            Assert.IsTrue(IsInRoom(place) && IsInArea(place, area));
        }

        [Test]
        public void PartBehindTheTrayIsNotCounted_AC94()
        {
            AssertPlace(new Vector2(0f, 3.16f), Find(Rect.MinMaxRect(-20f, -2f, 20f, 20f)));
        }

        [Test]
        public void TakenMiddleIsNotUsedAgain_AC11_AC79()
        {
            Vector2 middle = Find(WHOLE_ROOM_AREA);
            Vector2 place = Find(WHOLE_ROOM_AREA, middle);

            Assert.GreaterOrEqual(Vector2.Distance(middle, place), SPACING);
        }

        [Test]
        public void NearbyStickerWithAnotherCenterKeepsTheMiddle_AC80()
        {
            Vector2 middle = Find(WHOLE_ROOM_AREA);
            Vector2 place = Find(WHOLE_ROOM_AREA, middle + Vector2.right * 0.05f);

            AssertPlace(middle, place);
        }

        [Test]
        public void SameRoomGivesDifferentPlaces_AC95()
        {
            Vector2 middle = Find(WHOLE_ROOM_AREA);
            Vector2 firstPlace = Find(WHOLE_ROOM_AREA, middle);
            int differentCount = 0;

            for (int i = 1; i < 10; i++)
            {
                if (Vector2.Distance(firstPlace, Find(WHOLE_ROOM_AREA, middle)) > TOLERANCE)
                {
                    differentCount++;
                }
            }

            Assert.Greater(differentCount, 0);
        }

        [Test]
        public void RandomPlacesKeepTheSpacing_AC96()
        {
            List<Vector2> centers = TapManyTimes(WHOLE_ROOM_AREA, 20);

            Assert.GreaterOrEqual(FindSmallestDistance(centers), SPACING);
        }

        /// <summary>The sticker is too high for the visible part, so only its center has to be inside.</summary>
        [Test]
        public void CrowdedRoomWithoutPlaceForTheWholeSticker_AC97_AC105()
        {
            Rect area = Rect.MinMaxRect(1f, 0f, 3f, 2f);

            AssertEmptiestTriedPlace(area, SMALL_STICKER, TapManyTimes(area, 60), SPACING);
        }

        [Test]
        public void CrowdedRoomKeepsTheWholeStickerBeforeTheSpacing_AC98_AC104()
        {
            const float WIDE_SPACING = 3f;
            Rect area = Rect.MinMaxRect(-4f, -4f, 4f, 4f);
            Vector2 size = new Vector2(5.66f, 5.66f);
            List<Vector2> occupied = new List<Vector2> { Vector2.zero, new Vector2(1f, 0.5f) };
            Vector2 spaciousPlace = new Vector2(-3.9f, -3.9f);

            Vector2 place = AssertEmptiestTriedPlace(area, size, occupied, WIDE_SPACING);

            Assert.IsTrue(IsWholeStickerInside(place, size, area));
            Assert.IsTrue(IsInRoom(spaciousPlace) && FindNearestDistance(spaciousPlace, occupied) >= WIDE_SPACING);
            Assert.IsFalse(IsWholeStickerInside(spaciousPlace, size, area));
        }

        [Test]
        public void SkyAndTrayAreNeverUsed_AC82()
        {
            // Sky on both sides and above, tray over everything below -2.
            AssertManyTaps(Rect.MinMaxRect(-20f, -2f, 20f, 20f), 300);
        }

        [Test]
        public void RandomPlacesAreSpreadEvenly()
        {
            const int SAMPLE_COUNT = 20000;
            Vector2 middle = Find(WHOLE_ROOM_AREA);
            int centerStripCount = 0;
            int gableCount = 0;

            for (int i = 0; i < SAMPLE_COUNT; i++)
            {
                Vector2 place = finder.FindCenter(ROOM, WHOLE_ROOM_AREA, Vector2.zero, new[] { middle }, 0f);

                if (Mathf.Abs(place.x) < 3.2f)
                {
                    centerStripCount++;
                }

                if (place.y > 3.52f)
                {
                    gableCount++;
                }
            }

            // Shares of the room area: strip 96.32 and top triangle 46.08, out of 227.52.
            Assert.AreEqual(0.4233f, (float)centerStripCount / SAMPLE_COUNT, 0.015f);
            Assert.AreEqual(0.2025f, (float)gableCount / SAMPLE_COUNT, 0.015f);
        }

        [Test]
        public void ManyTapsStayInVisibleRoomAndNeverCoincide_AC12_AC75_AC81()
        {
            AssertManyTaps(WHOLE_ROOM_AREA, 300);
            AssertManyTaps(Rect.MinMaxRect(1f, 0f, 3f, 2f), 100);
            AssertManyTaps(Rect.MinMaxRect(6f, 4f, 20f, 20f), 100);
        }

        [TestCase(1.9f, 2.46f, TestName = "WholeStickerStaysInVisibleRoom_AC99(Cat)")]
        [TestCase(5.66f, 5.66f, TestName = "WholeStickerStaysInVisibleRoom_AC99(Sofa)")]
        [TestCase(7.32f, 3.74f, TestName = "WholeStickerStaysInVisibleRoom_AC99(Rug)")]
        public void WholeStickerStaysInVisibleRoom_AC99(float width, float height)
        {
            Vector2 size = new Vector2(width, height);
            Rect trayCoversFloor = Rect.MinMaxRect(-20f, -4f, 20f, 20f);

            AssertWholeStickerFits(WHOLE_ROOM_AREA, size);
            AssertWholeStickerFits(trayCoversFloor, size);
        }

        [Test]
        public void PlaceThatJustFitsIsFound_AC99()
        {
            // Only 0.02 wide: random tries over the whole part would nearly always miss it.
            AssertWholeStickerFits(Rect.MinMaxRect(-3f, -3f, 3f, 3f), new Vector2(5.98f, 5.98f));
        }

        [Test]
        public void TooLargeStickerKeepsItsCenterInVisibleRoom_AC100_AC101()
        {
            Rect area = Rect.MinMaxRect(1f, 0f, 3f, 2f);
            Vector2 middle = Find(area);

            for (int i = 0; i < 100; i++)
            {
                Vector2 place = finder.FindCenter(ROOM, area, new Vector2(7.32f, 3.74f), new[] { middle }, 0.5f);
                Assert.IsTrue(IsInRoom(place) && IsInArea(place, area), $"Outside: {place}");
                Assert.GreaterOrEqual(Vector2.Distance(middle, place), 0.5f);
            }
        }

        [Test]
        public void MiddleIsUsedEvenWhenTheStickerSticksOut_AC102()
        {
            Rect area = Rect.MinMaxRect(1f, 0f, 3f, 2f);
            Vector2 place = finder.FindCenter(ROOM, area, new Vector2(5.66f, 5.66f), new Vector2[0], SPACING);

            AssertPlace(new Vector2(2f, 1f), place);
        }

        /// <summary>Checks the found place against a list of all the places tried in a room without enough spacing.</summary>
        private Vector2 AssertEmptiestTriedPlace(Rect area, Vector2 size, List<Vector2> occupied, float spacing)
        {
            finder = CreateSeededFinder();
            QuickPlacementFinder candidateFinder = CreateSeededFinder();
            Vector2 expectedPlace = Vector2.zero;
            float largestDistance = -1f;

            // Without spacing every search takes its first try, so the same seed lists the tries one by one.
            for (int i = 0; i < GameStat.STICKER_RANDOM_PLACE_ATTEMPTS; i++)
            {
                Vector2 candidate = candidateFinder.FindCenter(ROOM, area, size, occupied, 0f);
                float distance = FindNearestDistance(candidate, occupied);

                if (distance > largestDistance)
                {
                    largestDistance = distance;
                    expectedPlace = candidate;
                }
            }

            Vector2 place = finder.FindCenter(ROOM, area, size, occupied, spacing);

            Assert.Less(largestDistance, spacing, "The room is not crowded enough for this test.");
            AssertPlace(expectedPlace, place);
            return place;
        }

        private void AssertWholeStickerFits(Rect area, Vector2 size)
        {
            Vector2 middle = Find(area);

            for (int i = 0; i < 300; i++)
            {
                Vector2 place = finder.FindCenter(ROOM, area, size, new[] { middle }, 0f);
                Assert.IsTrue(IsWholeStickerInside(place, size, area), $"Sticks out: {place}");
            }
        }

        private bool IsWholeStickerInside(Vector2 center, Vector2 size, Rect area)
        {
            Vector2 rising = size * 0.5f;
            Vector2 falling = new Vector2(rising.x, -rising.y);
            return IsInRoom(center + rising) && IsInArea(center + rising, area)
                && IsInRoom(center - rising) && IsInArea(center - rising, area)
                && IsInRoom(center + falling) && IsInArea(center + falling, area)
                && IsInRoom(center - falling) && IsInArea(center - falling, area);
        }

        private QuickPlacementFinder CreateSeededFinder()
        {
            System.Random random = new System.Random(RANDOM_SEED);
            return new QuickPlacementFinder(() => (float)random.NextDouble());
        }

        private Vector2 Find(Rect area, params Vector2[] occupied)
        {
            return finder.FindCenter(ROOM, area, SMALL_STICKER, occupied, SPACING);
        }

        private List<Vector2> TapManyTimes(Rect area, int count)
        {
            List<Vector2> centers = new List<Vector2>();

            for (int i = 0; i < count; i++)
            {
                centers.Add(finder.FindCenter(ROOM, area, SMALL_STICKER, centers, SPACING));
            }

            return centers;
        }

        private void AssertManyTaps(Rect area, int count)
        {
            List<Vector2> centers = TapManyTimes(area, count);

            for (int i = 0; i < centers.Count; i++)
            {
                Assert.IsTrue(IsInRoom(centers[i]) && IsInArea(centers[i], area), $"Tap {i} is outside: {centers[i]}");
            }

            Assert.Greater(FindSmallestDistance(centers), GameStat.STICKER_SAME_PLACE_DISTANCE);
        }

        private float FindSmallestDistance(List<Vector2> centers)
        {
            float smallestDistance = float.PositiveInfinity;

            for (int i = 1; i < centers.Count; i++)
            {
                smallestDistance = Mathf.Min(smallestDistance, FindNearestDistance(centers[i], centers.GetRange(0, i)));
            }

            return smallestDistance;
        }

        private float FindNearestDistance(Vector2 point, List<Vector2> centers)
        {
            float nearestDistance = float.PositiveInfinity;

            for (int i = 0; i < centers.Count; i++)
            {
                nearestDistance = Mathf.Min(nearestDistance, Vector2.Distance(point, centers[i]));
            }

            return nearestDistance;
        }

        private bool IsInArea(Vector2 point, Rect area)
        {
            return point.x >= area.xMin - TOLERANCE && point.x <= area.xMax + TOLERANCE
                && point.y >= area.yMin - TOLERANCE && point.y <= area.yMax + TOLERANCE;
        }

        private bool IsInRoom(Vector2 point)
        {
            float wallTop = 8.32f - Mathf.Abs(point.x) * 0.5f;
            float floorBottom = -8.33f + Mathf.Abs(point.x) * 0.5f;
            return Mathf.Abs(point.x) <= 9.6f + TOLERANCE
                && point.y <= wallTop + TOLERANCE
                && point.y >= floorBottom - TOLERANCE;
        }

        private void AssertPlace(Vector2 expected, Vector2 actual)
        {
            Assert.Less(Vector2.Distance(expected, actual), TOLERANCE, $"Expected {expected}, got {actual}");
        }
    }
}
