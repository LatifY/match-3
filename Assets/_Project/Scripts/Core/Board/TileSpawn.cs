namespace Match3.Core
{
    public readonly struct TileSpawn
    {
        public readonly Cell At;
        public readonly TileType Type;

        public TileSpawn(Cell At, TileType Type){
            this.At = At;
            this.Type = Type;
        }
    }
}