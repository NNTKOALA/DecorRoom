using System.Collections.Generic;
using UnityEngine;

namespace RoomDecor2D.Room
{
    /// <summary>The stickers placed in the room. Place is the only way to add one.</summary>
    public class StickerRoom : MonoBehaviour
    {
        /// <summary>From back to front.</summary>
        private readonly List<Sticker> STICKERS = new List<Sticker>();

        private readonly List<Vector2> CENTERS = new List<Vector2>();

        public IReadOnlyList<Sticker> Stickers => STICKERS;

        /// <summary>The only selected sticker, or null in an empty room.</summary>
        public Sticker SelectedSticker { get; private set; }

        /// <summary>Adds the sticker where it is now and selects it instead of the previous one.</summary>
        public void Place(Sticker sticker)
        {
            //TODO: batch 3 inserts by the depth rules R-1 to R-3 instead of always in front
            STICKERS.Add(sticker);
            sticker.SetSortingLayer(Constant.SORTING_LAYER_STICKERS);
            RefreshSortingOrders();
            Select(sticker);
        }

        public IReadOnlyList<Vector2> FindStickerCenters()
        {
            CENTERS.Clear();

            for (int i = 0; i < STICKERS.Count; i++)
            {
                CENTERS.Add(STICKERS[i].Center);
            }

            return CENTERS;
        }

        private void Select(Sticker sticker)
        {
            if (SelectedSticker != null)
            {
                SelectedSticker.SetSelected(false);
            }

            SelectedSticker = sticker;
            sticker.SetSelected(true);
        }

        private void RefreshSortingOrders()
        {
            for (int i = 0; i < STICKERS.Count; i++)
            {
                STICKERS[i].SetSortingOrder(i * GameStat.STICKER_SORTING_ORDER_STEP);
            }
        }
    }
}
