using System.Collections.Generic;

namespace Match3.Core
{
    public class Gravity
    {
        public List<TileMove> Apply(Board board)
        {
            List<TileMove> moves = new List<TileMove>();
            for (int c = 0; c < board.Width; c++)
            {
                int write = 0;
                for (int r = 0; r < board.Height; r++)
                {
                    TileType tile = board.GetCell(c, r);
                    if (tile != TileType.None)
                    {
                        if (r != write)
                        {
                            
                            moves.Add(new TileMove(new Cell(c, r), new Cell(c, write)));
                            board.SetCell(c, write, tile);
                            board.SetCell(c, r, TileType.None);
                        }
                        write++;
                    }
                }
            }

            return moves;
        }
    }
}