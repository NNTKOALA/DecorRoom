using RoomDecor2D.Data;
using RoomDecor2D.Room;
using UnityEngine;

namespace RoomDecor2D.Tray
{
    /// <summary>Turns tray gestures into stickers in the room.</summary>
    public class DragStickerController : MonoBehaviour
    {
        [SerializeField] private DragStickerSettings settings;
        [SerializeField] private TrayGestureInput gestureInput;
        [SerializeField] private RoomView roomView;
        [SerializeField] private StickerRoom stickerRoom;
        [SerializeField] private StickerPool stickerPool;

        private readonly QuickPlacementFinder PLACEMENT_FINDER = new QuickPlacementFinder(() => Random.value);

        /// <summary>The sticker over the finger, not in the room yet. Null when nothing is lifted.</summary>
        private Sticker liftedSticker;

        private bool hasLeftTray;

        private void Awake()
        {
#if UNITY_EDITOR
            Debug.Assert(settings != null, $"{name}: settings is not assigned.");
            Debug.Assert(gestureInput != null, $"{name}: gestureInput is not assigned.");
            Debug.Assert(roomView != null, $"{name}: roomView is not assigned.");
            Debug.Assert(stickerRoom != null, $"{name}: stickerRoom is not assigned.");
            Debug.Assert(stickerPool != null, $"{name}: stickerPool is not assigned.");
#endif
        }

        private void OnEnable()
        {
            gestureInput.TapAction += PlaceQuickly;
            gestureInput.LiftAction += LiftSticker;
            gestureInput.DragAction += DragSticker;
            gestureInput.DropAction += DropSticker;
            gestureInput.LiftCancelAction += ReturnSticker;
        }

        private void OnDisable()
        {
            gestureInput.TapAction -= PlaceQuickly;
            gestureInput.LiftAction -= LiftSticker;
            gestureInput.DragAction -= DragSticker;
            gestureInput.DropAction -= DropSticker;
            gestureInput.LiftCancelAction -= ReturnSticker;
            ReturnSticker();
        }

        private void PlaceQuickly(TrayItem item)
        {
            if (item.LoadedSprite == null)
            {
                return;
            }

            Vector2 center = PLACEMENT_FINDER.FindCenter(
                roomView.RoomCorners,
                roomView.FindVisibleArea(),
                item.Definition.Mask.VisibleBounds.size,
                stickerRoom.FindStickerCenters(),
                roomView.ConvertPixelsToWorld(settings.MinimumSpacingPixels));

            Sticker sticker = stickerPool.Take();
            sticker.Setup(item.Definition, item.LoadedSprite);
            sticker.MoveCenterTo(center);
            stickerRoom.Place(sticker);
        }

        private void LiftSticker(TrayItem item, Vector2 fingerPosition)
        {
            liftedSticker = stickerPool.Take();
            liftedSticker.Setup(item.Definition, item.LoadedSprite);
            liftedSticker.SetSortingLayer(Constant.SORTING_LAYER_DRAG_STICKER);
            MoveAboveFinger(fingerPosition);
            hasLeftTray = !roomView.IsInTray(liftedSticker.Center);
        }

        private void DragSticker(Vector2 fingerPosition)
        {
            MoveAboveFinger(fingerPosition);
            bool isInTray = roomView.IsInTray(liftedSticker.Center);
            hasLeftTray |= !isInTray;

            if (isInTray && hasLeftTray)
            {
                liftedSticker.SetOpacity(settings.CancelOpacity);
            }
            else
            {
                liftedSticker.SetOpacity(1f);
            }
        }

        private void DropSticker()
        {
            if (roomView.IsInTray(liftedSticker.Center))
            {
                ReturnSticker();
                return;
            }

            stickerRoom.Place(liftedSticker);
            liftedSticker = null;
        }

        private void ReturnSticker()
        {
            if (liftedSticker != null)
            {
                stickerPool.Return(liftedSticker);
            }

            liftedSticker = null;
        }

        /// <summary>
        /// Puts the lower edge of the visible part above the finger so the finger does not hide the sticker. The center
        /// never leaves the screen (Q-11).
        /// </summary>
        private void MoveAboveFinger(Vector2 fingerPosition)
        {
            Vector2 lowerEdge = roomView.ConvertScreenToWorld(fingerPosition + Vector2.up * settings.LiftOffsetPixels);
            float halfHeight = liftedSticker.Definition.Mask.VisibleBounds.height * 0.5f;
            liftedSticker.MoveCenterTo(roomView.KeepOnScreen(lowerEdge + Vector2.up * halfHeight));
        }
    }
}
