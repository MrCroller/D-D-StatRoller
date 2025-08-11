using System;
using System.Collections.Generic;
using System.Linq;

namespace D_D_Ch;

public class ConsoleRenderer
{
    public void HighlightMin(List<int> rolls, List<(int left, int top)> positions)
    {
        if (rolls.Count == 0) return;
        var min = rolls.Min();
        bool highlighted = false;
        for (int i = 0; i < rolls.Count; i++)
        {
            if (rolls[i] == min && !highlighted)
            {
                var (left, top) = positions[i];
                Console.SetCursorPosition(left, top);
                Print($"{rolls[i]} ", ConsoleColor.Red);
                highlighted = true;
            }
        }
    }

    public void PrintLine(string value, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(value);
        Console.ResetColor();
    }

    public void Print(string value, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.Write(value);
        Console.ResetColor();
    }
}