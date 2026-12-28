using System;
using RoomDecor2D.Data;
using UnityEngine;
using UnityEngine.EventSystems;

namespace RoomDecor2D.Tray
{
    public class TrayPanel : MonoBehaviour
    {
        [SerializeField] private StickerCatalog catalog;
        [SerializeField] private TrayItem[] items;

        public event Action<TrayItem, PointerEventData> ItemPressAction;

        private void Awake()
        {
#if UNITY_EDITOR
            Debug.Assert(catalog != null, $"{name}: catalog is not assigned.");
            Debug.Assert(items.Length >= catalog.Stickers.Count, $"{name}: not enough items for the catalog.");
#endif
        }

        private void OnEnable()
        {
            for (int i = 0; i < items.Length; i++)
            {
                items[i].PressAction += HandleItemPressed;
            }
        }

        private void Start()
        {
            ShowCatalog();
        }

        private void OnDisable()
        {
            for (int i = 0; i < items.Length; i++)
            {
                items[i].PressAction -= HandleItemPressed;
            }
        }

        private void ShowCatalog()
        {
            for (int i = 0; i < items.Length; i++)
            {
                bool hasSticker = i < catalog.Stickers.Count;
                items[i].gameObject.SetActive(hasSticker);

                if (hasSticker)
                {
                    items[i].Setup(catalog.Stickers[i]);
                }
            }
        }

        private void HandleItemPressed(TrayItem item, PointerEventData eventData)
        {
            ItemPressAction?.Invoke(item, eventData);
        }
    }
}
