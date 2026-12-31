using UnityEngine;

namespace RoomDecor2D.Data
{
    /// <summary>
    /// Which part of a sticker image is visible, white outline included. Baked by the menu RoomDecor2D/Bake Stickers.
    /// Points are in world units relative to the pivot.
    /// </summary>
    [System.Serializable]
    public class StickerMask
    {
        private const int BITS_PER_BYTE = 8;

        [SerializeField] private Rect visibleBounds;

        /// <summary>Cells per row of the grid that starts at the lower left corner of visibleBounds.</summary>
        [SerializeField] private int columnCount;

        /// <summary>One bit per cell, row by row from the bottom.</summary>
        [SerializeField] private byte[] visibleCells;

        [SerializeField] private Vector2[] outline;

        /// <summary>Frame around the visible part, white outline included, in world units relative to the pivot.</summary>
        public Rect VisibleBounds => visibleBounds;

        /// <summary>Outer edge of the visible part, counterclockwise. Holes inside are not part of it.</summary>
        public Vector2[] Outline => outline;

        private int RowCount => visibleCells.Length * BITS_PER_BYTE / columnCount;

        /// <param name="visibleBounds">Frame around the visible part.</param>
        /// <param name="visibleGrid">Visible cells, as column and row from the lower left corner of the frame.</param>
        /// <param name="outline">Outer edge of the visible part.</param>
        public StickerMask(Rect visibleBounds, bool[,] visibleGrid, Vector2[] outline)
        {
            this.visibleBounds = visibleBounds;
            this.outline = outline;
            columnCount = visibleGrid.GetLength(0);
            visibleCells = new byte[(visibleGrid.Length + BITS_PER_BYTE - 1) / BITS_PER_BYTE];

            for (int i = 0; i < visibleGrid.Length; i++)
            {
                if (visibleGrid[i % columnCount, i / columnCount])
                {
                    visibleCells[i / BITS_PER_BYTE] |= (byte)(1 << (i % BITS_PER_BYTE));
                }
            }
        }

        public bool Contains(Vector2 point)
        {
            Vector2Int cell = FindCell(point);
            return IsCellVisible(cell.x, cell.y);
        }

        /// <summary>Distance from a point to the nearest visible cell.</summary>
        /// <param name="point">Point relative to the pivot.</param>
        /// <param name="maximumDistance">Farther cells are not searched.</param>
        /// <returns>0 on the visible part, infinity when nothing visible is within the maximum distance.</returns>
        public float FindDistance(Vector2 point, float maximumDistance)
        {
            Vector2 reach = Vector2.one * maximumDistance;
            Vector2Int firstCell = Vector2Int.Max(FindCell(point - reach), Vector2Int.zero);
            Vector2Int lastCell = Vector2Int.Min(FindCell(point + reach), new Vector2Int(columnCount - 1, RowCount - 1));
            float nearestSquared = float.PositiveInfinity;

            for (int row = firstCell.y; row <= lastCell.y; row++)
            {
                for (int column = firstCell.x; column <= lastCell.x; column++)
                {
                    if (IsCellVisible(column, row))
                    {
                        nearestSquared = Mathf.Min(nearestSquared, FindSquaredDistanceToCell(point, column, row));
                    }
                }
            }

            float nearest = Mathf.Sqrt(nearestSquared);

            if (nearest > maximumDistance)
            {
                return float.PositiveInfinity;
            }

            return nearest;
        }

        /// <summary>True when visible parts of both masks are at the same place. Touching edges do not count.</summary>
        /// <param name="other">Mask of the other sticker.</param>
        /// <param name="offset">From the pivot of this mask to the pivot of the other.</param>
        public bool Overlaps(StickerMask other, Vector2 offset)
        {
            Rect otherBounds = other.visibleBounds;
            Vector2Int firstCell = Vector2Int.Max(FindCell(otherBounds.min + offset), Vector2Int.zero);
            Vector2Int lastCell = Vector2Int.Min(
                FindCell(otherBounds.max + offset),
                new Vector2Int(columnCount - 1, RowCount - 1));

            for (int row = firstCell.y; row <= lastCell.y; row++)
            {
                for (int column = firstCell.x; column <= lastCell.x; column++)
                {
                    if (IsCellVisible(column, row) && other.Contains(FindCellCenter(column, row) - offset))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private Vector2 FindCellCenter(int column, int row)
        {
            return visibleBounds.min + new Vector2(column + 0.5f, row + 0.5f) * Constant.STICKER_MASK_CELL_SIZE;
        }

        private Vector2Int FindCell(Vector2 point)
        {
            return Vector2Int.FloorToInt((point - visibleBounds.min) / Constant.STICKER_MASK_CELL_SIZE);
        }

        private bool IsCellVisible(int column, int row)
        {
            if (column < 0 || column >= columnCount || row < 0 || row >= RowCount)
            {
                return false;
            }

            int index = row * columnCount + column;
            return (visibleCells[index / BITS_PER_BYTE] & (1 << (index % BITS_PER_BYTE))) != 0;
        }

        private float FindSquaredDistanceToCell(Vector2 point, int column, int row)
        {
            Vector2 cellMinimum = visibleBounds.min + new Vector2(column, row) * Constant.STICKER_MASK_CELL_SIZE;
            Vector2 cellMaximum = cellMinimum + Vector2.one * Constant.STICKER_MASK_CELL_SIZE;
            Vector2 nearestPoint = Vector2.Max(cellMinimum, Vector2.Min(point, cellMaximum));
            return (point - nearestPoint).sqrMagnitude;
        }
    }
}
