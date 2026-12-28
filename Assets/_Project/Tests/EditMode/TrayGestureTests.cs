using System.Collections.Generic;
using NUnit.Framework;
using RoomDecor2D.Tray;
using UnityEngine;

namespace RoomDecor2D.Tests
{
    public class TrayGestureTests
    {
        private const float HOLD_SECONDS = 0.25f;
        private const float THRESHOLD = 10f;
        private const double SHORT_PRESS = 0.1;
        private const double LONG_PRESS = 0.5;

        private TrayGesture gesture;
        private int tapCount;
        private int scrollStartCount;
        private int scrollEndCount;
        private int liftCount;
        private int dropCount;
        private int liftCancelCount;
        private List<Vector2> dragPositions;

        [SetUp]
        public void SetUp()
        {
            tapCount = 0;
            scrollStartCount = 0;
            scrollEndCount = 0;
            liftCount = 0;
            dropCount = 0;
            liftCancelCount = 0;
            dragPositions = new List<Vector2>();
            gesture = new TrayGesture(HOLD_SECONDS, THRESHOLD);
            gesture.TapAction += () => tapCount++;
            gesture.ScrollStartAction += () => scrollStartCount++;
            gesture.ScrollEndAction += () => scrollEndCount++;
            gesture.LiftAction += position => liftCount++;
            gesture.DragAction += position => dragPositions.Add(position);
            gesture.DropAction += () => dropCount++;
            gesture.LiftCancelAction += () => liftCancelCount++;
        }

        [Test]
        public void ShortStillPressIsOneTap_AC01()
        {
            gesture.Press(Vector2.zero, false, true);
            gesture.Release(Vector2.zero, SHORT_PRESS);

            Assert.AreEqual(1, tapCount);
            Assert.AreEqual(0, scrollStartCount);
            Assert.AreEqual(TrayGestureState.Idle, gesture.State);
        }

        [Test]
        public void RepeatedTapsAreAllCounted_AC12()
        {
            for (int i = 0; i < 5; i++)
            {
                gesture.Press(Vector2.zero, false, true);
                gesture.Release(Vector2.zero, SHORT_PRESS);
            }

            Assert.AreEqual(5, tapCount);
        }

        [Test]
        public void MovingExactlyTheThresholdIsStillATap_AC01()
        {
            gesture.Press(Vector2.zero, false, true);
            gesture.Move(Vector2.right * THRESHOLD, SHORT_PRESS);
            gesture.Release(Vector2.right * THRESHOLD, SHORT_PRESS);

            Assert.AreEqual(1, tapCount);
        }

        [TestCase(1f, 0f)]
        [TestCase(-1f, 0f)]
        [TestCase(0f, 1f)]
        [TestCase(0f, -1f)]
        [TestCase(1f, 1f)]
        public void PassingTheThresholdScrolls(float x, float y)
        {
            Vector2 position = new Vector2(x, y).normalized * (THRESHOLD + 1f);
            gesture.Press(Vector2.zero, false, true);
            gesture.Move(position, SHORT_PRESS);
            gesture.Release(Vector2.zero, SHORT_PRESS);

            Assert.AreEqual(1, scrollStartCount);
            Assert.AreEqual(1, scrollEndCount);
            Assert.AreEqual(0, tapCount);
        }

        [Test]
        public void JumpSeenOnlyAtReleaseIsNotATap()
        {
            gesture.Press(Vector2.zero, false, true);
            gesture.Release(Vector2.right * (THRESHOLD + 1f), SHORT_PRESS);

            Assert.AreEqual(0, tapCount);
        }

        [TestCase(HOLD_SECONDS)]
        [TestCase(LONG_PRESS)]
        public void ReleaseFromHoldTimeOnIsNotATap(double heldSeconds)
        {
            gesture.Press(Vector2.zero, false, true);
            gesture.Release(Vector2.zero, heldSeconds);

            Assert.AreEqual(0, tapCount);
        }

        [Test]
        public void TouchOnMovingTrayOnlyStopsIt_AC71_AC72()
        {
            gesture.Press(Vector2.zero, true, true);
            Assert.AreEqual(TrayGestureState.Scrolling, gesture.State);

            gesture.Release(Vector2.zero, SHORT_PRESS);
            Assert.AreEqual(0, tapCount);
            Assert.AreEqual(1, scrollEndCount);
        }

        [Test]
        public void TapAfterStoppingTheTrayWorks_AC74()
        {
            gesture.Press(Vector2.zero, true, true);
            gesture.Release(Vector2.zero, SHORT_PRESS);
            gesture.Press(Vector2.zero, false, true);
            gesture.Release(Vector2.zero, SHORT_PRESS);

            Assert.AreEqual(1, tapCount);
        }

        [Test]
        public void CancelIsNotATap()
        {
            gesture.Press(Vector2.zero, false, true);
            gesture.Cancel();

            Assert.AreEqual(0, tapCount);
            Assert.AreEqual(TrayGestureState.Idle, gesture.State);
        }

