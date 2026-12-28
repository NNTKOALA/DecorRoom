using System;
using RoomDecor2D.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.UI;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace RoomDecor2D.Tray
{
    /// <summary>
    /// Follows the finger that pressed the tray and feeds it to the gesture. The EventSystem only tells what was
    /// pressed: it reports a touch canceled by the system as a normal pointer up, so the phase is read from the touch.
    /// </summary>
    public class TrayGestureInput : MonoBehaviour
    {
        [SerializeField] private DragStickerSettings settings;
        [SerializeField] private TrayPanel trayPanel;
        [SerializeField] private TrayScrollRect trayScrollRect;

        private TrayGesture gesture;
        private TrayItem pressedItem;
        private RaycastResult pressRaycast;
        private int trackedTouchId;
        private Vector2 touchPosition;

#if UNITY_EDITOR
        private bool isMouseTouchOwner;
#endif

        public event Action<TrayItem> TapAction;
        public event Action<TrayItem, Vector2> LiftAction;
        public event Action<Vector2> DragAction;
        public event Action DropAction;
        public event Action LiftCancelAction;

        private void Awake()
        {
#if UNITY_EDITOR
            Debug.Assert(settings != null, $"{name}: settings is not assigned.");
            Debug.Assert(trayPanel != null, $"{name}: trayPanel is not assigned.");
            Debug.Assert(trayScrollRect != null, $"{name}: trayScrollRect is not assigned.");
#endif
            gesture = new TrayGesture(settings.HoldSeconds, settings.MoveThresholdPixels);
        }

        private void OnEnable()
        {
            EnhancedTouchSupport.Enable();
#if UNITY_EDITOR
            StartMouseTouch();
#endif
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

        private void Update()
        {
#if UNITY_EDITOR
            KeepMouseTouch();
#endif

            if (gesture.State == TrayGestureState.Idle)
            {
                return;
            }

            if (!TryFindTrackedTouch(out Touch touch))
            {
                gesture.Cancel();
                return;
            }

            touchPosition = touch.screenPosition;
            FeedGesture(touch);

            if (gesture.State == TrayGestureState.Scrolling)
            {
                trayScrollRect.ScrollTo(touchPosition);
            }
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
            {
                gesture.Cancel();
            }
        }

        private void OnDisable()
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
#if UNITY_EDITOR
            StopMouseTouch();
#endif
            EnhancedTouchSupport.Disable();
        }

#if UNITY_EDITOR
        /// <summary>
        /// Editor only: turns the mouse into a touch, so the tray can be tried in the Game view through the same path as
        /// a finger. The Input System ignores this while the Device Simulator is open, which has its own touches.
        /// </summary>
        private void StartMouseTouch()
        {
            // Already turned on from the Input Debugger: use it and leave it on afterwards.
            if (TouchSimulation.instance != null && TouchSimulation.instance.enabled)
            {
                return;
            }

            TouchSimulation.Enable();
            isMouseTouchOwner = true;
        }

        /// <summary>
        /// The Input System turns mouse touches off whenever its settings change, and once more in the first Play after
        /// every script compile. Without this the mouse would do nothing in that Play.
        /// </summary>
        private void KeepMouseTouch()
        {
            if (isMouseTouchOwner)
            {
                StartMouseTouch();
            }
        }

        /// <summary>Gives the mouse back to the Editor and removes the hidden object and the simulated touchscreen.</summary>
        private void StopMouseTouch()
        {
            if (isMouseTouchOwner)
            {
                TouchSimulation.Destroy();
            }

            isMouseTouchOwner = false;
        }
#endif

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
            bool isTouch = eventData is ExtendedPointerEventData { pointerType: UIPointerType.Touch };

            if (gesture.State != TrayGestureState.Idle || !isTouch)
            {
                return;
            }

            pressedItem = item;

            // Copied now: the UI module clears the press data of the event before the scroll starts.
            pressRaycast = eventData.pointerCurrentRaycast;
            trackedTouchId = ((ExtendedPointerEventData)eventData).touchId;
            touchPosition = eventData.position;

            // Read again at every press: the screen size can change while playing, and so can the settings in the Editor.
            gesture.SetLimits(settings.HoldSeconds, settings.MoveThresholdPixels);

            // Decided at the press: an image that finishes loading while the finger is down does not lift.
            bool isStickerUsable = item != null && item.LoadedSprite != null;
            gesture.Press(FindPressPosition(), trayScrollRect.IsMoving, isStickerUsable);
        }

        /// <summary>
        /// The UI can report a press some frames late, with the position of that later moment. The threshold is counted
        /// from where the finger really touched the screen.
        /// </summary>
        private Vector2 FindPressPosition()
        {
            if (TryFindTrackedTouch(out Touch touch))
            {
                return touch.startScreenPosition;
            }

            return touchPosition;
        }

        private bool TryFindTrackedTouch(out Touch trackedTouch)
        {
            for (int i = 0; i < Touch.activeTouches.Count; i++)
            {
                if (Touch.activeTouches[i].touchId == trackedTouchId)
                {
                    trackedTouch = Touch.activeTouches[i];
                    return true;
                }
            }

            trackedTouch = default;
            return false;
        }

        private void FeedGesture(Touch touch)
        {
            if (touch.phase == TouchPhase.Canceled)
            {
                gesture.Cancel();
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                gesture.Release(touchPosition, touch.time - touch.startTime);
            }
            else
            {
                gesture.Move(touchPosition, InputState.currentTime - touch.startTime);
            }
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
