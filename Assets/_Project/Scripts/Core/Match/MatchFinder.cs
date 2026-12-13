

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
                    if (!continues)
                    {
                        if (c >= 3) runs.Add(new Run(x - c + 1, y, c, true));
                        c = 1;
                        continue;
                    }
                    c++;
                }
                if (c >= 3) runs.Add(new Run(board.Width - c, y, c, true));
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
                    if (!continues)
                    {
                        if (c >= 3) runs.Add(new Run(x, y - c + 1, c, false));
                        c = 1;
                        continue;
                    }
                    c++;
                }
                if (c >= 3) runs.Add(new Run(x, board.Height - c, c, false));
            }
        }


        public List<Match> FindMatches()
        {
            List<Run> runs = new List<Run>();
            FindMatchesHorizontal(runs);
            FindMatchesVertical(runs);

            List<Match> matches = new List<Match>();
            Grid<int> owner = new Grid<int>(board.Width, board.Height);
            for (int y = 0; y < board.Height; y++)
                for (int x = 0; x < board.Width; x++)
                    owner.SetCell(x, y, -1);

            foreach (Run run in runs)
            {
                int first = -1, second = -1;
                for (int i = 0; i < run.length; i++)
                {
                    int x = run.isHorizontal ? run.startX + i : run.startX;
                    int y = run.isHorizontal ? run.startY : run.startY + i;
                    int id = owner.GetCell(x, y);
                    if (id < 0) continue;
                    if (first < 0) first = id;
                    else if (id != first) second = id;
                }

                if (first < 0)
                {
                    matches.Add(new Match());
                    first = matches.Count - 1;
                }
                matches[first].AddRun(run);

                if (second >= 0)
                {
                    foreach (Run r in matches[second].Runs)
                        matches[first].AddRun(r);
                    matches[second] = null;
                    for (int y = 0; y < board.Height; y++)
                        for (int x = 0; x < board.Width; x++)
                            if (owner.GetCell(x, y) == second)
                                owner.SetCell(x, y, first);
                }

                for (int i = 0; i < run.length; i++)
                {
                    int x = run.isHorizontal ? run.startX + i : run.startX;
                    int y = run.isHorizontal ? run.startY : run.startY + i;
                    owner.SetCell(x, y, first);
                }
            }

            List<Match> result = new List<Match>();
            foreach (Match m in matches)
                if (m != null) result.Add(m);
            return result;
        }
    }
}