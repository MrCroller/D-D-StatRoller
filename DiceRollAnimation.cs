using System.Collections.Generic;
using System;

namespace D_D_Ch;

public class DiceRollAnimation
{
    public List<(int left, int top)> AnimateRoll(int diceCount, int spinCount, int delayMs, List<int> finalRolls, Action<string, ConsoleColor> print)
    {
        Random rnd = new();
        var positions = new List<(int left, int top)>();
        for (int d = 0; d < diceCount; d++)
        {
            int finalRoll = finalRolls[d];
            for (int spin = 0; spin < spinCount; spin++)
            {
                int tempRoll = rnd.Next(1, 7);
                print($"{tempRoll} ", ConsoleColor.DarkGray);
                Thread.Sleep(delayMs);
                Console.SetCursorPosition(Console.CursorLeft - 2, Console.CursorTop);
            }
            int left = Console.CursorLeft;
            int top = Console.CursorTop;
            print($"{finalRoll} ", ConsoleColor.White);
            positions.Add((left, top));
        }
        return positions;
    }
}