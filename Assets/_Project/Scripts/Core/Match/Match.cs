using System.Collections.Generic;

namespace Match3.Core
{
    public readonly struct Run
    {
        public readonly int startX, startY;
        public readonly int length;
        public readonly bool isHorizontal;

        public Run(int startX, int startY, int length, bool isHorizontal)
        {
            this.startX = startX;
            this.startY = startY;
            this.length = length;
            this.isHorizontal = isHorizontal;
        }
    }

    public class Match 
    {
        public IReadOnlyList<Cell> Cells {get { return cellsNonRepeating; } }
        public IReadOnlyList<Run> Runs {get { return runs; } }

        private List<Run> runs = new List<Run>();
        private List<Cell> cellsNonRepeating = new List<Cell>();
        public int LongestRun
        {
            get
            {
                int max = 0;
                foreach (Run r in runs)
                {
                    if (r.length > max) max = r.length;
                }
                return max;
            }
        }

        public bool IsLOrT
        {
            get
            {
                bool h = false, v = false;
                foreach (Run r in runs)
                {
                    if (!h) h = r.isHorizontal;
                    if (!v) v = !r.isHorizontal;
                }
                return h && v;
            }
        }

        public void AddRun(Run run)
        {
            runs.Add(run);
            for (int i = 0; i < run.length; i++)
            {
                int rx = run.startX, ry = run.startY;
                if (run.isHorizontal) rx += i;
                else ry += i;
                Cell newCell = new Cell(rx, ry);
                if (!cellsNonRepeating.Contains(newCell)) cellsNonRepeating.Add(newCell);
            }
        }

    }
}