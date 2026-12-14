using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace BreakWall.Source.Core
{
    public class Grid
    {
        public int TileSize = 64;
        public int Width = 16;
        public int Height = 12;
        public bool[,] IsOccupied;

        public Grid()
        {
            IsOccupied = new bool[Width, Height];
        }

        public Point GetTileFromPosition(Vector2 worldPosition)
        {
            int x = (int)(worldPosition.X / TileSize);
            int y = (int)(worldPosition.Y / TileSize);
            return new Point(x, y);
        }
    }
}
