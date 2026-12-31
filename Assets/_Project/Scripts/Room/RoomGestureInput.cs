using System;
using RoomDecor2D.Gestures;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace RoomDecor2D.Room
{
    /// <summary>
    /// Feeds the finger that pressed the room to the room gesture. Sits on a full-screen area behind the rest of the UI,
    /// so the EventSystem never reports a press here that belongs to the tray, a button or a popup.
    /// </summary>
    public class RoomGestureInput : AbstractGestureInput, IPointerDownHandler
    {
        private readonly RoomGesture GESTURE = new RoomGesture();

        protected override bool IsGestureActive => GESTURE.State != RoomGestureState.Idle;

        /// <summary>The room was pressed at this screen position.</summary>
        public event Action<Vector2> PressAction;

        /// <summary>The finger of the last press was lifted without dragging.</summary>
        public event Action TapAction;

        /// <summary>The finger of the last press started dragging.</summary>
        public event Action DragStartAction;

        public event Action<Vector2> DragAction;
        public event Action DropAction;
        public event Action DragCancelAction;

        protected override void OnEnable()
        {
            base.OnEnable();
            GESTURE.TapAction += HandleTap;
            GESTURE.DragStartAction += HandleDragStarted;
            GESTURE.DragAction += HandleDrag;
            GESTURE.DropAction += HandleDrop;
            GESTURE.DragCancelAction += HandleDragCanceled;
        }

        protected override void Update()
        {
            if (HasPressedBack())
            {
                CancelGesture();
            }

            base.Update();
        }

        protected override void OnDisable()
        {
            // Before unsubscribing, so a sticker that is being dragged goes back to its place.
            GESTURE.Cancel();
            GESTURE.TapAction -= HandleTap;
            GESTURE.DragStartAction -= HandleDragStarted;
            GESTURE.DragAction -= HandleDrag;
            GESTURE.DropAction -= HandleDrop;
            GESTURE.DragCancelAction -= HandleDragCanceled;
            base.OnDisable();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!TryTrackPress(eventData, out Vector2 pressPosition))
            {
                return;
            }

            // Read at every press: the screen size can change while playing, and so can the settings in the Editor.
            GESTURE.Press(pressPosition, Settings.MoveThresholdPixels);
            PressAction?.Invoke(pressPosition);
        }

        protected override void MoveGesture(Vector2 position, double heldSeconds)
        {
            GESTURE.Move(position);
        }

        protected override void ReleaseGesture(Vector2 position, double heldSeconds)
        {
            GESTURE.Release(position);
        }

        protected override void CancelGesture()
        {
            GESTURE.Cancel();
        }

        /// <summary>Android reports the Back key and the Back gesture as Escape.</summary>
        private bool HasPressedBack()
        {
            return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        }

        private void HandleTap()
        {
            TapAction?.Invoke();
        }

        private void HandleDragStarted()
        {
            DragStartAction?.Invoke();
        }

        private void HandleDrag(Vector2 position)
        {
            DragAction?.Invoke(position);
        }

        private void HandleDrop()
        {
            DropAction?.Invoke();
        }

        private void HandleDragCanceled()
        {
            DragCancelAction?.Invoke();
        }
    }
}
