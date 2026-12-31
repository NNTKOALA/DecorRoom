using System;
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

        /// <summary>The only selected sticker, or null when nothing is selected.</summary>
        public Sticker SelectedSticker { get; private set; }

        /// <summary>The selection, the order or the set of stickers may have changed.</summary>
        public event Action ChangeAction;

        /// <summary>Adds the sticker where it is now and selects it instead of the previous one.</summary>
        public void Place(Sticker sticker)
        {
            //TODO: batch 3 inserts by the depth rules R-1 to R-3 instead of always in front
            STICKERS.Add(sticker);
            sticker.SetSortingLayer(Constant.SORTING_LAYER_STICKERS);
            RefreshSortingOrders();
            Select(sticker);
        }

        /// <summary>Puts a sticker of the room in front of all others. The order of the others does not change (SP-02).</summary>
        public void MoveToFront(Sticker sticker)
        {
            STICKERS.Remove(sticker);
            STICKERS.Add(sticker);
            RefreshSortingOrders();
            ChangeAction?.Invoke();
        }

        /// <summary>Takes a sticker out of the room. The caller returns it to the pool.</summary>
        public void Remove(Sticker sticker)
        {
            if (SelectedSticker == sticker)
            {
                Select(null);
            }

            STICKERS.Remove(sticker);
            RefreshSortingOrders();
            ChangeAction?.Invoke();
        }

        /// <summary>Selects a sticker of the room instead of the previous one. Its place and order do not change.</summary>
        /// <param name="sticker">The sticker to select, or null to select nothing.</param>
        public void Select(Sticker sticker)
        {
            SelectedSticker = sticker;
            ChangeAction?.Invoke();
        }

        /// <summary>True when a visible part of the sticker is behind a visible part of another one.</summary>
        public bool IsCovered(Sticker sticker)
        {
            for (int i = STICKERS.IndexOf(sticker) + 1; i < STICKERS.Count; i++)
            {
                if (sticker.Overlaps(STICKERS[i]))
                {
                    return true;
                }
            }

            return false;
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

        private void RefreshSortingOrders()
        {
            for (int i = 0; i < STICKERS.Count; i++)
            {
                STICKERS[i].SetSortingOrder(i * GameStat.STICKER_SORTING_ORDER_STEP);
            }
        }
    }
}
