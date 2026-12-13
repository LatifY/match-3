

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

        private void FindMatchesHorizontal(List<Run> runs)
        {
            for (int y = 0; y < board.Height; y++)
            {
                int c = 1;
                for (int x = 0; x < board.Width - 1; x++)
                {
                    bool continues = board.GetCell(x + 1, y) == board.GetCell(x, y) && board.GetCell(x, y) != TileType.None;
                    if(!continues)
                    {
                        if(c >= 3) runs.Add(new Run(x - c + 1, y, c, true));
                        c = 1;
                        continue;
                    }
                    c++;
                }
                if(c >= 3) runs.Add(new Run(board.Width - c, y, c, true));
            }
        }

        private void FindMatchesVertical(List<Run> runs)
        {
            for (int x = 0; x < board.Width; x++)
            {
                int c = 1;
                for (int y = 0; y < board.Height - 1; y++)
                {
                    bool continues = board.GetCell(x, y + 1) == board.GetCell(x, y) && board.GetCell(x, y) != TileType.None;
                    if(!continues)
                    {
                        if(c >= 3) runs.Add(new Run(x, y - c + 1, c, false));
                        c = 1;
                        continue;
                    }
                    c++;
                }
                if(c >= 3) runs.Add(new Run(x, board.Height - c, c, false));
            }
        }


        public List<Match> FindMatches()
        {
            List<Run> runs = new List<Run>();
            FindMatchesHorizontal(runs);
            FindMatchesVertical(runs);

            List<Match> matches = new List<Match>();
            foreach (Run run in runs)
            {
                Match m = new Match();
                m.AddRun(run);
                matches.Add(m);

            }
            return matches;
        }
    }
}