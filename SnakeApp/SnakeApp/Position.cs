using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnakeApp
{
    public class Position
    {
        public int Row { get; set; }
        public int Column { get; set; } 

        public Position(int _row, int _column) {  
            Row = _row; 
            Column = _column; 
        }

        public Position Translate(Directions dr)
        {
            return new Position(Row + dr.rowOffSet, Column + dr.columnOffSet);
        }

        public override bool Equals(object? obj)
        {
            return obj is Position position &&
                   Row == position.Row &&
                   Column == position.Column;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Row, Column);
        }

        public static bool operator ==(Position? left, Position? right)
        {
            return EqualityComparer<Position>.Default.Equals(left, right);
        }

        public static bool operator !=(Position? left, Position? right)
        {
            return !(left == right);
        }
    }
}
