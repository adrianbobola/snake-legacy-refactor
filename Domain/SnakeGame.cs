using System;
using System.Collections.Generic;
using System.Linq;

namespace Snake.Domain
{
    // Contains the game state and rules independently of console input and rendering
    internal sealed class SnakeGame
    {
        private readonly int _boardWidth;
        private readonly int _boardHeight;
        private readonly Random _random;
        private readonly List<Position> _body;

        public SnakeGame(int boardWidth, int boardHeight, Random random)
        {
            _boardWidth = boardWidth;
            _boardHeight = boardHeight;
            _random = random;

            Head = new Position(boardWidth / 2, boardHeight / 2);
            CurrentDirection = Direction.Right;
            Score = 5;
            IsGameOver = false;

            _body = new List<Position>();
            Food = GenerateFoodPosition();
        }

        public Position Head { get; private set; }
        public Position Food { get; private set; }
        public Direction CurrentDirection { get; private set; }
        public int Score { get; private set; }
        public bool IsGameOver { get; private set; }
        public IReadOnlyList<Position> Body => _body;

        public void ChangeDirection(Direction newDirection)
        {
            if (IsOppositeDirection(CurrentDirection, newDirection))
            {
                return;
            }

            CurrentDirection = newDirection;
        }

        public void Update()
        {
            if (IsGameOver)
            {
                return;
            }

            AddHeadToBody();
            MoveHead();

            if (CollidedWithWall() || CollidedWithBody())
            {
                IsGameOver = true;
                return;
            }

            if (Head.Equals(Food))
            {
                Score++;
                Food = GenerateFoodPosition();
            }

            TrimTail();
        }

        private void AddHeadToBody()
        {
            _body.Add(Head);
        }

        private void MoveHead()
        {
            Head = CurrentDirection switch
            {
                Direction.Up => new Position(Head.X, Head.Y - 1),
                Direction.Down => new Position(Head.X, Head.Y + 1),
                Direction.Left => new Position(Head.X - 1, Head.Y),
                Direction.Right => new Position(Head.X + 1, Head.Y),
                _ => Head
            };
        }

        private bool CollidedWithWall()
        {
            return Head.X <= 0 ||
                   Head.X >= _boardWidth - 1 ||
                   Head.Y <= 0 ||
                   Head.Y >= _boardHeight - 1;
        }

        private bool CollidedWithBody()
        {
            return _body.Any(segment => segment.Equals(Head));
        }

        private void TrimTail()
        {
            while (_body.Count > Score)
            {
                _body.RemoveAt(0);
            }
        }

        private Position GenerateFoodPosition()
        {
            Position candidate;

            do
            {
                candidate = new Position(
                    _random.Next(1, _boardWidth - 1),
                    _random.Next(1, _boardHeight - 1));
            }
            while (candidate.Equals(Head) || _body.Contains(candidate));

            return candidate;
        }

        private static bool IsOppositeDirection(Direction current, Direction next)
        {
            return (current == Direction.Up && next == Direction.Down) ||
                   (current == Direction.Down && next == Direction.Up) ||
                   (current == Direction.Left && next == Direction.Right) ||
                   (current == Direction.Right && next == Direction.Left);
        }
    }
}