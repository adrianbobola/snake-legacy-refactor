using System;
using Snake.Domain;
using Snake.Input;
using Snake.Rendering;

namespace Snake
{
    internal class Program
    {
        private const int WindowWidth = 32;
        private const int WindowHeight = 16;
        private const int FrameDurationMs = 500;

        private static void Main(string[] args)
        {
            ConfigureConsole(WindowWidth, WindowHeight);

            var random = new Random();

            // Initialize application components
            var game = new SnakeGame(WindowWidth, WindowHeight, random);
            var renderer = new ConsoleRenderer();
            var input = new ConsoleInput();

            while (!game.IsGameOver)
            {
                renderer.Render(game);

                Direction? newDirection = input.ReadDirection(FrameDurationMs);
                if (newDirection.HasValue)
                {
                    game.ChangeDirection(newDirection.Value);
                }

                game.Update();
            }

            renderer.RenderGameOver(game.Score);
        }

        private static void ConfigureConsole(int width, int height)
        {
            Console.CursorVisible = false;
            Console.WindowWidth = width;
            Console.WindowHeight = height;
            Console.BufferWidth = width;
            Console.BufferHeight = height;
        }
    }
}