using System;
using RoomDecor2D.Gestures;
using UnityEngine;
using UnityEngine.EventSystems;

namespace RoomDecor2D.Tray
{
    /// <summary>Feeds the finger that pressed the tray to the tray gesture.</summary>
    public class TrayGestureInput : AbstractGestureInput
    {
        [SerializeField] private TrayPanel trayPanel;
        [SerializeField] private TrayScrollRect trayScrollRect;

        private TrayGesture gesture;
        private TrayItem pressedItem;
        private RaycastResult pressRaycast;
        private Vector2 touchPosition;

        protected override bool IsGestureActive => gesture.State != TrayGestureState.Idle;

        public event Action<TrayItem> TapAction;
        public event Action<TrayItem, Vector2> LiftAction;
        public event Action<Vector2> DragAction;
        public event Action DropAction;
        public event Action LiftCancelAction;

        protected override void Awake()
        {
            base.Awake();
#if UNITY_EDITOR
            Debug.Assert(trayPanel != null, $"{name}: trayPanel is not assigned.");
            Debug.Assert(trayScrollRect != null, $"{name}: trayScrollRect is not assigned.");
#endif
            gesture = new TrayGesture(Settings.HoldSeconds, Settings.MoveThresholdPixels);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            trayPanel.ItemPressAction += HandleItemPressed;
            trayScrollRect.PressAction += HandleGapPressed;
            gesture.TapAction += HandleTap;
            gesture.ScrollStartAction += HandleScrollStarted;
            gesture.ScrollEndAction += HandleScrollEnded;
            gesture.LiftAction += HandleLift;
            gesture.DragAction += HandleDrag;
            gesture.DropAction += HandleDrop;
            gesture.LiftCancelAction += HandleLiftCanceled;
        }

        protected override void OnDisable()
        {
            gesture.Cancel();
            trayPanel.ItemPressAction -= HandleItemPressed;
            trayScrollRect.PressAction -= HandleGapPressed;
            gesture.TapAction -= HandleTap;
            gesture.ScrollStartAction -= HandleScrollStarted;
            gesture.ScrollEndAction -= HandleScrollEnded;
            gesture.LiftAction -= HandleLift;
            gesture.DragAction -= HandleDrag;
            gesture.DropAction -= HandleDrop;
            gesture.LiftCancelAction -= HandleLiftCanceled;
            base.OnDisable();
        }

        protected override void MoveGesture(Vector2 position, double heldSeconds)
        {
            touchPosition = position;
            gesture.Move(position, heldSeconds);

            if (gesture.State == TrayGestureState.Scrolling)
            {
                trayScrollRect.ScrollTo(position);
            }
        }

        protected override void ReleaseGesture(Vector2 position, double heldSeconds)
        {
            touchPosition = position;
            gesture.Release(position, heldSeconds);
        }

        protected override void CancelGesture()
        {
            gesture.Cancel();
        }

        private void HandleItemPressed(TrayItem item, PointerEventData eventData)
        {
            StartGesture(item, eventData);
        }

        private void HandleGapPressed(PointerEventData eventData)
        {
            StartGesture(null, eventData);
        }

        private void StartGesture(TrayItem item, PointerEventData eventData)
        {
            if (!TryTrackPress(eventData, out Vector2 pressPosition))
            {
                return;
            }

            pressedItem = item;

            // Copied now: the UI module clears the press data of the event before the scroll starts.
            pressRaycast = eventData.pointerCurrentRaycast;
            touchPosition = eventData.position;

            // Read again at every press: the screen size can change while playing, and so can the settings in the Editor.
            gesture.SetLimits(Settings.HoldSeconds, Settings.MoveThresholdPixels);

            // Decided at the press: an image that finishes loading while the finger is down does not lift.
            bool isStickerUsable = item != null && item.LoadedSprite != null;
            gesture.Press(pressPosition, trayScrollRect.IsMoving, isStickerUsable);
        }

        private void HandleTap()
        {
            if (pressedItem != null)
            {
                TapAction?.Invoke(pressedItem);
            }
        }

        private void HandleLift(Vector2 position)
        {
            LiftAction?.Invoke(pressedItem, position);
        }

        private void HandleDrag(Vector2 position)
        {
            DragAction?.Invoke(position);
        }

        private void HandleDrop()
        {
            DropAction?.Invoke();
        }

        private void HandleLiftCanceled()
        {
            LiftCancelAction?.Invoke();
        }

        private void HandleScrollStarted()
        {
            trayScrollRect.BeginScroll(pressRaycast, touchPosition);
        }

        private void HandleScrollEnded()
        {
            trayScrollRect.EndScroll();
        }
    }
}
