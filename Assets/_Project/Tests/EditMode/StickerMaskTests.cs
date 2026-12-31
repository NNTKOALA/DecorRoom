using System.IO;
using NUnit.Framework;
using RoomDecor2D.Data;
using UnityEditor;
using UnityEngine;

namespace RoomDecor2D.Tests
{
    public class StickerMaskTests
    {
        private const string STICKER_FOLDER = "Assets/_Project/Data/Stickers";
        private const string IMAGE_GUID_PATH = "image.m_AssetGUID";
        private const float PIXELS_PER_UNIT = 100f;
        private const int BOTTOM_MARGIN = 4;

        [Test]
        public void TransparentHoleIsNotContained_AC22()
        {
            StickerMask mask = CreateRing();
            Assert.IsTrue(mask.Contains(new Vector2(0.05f, 0.5f)));
            Assert.IsFalse(mask.Contains(new Vector2(0.5f, 0.5f)));
            Assert.IsFalse(mask.Contains(new Vector2(-0.01f, 0.5f)));
            Assert.IsFalse(mask.Contains(new Vector2(1.01f, 0.5f)));
        }

        [Test]
        public void DistanceIsMeasuredToTheVisiblePart_AC23_AC24()
        {
            StickerMask mask = CreateRing();
            Assert.AreEqual(0f, mask.FindDistance(new Vector2(0.05f, 0.5f), 1f));
            Assert.AreEqual(0.4f, mask.FindDistance(new Vector2(0.5f, 0.5f), 1f), 0.001f);
            Assert.AreEqual(0.3f, mask.FindDistance(new Vector2(-0.3f, 0.5f), 0.31f), 0.001f);
            Assert.AreEqual(0.5f, mask.FindDistance(new Vector2(1.3f, 1.4f), 0.6f), 0.001f);
            Assert.IsTrue(float.IsInfinity(mask.FindDistance(new Vector2(-0.3f, 0.5f), 0.29f)));
        }

        [Test]
        public void OnlyVisiblePartsOverlap_AC15()
        {
            StickerMask ring = CreateRing();
            StickerMask small = CreateFullSquare(0.2f);
            Assert.IsTrue(ring.Overlaps(ring, Vector2.zero));
            Assert.IsTrue(ring.Overlaps(small, new Vector2(0f, 0.4f)));
            Assert.IsTrue(small.Overlaps(ring, new Vector2(0f, -0.4f)));
            Assert.IsFalse(ring.Overlaps(small, new Vector2(0.4f, 0.4f)), "In the transparent hole");
            Assert.IsFalse(small.Overlaps(ring, new Vector2(-0.4f, -0.4f)), "In the transparent hole");
            Assert.IsFalse(ring.Overlaps(ring, new Vector2(1f, 0f)), "Only touching");
            Assert.IsFalse(ring.Overlaps(ring, new Vector2(0f, -3f)), "Far away");
        }

        [Test]
        public void ToleranceSettingIsReadFromTheAsset_AC29()
        {
            DragStickerSettings settings = ScriptableObject.CreateInstance<DragStickerSettings>();
            float startTolerance = settings.TouchTolerancePixels;
            JsonUtility.FromJsonOverwrite("{\"touchToleranceDp\":16}", settings);
            Assert.AreEqual(startTolerance * 2f, settings.TouchTolerancePixels, 0.001f);
            Object.DestroyImmediate(settings);
        }

        /// <summary>Compares the baked data of every sticker with its image, pixel by pixel.</summary>
        [Test]
        public void BakedMasksMatchTheImages()
        {
            string[] guids = AssetDatabase.FindAssets("t:StickerDefinition", new[] { STICKER_FOLDER });
            Assert.AreEqual(10, guids.Length);

            for (int i = 0; i < guids.Length; i++)
            {
                AssertMaskMatchesImage(AssetDatabase.LoadAssetAtPath<StickerDefinition>(AssetDatabase.GUIDToAssetPath(guids[i])));
            }
        }

        private void AssertMaskMatchesImage(StickerDefinition definition)
        {
            string imageGuid = new SerializedObject(definition).FindProperty(IMAGE_GUID_PATH).stringValue;
            Texture2D texture = new Texture2D(1, 1);
            texture.LoadImage(File.ReadAllBytes(AssetDatabase.GUIDToAssetPath(imageGuid)));
            Color32[] pixels = texture.GetPixels32();
            Vector2 pivot = new Vector2(texture.width * 0.5f, BOTTOM_MARGIN);
            int differentCount = 0;
            int visibleCount = 0;

            for (int i = 0; i < pixels.Length; i++)
            {
                Vector2 pixelCenter = new Vector2(i % texture.width + 0.5f, i / texture.width + 0.5f);
                bool isVisible = pixels[i].a >= 128;
                Vector2 point = (pixelCenter - pivot) / PIXELS_PER_UNIT;

                if (isVisible)
                {
                    visibleCount++;
                }

                if (definition.Mask.Contains(point) != isVisible)
                {
                    differentCount++;
                    float distance = definition.Mask.FindDistance(point, 1f);
                    Assert.LessOrEqual(distance, 0.02f, $"{definition.name}: wrong away from the edge.");
                }
            }

            Object.DestroyImmediate(texture);
            Assert.Less(differentCount, visibleCount * 0.02f, definition.name);
            Assert.GreaterOrEqual(definition.Mask.Outline.Length, 4, definition.name);
        }

        private StickerMask CreateFullSquare(float size)
        {
            int cellCount = Mathf.RoundToInt(size / 0.02f);
            bool[,] grid = new bool[cellCount, cellCount];

            for (int i = 0; i < grid.Length; i++)
            {
                grid[i % cellCount, i / cellCount] = true;
            }

            return new StickerMask(new Rect(0f, 0f, size, size), grid, new Vector2[0]);
        }

        /// <summary>1 x 1 unit with a border 0.1 thick around a transparent hole. The pivot is the lower left corner.</summary>
        private StickerMask CreateRing()
        {
            bool[,] grid = new bool[50, 50];

            for (int x = 0; x < 50; x++)
            {
                for (int y = 0; y < 50; y++)
                {
                    grid[x, y] = x < 5 || x >= 45 || y < 5 || y >= 45;
                }
            }

            return new StickerMask(new Rect(0f, 0f, 1f, 1f), grid, new Vector2[0]);
        }
    }
}
