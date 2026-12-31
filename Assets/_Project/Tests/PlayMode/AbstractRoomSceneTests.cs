using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using RoomDecor2D.Room;
using RoomDecor2D.Tray;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace RoomDecor2D.Tests
{
    /// <summary>
    /// Opens RoomScene and drives it with simulated touches or a simulated mouse. Works at any portrait resolution. The
    /// scene is searched here because a test cannot have serialized references.
    /// </summary>
    public abstract class AbstractRoomSceneTests
    {
        protected const string FOCUS_CALLBACK = "OnApplicationFocus";
        protected const string DRAG_LAYER = "DragSticker";
        protected const string ROOM_LAYER = "Stickers";
        protected const float LONG_HOLD = 0.4f;
        protected const float WORLD_TOLERANCE = 0.01f;
        private const string SCENE_NAME = "RoomScene";
        private const string GAME_VIEW_MENU = "Window/General/Game";
        private const float LOAD_TIMEOUT = 10f;
        private const int DRAG_STEPS = 4;

        protected Touchscreen touchscreen;
        protected int touchId;
        protected Vector2 finger;
        protected Camera viewCamera;
        protected RoomView roomView;
        protected StickerRoom stickerRoom;
        protected TrayScrollRect trayScrollRect;
        protected TrayItem[] items;

        /// <summary>The room has only one selection mark: this ring and a faint copy of the sticker.</summary>
        protected MeshRenderer ringRenderer;

        protected SpriteRenderer ghostRenderer;

        /// <summary>When set, the helpers press with this mouse instead of the touchscreen.</summary>
        private Mouse mouse;

        private InputSettings.BackgroundBehavior previousBackgroundBehavior;
        private InputSettings.EditorInputBehaviorInPlayMode previousEditorBehavior;
        private bool wasRunningInBackground;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            // Touches must arrive even when the Editor window is not focused.
            previousBackgroundBehavior = InputSystem.settings.backgroundBehavior;
            previousEditorBehavior = InputSystem.settings.editorInputBehaviorInPlayMode;
            wasRunningInBackground = Application.runInBackground;
            Application.runInBackground = true;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;

            touchscreen = InputSystem.AddDevice<Touchscreen>();
            yield return SceneManager.LoadSceneAsync(SCENE_NAME);

            viewCamera = Camera.main;
            roomView = Object.FindAnyObjectByType<RoomView>();
            stickerRoom = Object.FindAnyObjectByType<StickerRoom>();
            trayScrollRect = Object.FindAnyObjectByType<TrayScrollRect>();
            items = Object.FindObjectsByType<TrayItem>();
            SelectionMark selectionMark = Object.FindAnyObjectByType<SelectionMark>();
            ringRenderer = selectionMark.GetComponentInChildren<MeshRenderer>();
            ghostRenderer = selectionMark.GetComponentInChildren<SpriteRenderer>();
            float timeout = Time.realtimeSinceStartup + LOAD_TIMEOUT;

            while (!AreAllImagesLoaded() && Time.realtimeSinceStartup < timeout)
            {
                yield return null;
            }

            Assert.IsTrue(AreAllImagesLoaded(), "Sticker images did not load.");
            yield return WaitFrames(3);
        }

        [TearDown]
        public void TearDown()
        {
            InputSystem.RemoveDevice(touchscreen);

            if (mouse != null)
            {
                InputSystem.RemoveDevice(mouse);
                mouse = null;
            }

            RestoreInputSettings();
        }

        /// <summary>
        /// Presses with a mouse from now on, with the focus settings a person has when pressing Play, not the ones that
        /// SetUp chose for the simulated touches.
        /// </summary>
        protected IEnumerator UseMouse()
        {
#if UNITY_EDITOR
            // The Input System turns mouse touches off while a Device Simulator window is open.
            if (UnityEditor.PlayModeWindow.GetViewType() == UnityEditor.PlayModeWindow.PlayModeViewTypes.SimulatorView)
            {
                Assert.Ignore("Needs the Game view, not the Device Simulator.");
            }

            // This also makes the Input System turn mouse touches off, as it does once in the first Play after a compile.
            // The tray has to turn them on again.
            RestoreInputSettings();
            FocusGameView();
            yield return WaitFrames(3);
            mouse = InputSystem.AddDevice<Mouse>();
            yield return WaitFrames(3);
            Assume.That(Application.isFocused, "The Game view cannot get the focus, someone is using another window.");
#else
            Assert.Ignore("The mouse works as a finger in the Editor only.");
            yield break;
#endif
        }

#if UNITY_EDITOR
        private void FocusGameView()
        {
            UnityEditor.EditorApplication.ExecuteMenuItem(GAME_VIEW_MENU);
        }
#endif

        private void RestoreInputSettings()
        {
            InputSystem.settings.backgroundBehavior = previousBackgroundBehavior;
            InputSystem.settings.editorInputBehaviorInPlayMode = previousEditorBehavior;
            Application.runInBackground = wasRunningInBackground;
        }

        protected IEnumerator Tap(Vector2 position)
        {
            yield return Press(position);
            yield return Release();
        }

        protected IEnumerator Press(Vector2 position)
        {
            touchId++;
            finger = position;
            SendTouch(TouchPhase.Began);
            yield return WaitFrames(2);
        }

        protected IEnumerator DragTo(Vector2 position)
        {
            Vector2 start = finger;

            for (int i = 1; i <= DRAG_STEPS; i++)
            {
                finger = Vector2.Lerp(start, position, (float)i / DRAG_STEPS);
                SendTouch(TouchPhase.Moved);
                yield return null;
            }

            yield return WaitFrames(2);
        }

        protected IEnumerator Release()
        {
            SendTouch(TouchPhase.Ended);
            yield return WaitFrames(3);
        }

        protected IEnumerator Cancel()
        {
            SendTouch(TouchPhase.Canceled);
            yield return WaitFrames(3);
        }

        protected void SendTouch(TouchPhase phase)
        {
            if (mouse != null)
            {
                MouseState state = new MouseState { position = finger };
                InputSystem.QueueStateEvent(mouse, state.WithButton(MouseButton.Left, phase != TouchPhase.Ended));
                return;
            }

            InputSystem.QueueStateEvent(touchscreen, new TouchState { touchId = touchId, phase = phase, position = finger });
        }

        protected IEnumerator WaitFrames(int count)
        {
            for (int i = 0; i < count; i++)
            {
                yield return null;
            }
        }

        protected IEnumerator WaitSeconds(float seconds)
        {
            yield return new WaitForSecondsRealtime(seconds);
            yield return null;
        }

        private bool AreAllImagesLoaded()
        {
            for (int i = 0; i < items.Length; i++)
            {
                if (items[i].LoadedSprite == null)
                {
                    return false;
                }
            }

            return items.Length > 0;
        }

        protected RectTransform FindItemArea(string stickerName)
        {
            for (int i = 0; i < items.Length; i++)
            {
                if (items[i].Definition.name == stickerName)
                {
                    return (RectTransform)items[i].transform;
                }
            }

            Assert.Fail($"{stickerName} is not in the tray.");
            return null;
        }

        protected Vector2 FindItemCenter(string stickerName)
        {
            RectTransform area = FindItemArea(stickerName);
            return viewCamera.WorldToScreenPoint(area.TransformPoint(area.rect.center));
        }

        protected Vector2 FindRoomCenter()
        {
            return viewCamera.WorldToScreenPoint((roomView.RoomCorners[0] + roomView.RoomCorners[3]) * 0.5f);
        }

        protected float FindTrayTop()
        {
            return viewCamera.WorldToScreenPoint(new Vector2(0f, roomView.FindVisibleArea().yMin)).y;
        }

        protected Vector2 FindScreenCenter(Sticker sticker)
        {
            return viewCamera.WorldToScreenPoint(sticker.Center);
        }

        protected List<int> FindSortingOrders()
        {
            List<int> orders = new List<int>();

            for (int i = 0; i < stickerRoom.Stickers.Count; i++)
            {
                orders.Add(stickerRoom.Stickers[i].GetComponentInChildren<SpriteRenderer>().sortingOrder);
            }

            return orders;
        }

        protected void AssertOnlySelected(Sticker selectedSticker)
        {
            Assert.AreSame(selectedSticker, stickerRoom.SelectedSticker);
            Assert.AreEqual(selectedSticker != null, ringRenderer.enabled, "The ring is shown");

            if (selectedSticker != null)
            {
                Assert.AreEqual(selectedSticker.transform.position, ringRenderer.transform.position, "Place of the ring");
            }
        }

        protected IEnumerator LiftAndDrag(string stickerName)
        {
            yield return Press(FindItemCenter(stickerName));
            yield return WaitSeconds(LONG_HOLD);
            Assert.IsNotNull(FindLiftedSticker(), $"{stickerName} did not lift.");

            // Down and sideways, enough to pass the threshold at 560 dpi without leaving the tray.
            yield return DragTo(finger + new Vector2(30f, -40f));
        }

        /// <summary>The sticker over the finger: shown in the scene but not placed in the room.</summary>
        protected Sticker FindLiftedSticker()
        {
            Sticker[] shownStickers = Object.FindObjectsByType<Sticker>();
            List<Sticker> placedStickers = new List<Sticker>(stickerRoom.Stickers);

            for (int i = 0; i < shownStickers.Length; i++)
            {
                if (!placedStickers.Contains(shownStickers[i]))
                {
                    return shownStickers[i];
                }
            }

            return null;
        }

        protected float FindOpacity(Sticker sticker)
        {
            float opacity = 0f;
            SpriteRenderer[] renderers = sticker.GetComponentsInChildren<SpriteRenderer>();

            for (int i = 0; i < renderers.Length; i++)
            {
                opacity = Mathf.Max(opacity, renderers[i].color.a);
            }

            return opacity;
        }

        protected void AssertSortingLayer(Sticker sticker, string layerName)
        {
            SpriteRenderer[] renderers = sticker.GetComponentsInChildren<SpriteRenderer>();

            for (int i = 0; i < renderers.Length; i++)
            {
                Assert.AreEqual(layerName, renderers[i].sortingLayerName);
            }
        }
    }
}
