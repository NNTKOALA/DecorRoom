using System.Collections.Generic;
using NUnit.Framework;
using RoomDecor2D.Data;
using RoomDecor2D.Room;
using UnityEditor;
using UnityEngine;

namespace RoomDecor2D.Tests
{
    /// <summary>Uses square stickers of 1 x 1 unit, listed from back to front as in the room.</summary>
    public class StickerPickerTests
    {
        private const string PREFAB_PATH = "Assets/_Project/Prefabs/Stickers/Sticker.prefab";
        private const string MASK_PATH = "mask";
        private const int CELLS = 50;
        private const float TOLERANCE = 0.3f;

        private readonly StickerPicker PICKER = new StickerPicker();
        private readonly List<Sticker> STICKERS = new List<Sticker>();
        private readonly List<Sticker> HITS = new List<Sticker>();

        private StickerDefinition definition;

        [SetUp]
        public void SetUp()
        {
            bool[,] grid = new bool[CELLS, CELLS];

            for (int i = 0; i < grid.Length; i++)
            {
                grid[i % CELLS, i / CELLS] = true;
            }

            definition = ScriptableObject.CreateInstance<StickerDefinition>();
            SerializedObject serializedDefinition = new SerializedObject(definition);
            serializedDefinition.FindProperty(MASK_PATH).boxedValue =
                new StickerMask(new Rect(-0.5f, 0f, 1f, 1f), grid, new Vector2[0]);
            serializedDefinition.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void TearDown()
        {
            for (int i = 0; i < STICKERS.Count; i++)
            {
                Object.DestroyImmediate(STICKERS[i].gameObject);
            }

            STICKERS.Clear();
            Object.DestroyImmediate(definition);
        }

        [Test]
        public void TapsGoDownAndBackToTheFront_AC06_AC07_AC09()
        {
            Sticker back = Add(0f);
            Sticker middle = Add(0.2f);
            Sticker front = Add(0.4f);
            Vector2 point = new Vector2(0.2f, 0f);

            Assert.AreSame(front, Tap(point, null));
            Assert.AreSame(middle, Tap(point, front));
            Assert.AreSame(back, Tap(point, middle));
            Assert.AreSame(front, Tap(point, back));
        }

        [Test]
        public void SelectedStickerElsewhereStartsAtTheFront_AC05()
        {
            Add(0f);
            Sticker front = Add(0.2f);
            Sticker elsewhere = Add(5f);
            Assert.AreSame(front, Tap(Vector2.zero, elsewhere));
        }

        [Test]
        public void AloneStaysSelected_AC08()
        {
            Sticker alone = Add(0f);
            Assert.AreSame(alone, Tap(Vector2.zero, alone));
        }

        [Test]
        public void StickersAtTheSamePlaceTakeTurns_AC11()
        {
            Sticker back = Add(0f);
            Sticker front = Add(0f);
            Assert.AreSame(back, Tap(Vector2.zero, front));
            Assert.AreSame(front, Tap(Vector2.zero, back));
        }

        [Test]
        public void NearMissCountsUpToTheTolerance_AC23_AC24()
        {
            Sticker sticker = Add(0f);
            Assert.AreSame(sticker, Tap(new Vector2(0.79f, 0f), null));
            Assert.IsNull(Tap(new Vector2(0.81f, 0f), sticker));
        }

        [Test]
        public void DirectHitIgnoresANearMissOfTheSelected_AC25()
        {
            Sticker chair = Add(0f);
            Sticker sofa = Add(1.1f);
            Assert.AreSame(chair, Tap(new Vector2(0.45f, 0f), sofa));
        }

        [Test]
        public void NearestNearMissWins_AC27()
        {
            Sticker near = Add(0f);
            Sticker far = Add(1.4f);
            Vector2 point = new Vector2(0.65f, 0f);
            Assert.AreSame(near, Tap(point, null));
            Assert.AreSame(near, Tap(point, far));
        }

        [Test]
        public void EquallyNearTakesTheFrontOne_AC103()
        {
            Sticker back = Add(0f);
            Sticker front = Add(0f);
            Vector2 point = new Vector2(0.65f, 0f);
            Assert.AreSame(front, Tap(point, back));
            Assert.AreSame(front, Tap(point, front));
        }

        [Test]
        public void SelectedStickerUnderOthersIsDragged_AC32_AC34()
        {
            Sticker back = Add(0f);
            Sticker front = Add(0.2f);
            Sticker elsewhere = Add(5f);
            Assert.AreSame(back, Drag(Vector2.zero, back));
            Assert.AreSame(front, Drag(Vector2.zero, elsewhere));
            Assert.AreSame(front, Drag(Vector2.zero, null));
            Assert.IsNull(Drag(new Vector2(-3f, 0f), back));
        }

        [Test]
        public void DragPrefersADirectHitThenTheNearest_AC26_AC28()
        {
            Sticker chair = Add(0f);
            Sticker sofa = Add(1.1f);
            Assert.AreSame(chair, Drag(new Vector2(0.45f, 0f), sofa));
            Assert.AreSame(chair, Drag(new Vector2(0.52f, 0f), sofa));
        }

        [Test]
        public void EquallyNearDragsTheFrontOne_AC104()
        {
            Sticker back = Add(0f);
            Sticker front = Add(0f);
            Assert.AreSame(front, Drag(new Vector2(0.65f, 0f), back));
        }

        private Sticker Drag(Vector2 point, Sticker selectedSticker)
        {
            PICKER.FindStickersAt(STICKERS, point, TOLERANCE, HITS);
            return PICKER.ChooseDragged(HITS, selectedSticker);
        }

        private Sticker Add(float centerX)
        {
            Sticker sticker = Object.Instantiate(AssetDatabase.LoadAssetAtPath<Sticker>(PREFAB_PATH));
            sticker.Setup(definition, null);
            sticker.MoveCenterTo(new Vector2(centerX, 0f));
            STICKERS.Add(sticker);
            return sticker;
        }

        private Sticker Tap(Vector2 point, Sticker selectedSticker)
        {
            PICKER.FindStickersAt(STICKERS, point, TOLERANCE, HITS);
            return PICKER.ChooseTapped(HITS, selectedSticker);
        }
    }
}
