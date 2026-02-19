using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb3_Databaser
{
    public struct Position
    {
        public int X { get; set; }
        public int Y { get; set; }
        public Position(int x, int y)
        {
            X = x;
            Y = y;
        }
        public int DistanceTo(Position compareTo)
        {
            return Math.Abs(X - compareTo.X) + Math.Abs(Y - compareTo.Y);
        }
        public static Position operator +(Position a, Position b)
        {
            return new Position(a.X + b.X, a.Y + b.Y);
        }
        public override bool Equals(object? obj)
        {
            if (obj is Position compareTo)
            {
                return this.X == compareTo.X && this.Y == compareTo.Y;
            }
            return false;
        }
        public static bool operator ==(Position a, Position b)
        {
            return a.X == b.X && a.Y == b.Y;
        }
        public static bool operator !=(Position a, Position b)
        {
            return !(a == b);
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y);
        }
    }
}