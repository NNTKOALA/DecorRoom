namespace RoomDecor2D
{
    public static class GameStat
    {
        /// <summary>Slower than this (canvas units per second), the tray looks still and a touch counts as a tap.</summary>
        public const float TRAY_MINIMUM_MOVING_SPEED = 30f;

        /// <summary>Two sticker centers closer than this (world units) are at the same place (P-11).</summary>
        public const float STICKER_SAME_PLACE_DISTANCE = 0.001f;

        /// <summary>Two stickers whose distances to the finger differ less than this (world units) are equally near (SM-11).</summary>
        public const float STICKER_SAME_DISTANCE_TOLERANCE = 0.001f;

        /// <summary>Random places tried by a quick tap before it settles for the emptiest one (P-20).</summary>
        public const int STICKER_RANDOM_PLACE_ATTEMPTS = 100;

        public const int STICKER_SORTING_ORDER_STEP = 2;

        /// <summary>In front of every sticker. The largest order that Unity allows is 32767.</summary>
        public const int SELECTION_GHOST_SORTING_ORDER = 30000;

        public const int SELECTION_RING_SORTING_ORDER = 30001;

        /// <summary>Longest straight piece of the selection ring, in dp. Shorter follows inner corners more closely.</summary>
        public const float SELECTION_RING_SAMPLE_DP = 1f;

        /// <summary>Largest angle, in degrees, between two pieces of the selection ring around an outer corner.</summary>
        public const float SELECTION_RING_CORNER_STEP = 10f;

        /// <summary>Lengths below this (world units) are rounding errors when the selection ring is built.</summary>
        public const float SELECTION_RING_TOLERANCE = 0.00001f;

        public const float ROOM_VIEW_PADDING = 0.4f;
    }
}
