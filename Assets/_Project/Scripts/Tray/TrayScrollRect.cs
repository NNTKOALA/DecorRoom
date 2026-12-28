using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RoomDecor2D.Tray
{
    /// <summary>
    /// Scrolls only when told to. Drag events of the EventSystem are ignored, so the tray gesture alone
    /// decides whether a finger scrolls the tray or takes a sticker.
    /// </summary>
    public class TrayScrollRect : ScrollRect, IPointerDownHandler
    {
        private PointerEventData scrollPointer;

        public bool IsMoving => velocity.magnitude > GameStat.TRAY_MINIMUM_MOVING_SPEED;

        public event Action<PointerEventData> PressAction;

        public void OnPointerDown(PointerEventData eventData)
        {
            PressAction?.Invoke(eventData);
        }

        public override void OnInitializePotentialDrag(PointerEventData eventData)
        {
        }

        public override void OnBeginDrag(PointerEventData eventData)
        {
        }

        public override void OnDrag(PointerEventData eventData)
        {
        }

        public override void OnEndDrag(PointerEventData eventData)
        {
        }

        public void BeginScroll(RaycastResult pressRaycast, Vector2 position)
        {
            scrollPointer = new PointerEventData(EventSystem.current)
            {
                button = PointerEventData.InputButton.Left,
                pointerPressRaycast = pressRaycast,
                position = position
            };

            StopMovement();
            base.OnBeginDrag(scrollPointer);
        }

        public void ScrollTo(Vector2 position)
        {
            scrollPointer.position = position;
            base.OnDrag(scrollPointer);
        }

        public void EndScroll()
        {
            base.OnEndDrag(scrollPointer);
        }
    }
}
