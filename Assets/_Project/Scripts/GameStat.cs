namespace RoomDecor2D
{
    public static class GameStat
    {
        /// <summary>Slower than this (canvas units per second), the tray looks still and a touch counts as a tap.</summary>
        public const float TRAY_MINIMUM_MOVING_SPEED = 30f;

        /// <summary>Two sticker centers closer than this (world units) are at the same place (P-11).</summary>
        public const float STICKER_SAME_PLACE_DISTANCE = 0.001f;

        /// <summary>Random places tried by a quick tap before it settles for the emptiest one (P-20).</summary>
        public const int STICKER_RANDOM_PLACE_ATTEMPTS = 100;

        public const int STICKER_SORTING_ORDER_STEP = 2;
        public const float ROOM_VIEW_PADDING = 0.4f;
    }
}
