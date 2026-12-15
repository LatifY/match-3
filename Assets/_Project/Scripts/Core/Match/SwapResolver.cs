using System;
using System.Collections.Generic;

namespace Match3.Core
{
    public class SwapResolver
    {
        private Board board;
        private MatchFinder matchFinder;

        public SwapResolver(Board board, MatchFinder matchFinder)
        {
            this.board = board;
            this.matchFinder = matchFinder;
        }

        public bool TrySwap(Cell a, Cell b, out List<Match> matches)
        {
            var (ax, ay) = (a.X, a.Y);
            var (bx, by) = (b.X, b.Y);
            matches = new List<Match>();

            if (Math.Abs(ay - by) + Math.Abs(ax - bx) == 1 )
            {
                if(board.GetCell(ax, ay) == TileType.None || board.GetCell(bx, by) == TileType.None) return false;

                board.Swap(a, b);
                matches = matchFinder.FindMatches();
                if(matches.Count == 0)
                {
                    board.Swap(a,b);
                    return false;
                }
                return true;
            }
            return false;
        }
    }
}