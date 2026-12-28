using UnityEngine;

namespace RoomDecor2D.Data
{
    [System.Serializable]
    public class StickerMask
    {
        [SerializeField] private Rect visibleBounds;

        /// <summary>Frame around the visible part, white outline included, in world units relative to the pivot.</summary>
        public Rect VisibleBounds => visibleBounds;
    }
}
