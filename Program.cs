List<int> rolls = [];
bool minUsed = false;

for (int i = 0; i < 6; i++)
{
    Randomization(rolls);
    var min = rolls.Min();
    rolls.ForEach(x => {
        if (x == min && !minUsed)
        {
            minUsed = true;
            Print($"{x} ", ConsoleColor.Red);
        }
        else
        {
            Print($"{x} ", ConsoleColor.White);
        }
    });

    Console.WriteLine();

    DeleteMin(rolls);
    PrintLine($"Сумма: {rolls.Sum()}\n", ConsoleColor.Green);
    rolls.Clear();
    minUsed = false;
}

Console.ReadLine();


static void Randomization(List<int> rolls)
{
    Random rnd = new();
    int roll;
    for (int i = 0; i < 4; i++)
    {
        roll = rnd.Next(1, 7);
        rolls.Add(roll);
    }
}

static void DeleteMin(List<int> rolls)
{
    int min = rolls.Min();
    PrintLine($"Отнимаем минимальное число: {min}", ConsoleColor.White);
    //PrintLine($"{min}", ConsoleColor.Red);
    rolls.Remove(min);
}

static void PrintLine(string value, ConsoleColor color)
{
    Console.ForegroundColor = color;
    Console.WriteLine(value);
    Console.ResetColor();
}

static void Print(string value, ConsoleColor color)
{
    Console.ForegroundColor = color;
    Console.Write(value);
    Console.ResetColor();
}