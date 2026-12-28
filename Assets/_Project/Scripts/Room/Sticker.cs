using RoomDecor2D.Data;
using UnityEngine;

namespace RoomDecor2D.Room
{
    /// <summary>One sticker in the room. The transform position is the foot of the sticker.</summary>
    public class Sticker : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer bodyRenderer;
        [SerializeField] private SpriteRenderer shadowRenderer;
        [SerializeField] private LineRenderer selectionMark;

        private float shadowOpacity;

        public StickerDefinition Definition { get; private set; }

        /// <summary>Center of the visible part, white outline included (P-14).</summary>
        public Vector2 Center => (Vector2)transform.position + Definition.Mask.VisibleBounds.center;

        private void Awake()
        {
#if UNITY_EDITOR
            Debug.Assert(bodyRenderer != null, $"{name}: bodyRenderer is not assigned.");
            Debug.Assert(shadowRenderer != null, $"{name}: shadowRenderer is not assigned.");
            Debug.Assert(selectionMark != null, $"{name}: selectionMark is not assigned.");
#endif
            shadowOpacity = shadowRenderer.color.a;
        }

        public void Setup(StickerDefinition definition, Sprite sprite)
        {
            Definition = definition;
            bodyRenderer.sprite = sprite;
            shadowRenderer.sprite = sprite;
            FitSelectionMark();
            SetSelected(false);
            SetOpacity(1f);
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

        public void SetSelected(bool isSelected)
        {
            selectionMark.enabled = isSelected;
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

        private void FitSelectionMark()
        {
            //TODO: temporary frame. The real mark belongs to select-move and is not designed yet.
            Rect frame = Definition.Mask.VisibleBounds;
            selectionMark.SetPosition(0, new Vector3(frame.xMin, frame.yMin));
            selectionMark.SetPosition(1, new Vector3(frame.xMin, frame.yMax));
            selectionMark.SetPosition(2, new Vector3(frame.xMax, frame.yMax));
            selectionMark.SetPosition(3, new Vector3(frame.xMax, frame.yMin));
        }
    }
}
