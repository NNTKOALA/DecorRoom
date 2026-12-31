using System.Collections.Generic;
using RoomDecor2D.Data;
using UnityEngine;

namespace RoomDecor2D.Room
{
    /// <summary>
    /// Turns room gestures into selecting, moving and deleting stickers. The order in the room changes only at the drop,
    /// and an interrupted drag puts everything back.
    /// </summary>
    public class SelectMoveController : MonoBehaviour
    {
        [SerializeField] private DragStickerSettings settings;
        [SerializeField] private RoomGestureInput gestureInput;
        [SerializeField] private RoomView roomView;
        [SerializeField] private StickerRoom stickerRoom;
        [SerializeField] private StickerPool stickerPool;

        private readonly StickerPicker PICKER = new StickerPicker();

        /// <summary>Stickers where the finger was pressed, not where it is lifted (T-01). From front to back.</summary>
        private readonly List<Sticker> TOUCHED_STICKERS = new List<Sticker>();

        private Vector2 pressPoint;

        /// <summary>Null when nothing is dragged, also while a finger drags from an empty place.</summary>
        private Sticker draggedSticker;

        private Vector2 centerBeforeDrag;
        private Sticker selectedBeforeDrag;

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
            gestureInput.PressAction += FindTouchedStickers;
            gestureInput.TapAction += SelectTouchedSticker;
            gestureInput.DragStartAction += StartDrag;
            gestureInput.DragAction += DragSticker;
            gestureInput.DropAction += DropSticker;
            gestureInput.DragCancelAction += CancelDrag;
        }

        private void OnDisable()
        {
            gestureInput.PressAction -= FindTouchedStickers;
            gestureInput.TapAction -= SelectTouchedSticker;
            gestureInput.DragStartAction -= StartDrag;
            gestureInput.DragAction -= DragSticker;
            gestureInput.DropAction -= DropSticker;
            gestureInput.DragCancelAction -= CancelDrag;
            CancelDrag();
        }

        private void FindTouchedStickers(Vector2 pressPosition)
        {
            pressPoint = roomView.ConvertScreenToWorld(pressPosition);
            PICKER.FindStickersAt(
                stickerRoom.Stickers,
                pressPoint,
                roomView.ConvertPixelsToWorld(settings.TouchTolerancePixels),
                TOUCHED_STICKERS);
        }

        private void SelectTouchedSticker()
        {
            stickerRoom.Select(PICKER.ChooseTapped(TOUCHED_STICKERS, stickerRoom.SelectedSticker));
        }

        private void StartDrag()
        {
            draggedSticker = PICKER.ChooseDragged(TOUCHED_STICKERS, stickerRoom.SelectedSticker);

            if (draggedSticker == null)
            {
                return;
            }

            centerBeforeDrag = draggedSticker.Center;
            selectedBeforeDrag = stickerRoom.SelectedSticker;
            stickerRoom.Select(draggedSticker);
            draggedSticker.SetSortingLayer(Constant.SORTING_LAYER_DRAG_STICKER);
        }

        /// <summary>
        /// Keeps the finger on the point of the sticker that was pressed (SP-01). The center never leaves the screen (Q-11).
        /// </summary>
        private void DragSticker(Vector2 fingerPosition)
        {
            if (draggedSticker == null)
            {
                return;
            }

            Vector2 movement = roomView.ConvertScreenToWorld(fingerPosition) - pressPoint;
            draggedSticker.MoveCenterTo(roomView.KeepOnScreen(centerBeforeDrag + movement));

            if (roomView.IsInTray(draggedSticker.Center))
            {
                draggedSticker.SetOpacity(settings.CancelOpacity);
            }
            else
            {
                draggedSticker.SetOpacity(1f);
            }
        }

        private void DropSticker()
        {
            if (draggedSticker == null)
            {
                return;
            }

            Sticker droppedSticker = EndDrag();

            if (roomView.IsInTray(droppedSticker.Center))
            {
                stickerRoom.Remove(droppedSticker);
                stickerPool.Return(droppedSticker);
                return;
            }

            stickerRoom.MoveToFront(droppedSticker);
            stickerRoom.Select(droppedSticker);
        }

        private void CancelDrag()
        {
            if (draggedSticker == null)
            {
                return;
            }

            EndDrag().MoveCenterTo(centerBeforeDrag);
            stickerRoom.Select(selectedBeforeDrag);
        }

        /// <summary>Lets go of the dragged sticker and makes it look like the others in the room again.</summary>
        private Sticker EndDrag()
        {
            Sticker releasedSticker = draggedSticker;
            draggedSticker = null;
            releasedSticker.SetOpacity(1f);
            releasedSticker.SetSortingLayer(Constant.SORTING_LAYER_STICKERS);
            return releasedSticker;
        }
    }
}
