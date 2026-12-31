using System.Collections.Generic;
using UnityEngine;

namespace RoomDecor2D.Room
{
    /// <summary>Decides which stickers a finger touches and which one of them a tap selects or a drag moves.</summary>
    public class StickerPicker
    {
        /// <summary>
        /// Finds the stickers at a point, from front to back. When the point is on the visible part of any sticker, these
        /// are all of them (SM-10). Otherwise it is only the nearest sticker within the tolerance, the front one when
        /// several are equally near (SM-11).
        /// </summary>
        /// <param name="stickers">All stickers, from back to front.</param>
        /// <param name="worldPoint">Where the finger touched.</param>
        /// <param name="tolerance">How far from the visible part still counts, in world units.</param>
        /// <param name="results">Cleared, then filled with the stickers found. Empty on an empty place.</param>
        public void FindStickersAt(
            IReadOnlyList<Sticker> stickers,
            Vector2 worldPoint,
            float tolerance,
            List<Sticker> results)
        {
            results.Clear();

            for (int i = stickers.Count - 1; i >= 0; i--)
            {
                if (stickers[i].IsVisibleAt(worldPoint))
                {
                    results.Add(stickers[i]);
                }
            }

            if (results.Count > 0)
            {
                return;
            }

            Sticker nearestSticker = FindNearestSticker(stickers, worldPoint, tolerance);

            if (nearestSticker != null)
            {
                results.Add(nearestSticker);
            }
        }

        /// <summary>Goes down one layer at every tap on the selected sticker, then back to the front (SM-02).</summary>
        /// <param name="touchedStickers">Stickers at the touched point, from front to back.</param>
        /// <param name="selectedSticker">The sticker selected before the tap, or null.</param>
        /// <returns>The sticker to select, or null on an empty place.</returns>
        public Sticker ChooseTapped(List<Sticker> touchedStickers, Sticker selectedSticker)
        {
            if (touchedStickers.Count == 0)
            {
                return null;
            }

            // IndexOf gives -1 when the selected sticker is not here, so the front one is next.
            int nextIndex = touchedStickers.IndexOf(selectedSticker) + 1;
            return touchedStickers[nextIndex % touchedStickers.Count];
        }

        /// <summary>The selected sticker moves even when it is under others (SM-03), otherwise the front one.</summary>
        /// <param name="touchedStickers">Stickers at the touched point, from front to back.</param>
        /// <param name="selectedSticker">The sticker selected before the drag, or null.</param>
        /// <returns>The sticker to move, or null on an empty place.</returns>
        public Sticker ChooseDragged(List<Sticker> touchedStickers, Sticker selectedSticker)
        {
            if (touchedStickers.Count == 0)
            {
                return null;
            }

            if (touchedStickers.Contains(selectedSticker))
            {
                return selectedSticker;
            }

            return touchedStickers[0];
        }

        private Sticker FindNearestSticker(IReadOnlyList<Sticker> stickers, Vector2 worldPoint, float tolerance)
        {
            Sticker nearestSticker = null;
            float nearestDistance = float.PositiveInfinity;

            for (int i = stickers.Count - 1; i >= 0; i--)
            {
                float distance = stickers[i].FindDistance(worldPoint, tolerance);

                if (distance < nearestDistance - GameStat.STICKER_SAME_DISTANCE_TOLERANCE)
                {
                    nearestSticker = stickers[i];
                    nearestDistance = distance;
                }
            }

            return nearestSticker;
        }
    }
}
