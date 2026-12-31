using RoomDecor2D.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.UI;
#if UNITY_EDITOR
using Unity.Scripting.LifecycleManagement;
#endif
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace RoomDecor2D.Gestures
{
    /// <summary>
    /// Follows the finger that started a gesture until it is lifted or interrupted. The EventSystem only tells what was
    /// pressed: it reports a touch canceled by the system as a normal pointer up, so the phase is read from the touch.
    /// </summary>
#if UNITY_EDITOR
    [NoAutoStaticsCleanup]
#endif
    public abstract class AbstractGestureInput : MonoBehaviour
    {
#if UNITY_EDITOR
        // Shared by all gesture inputs: there is only one simulated touchscreen, and one input that is disabled must not
        // take the mouse away from the others. OnDisable puts everything back at the end of every Play.
        private static int MouseTouchUserCount;
        private static bool IsMouseTouchOwner;
        private static bool WasEventMergingDisabled;
#endif

        [SerializeField] private DragStickerSettings settings;

        private int trackedTouchId;

        protected DragStickerSettings Settings => settings;

        protected abstract bool IsGestureActive { get; }

        protected virtual void Awake()
        {
#if UNITY_EDITOR
            Debug.Assert(settings != null, $"{name}: settings is not assigned.");
#endif
        }

        protected virtual void OnEnable()
        {
            EnhancedTouchSupport.Enable();
#if UNITY_EDITOR
            StartMouseTouch();
#endif
        }

        protected virtual void Update()
        {
#if UNITY_EDITOR
            KeepMouseTouch();
#endif

            if (!IsGestureActive)
            {
                return;
            }

            if (TryFindTrackedTouch(out Touch touch))
            {
                FeedGesture(touch);
            }
            else
            {
                CancelGesture();
            }
        }

        protected void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
            {
                CancelGesture();
            }
        }

        protected virtual void OnDisable()
        {
#if UNITY_EDITOR
            StopMouseTouch();
#endif
            EnhancedTouchSupport.Disable();
        }

        /// <summary>Starts following the finger of a press, unless another finger already has the gesture.</summary>
        /// <param name="eventData">The press reported by the EventSystem.</param>
        /// <param name="pressPosition">
        /// Where the finger really touched the screen. The UI can report a press some frames late, with the position of
        /// that later moment.
        /// </param>
        /// <returns>False when the press must be ignored.</returns>
        protected bool TryTrackPress(PointerEventData eventData, out Vector2 pressPosition)
        {
            pressPosition = eventData.position;

            if (IsGestureActive || !(eventData is ExtendedPointerEventData { pointerType: UIPointerType.Touch } touchData))
            {
                return false;
            }

            trackedTouchId = touchData.touchId;

            if (TryFindTrackedTouch(out Touch touch))
            {
                pressPosition = touch.startScreenPosition;
            }

            return true;
        }

        protected abstract void MoveGesture(Vector2 position, double heldSeconds);

        protected abstract void ReleaseGesture(Vector2 position, double heldSeconds);

        /// <summary>Ends the gesture because of an interruption. Does nothing when there is no gesture.</summary>
        protected abstract void CancelGesture();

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
                CancelGesture();
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                ReleaseGesture(touch.screenPosition, touch.time - touch.startTime);
            }
            else
            {
                MoveGesture(touch.screenPosition, InputState.currentTime - touch.startTime);
            }
        }

#if UNITY_EDITOR
        /// <summary>
        /// Editor only: turns the mouse into a touch, so gestures can be tried in the Game view through the same path as
        /// a finger. The Input System ignores this while the Device Simulator is open, which has its own touches.
        /// </summary>
        private void StartMouseTouch()
        {
            MouseTouchUserCount++;

            // Already turned on from the Input Debugger: use it and leave it on afterwards.
            if (!IsMouseTouchRunning())
            {
                // Otherwise a press and a quick move in the same frame become one event, and the press is reported where
                // the mouse went instead of where it was pressed. Touches of a real finger are never merged like that.
                WasEventMergingDisabled = InputSystem.settings.disableRedundantEventsMerging;
                InputSystem.settings.disableRedundantEventsMerging = true;
                TouchSimulation.Enable();
                IsMouseTouchOwner = true;
            }
        }

        /// <summary>
        /// The Input System turns mouse touches off whenever its settings change, and once more in the first Play after
        /// every script compile. Without this the mouse would do nothing in that Play.
        /// </summary>
        private void KeepMouseTouch()
        {
            if (IsMouseTouchOwner && !IsMouseTouchRunning())
            {
                TouchSimulation.Enable();
            }
        }

        /// <summary>
        /// The last input gives the mouse back to the Editor and removes the hidden object and the simulated touchscreen.
        /// </summary>
        private void StopMouseTouch()
        {
            MouseTouchUserCount--;

            if (MouseTouchUserCount == 0 && IsMouseTouchOwner)
            {
                TouchSimulation.Destroy();
                InputSystem.settings.disableRedundantEventsMerging = WasEventMergingDisabled;
                IsMouseTouchOwner = false;
            }
        }

        private bool IsMouseTouchRunning()
        {
            return TouchSimulation.instance != null && TouchSimulation.instance.enabled;
        }
#endif
    }
}
