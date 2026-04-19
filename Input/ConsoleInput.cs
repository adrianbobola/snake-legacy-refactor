using System;
using System.Threading;
using Snake.Domain;

namespace Snake.Input
{
    // Reads keyboard input and translates it to game directions
    internal sealed class ConsoleInput
    {
        public Direction? ReadDirection(int timeoutMs)
        {
            DateTime endTime = DateTime.Now.AddMilliseconds(timeoutMs);

            while (DateTime.Now < endTime)
            {
                if (!Console.KeyAvailable)
                {
                    Thread.Sleep(10);
                    continue;
                }

                ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                Direction? direction = MapKeyToDirection(keyInfo.Key);

                if (direction.HasValue)
                {
                    return direction;
                }
            }

            return null;
        }

        private static Direction? MapKeyToDirection(ConsoleKey key)
        {
            return key switch
            {
                ConsoleKey.UpArrow => Direction.Up,
                ConsoleKey.DownArrow => Direction.Down,
                ConsoleKey.LeftArrow => Direction.Left,
                ConsoleKey.RightArrow => Direction.Right,
                _ => null
            };
        }
    }
}