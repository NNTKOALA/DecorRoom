using System.Collections.Generic;
using UnityEngine;

namespace RoomDecor2D.Room
{
    /// <summary>Fits the room into the screen above the tray and tells which part of the world is visible there.</summary>
    public class RoomView : MonoBehaviour
    {
        [SerializeField] private Camera viewCamera;
        [SerializeField] private RectTransform trayArea;

        /// <summary>Outline of walls and floor in world units, in order around the room. Must be convex.</summary>
        [SerializeField] private Vector2[] roomCorners;

        private readonly Vector3[] TRAY_CORNERS = new Vector3[4];

        public IReadOnlyList<Vector2> RoomCorners => roomCorners;

        private void Awake()
        {
#if UNITY_EDITOR
            Debug.Assert(viewCamera != null, $"{name}: viewCamera is not assigned.");
            Debug.Assert(trayArea != null, $"{name}: trayArea is not assigned.");
            Debug.Assert(roomCorners.Length >= Constant.MINIMUM_POLYGON_CORNERS, $"{name}: roomCorners is not an outline.");
#endif
        }

        private void Start()
        {
            FitRoom();
        }

        /// <summary>Shows the whole room, centered between the tray and the top of the safe area.</summary>
        public void FitRoom()
        {
            float trayTop = FindTrayTop();
            float freeHeight = Screen.safeArea.yMax - trayTop;
            Rect roomFrame = FindRoomFrame();
            float unitsPerPixel = Mathf.Max(roomFrame.width / viewCamera.pixelWidth, roomFrame.height / freeHeight);

            viewCamera.orthographicSize = unitsPerPixel * viewCamera.pixelHeight * 0.5f;

            float freeCenter = trayTop + freeHeight * 0.5f;
            float cameraOffset = (viewCamera.pixelHeight * 0.5f - freeCenter) * unitsPerPixel;
            Vector2 roomCenter = roomFrame.center;
            viewCamera.transform.position = new Vector3(
                roomCenter.x,
                roomCenter.y + cameraOffset,
                viewCamera.transform.position.z);
        }

        /// <summary>World area on screen that the tray does not cover (P-19). It can include sky.</summary>
        public Rect FindVisibleArea()
        {
            Vector2 bottomLeft = viewCamera.ScreenToWorldPoint(new Vector3(0f, FindTrayTop()));
            Vector2 topRight = viewCamera.ScreenToWorldPoint(new Vector3(viewCamera.pixelWidth, viewCamera.pixelHeight));
            return new Rect(bottomLeft, topRight - bottomLeft);
        }

        /// <summary>Only the top edge of the tray counts (P-15). A point exactly on it is not in the tray.</summary>
        public bool IsInTray(Vector2 worldPoint)
        {
            return worldPoint.y < FindVisibleArea().yMin;
        }

        public Vector2 KeepOnScreen(Vector2 worldPoint)
        {
            Vector2 bottomLeft = viewCamera.ScreenToWorldPoint(Vector3.zero);
            Vector2 topRight = viewCamera.ScreenToWorldPoint(new Vector3(viewCamera.pixelWidth, viewCamera.pixelHeight));
            return Vector2.Min(Vector2.Max(worldPoint, bottomLeft), topRight);
        }

        public Vector2 ConvertScreenToWorld(Vector2 screenPoint)
        {
            return viewCamera.ScreenToWorldPoint(screenPoint);
        }

        public float ConvertPixelsToWorld(float pixels)
        {
            return pixels * viewCamera.orthographicSize * 2f / viewCamera.pixelHeight;
        }

        private float FindTrayTop()
        {
            trayArea.GetWorldCorners(TRAY_CORNERS);
            return viewCamera.WorldToScreenPoint(TRAY_CORNERS[1]).y;
        }

        private Rect FindRoomFrame()
        {
            Vector2 minimum = roomCorners[0];
            Vector2 maximum = roomCorners[0];

            for (int i = 1; i < roomCorners.Length; i++)
            {
                minimum = Vector2.Min(minimum, roomCorners[i]);
                maximum = Vector2.Max(maximum, roomCorners[i]);
            }

            Vector2 padding = Vector2.one * GameStat.ROOM_VIEW_PADDING;
            return new Rect(minimum - padding, maximum - minimum + padding * 2f);
        }
    }
}
