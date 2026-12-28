using UnityEngine;

namespace RoomDecor2D.UI
{
    [RequireComponent(typeof(RectTransform))]
    public class SafeArea : MonoBehaviour
    {
        [SerializeField] private RectTransform safeAreaRect;

        private int lastScreenWidth;
        private int lastScreenHeight;
        private ScreenOrientation lastOrientation;

        private void Reset()
        {
            safeAreaRect = GetComponent<RectTransform>();
        }

        private void Awake()
        {
#if UNITY_EDITOR
            Debug.Assert(safeAreaRect != null, $"{name}: safeAreaRect is not assigned.");
#endif
            ApplySafeArea();
        }

        private void Update()
        {
            if (HasScreenChanged())
            {
                ApplySafeArea();
            }
        }

        private bool HasScreenChanged()
        {
            return Screen.width != lastScreenWidth
                || Screen.height != lastScreenHeight
                || Screen.orientation != lastOrientation;
        }

        private void ApplySafeArea()
        {
            lastScreenWidth = Screen.width;
            lastScreenHeight = Screen.height;
            lastOrientation = Screen.orientation;

            Rect safeArea = Screen.safeArea;
            Vector2 anchorMin = safeArea.position;
            Vector2 anchorMax = safeArea.position + safeArea.size;

            anchorMin.x /= Screen.width;
            anchorMin.y /= Screen.height;
            anchorMax.x /= Screen.width;
            anchorMax.y /= Screen.height;

            safeAreaRect.anchorMin = anchorMin;
            safeAreaRect.anchorMax = anchorMax;
        }
    }
}
