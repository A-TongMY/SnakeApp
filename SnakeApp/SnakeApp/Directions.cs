using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnakeApp
{
    public class Directions
    {
        public static readonly Directions Left = new Directions(0, -1);
        public static readonly Directions Right = new Directions(0, 1);
        public static readonly Directions Up = new Directions(-1, 0);
        public static readonly Directions Down = new Directions(1, 0);
        public int rowOffSet { get; set; }
        public int columnOffSet { get; set; }

        public Directions(int _rowOffSet, int _columnOffSet)
        {
            rowOffSet = _rowOffSet;
            columnOffSet = _columnOffSet;
        }

        public Directions Opposite()
        {
            return new Directions(-rowOffSet, -columnOffSet);
        }

        public override bool Equals(object? obj)
        {
            return obj is Directions directions &&
                   rowOffSet == directions.rowOffSet &&
                   columnOffSet == directions.columnOffSet;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(rowOffSet, columnOffSet);
        }

        public static bool operator ==(Directions? left, Directions? right)
        {
            return EqualityComparer<Directions>.Default.Equals(left, right);
        }

        public static bool operator !=(Directions? left, Directions? right)
        {
            return !(left == right);
        }
    }
}
