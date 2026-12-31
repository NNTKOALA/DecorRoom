namespace RoomDecor2D
{
    public static class Constant
    {
        public const float DP_REFERENCE_DPI = 160f;

#if UNITY_EDITOR
        /// <summary>
        /// Width in dp of a common phone. The Game view reports the dpi of the computer monitor, which has nothing to do
        /// with the size of the simulated screen, so the Editor counts dp as if the Game view were this phone.
        /// </summary>
        public const float EDITOR_PHONE_WIDTH_DP = 360f;
#endif

        public const float STICKER_PIXELS_PER_UNIT = 100f;

        /// <summary>Image pixels per side of one cell in the grid that tells which part of a sticker is visible.</summary>
        public const int STICKER_MASK_CELL_PIXELS = 2;

        /// <summary>The same cell in world units.</summary>
        public const float STICKER_MASK_CELL_SIZE = STICKER_MASK_CELL_PIXELS / STICKER_PIXELS_PER_UNIT;

        public const int MINIMUM_POLYGON_CORNERS = 3;
        public const string SORTING_LAYER_STICKERS = "Stickers";
        public const string SORTING_LAYER_DRAG_STICKER = "DragSticker";
    }
}
