using System.Collections.Generic;
using UnityEngine;

namespace RoomDecor2D.Data
{
    [CreateAssetMenu(fileName = "StickerCatalog", menuName = "RoomDecor2D/Sticker Catalog")]
    public class StickerCatalog : ScriptableObject
    {
        [SerializeField] private StickerDefinition[] stickers;

        public IReadOnlyList<StickerDefinition> Stickers => stickers;
    }
}
