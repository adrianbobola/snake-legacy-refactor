using System;
using System.Collections.Generic;
using Snake.Domain;

namespace Snake.Rendering
{
    // Renders the current state to the console
    internal sealed class ConsoleRenderer
    {
        private const char Block = '■';

        public void Render(SnakeGame game)
        {
            Console.Clear();

            DrawBorder();
            DrawFood(game.Food);
            DrawBody(game.Body);
            DrawHead(game.Head);
        }

        public void RenderGameOver(int score)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
            Console.SetCursorPosition(6, 7);
            Console.Write($"Game over, Score: {score}");
        }

        private void DrawBorder()
        {
            int width = Console.WindowWidth;
            int height = Console.WindowHeight;

            Console.ForegroundColor = ConsoleColor.White;

            for (int x = 0; x < width; x++)
            {
                DrawAt(x, 0, Block);
                DrawAt(x, height - 1, Block);
            }

            for (int y = 0; y < height; y++)
            {
                DrawAt(0, y, Block);
                DrawAt(width - 1, y, Block);
            }
        }

        private void DrawFood(Position food)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            DrawAt(food.X, food.Y, Block);
        }

        private void DrawBody(IEnumerable<Position> body)
        {
            Console.ForegroundColor = ConsoleColor.Green;

            foreach (Position segment in body)
            {
                DrawAt(segment.X, segment.Y, Block);
            }
        }

        private void DrawHead(Position head)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            DrawAt(head.X, head.Y, Block);
        }

        private static void DrawAt(int x, int y, char symbol)
        {
            Console.SetCursorPosition(x, y);
            Console.Write(symbol);
        }
    }
}