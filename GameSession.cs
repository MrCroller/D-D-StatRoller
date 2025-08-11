using System;
using System.Collections.Generic;
using System.Linq;

namespace D_D_Ch;

public class GameSession(DiceRoller roller, DiceRollAnimation animation, ConsoleRenderer renderer, int capacity, int spinCount, int delayMs)
{
    public void Run()
    {
        for (int i = 0; i < 6; i++)
        {
            var rolls = roller.Roll(capacity);
            var positions = animation.AnimateRoll(capacity, spinCount, delayMs, rolls, renderer.Print);
            renderer.HighlightMin(rolls, positions);
            Console.WriteLine();
            DeleteMin(rolls);
            renderer.PrintLine($"Сумма: {rolls.Sum()}\n", ConsoleColor.Green);
        }
        Console.ReadLine();
    }

    private void DeleteMin(List<int> rolls)
    {
        int min = rolls.Min();
        renderer.PrintLine($"Отнимаем минимальное число: {min}", ConsoleColor.White);
        rolls.Remove(min);
    }
}