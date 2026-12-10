using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace BreakWall.Source.Core
{
    public class Grid
    {
        public int TileSize = 64; // Размер клетки в пикселях
        public int Width = 10;    // Сколько клеток в ширину
        public int Height = 10;   // Сколько в высоту

        // Просто храним, занята ли клетка (стеной или башней)
        public bool[,] IsOccupied;

        public Grid()
        {
            IsOccupied = new bool[Width, Height];
        }

        // Превращает позицию мыши в номер клетки (0,0 или 5,3)
        public Point GetTileFromPosition(Vector2 worldPosition)
        {
            int x = (int)(worldPosition.X / TileSize);
            int y = (int)(worldPosition.Y / TileSize);
            return new Point(x, y);
        }
    }
}
