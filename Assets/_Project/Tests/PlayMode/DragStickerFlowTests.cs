using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using RoomDecor2D.Room;
using RoomDecor2D.Tray;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;
using UnityEngine.UI;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace RoomDecor2D.Tests
{
    /// <summary>Drives the tray with simulated touches, up to the sticker in the room.</summary>
    public class DragStickerFlowTests : AbstractRoomSceneTests
    {
        private const float REFERENCE_WIDTH = 1080f;

        [UnityTest]
        public IEnumerator HoldLiftsTheStickerAboveTheFinger_AC07_AC14_AC32()
        {
            yield return Press(FindItemCenter("CozyMug01"));
            Assert.IsNull(FindLiftedSticker(), "Lifted before the hold time.");
            yield return WaitSeconds(LONG_HOLD);

            Sticker sticker = FindLiftedSticker();
            Assert.IsNotNull(sticker);
            Rect frame = sticker.Definition.Mask.VisibleBounds;
            float lowerEdge = viewCamera.WorldToScreenPoint(sticker.Center - Vector2.up * frame.height * 0.5f).y;
            Assert.Greater(lowerEdge, finger.y);
            Assert.AreEqual(finger.x, viewCamera.WorldToScreenPoint(sticker.Center).x, 1f);
            Assert.AreEqual(1f, FindOpacity(sticker));
            Assert.AreEqual(0, stickerRoom.Stickers.Count);
            yield return Release();
        }

        [UnityTest]
        public IEnumerator DraggedStickerIsPlacedWhereShownAndSelected_AC08_AC15_AC16_AC18_AC35_AC36()
        {
            float trayPosition = trayScrollRect.content.anchoredPosition.x;
            yield return Tap(FindItemCenter("CozyMug01"));
            Sticker tappedSticker = stickerRoom.Stickers[0];
            Assert.AreSame(tappedSticker, stickerRoom.SelectedSticker);

            yield return LiftAndDrag("CozyMug01");
            Sticker sticker = FindLiftedSticker();
            Vector2 offset = FindScreenCenter(sticker) - finger;
            yield return DragTo(FindRoomCenter() + new Vector2(80f, 40f) - offset);
            Assert.Less(Vector2.Distance(finger + offset, FindScreenCenter(sticker)), 1f, "Does not follow the finger.");
            AssertSortingLayer(sticker, DRAG_LAYER);

            Vector2 shownCenter = sticker.Center;
            yield return Release();

            Assert.AreEqual(2, stickerRoom.Stickers.Count);
            Assert.AreSame(sticker, stickerRoom.Stickers[1]);
            Assert.Less(Vector2.Distance(shownCenter, sticker.Center), WORLD_TOLERANCE);
            AssertSortingLayer(sticker, ROOM_LAYER);
            AssertOnlySelected(sticker);
            Assert.AreEqual(trayPosition, trayScrollRect.content.anchoredPosition.x, 0.01f, "The tray scrolled.");

            yield return LiftAndDrag("CozyMug01");
            Assert.IsNotNull(FindLiftedSticker(), "Cannot take the same sticker again.");
            yield return Cancel();
        }

        [UnityTest]
        public IEnumerator DropOnTheSkyIsKept_AC19()
        {
            yield return LiftAndDrag("CozyMug01");
            Vector2 offset = FindScreenCenter(FindLiftedSticker()) - finger;
            Vector2 skyCorner = viewCamera.WorldToScreenPoint(new Vector2(roomView.RoomCorners[4].x, roomView.RoomCorners[0].y));
            yield return DragTo(skyCorner - offset);
            yield return Release();

            Assert.AreEqual(1, stickerRoom.Stickers.Count);
            Assert.Less(Vector2.Distance(skyCorner, FindScreenCenter(stickerRoom.Stickers[0])), 1f);
        }

        [UnityTest]
        public IEnumerator VisibleCenterAgainstTheTrayTopDecides_AC20_AC21_AC26_AC88()
        {
            // The image center of this sticker is above its visible center, so one pixel below the edge tells them apart.
            yield return DropWithCenterAtTrayTop("CozyPlant01", -1f);
            Assert.AreEqual(0, stickerRoom.Stickers.Count, "Center in the tray.");

            yield return DropWithCenterAtTrayTop("CozyPlant01", 1f);
            Assert.AreEqual(1, stickerRoom.Stickers.Count, "Center above the tray.");
            Assert.Less(finger.y, FindTrayTop(), "The finger should still be on the tray.");

            Vector2 edge = new Vector2(0f, roomView.FindVisibleArea().yMin);
            Assert.IsFalse(roomView.IsInTray(edge), "Exactly on the edge is outside the tray.");
        }

        [UnityTest]
        public IEnumerator OnlyTheTopEdgeOfTheTrayCounts_AC89()
        {
            Vector2[] outsidePoints =
            {
                new Vector2(-50f, 100f),
                new Vector2(Screen.width + 50f, 100f),
                new Vector2(Screen.width * 0.5f, -300f)
            };

            for (int i = 0; i < outsidePoints.Length; i++)
            {
                yield return LiftAndDrag("CozyMug01");
                yield return DragTo(outsidePoints[i]);
                yield return Release();
                Assert.AreEqual(0, stickerRoom.Stickers.Count, $"Point {outsidePoints[i]}");
                Assert.IsNull(FindLiftedSticker());
            }
        }

        [UnityTest]
        public IEnumerator FadesOnlyBackInTheTray_AC27_AC28_AC29()
        {
            yield return LiftAndDrag("CozyMug01");
            Sticker sticker = FindLiftedSticker();
            Vector2 offset = FindScreenCenter(sticker) - finger;
            Vector2 inTray = finger;
            Vector2 inRoom = FindRoomCenter() - offset;
            Assert.IsTrue(roomView.IsInTray(sticker.Center));
            Assert.AreEqual(1f, FindOpacity(sticker), "Faded before leaving the tray.");

            yield return DragTo(inRoom);
            Assert.AreEqual(1f, FindOpacity(sticker));
            yield return DragTo(inTray);
            Assert.Less(FindOpacity(sticker), 1f, "Not faded back in the tray.");
            yield return DragTo(inRoom);
            Assert.AreEqual(1f, FindOpacity(sticker), "Still faded in the room.");
            yield return DragTo(inTray);
            yield return Release();

            Assert.AreEqual(0, stickerRoom.Stickers.Count);
            yield return LiftAndDrag("CozyMug01");
            Assert.AreEqual(1f, FindOpacity(FindLiftedSticker()), "A reused sticker keeps the old fade.");
            yield return Cancel();
        }

        [UnityTest]
        public IEnumerator LiftedOutsideTheTrayCountsAsLeft_AC31_AC91()
        {
            // Zoomed in, a tall sticker of the upper row reaches over the tray top as soon as it lifts, on any screen.
            viewCamera.orthographicSize *= 0.5f;
            yield return null;
            Vector2 start = FindItemTop("CozySofa01");
            yield return Press(start);
            yield return WaitSeconds(LONG_HOLD);
            Assert.IsFalse(roomView.IsInTray(FindLiftedSticker().Center), "The center should start above the tray.");
            yield return Release();
            Assert.AreEqual(0, stickerRoom.Stickers.Count, "Released without dragging.");

            yield return Press(start);
            yield return WaitSeconds(LONG_HOLD);
            yield return DragTo(new Vector2(start.x, FindTrayTop() * 0.3f));
            Assert.Less(FindOpacity(FindLiftedSticker()), 1f);
            yield return Release();
            Assert.AreEqual(0, stickerRoom.Stickers.Count);
        }

        [UnityTest]
        public IEnumerator CancelKeepsTheSelectionAndTheOrder_AC30_AC33_AC34()
        {
            yield return Tap(FindItemCenter("CozyMug01"));
            yield return Tap(FindItemCenter("CozyMug01"));
            List<Sticker> before = new List<Sticker>(stickerRoom.Stickers);
            List<int> ordersBefore = FindSortingOrders();

            yield return Press(FindItemCenter("CozyMug01"));
            yield return WaitSeconds(LONG_HOLD);
            yield return Release();

            yield return LiftAndDrag("CozyMug01");
            yield return DragTo(finger + Vector2.left * 60f);
            yield return Release();

            CollectionAssert.AreEqual(before, stickerRoom.Stickers);
            CollectionAssert.AreEqual(ordersBefore, FindSortingOrders());
            AssertOnlySelected(before[1]);
        }

        [UnityTest]
        public IEnumerator ScrollNeverLifts_AC03_AC04()
        {
            Vector2[] directions = { Vector2.up, Vector2.down, new Vector2(1f, 1f).normalized, Vector2.left };

            for (int i = 0; i < directions.Length; i++)
            {
                yield return Press(FindItemCenter("CozyMug01"));
                yield return DragTo(finger + directions[i] * 150f);
                yield return WaitSeconds(LONG_HOLD);
                Assert.IsNull(FindLiftedSticker(), $"Direction {directions[i]}");
                yield return Release();
                trayScrollRect.StopMovement();
                trayScrollRect.content.anchoredPosition = Vector2.zero;
                yield return WaitFrames(2);
            }

            Assert.AreEqual(0, stickerRoom.Stickers.Count);
        }

        [UnityTest]
        public IEnumerator HoldOnAGlidingTrayNeverLifts_AC73()
        {
            trayScrollRect.velocity = Vector2.left * 2000f;
            yield return null;
            Assert.IsTrue(trayScrollRect.IsMoving);
            yield return Press(new Vector2(Screen.width * 0.5f, FindTrayTop() * 0.5f));
            yield return WaitSeconds(LONG_HOLD);
            Assert.IsNull(FindLiftedSticker());
            yield return Release();
            Assert.AreEqual(0, stickerRoom.Stickers.Count);
        }

        [UnityTest]
        public IEnumerator DropOnAButtonPlacesUnderItWithoutAClick_AC22_AC23_AC24()
        {
            Button button = GameObject.Find("TemporaryRoomButton").GetComponent<Button>();
            RectTransform buttonArea = (RectTransform)button.transform;
            Vector2 buttonCenter = viewCamera.WorldToScreenPoint(buttonArea.TransformPoint(buttonArea.rect.center));
            int clickCount = 0;
            button.onClick.AddListener(() => clickCount++);

            yield return LiftAndDrag("CozyMug01");
            Vector2 offset = FindScreenCenter(FindLiftedSticker()) - finger;
            yield return DragTo(buttonCenter - offset);
            yield return Release();
            Assert.AreEqual(1, stickerRoom.Stickers.Count, "Sticker on the button.");
            SpriteRenderer body = stickerRoom.Stickers[0].GetComponentInChildren<SpriteRenderer>();
            Canvas canvas = button.GetComponentInParent<Canvas>().rootCanvas;
            Assert.Less(
                SortingLayer.GetLayerValueFromID(body.sortingLayerID),
                SortingLayer.GetLayerValueFromID(canvas.sortingLayerID));

            yield return LiftAndDrag("CozyMug01");
            yield return DragTo(buttonCenter);
            yield return Release();
            Assert.AreEqual(2, stickerRoom.Stickers.Count, "Finger on the button.");
            Assert.AreEqual(0, clickCount);

            // Proves that the button works, so the zero above means something.
            yield return Tap(buttonCenter);
            Assert.AreEqual(1, clickCount);
        }

        [UnityTest]
        public IEnumerator DragWhileZoomedKeepsTheCamera_AC25()
        {
            viewCamera.orthographicSize *= 0.6f;
            viewCamera.transform.position += new Vector3(2f, 1f);
            float size = viewCamera.orthographicSize;
            Vector3 position = viewCamera.transform.position;

            yield return LiftAndDrag("CozyMug01");
            yield return DragTo(new Vector2(Screen.width * 0.5f, Screen.height * 0.7f));
            yield return Release();

            Assert.AreEqual(1, stickerRoom.Stickers.Count);
            Assert.AreEqual(size, viewCamera.orthographicSize);
            Assert.AreEqual(position, viewCamera.transform.position);
        }

        [UnityTest]
        public IEnumerator CenterStaysOnScreen_AC17()
        {
            Vector2[] outsidePoints =
            {
                new Vector2(Screen.width * 0.5f, Screen.height + 200f),
                new Vector2(-200f, Screen.height * 0.7f),
                new Vector2(Screen.width + 200f, Screen.height * 0.7f)
            };
            yield return LiftAndDrag("CozyMug01");

            for (int i = 0; i < outsidePoints.Length; i++)
            {
                yield return DragTo(outsidePoints[i]);
                Vector2 center = FindScreenCenter(FindLiftedSticker());
                Assert.IsTrue(
                    center.x >= -1f && center.x <= Screen.width + 1f && center.y >= -1f && center.y <= Screen.height + 1f,
                    $"Finger {outsidePoints[i]}, center {center}");
            }

            yield return Cancel();
        }

        [UnityTest]
        public IEnumerator InterruptedDragLeavesNothingBehind()
        {
            yield return LiftAndDrag("CozyMug01");
            yield return DragTo(FindRoomCenter());
            yield return Cancel();

            Assert.IsNull(FindLiftedSticker());
            Assert.AreEqual(0, stickerRoom.Stickers.Count);

            yield return Tap(FindItemCenter("CozyMug01"));
            Assert.AreEqual(1, stickerRoom.Stickers.Count, "The tray is stuck after the interruption.");
        }

        [UnityTest]
        public IEnumerator LosingFocusWhileDraggingLeavesNothingBehind()
        {
            yield return LiftAndDrag("CozyMug01");
            yield return DragTo(FindRoomCenter());

            // The Editor cannot lose focus on demand, so the callback is sent by hand.
            Object.FindAnyObjectByType<TrayGestureInput>().SendMessage(FOCUS_CALLBACK, false);
            yield return null;
            Assert.IsNull(FindLiftedSticker());

            yield return Release();
            Assert.AreEqual(0, stickerRoom.Stickers.Count);
        }

        [UnityTest]
        public IEnumerator LiftedSizeIsTheSizeAfterTheDrop_AC106()
        {
            float[] zooms = { 1f, 0.6f };

            for (int i = 0; i < zooms.Length; i++)
            {
                viewCamera.orthographicSize *= zooms[i];
                yield return null;
                yield return Press(FindItemCenter("CozyMug01"));
                yield return WaitSeconds(LONG_HOLD);
                Sticker sticker = FindLiftedSticker();
                Vector2 liftedSize = FindScreenSize(sticker);
                yield return DragTo(new Vector2(Screen.width * 0.5f, FindTrayTop() + 100f));
                yield return Release();

                Assert.AreEqual(i + 1, stickerRoom.Stickers.Count);
                Assert.Greater(liftedSize.x, 1f);
                Assert.Less(Vector2.Distance(liftedSize, FindScreenSize(sticker)), 0.1f, $"Zoom {zooms[i]}");
            }
        }

        [UnityTest]
        public IEnumerator MouseTapsAndScrolls()
        {
            yield return UseMouse();
            yield return Tap(FindItemCenter("CozyMug01"));
            Assert.AreEqual(1, stickerRoom.Stickers.Count, "One click must place one sticker.");

            float startPosition = trayScrollRect.content.anchoredPosition.x;
            yield return Press(FindItemCenter("CozyPlant01"));
            yield return DragTo(finger + Vector2.left * Screen.width * 0.4f);
            Assert.Less(trayScrollRect.content.anchoredPosition.x, startPosition, "The tray did not scroll.");
            yield return Release();
            Assert.AreEqual(1, stickerRoom.Stickers.Count);
        }

        [UnityTest]
        public IEnumerator MouseDragsIntoTheRoomAndTheSkyAndCancelsInTheTray()
        {
            yield return UseMouse();
            yield return LiftAndDrag("CozyMug01");
            Sticker sticker = FindLiftedSticker();
            Vector2 inTray = finger;
            Vector2 offset = FindScreenCenter(sticker) - finger;
            yield return DragTo(FindRoomCenter() - offset);
            Vector2 shownCenter = sticker.Center;
            yield return Release();
            Assert.AreEqual(1, stickerRoom.Stickers.Count);
            Assert.Less(Vector2.Distance(shownCenter, sticker.Center), WORLD_TOLERANCE);
            AssertOnlySelected(sticker);

            yield return LiftAndDrag("CozyMug01");
            yield return DragTo(FindRoomCenter() - offset);
            yield return DragTo(inTray);
            Assert.Less(FindOpacity(FindLiftedSticker()), 1f, "Not faded back in the tray.");
            yield return Release();
            Assert.AreEqual(1, stickerRoom.Stickers.Count, "The drop in the tray must cancel.");
            Assert.IsNull(FindLiftedSticker());

            Vector2 skyCorner = viewCamera.WorldToScreenPoint(new Vector2(roomView.RoomCorners[4].x, roomView.RoomCorners[0].y));
            yield return LiftAndDrag("CozyMug01");
            yield return DragTo(skyCorner - offset);
            yield return Release();
            Assert.AreEqual(2, stickerRoom.Stickers.Count, "The sky must keep the sticker.");
        }

        /// <summary>A hand never holds a mouse still. In a small Game view one screen pixel is several game pixels.</summary>
        [UnityTest]
        public IEnumerator MouseHoldWithAShakingHandStillDrags()
        {
            // At most 20 pixels from the press, at 1080 pixels wide. The first two are far apart, to catch a threshold
            // that is measured from where the finger is one frame later instead of from the press.
            Vector2[] shakes = { new Vector2(19f, 0f), new Vector2(-19f, 0f), new Vector2(-5f, 15f), new Vector2(16f, -12f) };
            float scale = Screen.width / REFERENCE_WIDTH;
            yield return UseMouse();
            Vector2 start = FindItemCenter("CozyMug01");
            finger = start;
            SendTouch(TouchPhase.Began);

            // The first move comes one frame after the press.
            yield return null;
            float endTime = Time.realtimeSinceStartup + LONG_HOLD;

            for (int i = 0; Time.realtimeSinceStartup < endTime; i++)
            {
                finger = start + shakes[i % shakes.Length] * scale;
                SendTouch(TouchPhase.Moved);
                yield return null;
            }

            Assert.IsNotNull(FindLiftedSticker(), "Shaking scrolled the tray instead of lifting the sticker.");
            yield return DragTo(FindRoomCenter());
            yield return Release();
            Assert.AreEqual(1, stickerRoom.Stickers.Count);
        }

        [UnityTest]
        public IEnumerator MouseClicksARoomButtonButADropDoesNot()
        {
            yield return UseMouse();
            Button button = GameObject.Find("TemporaryRoomButton").GetComponent<Button>();
            RectTransform buttonArea = (RectTransform)button.transform;
            Vector2 buttonCenter = viewCamera.WorldToScreenPoint(buttonArea.TransformPoint(buttonArea.rect.center));
            int clickCount = 0;
            button.onClick.AddListener(() => clickCount++);

            yield return LiftAndDrag("CozyMug01");
            yield return DragTo(buttonCenter);
            yield return Release();
            Assert.AreEqual(1, stickerRoom.Stickers.Count);
            Assert.AreEqual(0, clickCount);

            yield return Tap(buttonCenter);
            Assert.AreEqual(1, clickCount);
        }

        private Vector2 FindScreenSize(Sticker sticker)
        {
            Bounds bounds = sticker.GetComponentInChildren<SpriteRenderer>().bounds;
            return viewCamera.WorldToScreenPoint(bounds.max) - viewCamera.WorldToScreenPoint(bounds.min);
        }

        private IEnumerator DropWithCenterAtTrayTop(string stickerName, float pixelsAbove)
        {
            yield return LiftAndDrag(stickerName);
            Vector2 offset = FindScreenCenter(FindLiftedSticker()) - finger;
            yield return DragTo(new Vector2(Screen.width * 0.5f, FindTrayTop() + pixelsAbove) - offset);
            yield return Release();
        }

        private Vector2 FindItemTop(string stickerName)
        {
            RectTransform area = FindItemArea(stickerName);
            return viewCamera.WorldToScreenPoint(area.TransformPoint(new Vector2(area.rect.center.x, area.rect.yMax - 10f)));
        }
    }
}
