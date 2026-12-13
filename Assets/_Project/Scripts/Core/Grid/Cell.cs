using System;

namespace Match3.Core
{
    public readonly struct Cell : IEquatable<Cell>
    {
        public int X { get; }
        public int Y { get; }

        public Cell(int x, int y)
        {
            X = x;
            Y = y;
        }

        public bool Equals(Cell other)
        {
            // if (other is null) return false;
            // if (ReferenceEquals(this, other)) return true;
            return X == other.X && Y == other.Y;
        }
        public override bool Equals(object obj)
        {
            if (obj is Cell c)
            {
                return Equals(c);
            }
            return false;
        }
        public override int GetHashCode() => HashCode.Combine(X, Y);
    }
}