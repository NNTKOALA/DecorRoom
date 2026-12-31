using UnityEngine;

namespace RoomDecor2D.Data
{
    // CodingConvention section 2 puts tuning values in GameStat as const. These values are an approved exception:
    // spec section 3.6 requires tuning them on a real device without changing code.
    [CreateAssetMenu(fileName = "DragStickerSettings", menuName = "RoomDecor2D/Drag Sticker Settings")]
    public class DragStickerSettings : ScriptableObject
    {
        [SerializeField, Min(0f)] private float holdSeconds = 0.25f;
        [SerializeField, Min(0f)] private float moveThresholdDp = 10f;
        [SerializeField, Min(0f)] private float liftOffsetDp = 24f;
        [SerializeField, Min(0f)] private float minimumSpacingDp = 48f;
        [SerializeField, Range(0f, 1f)] private float cancelOpacity = 0.5f;
        [SerializeField, Min(0f)] private float touchToleranceDp = 8f;

        public float HoldSeconds => holdSeconds;
        public float MoveThresholdPixels => ConvertDpToPixels(moveThresholdDp);

        /// <summary>From the finger up to the lower edge of the lifted sticker.</summary>
        public float LiftOffsetPixels => ConvertDpToPixels(liftOffsetDp);

        public float MinimumSpacingPixels => ConvertDpToPixels(minimumSpacingDp);

        /// <summary>Opacity left on a sticker that goes back to the tray when dropped.</summary>
        public float CancelOpacity => cancelOpacity;

        /// <summary>A touch this close to the visible part of a sticker in the room still hits it (SM-08).</summary>
        public float TouchTolerancePixels => ConvertDpToPixels(touchToleranceDp);

        public float ConvertDpToPixels(float dp)
        {
#if UNITY_EDITOR
            // The Device Simulator counts as a mobile platform and reports the dpi of the simulated phone.
            if (!UnityEngine.Device.Application.isMobilePlatform)
            {
                return dp * Mathf.Min(Screen.width, Screen.height) / Constant.EDITOR_PHONE_WIDTH_DP;
            }
#endif

            // Screen.dpi is 0 when the device does not report it.
            if (Screen.dpi <= 0f)
            {
                return dp;
            }

            return dp * Screen.dpi / Constant.DP_REFERENCE_DPI;
        }
    }
}
