using System.Collections.Generic;
using Match3.Core;

namespace Match3.Core
{
    public class CascadeResolver
    {
        private readonly Board board;
        private readonly MatchFinder finder;
        private readonly Gravity gravity;
        private readonly Refiller refiller;

        const int MaxRounds = 50;

        public CascadeResolver(Board board, MatchFinder finder, Gravity gravity, Refiller refiller)
        {
            this.board = board;
            this.finder = finder;
            this.gravity = gravity;
            this.refiller = refiller;
        }

        public List<CascadeStep> Resolve()
        {
            List<CascadeStep> steps = new List<CascadeStep>();
            for (int i = 0; i < MaxRounds; i++)
            {
                List<Match> matches = finder.FindMatches();
                if(matches.Count == 0) break;
                foreach(var match in matches)
                {
                    foreach(var cell in match.Cells)
                    {
                        board.SetCell(cell.X, cell.Y, TileType.None);
                    }
                }
                List<TileMove> moves = gravity.Apply(board);
                List<TileSpawn> spawns = refiller.Fill(board);
                steps.Add(new CascadeStep(matches, moves, spawns));
            }
            return steps;
        }
    }
}