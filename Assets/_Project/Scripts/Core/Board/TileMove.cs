namespace Match3.Core
{
    public readonly struct TileMove
    {
        public readonly Cell From, To;

        public TileMove(Cell From, Cell To)
        {
            this.From = From;
            this.To = To;
        }
    }
}