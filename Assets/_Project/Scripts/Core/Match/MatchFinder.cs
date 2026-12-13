

using System.Collections.Generic;

namespace Match3.Core
{
    public class MatchFinder
    {
        private Board board;
        public MatchFinder(Board board)
        {
            this.board = board;
        }


        public List<Match> FindMatches()
        {
            List<Match> matches = new List<Match>();
            for (int y = 0; y < board.Height; y++)
            {
                int c = 1;
                Match match = new Match();
                for (int x = 0; x < board.Width - 1; x++)
                {
                    bool continues = board.GetCell(x + 1, y) == board.GetCell(x, y) && board.GetCell(x, y) != TileType.None;
                    if(!continues)
                    {
                        if(c >= 3) match.AddRun(new Run(x - c + 1, y, c, true));
                        c = 1;
                        continue;
                    }
                    c++;
                }
                if(c >= 3) match.AddRun(new Run(board.Width - c, y, c, true));
                if(match.Runs.Count > 0 )matches.Add(match);
            }

            return matches;
        }
    }
}