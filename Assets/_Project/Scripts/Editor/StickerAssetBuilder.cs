using System.IO;
using RoomDecor2D.Data;
using UnityEditor;
using UnityEngine;

namespace RoomDecor2D.Editor
{
    /// <summary>Applies the import settings of docs/drag-sticker/art.md and bakes the visible frame of each sticker.</summary>
    public class StickerAssetBuilder
    {
        private const string MENU_PATH = "RoomDecor2D/Bake Stickers";
        private const string DEFINITION_FILTER = "t:StickerDefinition";
        private const string VISIBLE_BOUNDS_PATH = "mask.visibleBounds";
        private const float PIXELS_PER_UNIT = 100f;
        private const int BOTTOM_MARGIN_PIXELS = 4;
        private const byte VISIBLE_ALPHA = 128;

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
            RectInt visibleFrame = FindVisibleFrame(texture.GetPixels32(), texture.width, texture.height);
            Vector2Int imageSize = new Vector2Int(texture.width, texture.height);
            Object.DestroyImmediate(texture);

            ApplyImportSettings(imagePath, imageSize);
            SaveVisibleBounds(definition, visibleFrame, imageSize);

            if (visibleFrame.yMin != BOTTOM_MARGIN_PIXELS)
            {
                Debug.LogError(
                    $"{imagePath}: lowest visible pixel is {visibleFrame.yMin} px from the bottom, expected {BOTTOM_MARGIN_PIXELS}.",
                    definition);
                return false;
            }

            return true;
        }

        private RectInt FindVisibleFrame(Color32[] pixels, int width, int height)
        {
            Vector2Int minimum = new Vector2Int(width, height);
            Vector2Int maximum = Vector2Int.zero;

            for (int i = 0; i < pixels.Length; i++)
            {
                if (pixels[i].a >= VISIBLE_ALPHA)
                {
                    Vector2Int pixel = new Vector2Int(i % width, i / width);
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
            settings.spritePixelsPerUnit = PIXELS_PER_UNIT;
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = new Vector2(0.5f, (float)BOTTOM_MARGIN_PIXELS / imageSize.y);
            settings.spriteGenerateFallbackPhysicsOutline = false;
            settings.alphaIsTransparency = true;
            settings.mipmapEnabled = true;

            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
        }

        private void SaveVisibleBounds(StickerDefinition definition, RectInt visibleFrame, Vector2Int imageSize)
        {
            Vector2 pivot = new Vector2(imageSize.x * 0.5f, BOTTOM_MARGIN_PIXELS);
            Vector2 position = (visibleFrame.position - pivot) / PIXELS_PER_UNIT;
            Vector2 size = (Vector2)visibleFrame.size / PIXELS_PER_UNIT;

            SerializedObject serializedDefinition = new SerializedObject(definition);
            serializedDefinition.FindProperty(VISIBLE_BOUNDS_PATH).rectValue = new Rect(position, size);
            serializedDefinition.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
