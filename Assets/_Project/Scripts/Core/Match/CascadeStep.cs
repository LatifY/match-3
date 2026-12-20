using System.Collections.Generic;
using Match3.Core;

namespace Match3.Core
{
    public class CascadeStep
    {
        public List<Match> Matches;
        public List<TileMove> Moves;
        public List<TileSpawn> Spawns;

        public CascadeStep(List<Match> Matches, List<TileMove> Moves, List<TileSpawn> Spawns)
        {
            this.Matches = Matches;
            this.Moves = Moves;
            this.Spawns = Spawns;
        }
    }
}