        [Test]
        public void HoldingStillLiftsBeforeRelease_AC07_AC08()
        {
            gesture.Press(Vector2.zero, false, true);
            gesture.Move(Vector2.right * THRESHOLD, HOLD_SECONDS - 0.001);
            Assert.AreEqual(0, liftCount);

            gesture.Move(Vector2.right * THRESHOLD, HOLD_SECONDS);
            Assert.AreEqual(1, liftCount);
            Assert.AreEqual(TrayGestureState.Lifted, gesture.State);

            gesture.Move(Vector2.right * 500f, LONG_PRESS);
            gesture.Release(Vector2.right * 500f, LONG_PRESS);
            Assert.AreEqual(1, liftCount);
            Assert.AreEqual(0, scrollStartCount);
            Assert.AreEqual(0, tapCount);
        }

        [Test]
        public void HoldingWithoutAUsableStickerDoesNothing()
        {
            gesture.Press(Vector2.zero, false, false);
            gesture.Move(Vector2.zero, LONG_PRESS);
            gesture.Release(Vector2.zero, LONG_PRESS);

            Assert.AreEqual(0, liftCount + tapCount + dropCount + liftCancelCount);
        }

        [TestCase(0f, 1f)]
        [TestCase(0f, -1f)]
        [TestCase(1f, 1f)]
        [TestCase(1f, 0f)]
        public void ScrollNeverBecomesALift_AC03_AC04(float x, float y)
        {
            Vector2 position = new Vector2(x, y).normalized * (THRESHOLD + 1f);
            gesture.Press(Vector2.zero, false, true);
            gesture.Move(position, SHORT_PRESS);
            gesture.Move(position, LONG_PRESS);
            gesture.Move(Vector2.zero, LONG_PRESS);

            Assert.AreEqual(0, liftCount);
            Assert.AreEqual(TrayGestureState.Scrolling, gesture.State);
        }

        [Test]
        public void MoveSeenTogetherWithTheHoldTimeScrolls_AC03()
        {
            gesture.Press(Vector2.zero, false, true);
            gesture.Move(Vector2.up * (THRESHOLD + 1f), LONG_PRESS);

            Assert.AreEqual(0, liftCount);
        }

        [Test]
        public void TouchOnMovingTrayNeverLifts_AC73()
        {
            gesture.Press(Vector2.zero, true, true);
            gesture.Move(Vector2.zero, LONG_PRESS);

            Assert.AreEqual(0, liftCount);
        }

        [Test]
        public void DragStartsPastTheThresholdFromTheLift_AC15()
        {
            Vector2 liftPosition = Vector2.right * THRESHOLD;
            gesture.Press(Vector2.zero, false, true);
            gesture.Move(liftPosition, LONG_PRESS);
            gesture.Move(liftPosition + Vector2.right * THRESHOLD, LONG_PRESS);
            Assert.AreEqual(0, dragPositions.Count);

            Vector2 farPosition = liftPosition + Vector2.right * (THRESHOLD + 1f);
            gesture.Move(farPosition, LONG_PRESS);
            gesture.Move(liftPosition, LONG_PRESS);
            CollectionAssert.AreEqual(new[] { farPosition, liftPosition }, dragPositions);
        }

        [Test]
        public void DropGivesTheFinalPositionFirst_AC18()
        {
            Vector2 endPosition = Vector2.up * 300f;
            Lift();
            gesture.Release(endPosition, LONG_PRESS);

            Assert.AreEqual(endPosition, dragPositions[dragPositions.Count - 1]);
            Assert.AreEqual(1, dropCount);
            Assert.AreEqual(0, liftCancelCount);
        }

        [Test]
        public void ReleaseBeforeDraggingCancels_AC30_AC31()
        {
            Lift();
            gesture.Release(Vector2.up * THRESHOLD, LONG_PRESS);

            Assert.AreEqual(1, liftCancelCount);
            Assert.AreEqual(0, dropCount + tapCount + dragPositions.Count);
        }

        [Test]
        public void NewLimitsApplyToTheNextPress()
        {
            gesture.SetLimits(HOLD_SECONDS, THRESHOLD * 3f);
            gesture.Press(Vector2.zero, false, true);
            gesture.Move(Vector2.right * THRESHOLD * 2f, LONG_PRESS);

            Assert.AreEqual(TrayGestureState.Lifted, gesture.State);
        }

        [Test]
        public void InterruptedDragCancelsOnce()
        {
            Lift();
            gesture.Move(Vector2.up * 300f, LONG_PRESS);
            gesture.Cancel();
            gesture.Cancel();

            Assert.AreEqual(1, liftCancelCount);
            Assert.AreEqual(0, dropCount);
        }

        private void Lift()
        {
            gesture.Press(Vector2.zero, false, true);
            gesture.Move(Vector2.zero, HOLD_SECONDS);
        }
    }
}
