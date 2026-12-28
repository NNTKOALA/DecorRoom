using System;
using UnityEngine;

namespace RoomDecor2D.Tray
{
    /// <summary>
    /// Tells a quick tap, a tray scroll and a sticker drag apart. Positions are in screen pixels. Reaching the
    /// threshold or the hold time exactly: the threshold is not passed yet, the hold time is.
    /// </summary>
    public class TrayGesture
    {
        private float holdSeconds;
        private float moveThresholdPixels;

        /// <summary>Where the finger was when the threshold started counting: at the press, then again at the lift (P-03).</summary>
        private Vector2 originPosition;

        private bool canLift;

        public TrayGestureState State { get; private set; } = TrayGestureState.Idle;

        public event Action TapAction;
        public event Action ScrollStartAction;
        public event Action ScrollEndAction;

        /// <summary>The hold time is reached: the sticker lifts at this finger position.</summary>
        public event Action<Vector2> LiftAction;

        /// <summary>The lifted sticker follows the finger to this position.</summary>
        public event Action<Vector2> DragAction;

        /// <summary>The finger was lifted while dragging. The last DragAction gave the final position.</summary>
        public event Action DropAction;

        /// <summary>The lifted sticker goes back to the tray: it was never dragged, or the touch was interrupted.</summary>
        public event Action LiftCancelAction;

        public TrayGesture(float holdSeconds, float moveThresholdPixels)
        {
            SetLimits(holdSeconds, moveThresholdPixels);
        }

        /// <summary>Changes the limits, for example after the screen size changed. Call it between two gestures.</summary>
        public void SetLimits(float newHoldSeconds, float newMoveThresholdPixels)
        {
            holdSeconds = newHoldSeconds;
            moveThresholdPixels = newMoveThresholdPixels;
        }

        /// <summary>Starts a gesture.</summary>
        /// <param name="position">Where the finger touched the tray.</param>
        /// <param name="isTrayMoving">True when the tray was still gliding: the touch only stops the tray (P-01).</param>
        /// <param name="isStickerUsable">True when holding lifts a sticker.</param>
        public void Press(Vector2 position, bool isTrayMoving, bool isStickerUsable)
        {
            if (State != TrayGestureState.Idle)
            {
                return;
            }

            originPosition = position;
            canLift = isStickerUsable;

            if (isTrayMoving)
            {
                StartScroll();
                return;
            }

            State = TrayGestureState.Pressing;
        }

        /// <summary>Call every frame while the finger is down: a still finger also reaches the hold time.</summary>
        /// <param name="position">Where the finger is now.</param>
        /// <param name="heldSeconds">Time since the finger touched the tray.</param>
        public void Move(Vector2 position, double heldSeconds)
        {
            if (State == TrayGestureState.Pressing)
            {
                MovePressing(position, heldSeconds);
            }
            else if (State == TrayGestureState.Lifted && HasPassedThreshold(position))
            {
                State = TrayGestureState.Dragging;
            }

            if (State == TrayGestureState.Dragging)
            {
                DragAction?.Invoke(position);
            }
        }

        /// <summary>Ends the gesture because the finger was lifted.</summary>
        /// <param name="position">Where the finger was lifted.</param>
        /// <param name="heldSeconds">Time between touching and lifting.</param>
        public void Release(Vector2 position, double heldSeconds)
        {
            Move(position, heldSeconds);

            if (State == TrayGestureState.Pressing && heldSeconds < holdSeconds)
            {
                State = TrayGestureState.Idle;
                TapAction?.Invoke();
            }
            else if (State == TrayGestureState.Dragging)
            {
                State = TrayGestureState.Idle;
                DropAction?.Invoke();
            }
            else
            {
                Cancel();
            }
        }

        /// <summary>Ends the gesture without a tap or a drop.</summary>
        public void Cancel()
        {
            TrayGestureState endedState = State;
            State = TrayGestureState.Idle;

            if (endedState == TrayGestureState.Scrolling)
            {
                ScrollEndAction?.Invoke();
            }
            else if (endedState == TrayGestureState.Lifted || endedState == TrayGestureState.Dragging)
            {
                LiftCancelAction?.Invoke();
            }
        }

        private void MovePressing(Vector2 position, double heldSeconds)
        {
            // Movement first: a finger that already left does not lift a sticker, even after a slow frame.
            if (HasPassedThreshold(position))
            {
                StartScroll();
            }
            else if (canLift && heldSeconds >= holdSeconds)
            {
                originPosition = position;
                State = TrayGestureState.Lifted;
                LiftAction?.Invoke(position);
            }
        }

        private bool HasPassedThreshold(Vector2 position)
        {
            return (position - originPosition).sqrMagnitude > moveThresholdPixels * moveThresholdPixels;
        }

        private void StartScroll()
        {
            State = TrayGestureState.Scrolling;
            ScrollStartAction?.Invoke();
        }
    }
}
