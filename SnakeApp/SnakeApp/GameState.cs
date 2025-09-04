using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnakeApp
{
    public class GameState
    {
        public int Rows { get; set; }
        public int Columns { get; set; }
        public GridValue[,] Grid { get; set; }
        public Directions Dir { get; set; }
        public int Score { get; set; }
        public bool IsOver { get; set; }

        private readonly LinkedList<Directions> dirChanges = new LinkedList<Directions>();
        private readonly LinkedList<Position> snakePositions = new LinkedList<Position>();
        private readonly Random random = new Random();

        public GameState(int _rows, int _columns)
        {
            Rows = _rows; 
            Columns = _columns;
            Grid = new GridValue[_rows, _columns];
            Dir = Directions.Right;


            CreateSnake();
            CreateItem();
        }

        private void CreateSnake()
        {
            int r = Rows / 2;
            for (int c = 1; c <= 3; c++)
            {
                Grid[r, c] = GridValue.Snake;
                snakePositions.AddFirst(new Position(r, c));
            }
        }

        private IEnumerable<Position> EmptyPositions()
        {
            for (int r = 0; r < Rows; r ++)
            {
                for (int c = 0; c < Columns; c++)
                {
                    if (Grid[r,c] == GridValue.Grid)
                    {
                        yield return new Position(r, c);
                    }
                }
            }
        }

        private void CreateItem()
        {
            List<Position> emptyPositions = new List<Position>(EmptyPositions());
            if (emptyPositions.Count == 0)
                return;

            Position pos = emptyPositions[random.Next(emptyPositions.Count)];
            Grid[pos.Row, pos.Column] = GridValue.Item;

        }

        public Position HeadPosition()
        {
            return snakePositions.First.Value;
        }

        public Position TailPosition()
        {
            return snakePositions.Last.Value;
        }

        public IEnumerable<Position> SnakePositions()
        {
            return snakePositions;
        }

        private void AddHead(Position pos)
        {
            snakePositions.AddFirst(pos);
            Grid[pos.Row, pos.Column] = GridValue.Snake;
        }

        private void RemoveTail()
        {
            Position tail = TailPosition();
            Grid[tail.Row, tail.Column] = GridValue.Grid;
            snakePositions.RemoveLast();
        }

        private Directions GetLastDirection()
        {
            if (dirChanges.Count == 0)
            {
                return Dir;
            }

            return dirChanges.Last.Value;
        }

        private bool CanChangeDirections(Directions newDir)
        {
            if (dirChanges.Count == 2)
            {
                return false;
            }
            Directions lastDir = GetLastDirection();
            return newDir != lastDir && newDir != lastDir.Opposite();
        }

        public void ChangeDirection(Directions dir)
        {
            if (CanChangeDirections(dir))
            {
                dirChanges.AddLast(dir);
            }
        }

        public bool IsOutsideGrid(Position pos)
        {
            return pos.Row < 0 || pos.Row >= Rows || pos.Column < 0 || pos.Column >= Columns;
        }

        private GridValue SetMovingGrid(Position newHeadPosition)
        {
            if (IsOutsideGrid(newHeadPosition))
                return GridValue.Void;

            if (newHeadPosition == TailPosition())
                return GridValue.Grid;

            return Grid[newHeadPosition.Row, newHeadPosition.Column];
        }

        public void Move()
        {
            if (dirChanges.Count > 0)
            {
                Dir = dirChanges.First.Value;
                dirChanges.RemoveFirst();
            }

            Position pos = HeadPosition().Translate(Dir);
            GridValue toGrid = SetMovingGrid(pos);

            if (toGrid == GridValue.Void || toGrid == GridValue.Snake)
            {
                IsOver = true;
            }
            else if (toGrid == GridValue.Grid)
            {
                RemoveTail();
                AddHead(pos);
            }
            else if (toGrid == GridValue.Item)
            {
                AddHead(pos);
                Score++;
                CreateItem();
            }
        }
    }
}
