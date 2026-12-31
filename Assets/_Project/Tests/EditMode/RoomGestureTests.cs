using System.Collections.Generic;
using NUnit.Framework;
using RoomDecor2D.Room;
using UnityEngine;

namespace RoomDecor2D.Tests
{
    public class RoomGestureTests
    {
        private const float THRESHOLD = 30f;

        private readonly Vector2 PRESS = new Vector2(100f, 100f);

        private RoomGesture gesture;
        private int tapCount;

        [SetUp]
        public void SetUp()
        {
            gesture = new RoomGesture();
            tapCount = 0;
            gesture.TapAction += () => tapCount++;
        }

        [Test]
        public void ExactlyTheThresholdIsStillATap_AC35()
        {
            gesture.Press(PRESS, THRESHOLD);
            gesture.Release(PRESS + Vector2.right * THRESHOLD);
            Assert.AreEqual(1, tapCount);
        }

        [Test]
        public void PastTheThresholdIsNotATapInAnyDirection()
        {
            Vector2[] directions = { Vector2.up, Vector2.down, Vector2.left, Vector2.right, new Vector2(0.8f, 0.6f) };

            for (int i = 0; i < directions.Length; i++)
            {
                gesture.Press(PRESS, THRESHOLD);
                gesture.Release(PRESS + directions[i] * (THRESHOLD + 0.5f));
            }

            Assert.AreEqual(0, tapCount);
        }

        [Test]
        public void ReturningToThePressIsStillADrag()
        {
            gesture.Press(PRESS, THRESHOLD);
            gesture.Move(PRESS + Vector2.up * (THRESHOLD + 1f));
            Assert.AreEqual(RoomGestureState.Dragging, gesture.State);
            gesture.Release(PRESS);
            Assert.AreEqual(0, tapCount);
        }

        [Test]
        public void DragStartsOnceAndFollowsUntilTheDrop()
        {
            List<string> calls = RecordDrag();
            gesture.Press(PRESS, THRESHOLD);
            gesture.Move(PRESS + Vector2.right * THRESHOLD);
            CollectionAssert.IsEmpty(calls);
            gesture.Move(PRESS + Vector2.right * 200f);
            gesture.Release(PRESS);
            CollectionAssert.AreEqual(new[] { "start", "300", "100", "drop" }, calls);
        }

        [Test]
        public void JumpAndReleaseInOneFrameIsADrag()
        {
            List<string> calls = RecordDrag();
            gesture.Press(PRESS, THRESHOLD);
            gesture.Release(PRESS + Vector2.right * 200f);
            CollectionAssert.AreEqual(new[] { "start", "300", "drop" }, calls);
            Assert.AreEqual(0, tapCount);
        }

        [Test]
        public void OnlyADragIsCanceled()
        {
            List<string> calls = RecordDrag();
            gesture.Press(PRESS, THRESHOLD);
            gesture.Cancel();
            CollectionAssert.IsEmpty(calls);
            gesture.Press(PRESS, THRESHOLD);
            gesture.Move(PRESS + Vector2.right * 200f);
            gesture.Cancel();
            gesture.Cancel();
            CollectionAssert.AreEqual(new[] { "start", "300", "cancel" }, calls);
        }

        [Test]
        public void ShakingFartherThanTheThresholdInTotalIsATap_AC82()
        {
            gesture.Press(PRESS, THRESHOLD);

            for (int i = 0; i < 10; i++)
            {
                gesture.Move(PRESS + Vector2.right * THRESHOLD * 0.9f);
                gesture.Move(PRESS + Vector2.left * THRESHOLD * 0.9f);
            }

            gesture.Release(PRESS);
            Assert.AreEqual(1, tapCount);
        }

        [Test]
        public void CancelIsNotATap_AC70_AC71()
        {
            gesture.Press(PRESS, THRESHOLD);
            gesture.Cancel();
            Assert.AreEqual(RoomGestureState.Idle, gesture.State);
            Assert.AreEqual(0, tapCount);
        }

        private List<string> RecordDrag()
        {
            List<string> calls = new List<string>();
            gesture.DragStartAction += () => calls.Add("start");
            gesture.DragAction += position => calls.Add(position.x.ToString("0"));
            gesture.DropAction += () => calls.Add("drop");
            gesture.DragCancelAction += () => calls.Add("cancel");
            return calls;
        }
    }
}
