using System;
using RoomDecor2D.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RoomDecor2D.Tray
{
    public class TrayItem : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField] private Image stickerImage;

        private readonly StickerImageLoader IMAGE_LOADER = new StickerImageLoader();

        public StickerDefinition Definition { get; private set; }
        public Sprite LoadedSprite => IMAGE_LOADER.LoadedSprite;

        public event Action<TrayItem, PointerEventData> PressAction;

        private void Awake()
        {
#if UNITY_EDITOR
            Debug.Assert(stickerImage != null, $"{name}: stickerImage is not assigned.");
#endif
            IMAGE_LOADER.LoadAction += ShowImage;
        }

        private void OnDestroy()
        {
            IMAGE_LOADER.LoadAction -= ShowImage;
            IMAGE_LOADER.Release();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            PressAction?.Invoke(this, eventData);
        }

        public void Setup(StickerDefinition definition)
        {
            Definition = definition;
            stickerImage.enabled = false;
            IMAGE_LOADER.Release();
            IMAGE_LOADER.Load(definition);
        }

        private void ShowImage()
        {
            stickerImage.sprite = LoadedSprite;
            stickerImage.enabled = true;
        }
    }
}
