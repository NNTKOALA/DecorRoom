using RoomDecor2D.Data;
using UnityEngine;

namespace RoomDecor2D.Room
{
    /// <summary>
    /// Shows which sticker is selected (SA-01): a ring around it, dashed when other stickers cover it, and a faint copy of
    /// the covered sticker above the ones that cover it. The room has only one mark.
    /// </summary>
    public class SelectionMark : MonoBehaviour
    {
        private const string COLOR_PROPERTY = "_Color";

        [SerializeField] private DragStickerSettings settings;
        [SerializeField] private RoomView roomView;
        [SerializeField] private StickerRoom stickerRoom;
        [SerializeField] private MeshFilter ringFilter;
        [SerializeField] private MeshRenderer ringRenderer;
        [SerializeField] private SpriteRenderer ghostRenderer;
        [SerializeField, Range(0.01f, 1f)] private float ghostOpacity = 0.35f;
        [SerializeField] private SelectionRingBuilder ringBuilder = new SelectionRingBuilder();

        private Mesh ringMesh;
        private MaterialPropertyBlock ringProperties;
        private int colorPropertyId;
        private float ringOpacity = 1f;
        private int roomLayerId;
        private bool isCovered;
        private bool isCoverOutdated;

        // What the current ring mesh was built for.
        private bool isRingOutdated;
        private StickerDefinition ringDefinition;
        private bool isRingDashed;
        private float ringUnitsPerDp;
        private float ringUnitsPerPixel;

        private void Awake()
        {
#if UNITY_EDITOR
            Debug.Assert(settings != null, $"{name}: settings is not assigned.");
            Debug.Assert(roomView != null, $"{name}: roomView is not assigned.");
            Debug.Assert(stickerRoom != null, $"{name}: stickerRoom is not assigned.");
            Debug.Assert(ringFilter != null, $"{name}: ringFilter is not assigned.");
            Debug.Assert(ringRenderer != null, $"{name}: ringRenderer is not assigned.");
            Debug.Assert(ghostRenderer != null, $"{name}: ghostRenderer is not assigned.");
#endif
            ringMesh = new Mesh { name = name };
            ringMesh.MarkDynamic();
            ringFilter.sharedMesh = ringMesh;
            isRingOutdated = true;
            ringProperties = new MaterialPropertyBlock();
            colorPropertyId = Shader.PropertyToID(COLOR_PROPERTY);

            roomLayerId = SortingLayer.NameToID(Constant.SORTING_LAYER_STICKERS);
            ghostRenderer.sortingLayerID = roomLayerId;
            ghostRenderer.sortingOrder = GameStat.SELECTION_GHOST_SORTING_ORDER;
            ringRenderer.sortingOrder = GameStat.SELECTION_RING_SORTING_ORDER;
        }

        private void OnEnable()
        {
            stickerRoom.ChangeAction += CheckCoverAgain;
            CheckCoverAgain();
        }

        private void OnDisable()
        {
            stickerRoom.ChangeAction -= CheckCoverAgain;
            ringRenderer.enabled = false;
            ghostRenderer.enabled = false;
        }

        private void OnDestroy()
        {
            Destroy(ringMesh);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            // Shows Inspector changes at once while playing.
            isRingOutdated = true;
        }
#endif

        /// <summary>After all input of the frame, so the mark never trails behind a dragged sticker.</summary>
        private void LateUpdate()
        {
            Sticker sticker = stickerRoom.SelectedSticker;
            ringRenderer.enabled = sticker != null;

            if (sticker == null)
            {
                ghostRenderer.enabled = false;
                return;
            }

            if (isCoverOutdated)
            {
                isCovered = stickerRoom.IsCovered(sticker);
                isCoverOutdated = false;
            }

            // A dragged sticker is in a layer of its own, in front of everything in the room.
            bool isDashed = isCovered && sticker.SortingLayerId == roomLayerId;
            transform.position = sticker.transform.position;
            ringRenderer.sortingLayerID = sticker.SortingLayerId;
            ShowGhost(sticker, isDashed);
            FadeRing(sticker.Opacity);
            FitRing(sticker, isDashed);
        }

        private void CheckCoverAgain()
        {
            isCoverOutdated = true;
        }

        private void ShowGhost(Sticker sticker, bool isShown)
        {
            ghostRenderer.enabled = isShown;

            if (isShown)
            {
                ghostRenderer.sprite = sticker.Sprite;
                ghostRenderer.color = new Color(1f, 1f, 1f, ghostOpacity);
            }
        }

        private void FadeRing(float opacity)
        {
            if (ringOpacity == opacity)
            {
                return;
            }

            ringOpacity = opacity;
            ringProperties.SetColor(colorPropertyId, new Color(1f, 1f, 1f, opacity));
            ringRenderer.SetPropertyBlock(ringProperties);
        }

        /// <summary>Builds the ring again only when it would look different. Moving the sticker does not need it.</summary>
        private void FitRing(Sticker sticker, bool isDashed)
        {
            float unitsPerDp = roomView.ConvertPixelsToWorld(settings.ConvertDpToPixels(1f));
            float unitsPerPixel = roomView.ConvertPixelsToWorld(1f);

            if (!isRingOutdated
                && ringDefinition == sticker.Definition
                && isRingDashed == isDashed
                && ringUnitsPerDp == unitsPerDp
                && ringUnitsPerPixel == unitsPerPixel)
            {
                return;
            }

            isRingOutdated = false;
            ringDefinition = sticker.Definition;
            isRingDashed = isDashed;
            ringUnitsPerDp = unitsPerDp;
            ringUnitsPerPixel = unitsPerPixel;
            ringBuilder.Build(ringMesh, ringDefinition.Mask.Outline, unitsPerDp, unitsPerPixel, isDashed);
        }
    }
}
