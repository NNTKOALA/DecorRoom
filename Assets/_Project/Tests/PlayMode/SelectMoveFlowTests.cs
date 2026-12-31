using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using RoomDecor2D.Data;
using RoomDecor2D.Room;
using RoomDecor2D.Tray;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;
using UnityEngine.UI;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace RoomDecor2D.Tests
{
    /// <summary>Selects, moves and deletes stickers in the room with simulated touches or a simulated mouse.</summary>
    public class SelectMoveFlowTests : AbstractRoomSceneTests
    {
        private const string MUG = "CozyMug01";
        private const string SOFA = "CozySofa01";
        private const string RUG = "CozyRug01";
        private const string CAKE = "CozyCake01";

        /// <summary>In a Game view shown at 0.2, one pixel of the monitor is five game pixels.</summary>
        private const float SMALL_VIEW_STEP = 5f;

        /// <summary>Lines of vertices in the mesh of the selection ring.</summary>
        private const int RING_ROW_COUNT = 6;

        private readonly Vector2 LEFT_PLACE = new Vector2(-5f, 0f);
        private readonly Vector2 RIGHT_PLACE = new Vector2(5f, 0f);

        [UnityTest]
        public IEnumerator TapSelectsOnlyWhenLifted_AC01_AC02_AC03_AC04_AC12_AC13()
        {
            yield return Place(MUG, LEFT_PLACE);
            yield return Place(CAKE, RIGHT_PLACE);
            stickerRoom.Select(null);
            List<Sticker> before = new List<Sticker>(stickerRoom.Stickers);
            List<int> ordersBefore = FindSortingOrders();

            yield return Tap(FindScreenPoint(LEFT_PLACE));
            AssertOnlySelected(before[0]);

            yield return Press(FindScreenPoint(RIGHT_PLACE));
            yield return WaitSeconds(LONG_HOLD);
            AssertOnlySelected(before[0]);
            yield return Release();
            AssertOnlySelected(before[1]);

            CollectionAssert.AreEqual(before, stickerRoom.Stickers);
            CollectionAssert.AreEqual(ordersBefore, FindSortingOrders());
            Assert.Less(Vector2.Distance(LEFT_PLACE, before[0].Center), WORLD_TOLERANCE);
            Assert.Less(Vector2.Distance(RIGHT_PLACE, before[1].Center), WORLD_TOLERANCE);
        }

        [UnityTest]
        public IEnumerator TapsGoThroughTheLayers_AC05_AC06_AC07_AC08_AC09()
        {
            yield return PlaceThreeLayers();
            Sticker[] expected =
            {
                stickerRoom.Stickers[2], stickerRoom.Stickers[1], stickerRoom.Stickers[0], stickerRoom.Stickers[2]
            };

            for (int i = 0; i < expected.Length; i++)
            {
                yield return Tap(FindRoomCenter());
                AssertOnlySelected(expected[i]);
            }

            yield return Place(CAKE, new Vector2(0f, 6f));
            yield return Tap(FindScreenPoint(new Vector2(0f, 6f)));
            AssertOnlySelected(stickerRoom.Stickers[3]);
            yield return Tap(FindRoomCenter());
            AssertOnlySelected(stickerRoom.Stickers[2]);
        }

        [UnityTest]
        public IEnumerator TapOnAStickerJustPlacedGoesUnderIt_AC10()
        {
            yield return Place(SOFA, new Vector2(0.5f, 0f));
            yield return Tap(FindItemCenter(MUG));
            Sticker mug = stickerRoom.Stickers[1];
            AssertOnlySelected(mug);
            yield return Tap(FindScreenCenter(mug));
            AssertOnlySelected(stickerRoom.Stickers[0]);
        }

        [UnityTest]
        public IEnumerator EmptyPlaceDeselectsOnATapOnly_AC17_AC18_AC19_AC20()
        {
            yield return Place(MUG, LEFT_PLACE);
            Sticker mug = stickerRoom.Stickers[0];
            Vector2 empty = FindScreenPoint(RIGHT_PLACE);

            yield return Press(empty);
            yield return DragTo(FindScreenCenter(mug));
            yield return Release();
            AssertOnlySelected(mug);

            yield return Tap(empty);
            AssertOnlySelected(null);
            yield return Tap(empty);
            AssertOnlySelected(null);

            yield return Tap(FindScreenCenter(mug));
            AssertOnlySelected(mug);
            yield return Tap(FindSkyPoint());
            AssertOnlySelected(null);
        }

        [UnityTest]
        public IEnumerator StickerOnTheSkyCanBeSelected_AC47()
        {
            yield return Place(MUG, viewCamera.ScreenToWorldPoint(FindSkyPoint()));
            stickerRoom.Select(null);
            yield return Tap(FindSkyPoint());
            AssertOnlySelected(stickerRoom.Stickers[0]);
        }

        [UnityTest]
        public IEnumerator TransparentPartOfTheFrontStickerIsNotTouched_AC22()
        {
            yield return Place(RUG, Vector2.zero);
            yield return Place(SOFA, Vector2.zero);
            Sticker rug = stickerRoom.Stickers[0];
            Sticker sofa = stickerRoom.Stickers[1];
            stickerRoom.Select(null);
            yield return Tap(FindScreenPoint(FindPointOnlyOn(rug, sofa)));
            AssertOnlySelected(rug);
        }

        [UnityTest]
        public IEnumerator NearMissSelectsWithinTheTolerance_AC23_AC24()
        {
            yield return Place(MUG, Vector2.zero);
            Sticker mug = stickerRoom.Stickers[0];
            float tolerance = roomView.ConvertPixelsToWorld(FindSettings().TouchTolerancePixels);
            float edge = mug.Center.x + mug.Definition.Mask.VisibleBounds.width * 0.5f;
            float height = FindHeightOfRightEdge(mug, edge);
            stickerRoom.Select(null);

            yield return Tap(FindScreenPoint(new Vector2(edge + tolerance * 0.8f, height)));
            AssertOnlySelected(mug);
            yield return Tap(FindScreenPoint(new Vector2(edge + tolerance * 1.3f, height)));
            AssertOnlySelected(null);
        }

        [UnityTest]
        public IEnumerator ButtonsAndTrayKeepTheSelection_AC59_AC60_AC61_AC62()
        {
            Button button = GameObject.Find("TemporaryRoomButton").GetComponent<Button>();
            RectTransform buttonArea = (RectTransform)button.transform;
            Vector2 buttonWorld = buttonArea.TransformPoint(buttonArea.rect.center);
            int clickCount = 0;
            button.onClick.AddListener(() => clickCount++);
            yield return Place(CAKE, buttonWorld);
            yield return Place(MUG, LEFT_PLACE);
            Sticker mug = stickerRoom.Stickers[1];

            yield return Tap(FindScreenPoint(buttonWorld));
            Assert.AreEqual(1, clickCount);
            AssertOnlySelected(mug);

            float scrollStart = trayScrollRect.content.anchoredPosition.x;
            yield return Press(FindItemCenter("CozyPlant01"));
            yield return DragTo(finger + Vector2.left * Screen.width * 0.4f);
            yield return Release();
            Assert.Less(trayScrollRect.content.anchoredPosition.x, scrollStart, "The tray did not scroll.");
            AssertOnlySelected(mug);

            // Held until it lifts and let go without dragging: touches the tray without placing anything.
            trayScrollRect.StopMovement();
            yield return WaitFrames(2);
            yield return Press(new Vector2(Screen.width * 0.5f, FindTrayTop() * 0.5f));
            yield return WaitSeconds(LONG_HOLD);
            yield return Release();
            Assert.AreEqual(2, stickerRoom.Stickers.Count);
            AssertOnlySelected(mug);
        }

        [UnityTest]
        public IEnumerator SecondFingerIsIgnored_AC65()
        {
            yield return Place(MUG, LEFT_PLACE);
            yield return Place(CAKE, RIGHT_PLACE);
            stickerRoom.Select(null);
            yield return Press(FindScreenPoint(LEFT_PLACE));
            int firstTouchId = touchId;

            yield return Tap(FindScreenPoint(RIGHT_PLACE));
            AssertOnlySelected(null);

            touchId = firstTouchId;
            finger = FindScreenPoint(LEFT_PLACE);
            yield return Release();
            AssertOnlySelected(stickerRoom.Stickers[0]);
            touchId = firstTouchId + 1;
        }

        [UnityTest]
        public IEnumerator InterruptedPressKeepsTheSelection_AC70_AC71()
        {
            yield return Place(MUG, LEFT_PLACE);
            yield return Place(CAKE, RIGHT_PLACE);
            Sticker cake = stickerRoom.Stickers[1];
            Vector2[] pressPoints = { FindScreenPoint(LEFT_PLACE), FindScreenPoint(new Vector2(0f, 5f)) };
            Keyboard keyboard = InputSystem.AddDevice<Keyboard>();

            // The UI drops a press that arrives in the frame a device is added or removed.
            yield return WaitFrames(3);

            for (int i = 0; i < pressPoints.Length; i++)
            {
                yield return Press(pressPoints[i]);
                yield return Cancel();
                AssertOnlySelected(cake);

                // The Editor cannot lose focus on demand, so the callback is sent by hand.
                yield return Press(pressPoints[i]);
                Object.FindAnyObjectByType<RoomGestureInput>().SendMessage(FOCUS_CALLBACK, false);
                yield return Release();
                AssertOnlySelected(cake);

                yield return Press(pressPoints[i]);
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Escape));
                yield return WaitFrames(2);
                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                yield return Release();
                AssertOnlySelected(cake);
            }

            InputSystem.RemoveDevice(keyboard);
            yield return WaitFrames(3);
            yield return Tap(pressPoints[0]);
            AssertOnlySelected(stickerRoom.Stickers[0]);
        }

        /// <summary>Moves in steps of a small Game view, up to the threshold and farther than it in total.</summary>
        [UnityTest]
        public IEnumerator MouseClickWithAShakingHandSelects_AC80_AC81_AC82_AC84()
        {
            yield return Place(MUG, LEFT_PLACE);
            Sticker mug = stickerRoom.Stickers[0];
            stickerRoom.Select(null);
            yield return UseMouse();

            yield return ClickShaking(FindScreenPoint(LEFT_PLACE));
            AssertOnlySelected(mug);
            Assert.Less(Vector2.Distance(LEFT_PLACE, mug.Center), WORLD_TOLERANCE, "The sticker moved.");

            yield return ClickShaking(FindScreenPoint(RIGHT_PLACE));
            AssertOnlySelected(null);
        }

        [UnityTest]
        public IEnumerator MouseClicksGoOneLayerEach_AC86()
        {
            yield return PlaceThreeLayers();
            yield return UseMouse();

            for (int i = 0; i < 6; i++)
            {
                yield return ClickShaking(FindRoomCenter());
                AssertOnlySelected(stickerRoom.Stickers[2 - i % 3]);
            }
        }

        [UnityTest]
        public IEnumerator MouseWorksInTheRoomWithoutTheTrayAndBack()
        {
            yield return Place(MUG, LEFT_PLACE);
            stickerRoom.Select(null);
            yield return UseMouse();
            TrayGestureInput trayInput = Object.FindAnyObjectByType<TrayGestureInput>();
            RoomGestureInput roomInput = Object.FindAnyObjectByType<RoomGestureInput>();

            trayInput.enabled = false;
            yield return WaitFrames(3);
            yield return Tap(FindScreenPoint(LEFT_PLACE));
            AssertOnlySelected(stickerRoom.Stickers[0]);

            trayInput.enabled = true;
            roomInput.enabled = false;
            yield return WaitFrames(3);
            yield return Tap(FindItemCenter(MUG));
            Assert.AreEqual(2, stickerRoom.Stickers.Count, "The tray lost the mouse.");
            roomInput.enabled = true;
        }

        [UnityTest]
        public IEnumerator DraggedStickerKeepsTheFingerOnThePressedPoint_AC30_AC31_AC35_AC36_AC37_AC38_AC39_AC98_AC99()
        {
            yield return Place(MUG, LEFT_PLACE);
            yield return Place(CAKE, RIGHT_PLACE);
            Sticker mug = stickerRoom.Stickers[0];
            Sticker cake = stickerRoom.Stickers[1];
            Vector2 press = FindScreenPoint(LEFT_PLACE + new Vector2(0.2f, 0.1f));
            Vector2 offset = FindScreenCenter(mug) - press;

            yield return Press(press);
            yield return DragTo(press + Vector2.up * Mathf.Floor(FindSettings().MoveThresholdPixels));
            Assert.Less(Vector2.Distance(LEFT_PLACE, mug.Center), WORLD_TOLERANCE, "Moved before the threshold.");
            AssertOnlySelected(cake);

            yield return DragTo(press + Vector2.up * (FindSettings().MoveThresholdPixels + 2f));
            Assert.Less(Vector2.Distance(finger + offset, FindScreenCenter(mug)), 1f, "Did not catch up with the finger.");
            AssertOnlySelected(mug);
            AssertSortingLayer(mug, DRAG_LAYER);

            yield return DragTo(FindRoomCenter());
            Assert.Less(Vector2.Distance(finger + offset, FindScreenCenter(mug)), 1f, "Does not follow the finger.");
            yield return DragTo(press);
            Assert.Less(Vector2.Distance(LEFT_PLACE, mug.Center), 0.0001f, "Not back at the start.");
            yield return Release();
            AssertOnlySelected(mug);
            AssertSortingLayer(mug, ROOM_LAYER);
        }

        [UnityTest]
        public IEnumerator DroppedStickerIsInFrontAndTheOthersKeepTheirOrder_AC33_AC34_AC41_AC45_AC87_AC92_AC101()
        {
            yield return PlaceThreeLayers();
            Sticker rug = stickerRoom.Stickers[0];
            Sticker sofa = stickerRoom.Stickers[1];
            Sticker mug = stickerRoom.Stickers[2];
            Vector2 rugCenter = rug.Center;
            Vector2 mugCenter = mug.Center;
            yield return Press(FindScreenPoint(FindPointOnlyOn(sofa, mug)));
            yield return DragTo(finger + new Vector2(40f, 40f));
            Vector2 shownCenter = sofa.Center;
            CollectionAssert.AreEqual(new[] { rug, sofa, mug }, stickerRoom.Stickers, "The order changed before the drop.");
            yield return Release();

            CollectionAssert.AreEqual(new[] { rug, mug, sofa }, stickerRoom.Stickers);
            AssertAscending(FindSortingOrders());
            Assert.Less(Vector2.Distance(shownCenter, sofa.Center), WORLD_TOLERANCE);
            Assert.AreEqual(rugCenter, rug.Center);
            Assert.AreEqual(mugCenter, mug.Center);
            AssertOnlySelected(sofa);
        }

        [UnityTest]
        public IEnumerator SelectedStickerUnderOthersMovesAndADropAtTheStartBringsItToFront_AC32_AC46()
        {
            yield return PlaceThreeLayers();
            Sticker rug = stickerRoom.Stickers[0];
            Vector2 center = rug.Center;
            stickerRoom.Select(rug);
            Vector2 press = FindRoomCenter();
            yield return Press(press);
            yield return DragTo(press + Vector2.right * 150f);
            Assert.Greater(rug.Center.x, center.x);
            yield return DragTo(press);
            yield return Release();
            Assert.Less(Vector2.Distance(center, rug.Center), 0.0001f);
            Assert.AreSame(rug, stickerRoom.Stickers[2]);
            AssertOnlySelected(rug);
        }

        [UnityTest]
        public IEnumerator SkyKeepsStickersInFront_AC42_AC48_AC100()
        {
            yield return Place(MUG, LEFT_PLACE);
            yield return Place(CAKE, RIGHT_PLACE);
            Sticker mug = stickerRoom.Stickers[0];
            yield return DragSticker(mug, FindSkyPoint());
            Assert.AreSame(mug, stickerRoom.Stickers[1]);
            Assert.Less(Vector2.Distance(FindSkyPoint(), FindScreenCenter(mug)), 1f);

            yield return DragSticker(mug, FindScreenPoint(LEFT_PLACE));
            Assert.Less(Vector2.Distance(LEFT_PLACE, mug.Center), WORLD_TOLERANCE);
        }

        [UnityTest]
        public IEnumerator CenterAgainstTheTrayTopDecides_AC43_AC44_AC53()
        {
            yield return Place(SOFA, Vector2.zero);
            Sticker sofa = stickerRoom.Stickers[0];
            Vector2 press = FindScreenPoint(FindLowVisiblePoint(sofa));
            Vector2 offset = FindScreenCenter(sofa) - press;
            yield return Press(press);
            yield return DragTo(new Vector2(Screen.width * 0.5f, FindTrayTop() + 1f) - offset);
            Assert.Less(finger.y, FindTrayTop(), "The finger should be on the tray.");
            yield return Release();
            Assert.AreEqual(1, stickerRoom.Stickers.Count, "Center above the tray.");

            press = FindScreenPoint(FindVisiblePointAboveTray(sofa));
            offset = FindScreenCenter(sofa) - press;
            yield return Press(press);
            yield return DragTo(press + Vector2.up * 200f);
            yield return DragTo(new Vector2(Screen.width * 0.5f, FindTrayTop() - 1f) - offset);
            yield return Release();
            Assert.AreEqual(0, stickerRoom.Stickers.Count, "Center in the tray.");
        }

        [UnityTest]
        public IEnumerator CenterStaysOnScreen_AC40()
        {
            yield return Place(MUG, Vector2.zero);
            Sticker mug = stickerRoom.Stickers[0];
            Vector2[] outsidePoints =
            {
                new Vector2(-300f, Screen.height * 0.8f),
                new Vector2(Screen.width + 300f, Screen.height * 0.8f),
                new Vector2(Screen.width * 0.5f, Screen.height + 300f)
            };
            yield return Press(FindScreenCenter(mug));

            for (int i = 0; i < outsidePoints.Length; i++)
            {
                yield return DragTo(outsidePoints[i]);
                Vector2 center = FindScreenCenter(mug);
                Assert.That(center.x, Is.InRange(-0.5f, Screen.width + 0.5f));
                Assert.That(center.y, Is.InRange(-0.5f, Screen.height + 0.5f));
            }

            yield return Release();
            Assert.AreEqual(1, stickerRoom.Stickers.Count);
        }

        [UnityTest]
        public IEnumerator DragWhileZoomedKeepsTheCamera_AC49_AC50()
        {
            yield return Place(MUG, Vector2.zero);
            viewCamera.orthographicSize *= 0.6f;
            yield return null;
            Sticker mug = stickerRoom.Stickers[0];
            float size = viewCamera.orthographicSize;
            Vector3 cameraPosition = viewCamera.transform.position;
            Vector2 start = FindScreenCenter(mug);
            yield return Press(start);
            yield return DragTo(start + new Vector2(150f, 90f));
            Assert.Less(Vector2.Distance(start + new Vector2(150f, 90f), FindScreenCenter(mug)), 1f);
            yield return Release();
            Assert.AreEqual(size, viewCamera.orthographicSize);
            Assert.AreEqual(cameraPosition, viewCamera.transform.position);
        }

        [UnityTest]
        public IEnumerator DropInTheTrayDeletesACleanSticker_AC51_AC52_AC53_AC54_AC55_AC102()
        {
            yield return Place(MUG, LEFT_PLACE);
            yield return Place(CAKE, RIGHT_PLACE);
            Sticker cake = stickerRoom.Stickers[1];
            Vector2 tray = new Vector2(Screen.width * 0.5f, FindTrayTop() * 0.5f);
            yield return Press(FindScreenPoint(RIGHT_PLACE));
            yield return DragTo(tray);
            Assert.AreEqual(FindSettings().CancelOpacity, FindOpacity(cake), 0.001f);
            yield return DragTo(FindRoomCenter());
            Assert.AreEqual(1f, FindOpacity(cake));
            yield return DragTo(tray);
            yield return Release();
            Assert.AreEqual(1, stickerRoom.Stickers.Count);
            Assert.IsFalse(cake.gameObject.activeSelf);
            AssertOnlySelected(null);

            yield return Place(CAKE, RIGHT_PLACE);
            Assert.AreSame(cake, stickerRoom.Stickers[1], "The test needs the deleted sticker to be used again.");
            Assert.AreEqual(1f, FindOpacity(cake));
            AssertSortingLayer(cake, ROOM_LAYER);
            AssertOnlySelected(cake);
            yield return DragSticker(cake, FindRoomCenter());
            Assert.Less(Vector2.Distance(FindRoomCenter(), FindScreenCenter(cake)), 1f, "Cannot be dragged again.");
        }

        [UnityTest]
        public IEnumerator DropOnAButtonKeepsTheStickerUnderIt_AC56_AC57_AC58()
        {
            Button button = GameObject.Find("TemporaryRoomButton").GetComponent<Button>();
            RectTransform buttonArea = (RectTransform)button.transform;
            Vector2 buttonCenter = FindScreenPoint(buttonArea.TransformPoint(buttonArea.rect.center));
            int clickCount = 0;
            button.onClick.AddListener(() => clickCount++);
            yield return Place(MUG, LEFT_PLACE);
            yield return DragSticker(stickerRoom.Stickers[0], buttonCenter);
            Assert.AreEqual(1, stickerRoom.Stickers.Count);
            Assert.AreEqual(0, clickCount);
            Assert.Less(Vector2.Distance(buttonCenter, FindScreenCenter(stickerRoom.Stickers[0])), 1f);
            AssertSortingLayer(stickerRoom.Stickers[0], ROOM_LAYER);
        }

        [UnityTest]
        public IEnumerator DragFromAnEmptyPlaceMovesNothing_AC21()
        {
            yield return Place(MUG, LEFT_PLACE);
            yield return Press(FindScreenPoint(RIGHT_PLACE));
            yield return DragTo(FindScreenPoint(LEFT_PLACE));
            yield return DragTo(FindRoomCenter());
            yield return Release();
            Assert.AreEqual(LEFT_PLACE, stickerRoom.Stickers[0].Center);
            AssertOnlySelected(stickerRoom.Stickers[0]);
        }

        [UnityTest]
        public IEnumerator SecondFingerDoesNotTakeOver_AC64_AC66_AC67_AC68()
        {
            yield return Place(MUG, LEFT_PLACE);
            yield return Place(CAKE, RIGHT_PLACE);
            Sticker mug = stickerRoom.Stickers[0];
            float cameraSize = viewCamera.orthographicSize;
            Vector2 firstFinger = FindRoomCenter();
            yield return Press(FindScreenPoint(LEFT_PLACE));
            yield return DragTo(firstFinger);
            int firstTouchId = touchId;

            yield return Press(FindScreenPoint(RIGHT_PLACE));
            int secondTouchId = touchId;
            yield return DragTo(FindScreenPoint(new Vector2(4f, 5f)));
            Vector2 secondFinger = finger;
            Assert.Less(Vector2.Distance(firstFinger, FindScreenCenter(mug)), 1f);

            touchId = firstTouchId;
            finger = firstFinger;
            yield return Release();
            Vector2 droppedCenter = mug.Center;
            AssertOnlySelected(mug);

            touchId = secondTouchId;
            finger = secondFinger;
            yield return DragTo(FindRoomCenter());
            yield return Release();
            Assert.AreEqual(droppedCenter, mug.Center);
            Assert.AreEqual(RIGHT_PLACE, stickerRoom.Stickers[0].Center);
            Assert.AreEqual(mug.transform.localScale, Vector3.one);
            Assert.AreEqual(cameraSize, viewCamera.orthographicSize);
            AssertOnlySelected(mug);
        }

        /// <summary>Interrupts in the room and in the tray, with another sticker selected before and with none.</summary>
        [UnityTest]
        public IEnumerator InterruptedDragPutsEverythingBack_AC72_AC73_AC74_AC75_AC76()
        {
            yield return Place(MUG, LEFT_PLACE);
            yield return Place(CAKE, RIGHT_PLACE);
            Sticker cake = stickerRoom.Stickers[1];
            Vector2 tray = new Vector2(Screen.width * 0.5f, FindTrayTop() * 0.5f);
            Keyboard keyboard = InputSystem.AddDevice<Keyboard>();

            // The UI drops a press that arrives in the frame a device is added or removed.
            yield return WaitFrames(3);

            for (int i = 0; i < 5; i++)
            {
                yield return AssertInterruptionRestores(i, FindRoomCenter(), cake, keyboard);
                yield return AssertInterruptionRestores(i, tray, null, keyboard);
            }

            InputSystem.RemoveDevice(keyboard);
            yield return WaitFrames(3);
            yield return DragSticker(stickerRoom.Stickers[0], FindRoomCenter());
            Assert.Less(Vector2.Distance(FindRoomCenter(), FindScreenCenter(stickerRoom.Stickers[1])), 1f, "Cannot drag again.");
        }

        [UnityTest]
        public IEnumerator LosingFocusAfterTheDropKeepsTheResult_AC77_AC78()
        {
            yield return Place(MUG, LEFT_PLACE);
            yield return Place(CAKE, RIGHT_PLACE);
            Sticker mug = stickerRoom.Stickers[0];
            yield return DragSticker(mug, FindRoomCenter());
            LoseFocus();
            Assert.AreSame(mug, stickerRoom.Stickers[1]);
            Assert.Less(Vector2.Distance(FindRoomCenter(), FindScreenCenter(mug)), 1f);

            yield return DragSticker(mug, new Vector2(Screen.width * 0.5f, FindTrayTop() * 0.5f));
            LoseFocus();
            yield return WaitFrames(2);
            Assert.AreEqual(1, stickerRoom.Stickers.Count);
            Assert.IsFalse(mug.gameObject.activeSelf);
        }

        [UnityTest]
        public IEnumerator MouseDragsRightAfterPlacingFromTheTray_AC83_AC85()
        {
            yield return UseMouse();
            yield return LiftAndDrag(MUG);
            yield return DragTo(FindRoomCenter());
            SendTouch(TouchPhase.Ended);
            yield return null;
            Assert.AreEqual(1, stickerRoom.Stickers.Count);
            Sticker mug = stickerRoom.Stickers[0];

            // No pause at all between the drop and the next press.
            finger = FindScreenCenter(mug);
            SendTouch(TouchPhase.Began);
            yield return null;
            Vector2 target = FindScreenPoint(LEFT_PLACE);
            yield return DragTo(target);
            yield return Release();
            Assert.Less(Vector2.Distance(target, FindScreenCenter(mug)), 1f);

            yield return DragSticker(mug, new Vector2(Screen.width * 0.5f, FindTrayTop() * 0.5f));
            Assert.AreEqual(0, stickerRoom.Stickers.Count, "Dropping in the tray must delete.");
        }

        /// <summary>One pixel of the monitor per frame, starting in the first frame after the press.</summary>
        [UnityTest]
        public IEnumerator MouseDragsSlowlyFromTheFirstFrame_AC83()
        {
            yield return Place(MUG, LEFT_PLACE);
            Sticker mug = stickerRoom.Stickers[0];
            yield return UseMouse();
            Vector2 start = FindScreenPoint(LEFT_PLACE);
            finger = start;
            SendTouch(TouchPhase.Began);
            yield return null;

            for (int i = 1; i <= 40; i++)
            {
                finger = start + Vector2.right * SMALL_VIEW_STEP * i;
                SendTouch(TouchPhase.Moved);
                yield return null;
            }

            yield return Release();
            Assert.Less(Vector2.Distance(finger, FindScreenCenter(mug)), 1f);
        }

        [UnityTest]
        public IEnumerator MouseDragsWithOneBigJump_AC83()
        {
            yield return Place(MUG, LEFT_PLACE);
            Sticker mug = stickerRoom.Stickers[0];
            yield return UseMouse();
            finger = FindScreenPoint(LEFT_PLACE);
            SendTouch(TouchPhase.Began);
            yield return null;
            finger = FindScreenPoint(RIGHT_PLACE);
            SendTouch(TouchPhase.Moved);
            yield return Release();
            Assert.Less(Vector2.Distance(RIGHT_PLACE, mug.Center), WORLD_TOLERANCE);

            // Press, jump and release without a frame in between.
            finger = FindScreenPoint(RIGHT_PLACE);
            SendTouch(TouchPhase.Began);
            finger = FindScreenPoint(LEFT_PLACE);
            SendTouch(TouchPhase.Moved);
            yield return Release();
            yield return WaitFrames(3);
            Assert.Less(Vector2.Distance(LEFT_PLACE, mug.Center), WORLD_TOLERANCE, "Everything in one frame.");
        }

        [UnityTest]
        public IEnumerator MouseClickWithinOneFrameSelectsOnce()
        {
            yield return PlaceThreeLayers();
            yield return UseMouse();

            for (int i = 0; i < 3; i++)
            {
                finger = FindRoomCenter();
                SendTouch(TouchPhase.Began);
                yield return Release();
                yield return WaitFrames(3);
                AssertOnlySelected(stickerRoom.Stickers[2 - i]);
            }
        }

        [UnityTest]
        public IEnumerator MouseShakesBeforeDragging_AC83()
        {
            yield return Place(MUG, LEFT_PLACE);
            Sticker mug = stickerRoom.Stickers[0];
            yield return UseMouse();
            yield return PressShaking(FindScreenPoint(LEFT_PLACE));
            Assert.AreEqual(LEFT_PLACE, mug.Center);
            yield return DragTo(FindRoomCenter());
            yield return Release();
            Assert.Less(Vector2.Distance(FindRoomCenter(), FindScreenCenter(mug)), 1f);
        }

        [UnityTest]
        public IEnumerator MarkShowsWhetherTheStickerIsCovered_AC14_AC15_AC16()
        {
            yield return Place(MUG, Vector2.zero);
            Sticker mug = stickerRoom.Stickers[0];
            AssertMark(mug, false);

            yield return Place(SOFA, Vector2.zero);
            Sticker sofa = stickerRoom.Stickers[1];
            AssertMark(sofa, false);

            stickerRoom.Select(mug);
            yield return null;
            AssertMark(mug, true);
            Assert.Greater(ghostRenderer.sortingOrder, FindSortingOrders()[1] + 1);
            Assert.Greater(ringRenderer.sortingOrder, ghostRenderer.sortingOrder);

            // Another sticker changes while the selection stays.
            stickerRoom.MoveToFront(mug);
            yield return null;
            AssertMark(mug, false);
            stickerRoom.MoveToFront(sofa);
            yield return null;
            AssertMark(mug, true);
            stickerRoom.Remove(sofa);
            yield return null;
            AssertMark(mug, false);
        }

        [UnityTest]
        public IEnumerator MarkTellsTwoEqualStickersApart_AC11_AC103()
        {
            yield return Place(MUG, Vector2.zero);
            yield return Place(MUG, Vector2.zero);
            Sticker back = stickerRoom.Stickers[0];
            Sticker front = stickerRoom.Stickers[1];
            AssertMark(front, false);

            yield return Tap(FindScreenPoint(Vector2.zero));
            AssertMark(back, true);
            yield return Tap(FindScreenPoint(Vector2.zero));
            AssertMark(front, false);

            yield return Tap(FindScreenPoint(Vector2.zero));
            float edge = front.Definition.Mask.VisibleBounds.width * 0.5f;
            float nearMiss = roomView.ConvertPixelsToWorld(FindSettings().TouchTolerancePixels * 0.5f);
            yield return Tap(FindScreenPoint(new Vector2(edge + nearMiss, FindHeightOfRightEdge(front, edge))));
            AssertMark(front, false);
        }

        [UnityTest]
        public IEnumerator MarkFollowsAndFadesWithTheDraggedSticker_AC39_AC51_AC52_AC74_AC76_AC102()
        {
            yield return Place(MUG, Vector2.zero);
            yield return Place(SOFA, Vector2.zero);
            Sticker mug = stickerRoom.Stickers[0];
            stickerRoom.Select(mug);
            yield return null;
            AssertMark(mug, true);

            yield return Press(FindScreenPoint(Vector2.zero));
            AssertMark(mug, true);
            yield return DragTo(FindScreenPoint(LEFT_PLACE));
            AssertMark(mug, false);
            Assert.AreEqual(DRAG_LAYER, ringRenderer.sortingLayerName);
            yield return DragTo(new Vector2(finger.x, FindTrayTop() * 0.5f));
            AssertMark(mug, false);
            Assert.AreEqual(FindSettings().CancelOpacity, FindRingOpacity(), 0.001f);
            yield return DragTo(FindScreenPoint(Vector2.zero));
            AssertMark(mug, false);
            Assert.AreEqual(1f, FindRingOpacity());

            yield return DragTo(new Vector2(finger.x, FindTrayTop() * 0.5f));
            yield return Cancel();
            AssertMark(mug, true);
            Assert.AreEqual(ROOM_LAYER, ringRenderer.sortingLayerName);
            Assert.AreEqual(1f, FindRingOpacity());

            yield return DragSticker(mug, FindScreenPoint(LEFT_PLACE));
            AssertMark(mug, false);
            yield return DragSticker(mug, new Vector2(finger.x, FindTrayTop() * 0.5f));
            AssertOnlySelected(null);
            Assert.IsFalse(ghostRenderer.enabled);
        }

        [UnityTest]
        public IEnumerator NewStickerFromTheTrayLeavesTheMarkAlone()
        {
            yield return Place(MUG, Vector2.zero);
            yield return Place(SOFA, Vector2.zero);
            Sticker mug = stickerRoom.Stickers[0];
            stickerRoom.Select(mug);
            yield return ShowItem(CAKE);
            yield return LiftAndDrag(CAKE);
            yield return DragTo(FindScreenPoint(RIGHT_PLACE));
            AssertMark(mug, true);
            Assert.AreEqual(ROOM_LAYER, ringRenderer.sortingLayerName);
            yield return Release();
            AssertMark(stickerRoom.Stickers[2], false);
        }

        [UnityTest]
        public IEnumerator RingKeepsItsWidthOnScreenAndIsBuiltOnlyWhenNeeded()
        {
            yield return Place(MUG, LEFT_PLACE);
            yield return Place(CAKE, RIGHT_PLACE);
            Sticker cake = stickerRoom.Stickers[1];
            Mesh ringMesh = ringRenderer.GetComponent<MeshFilter>().sharedMesh;
            float widthBefore = FindRingWidthOnScreen(cake);
            viewCamera.orthographicSize *= 0.5f;
            yield return null;
            Assert.AreEqual(widthBefore, FindRingWidthOnScreen(cake), 0.5f);

            // Would be filled again by any build.
            ringMesh.Clear();
            cake.MoveCenterTo(Vector2.zero);
            yield return WaitFrames(3);
            Assert.AreEqual(0, ringMesh.vertexCount);
            Assert.AreEqual(cake.transform.position, ringRenderer.transform.position);
            stickerRoom.Select(stickerRoom.Stickers[0]);
            yield return null;
            Assert.Greater(ringMesh.vertexCount, 0);

            Object.Destroy(Object.FindAnyObjectByType<SelectionMark>().gameObject);
            yield return null;
            Assert.IsTrue(ringMesh == null, "The mesh was not destroyed.");
        }

        /// <summary>Reads real pixels: a correct mesh can still be invisible when its material does not suit it.</summary>
        [UnityTest]
        public IEnumerator RingIsDrawnInItsColorsAboveTheCoveringSticker_AC14_AC16()
        {
            yield return Place(MUG, Vector2.down);
            AssertRingIsDrawn(stickerRoom.Stickers[0]);
            yield return Place(SOFA, Vector2.zero);
            stickerRoom.Select(stickerRoom.Stickers[0]);
            yield return null;
            AssertRingIsDrawn(stickerRoom.Stickers[0]);
        }

        /// <summary>Looks for both colors of the ring along the left side of the sticker.</summary>
        private void AssertRingIsDrawn(Sticker sticker)
        {
            RenderTexture target = new RenderTexture(Screen.width, Screen.height, 24);
            viewCamera.targetTexture = target;
            viewCamera.Render();
            RenderTexture.active = target;
            Vector2 left = sticker.Center + Vector2.left * sticker.Definition.Mask.VisibleBounds.width * 0.5f;
            Vector2Int edge = Vector2Int.RoundToInt(FindScreenPoint(left));
            Texture2D image = new Texture2D(20, 60);
            image.ReadPixels(new Rect(edge.x - 18, edge.y - 30, 20, 60), 0, 0);
            Color32[] pixels = image.GetPixels32();
            RenderTexture.active = null;
            viewCamera.targetTexture = null;
            Object.Destroy(target);
            Object.Destroy(image);

            Assert.Greater(CountPixels(pixels, new Color32(0x1B, 0x64, 0x80, 0xFF)), 20, "Dark band");
            Assert.Greater(CountPixels(pixels, new Color32(0xFF, 0xF4, 0xE2, 0xFF)), 20, "Light band");
        }

        private int CountPixels(Color32[] pixels, Color32 color)
        {
            int count = 0;

            for (int i = 0; i < pixels.Length; i++)
            {
                int difference = Mathf.Abs(pixels[i].r - color.r)
                    + Mathf.Abs(pixels[i].g - color.g)
                    + Mathf.Abs(pixels[i].b - color.b);

                if (difference <= 6)
                {
                    count++;
                }
            }

            return count;
        }

        private void AssertMark(Sticker sticker, bool isCovered)
        {
            AssertOnlySelected(sticker);
            Assert.AreEqual(isCovered, IsRingDashed(), "The ring is dashed");
            Assert.AreEqual(isCovered, ghostRenderer.enabled, "The faint copy is shown");

            if (isCovered)
            {
                Assert.AreSame(sticker.Sprite, ghostRenderer.sprite);
                Assert.AreEqual(sticker.transform.position, ghostRenderer.transform.position);
            }
        }

        /// <summary>The dark band has light vertices only where it is dashed.</summary>
        private bool IsRingDashed()
        {
            Color[] colors = ringRenderer.GetComponent<MeshFilter>().sharedMesh.colors;

            for (int i = 1; i < colors.Length; i += RING_ROW_COUNT)
            {
                if (colors[i].r > 0.9f)
                {
                    return true;
                }
            }

            return false;
        }

        private float FindRingOpacity()
        {
            MaterialPropertyBlock properties = new MaterialPropertyBlock();
            ringRenderer.GetPropertyBlock(properties);
            return properties.GetColor("_Color").a;
        }

        private float FindRingWidthOnScreen(Sticker sticker)
        {
            float width = (ringRenderer.bounds.size.x - sticker.Definition.Mask.VisibleBounds.width) * 0.5f;
            return width / roomView.ConvertPixelsToWorld(1f);
        }

        private IEnumerator AssertInterruptionRestores(int kind, Vector2 target, Sticker selectedSticker, Keyboard keyboard)
        {
            Sticker mug = stickerRoom.Stickers[0];
            List<Sticker> before = new List<Sticker>(stickerRoom.Stickers);
            List<int> ordersBefore = FindSortingOrders();
            stickerRoom.Select(selectedSticker);
            yield return Press(FindScreenPoint(LEFT_PLACE));
            yield return DragTo(target);
            AssertSortingLayer(mug, DRAG_LAYER);
            yield return Interrupt(kind, keyboard);

            Assert.Less(Vector2.Distance(LEFT_PLACE, mug.Center), 0.0001f, $"Place after interruption {kind}");
            CollectionAssert.AreEqual(before, stickerRoom.Stickers);
            CollectionAssert.AreEqual(ordersBefore, FindSortingOrders());
            Assert.AreEqual(1f, FindOpacity(mug), $"Opacity after interruption {kind}");
            AssertSortingLayer(mug, ROOM_LAYER);
            AssertOnlySelected(selectedSticker);
        }

        private IEnumerator Interrupt(int kind, Keyboard keyboard)
        {
            if (kind == 0)
            {
                yield return Cancel();
                yield break;
            }

            if (kind == 1)
            {
                LoseFocus();
            }
            else if (kind == 2)
            {
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Escape));
                yield return WaitFrames(2);
                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            }
            else if (kind == 3)
            {
                yield return Restart(Object.FindAnyObjectByType<RoomGestureInput>());
            }
            else
            {
                yield return Restart(Object.FindAnyObjectByType<SelectMoveController>());
            }

            // The finger is still down and moves on: nothing may follow it any more.
            yield return DragTo(finger + Vector2.up * 100f);
            yield return Release();
        }

        private IEnumerator Restart(MonoBehaviour component)
        {
            component.enabled = false;
            yield return null;
            component.enabled = true;
        }

        /// <summary>The Editor cannot lose focus on demand, so the callback is sent by hand.</summary>
        private void LoseFocus()
        {
            Object.FindAnyObjectByType<RoomGestureInput>().SendMessage(FOCUS_CALLBACK, false);
        }

        /// <summary>Drags a sticker by its center.</summary>
        private IEnumerator DragSticker(Sticker sticker, Vector2 screenTarget)
        {
            yield return Press(FindScreenCenter(sticker));
            yield return DragTo(screenTarget);
            yield return Release();
        }

        private void AssertAscending(List<int> orders)
        {
            for (int i = 1; i < orders.Count; i++)
            {
                Assert.Greater(orders[i], orders[i - 1]);
            }
        }

        private Vector2 FindLowVisiblePoint(Sticker sticker)
        {
            float bottom = sticker.Center.y - sticker.Definition.Mask.VisibleBounds.height * 0.5f;
            return FindVisiblePointAbove(sticker, bottom + 0.1f);
        }

        private Vector2 FindVisiblePointAboveTray(Sticker sticker)
        {
            return FindVisiblePointAbove(sticker, roomView.FindVisibleArea().yMin + 0.3f);
        }

        private Vector2 FindVisiblePointAbove(Sticker sticker, float minimumHeight)
        {
            Rect frame = sticker.Definition.Mask.VisibleBounds;

            for (float y = minimumHeight; y < sticker.Center.y + frame.height; y += 0.05f)
            {
                for (float x = 0f; x < frame.width; x += 0.05f)
                {
                    Vector2 point = new Vector2(sticker.Center.x - frame.width * 0.5f + x, y);

                    if (sticker.IsVisibleAt(point))
                    {
                        return point;
                    }
                }
            }

            Assert.Fail("Nothing visible above that height.");
            return Vector2.zero;
        }

        private IEnumerator ClickShaking(Vector2 position)
        {
            yield return PressShaking(position);
            yield return Release();
        }

        private IEnumerator PressShaking(Vector2 position)
        {
            float limit = Mathf.Floor(FindSettings().MoveThresholdPixels / SMALL_VIEW_STEP) * SMALL_VIEW_STEP;
            float diagonal = Mathf.Floor(limit * 0.7f / SMALL_VIEW_STEP) * SMALL_VIEW_STEP;
            Vector2[] shakes =
            {
                new Vector2(limit, 0f), new Vector2(-limit, 0f), new Vector2(0f, limit), new Vector2(-diagonal, -diagonal)
            };
            finger = position;
            SendTouch(TouchPhase.Began);

            // The first move comes one frame after the press.
            yield return null;

            for (int i = 0; i < shakes.Length * 2; i++)
            {
                finger = position + shakes[i % shakes.Length];
                SendTouch(TouchPhase.Moved);
                yield return null;
            }
        }

        private IEnumerator PlaceThreeLayers()
        {
            yield return Place(RUG, Vector2.zero);
            yield return Place(SOFA, new Vector2(0.3f, 0f));
            yield return Place(MUG, new Vector2(0f, 0.1f));
            stickerRoom.Select(null);
        }

        /// <summary>Takes a sticker from the tray, then puts its center at a point of the world.</summary>
        private IEnumerator Place(string stickerName, Vector2 center)
        {
            int countBefore = stickerRoom.Stickers.Count;
            yield return ShowItem(stickerName);
            yield return Tap(FindItemCenter(stickerName));
            Assert.AreEqual(countBefore + 1, stickerRoom.Stickers.Count, $"{stickerName} was not placed.");
            stickerRoom.Stickers[countBefore].MoveCenterTo(center);
            trayScrollRect.content.anchoredPosition = Vector2.zero;
            yield return WaitFrames(2);
        }

        /// <summary>Scrolls the tray by hand, because not every sticker is on screen at the start.</summary>
        private IEnumerator ShowItem(string stickerName)
        {
            RectTransform content = trayScrollRect.content;
            float distance = FindItemCenter(stickerName).x - Screen.width * 0.5f;
            float maximumScroll = Mathf.Max(0f, content.rect.width - trayScrollRect.viewport.rect.width);
            float scroll = Mathf.Clamp(distance * trayScrollRect.viewport.rect.width / Screen.width, 0f, maximumScroll);
            content.anchoredPosition = Vector2.left * scroll;
            yield return WaitFrames(2);
        }

        private Vector2 FindScreenPoint(Vector2 worldPoint)
        {
            return viewCamera.WorldToScreenPoint(worldPoint);
        }

        private Vector2 FindSkyPoint()
        {
            return FindScreenPoint(new Vector2(roomView.RoomCorners[4].x + 1.5f, roomView.RoomCorners[0].y - 1.5f));
        }

        private DragStickerSettings FindSettings()
        {
            return Resources.FindObjectsOfTypeAll<DragStickerSettings>()[0];
        }

        /// <summary>A point inside the frame of the other sticker but on its transparent part.</summary>
        private Vector2 FindPointOnlyOn(Sticker sticker, Sticker other)
        {
            Rect frame = other.Definition.Mask.VisibleBounds;

            for (float x = 0f; x < frame.width; x += 0.1f)
            {
                for (float y = 0f; y < frame.height; y += 0.1f)
                {
                    Vector2 point = other.Center - frame.size * 0.5f + new Vector2(x, y);

                    if (sticker.IsVisibleAt(point) && !other.IsVisibleAt(point))
                    {
                        return point;
                    }
                }
            }

            Assert.Fail("The stickers have no such point.");
            return Vector2.zero;
        }

        private float FindHeightOfRightEdge(Sticker sticker, float edge)
        {
            float halfHeight = sticker.Definition.Mask.VisibleBounds.height * 0.5f;

            for (float y = -halfHeight; y < halfHeight; y += 0.01f)
            {
                if (sticker.IsVisibleAt(new Vector2(edge - 0.01f, sticker.Center.y + y)))
                {
                    return sticker.Center.y + y;
                }
            }

            Assert.Fail("The sticker does not reach its frame.");
            return 0f;
        }
    }
}
