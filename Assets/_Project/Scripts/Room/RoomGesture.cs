using System;
using UnityEngine;

namespace RoomDecor2D.Room
{
    /// <summary>
    /// Tells a tap and a drag in the room apart. Holding still never matters here (N-01). Positions are in screen pixels.
    /// Moving exactly as far as the threshold is still a tap.
    /// </summary>
    public class RoomGesture
    {
        private float moveThresholdPixels;
        private Vector2 pressPosition;

        public RoomGestureState State { get; private set; } = RoomGestureState.Idle;

        /// <summary>The finger was lifted without dragging.</summary>
        public event Action TapAction;

        /// <summary>The threshold is passed. A DragAction with the finger position follows right away.</summary>
        public event Action DragStartAction;

        public event Action<Vector2> DragAction;

        /// <summary>The finger was lifted while dragging. The last DragAction gave the final position.</summary>
        public event Action DropAction;

        /// <summary>The drag was interrupted.</summary>
        public event Action DragCancelAction;

        /// <summary>Starts a gesture.</summary>
        /// <param name="position">Where the finger touched the room. The threshold is counted from here.</param>
        /// <param name="newMoveThresholdPixels">Farther than this from the press, the gesture is a drag.</param>
        public void Press(Vector2 position, float newMoveThresholdPixels)
        {
            if (State != RoomGestureState.Idle)
            {
                return;
            }

            pressPosition = position;
            moveThresholdPixels = newMoveThresholdPixels;
            State = RoomGestureState.Pressing;
        }

        public void Move(Vector2 position)
        {
            if (State == RoomGestureState.Pressing && HasPassedThreshold(position))
            {
                State = RoomGestureState.Dragging;
                DragStartAction?.Invoke();
            }

            if (State == RoomGestureState.Dragging)
            {
                DragAction?.Invoke(position);
            }
        }

        /// <summary>Ends the gesture because the finger was lifted.</summary>
        public void Release(Vector2 position)
        {
            Move(position);
            RoomGestureState endedState = State;
            State = RoomGestureState.Idle;

            if (endedState == RoomGestureState.Pressing)
            {
                TapAction?.Invoke();
            }
            else if (endedState == RoomGestureState.Dragging)
            {
                DropAction?.Invoke();
            }
        }

        /// <summary>Ends the gesture because of an interruption, without a tap or a drop.</summary>
        public void Cancel()
        {
            RoomGestureState endedState = State;
            State = RoomGestureState.Idle;

            if (endedState == RoomGestureState.Dragging)
            {
                DragCancelAction?.Invoke();
            }
        }

        private bool HasPassedThreshold(Vector2 position)
        {
            return (position - pressPosition).sqrMagnitude > moveThresholdPixels * moveThresholdPixels;
        }
    }
}
