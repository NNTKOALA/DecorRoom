using UnityEngine;
using UnityEngine.AddressableAssets;

namespace RoomDecor2D.Data
{
    [CreateAssetMenu(fileName = "StickerDefinition", menuName = "RoomDecor2D/Sticker Definition")]
    public class StickerDefinition : ScriptableObject
    {
        [SerializeField] private AssetReferenceSprite image;
        [SerializeField] private StickerMask mask;

        public AssetReferenceSprite Image => image;
        public StickerMask Mask => mask;
    }
}
