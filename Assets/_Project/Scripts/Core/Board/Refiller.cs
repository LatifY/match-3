using System;
using System.Collections.Generic;

namespace Match3.Core
{
    public class Refiller
    {
        private Random random;
        private int colorCount;

        public Refiller(Random random, int colorCount)
        {
            if (colorCount < 3 || colorCount > 5) throw new ArgumentException("Colorcount should be between 3 - 5", nameof(colorCount));
            this.random = random;
            this.colorCount = colorCount;
        }

        public List<TileSpawn> Fill(Board board)
        {
            List<TileSpawn> tileSpawns = new List<TileSpawn>();
            for (int c = 0; c < board.Width; c++)
            {
                for (int r = 0; r < board.Height; r++)
                {
                    if (board.GetCell(c, r) != TileType.None) continue;
                    var type = (TileType)(random.Next() % colorCount + 1);
                    board.SetCell(c, r, type);
                    tileSpawns.Add(new TileSpawn(new Cell(c,r), type));
                }
            }

            return tileSpawns;
        }
    }
}