using UnityEngine;
using UnityEngine.Pool;

namespace RoomDecor2D.Room
{
    public class StickerPool : MonoBehaviour
    {
        [SerializeField] private Sticker stickerPrefab;
        [SerializeField] private Transform stickerContainer;

        private ObjectPool<Sticker> pool;

        private void Awake()
        {
#if UNITY_EDITOR
            Debug.Assert(stickerPrefab != null, $"{name}: stickerPrefab is not assigned.");
            Debug.Assert(stickerContainer != null, $"{name}: stickerContainer is not assigned.");
#endif
            pool = new ObjectPool<Sticker>(CreateSticker, ShowSticker, HideSticker);
        }

        public Sticker Take()
        {
            return pool.Get();
        }

        /// <summary>Takes back a sticker that was not placed in the room.</summary>
        public void Return(Sticker sticker)
        {
            pool.Release(sticker);
        }

        private Sticker CreateSticker()
        {
            return Instantiate(stickerPrefab, stickerContainer);
        }

        private void ShowSticker(Sticker sticker)
        {
            sticker.gameObject.SetActive(true);
        }

        private void HideSticker(Sticker sticker)
        {
            sticker.gameObject.SetActive(false);
        }
    }
}
