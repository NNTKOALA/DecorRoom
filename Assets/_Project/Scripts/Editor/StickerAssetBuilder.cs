using System.IO;
using RoomDecor2D.Data;
using UnityEditor;
using UnityEngine;

namespace RoomDecor2D.Editor
{
    /// <summary>Applies the import settings of docs/drag-sticker/art.md and bakes the visible part of each sticker.</summary>
    public class StickerAssetBuilder
    {
        private const string MENU_PATH = "RoomDecor2D/Bake Stickers";
        private const string DEFINITION_FILTER = "t:StickerDefinition";
        private const string MASK_PATH = "mask";
        private const int BOTTOM_MARGIN_PIXELS = 4;
        private const byte VISIBLE_ALPHA = 128;

        /// <summary>A cell of the visible grid is visible when at least this many of its pixels are.</summary>
        private const int CELL_VISIBLE_PIXELS = Constant.STICKER_MASK_CELL_PIXELS * Constant.STICKER_MASK_CELL_PIXELS / 2;

        private readonly StickerOutlineTracer OUTLINE_TRACER = new StickerOutlineTracer();

        [MenuItem(MENU_PATH)]
        private static void BakeFromMenu()
        {
            new StickerAssetBuilder().BakeAll();
        }

        /// <returns>Number of stickers whose image is missing or breaks the art rules.</returns>
        public int BakeAll()
        {
            string[] definitionGuids = AssetDatabase.FindAssets(DEFINITION_FILTER);
            int failedCount = 0;

            for (int i = 0; i < definitionGuids.Length; i++)
            {
                string definitionPath = AssetDatabase.GUIDToAssetPath(definitionGuids[i]);

                if (!Bake(AssetDatabase.LoadAssetAtPath<StickerDefinition>(definitionPath)))
                {
                    failedCount++;
                }
            }

            AssetDatabase.SaveAssets();
            return failedCount;
        }

        private bool Bake(StickerDefinition definition)
        {
            string imagePath = AssetDatabase.GUIDToAssetPath(definition.Image.AssetGUID);

            if (string.IsNullOrEmpty(imagePath))
            {
                Debug.LogError($"{definition.name}: image is not assigned.", definition);
                return false;
            }

            Texture2D texture = new Texture2D(1, 1);
            texture.LoadImage(File.ReadAllBytes(imagePath));
            bool[] visiblePixels = FindVisiblePixels(texture.GetPixels32());
            Vector2Int imageSize = new Vector2Int(texture.width, texture.height);
            Object.DestroyImmediate(texture);

            ApplyImportSettings(imagePath, imageSize);
            RectInt visibleFrame = FindVisibleFrame(visiblePixels, imageSize);
            SaveMask(definition, BuildMask(visiblePixels, visibleFrame, imageSize));

            if (OUTLINE_TRACER.CountParts(visiblePixels, imageSize.x, imageSize.y) > 1)
            {
                Debug.LogError($"{imagePath}: the visible part must be in one piece to get one outline.", definition);
                return false;
            }

            if (visibleFrame.yMin != BOTTOM_MARGIN_PIXELS)
            {
                Debug.LogError(
                    $"{imagePath}: lowest visible pixel is {visibleFrame.yMin} px from the bottom, expected {BOTTOM_MARGIN_PIXELS}.",
                    definition);
                return false;
            }

            return true;
        }

        private bool[] FindVisiblePixels(Color32[] pixels)
        {
            bool[] visiblePixels = new bool[pixels.Length];

            for (int i = 0; i < pixels.Length; i++)
            {
                visiblePixels[i] = pixels[i].a >= VISIBLE_ALPHA;
            }

            return visiblePixels;
        }

        private RectInt FindVisibleFrame(bool[] visiblePixels, Vector2Int imageSize)
        {
            Vector2Int minimum = imageSize;
            Vector2Int maximum = Vector2Int.zero;

            for (int i = 0; i < visiblePixels.Length; i++)
            {
                if (visiblePixels[i])
                {
                    Vector2Int pixel = new Vector2Int(i % imageSize.x, i / imageSize.x);
                    minimum = Vector2Int.Min(minimum, pixel);
                    maximum = Vector2Int.Max(maximum, pixel + Vector2Int.one);
                }
            }

            return new RectInt(minimum, maximum - minimum);
        }

        private void ApplyImportSettings(string imagePath, Vector2Int imageSize)
        {
            TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(imagePath);
            TextureImporterSettings settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);

            settings.textureType = TextureImporterType.Sprite;
            settings.spriteMode = (int)SpriteImportMode.Single;
            settings.spritePixelsPerUnit = Constant.STICKER_PIXELS_PER_UNIT;
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = new Vector2(0.5f, (float)BOTTOM_MARGIN_PIXELS / imageSize.y);
            settings.spriteGenerateFallbackPhysicsOutline = false;
            settings.alphaIsTransparency = true;
            settings.mipmapEnabled = true;

            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
        }

        private StickerMask BuildMask(bool[] visiblePixels, RectInt visibleFrame, Vector2Int imageSize)
        {
            Vector2 pivot = new Vector2(imageSize.x * 0.5f, BOTTOM_MARGIN_PIXELS);
            Vector2 position = (visibleFrame.position - pivot) / Constant.STICKER_PIXELS_PER_UNIT;
            Vector2 size = (Vector2)visibleFrame.size / Constant.STICKER_PIXELS_PER_UNIT;
            Vector2[] outline = OUTLINE_TRACER.Trace(visiblePixels, imageSize.x, imageSize.y);

            for (int i = 0; i < outline.Length; i++)
            {
                outline[i] = (outline[i] - pivot) / Constant.STICKER_PIXELS_PER_UNIT;
            }

            return new StickerMask(new Rect(position, size), BuildVisibleGrid(visiblePixels, visibleFrame, imageSize.x), outline);
        }

        /// <summary>Groups the pixels of the visible frame into cells, starting at its lower left corner.</summary>
        private bool[,] BuildVisibleGrid(bool[] visiblePixels, RectInt visibleFrame, int imageWidth)
        {
            int columnCount = Mathf.CeilToInt((float)visibleFrame.width / Constant.STICKER_MASK_CELL_PIXELS);
            int rowCount = Mathf.CeilToInt((float)visibleFrame.height / Constant.STICKER_MASK_CELL_PIXELS);
            int[,] pixelCounts = new int[columnCount, rowCount];
            bool[,] visibleGrid = new bool[columnCount, rowCount];

            for (int i = 0; i < visiblePixels.Length; i++)
            {
                if (visiblePixels[i])
                {
                    int column = (i % imageWidth - visibleFrame.xMin) / Constant.STICKER_MASK_CELL_PIXELS;
                    int row = (i / imageWidth - visibleFrame.yMin) / Constant.STICKER_MASK_CELL_PIXELS;
                    pixelCounts[column, row]++;
                    visibleGrid[column, row] = pixelCounts[column, row] >= CELL_VISIBLE_PIXELS;
                }
            }

            return visibleGrid;
        }

        private void SaveMask(StickerDefinition definition, StickerMask mask)
        {
            SerializedObject serializedDefinition = new SerializedObject(definition);
            serializedDefinition.FindProperty(MASK_PATH).boxedValue = mask;
            serializedDefinition.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
