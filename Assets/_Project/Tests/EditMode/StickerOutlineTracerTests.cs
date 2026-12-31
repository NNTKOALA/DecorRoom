using NUnit.Framework;
using RoomDecor2D.Editor;
using UnityEngine;

namespace RoomDecor2D.Tests
{
    public class StickerOutlineTracerTests
    {
        private const int SIZE = 40;

        private readonly StickerOutlineTracer TRACER = new StickerOutlineTracer();

        [Test]
        public void SquareHasFourCornersCounterclockwise()
        {
            bool[] pixels = new bool[SIZE * SIZE];
            Fill(pixels, new RectInt(5, 5, 20, 10), true);
            Vector2[] outline = TRACER.Trace(pixels, SIZE, SIZE);
            Assert.AreEqual(4, outline.Length);
            Assert.AreEqual(200f, FindArea(outline), 0.01f);
        }

        [Test]
        public void HolesAreNotOutlined()
        {
            bool[] pixels = new bool[SIZE * SIZE];
            Fill(pixels, new RectInt(5, 5, 30, 30), true);
            Fill(pixels, new RectInt(12, 12, 10, 10), false);
            Assert.AreEqual(900f, FindArea(TRACER.Trace(pixels, SIZE, SIZE)), 0.01f);
        }

        [Test]
        public void InwardCornersAndImageBordersAreFollowed()
        {
            bool[] pixels = new bool[SIZE * SIZE];
            Fill(pixels, new RectInt(0, 0, SIZE, 10), true);
            Fill(pixels, new RectInt(0, 0, 10, SIZE), true);
            Vector2[] outline = TRACER.Trace(pixels, SIZE, SIZE);
            Assert.AreEqual(6, outline.Length);
            Assert.AreEqual(700f, FindArea(outline), 0.01f);
        }

        [Test]
        public void PartsThatShareOnlyACornerAreSeparate()
        {
            bool[] pixels = new bool[SIZE * SIZE];
            Fill(pixels, new RectInt(5, 5, 10, 10), true);
            Assert.AreEqual(1, TRACER.CountParts(pixels, SIZE, SIZE));
            Fill(pixels, new RectInt(15, 15, 10, 10), true);
            Assert.AreEqual(2, TRACER.CountParts(pixels, SIZE, SIZE));
            Assert.AreEqual(100f, FindArea(TRACER.Trace(pixels, SIZE, SIZE)), 0.01f);
        }

        private void Fill(bool[] pixels, RectInt area, bool isVisible)
        {
            for (int y = area.yMin; y < area.yMax; y++)
            {
                for (int x = area.xMin; x < area.xMax; x++)
                {
                    pixels[y * SIZE + x] = isVisible;
                }
            }
        }

        /// <summary>Positive for a counterclockwise outline.</summary>
        private float FindArea(Vector2[] outline)
        {
            float doubleArea = 0f;

            for (int i = 0; i < outline.Length; i++)
            {
                Vector2 next = outline[(i + 1) % outline.Length];
                doubleArea += outline[i].x * next.y - next.x * outline[i].y;
            }

            return doubleArea * 0.5f;
        }
    }
}
