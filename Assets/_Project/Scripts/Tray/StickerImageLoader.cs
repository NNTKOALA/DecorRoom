using System;
using RoomDecor2D.Data;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace RoomDecor2D.Tray
{
    /// <summary>Loads the image of one sticker and keeps it in memory until released.</summary>
    public class StickerImageLoader
    {
        private AsyncOperationHandle<Sprite> loadHandle;

        public Sprite LoadedSprite { get; private set; }

        public event Action LoadAction;

        public void Load(StickerDefinition definition)
        {
            // Loads by key instead of definition.Image.LoadAssetAsync, which allows only one load per reference.
            loadHandle = Addressables.LoadAssetAsync<Sprite>(definition.Image.RuntimeKey);
            loadHandle.Completed += HandleLoadCompleted;
        }

        public void Release()
        {
            if (!loadHandle.IsValid())
            {
                return;
            }

            loadHandle.Completed -= HandleLoadCompleted;
            Addressables.Release(loadHandle);
            loadHandle = default;
            LoadedSprite = null;
        }

        private void HandleLoadCompleted(AsyncOperationHandle<Sprite> handle)
        {
            if (handle.Status != AsyncOperationStatus.Succeeded)
            {
                //TODO: batch 4 shows the error state and allows a retry (AC-54, AC-57)
                return;
            }

            LoadedSprite = handle.Result;
            LoadAction?.Invoke();
        }
    }
}
