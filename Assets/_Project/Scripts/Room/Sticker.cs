using RoomDecor2D.Data;
using UnityEngine;

namespace RoomDecor2D.Room
{
    /// <summary>One sticker in the room. The transform position is the foot of the sticker.</summary>
    public class Sticker : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer bodyRenderer;
        [SerializeField] private SpriteRenderer shadowRenderer;

        private float shadowOpacity;

        public StickerDefinition Definition { get; private set; }

        /// <summary>Center of the visible part, white outline included (P-14).</summary>
        public Vector2 Center => (Vector2)transform.position + Definition.Mask.VisibleBounds.center;

        public Sprite Sprite => bodyRenderer.sprite;

        /// <summary>Opacity set by SetOpacity.</summary>
        public float Opacity => bodyRenderer.color.a;

        public int SortingLayerId => bodyRenderer.sortingLayerID;

        private void Awake()
        {
#if UNITY_EDITOR
            Debug.Assert(bodyRenderer != null, $"{name}: bodyRenderer is not assigned.");
            Debug.Assert(shadowRenderer != null, $"{name}: shadowRenderer is not assigned.");
#endif
            shadowOpacity = shadowRenderer.color.a;
        }

        public void Setup(StickerDefinition definition, Sprite sprite)
        {
            Definition = definition;
            bodyRenderer.sprite = sprite;
            shadowRenderer.sprite = sprite;
            SetOpacity(1f);
        }

        /// <summary>True on the visible part of the image, even where another sticker covers it.</summary>
        public bool IsVisibleAt(Vector2 worldPoint)
        {
            return Definition.Mask.Contains(worldPoint - (Vector2)transform.position);
        }

        /// <summary>Distance to the visible part, or infinity when it is more than the maximum.</summary>
        public float FindDistance(Vector2 worldPoint, float maximumDistance)
        {
            return Definition.Mask.FindDistance(worldPoint - (Vector2)transform.position, maximumDistance);
        }

        /// <summary>True when visible parts of both stickers are at the same place, whichever is in front.</summary>
        public bool Overlaps(Sticker other)
        {
            return Definition.Mask.Overlaps(other.Definition.Mask, other.transform.position - transform.position);
        }

        public void MoveCenterTo(Vector2 center)
        {
            transform.position = center - Definition.Mask.VisibleBounds.center;
        }

        /// <summary>Fades the sticker together with its shadow.</summary>
        public void SetOpacity(float opacity)
        {
            SetRendererOpacity(bodyRenderer, opacity);
            SetRendererOpacity(shadowRenderer, shadowOpacity * opacity);
        }

        public void SetSortingLayer(string sortingLayerName)
        {
            shadowRenderer.sortingLayerName = sortingLayerName;
            bodyRenderer.sortingLayerName = sortingLayerName;
        }

        public void SetSortingOrder(int sortingOrder)
        {
            shadowRenderer.sortingOrder = sortingOrder;
            bodyRenderer.sortingOrder = sortingOrder + 1;
        }

        private void SetRendererOpacity(SpriteRenderer spriteRenderer, float opacity)
        {
            Color color = spriteRenderer.color;
            color.a = opacity;
            spriteRenderer.color = color;
        }
    }
}
