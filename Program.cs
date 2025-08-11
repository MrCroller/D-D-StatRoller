namespace D_D_Ch;

class Program
{
    static void Main(string[] args)
    {
        int capacity = 4;
        int spinCount = 8;
        int delayMs = 60;
        if (args.Contains("speed"))
        {
            spinCount = 1;
            delayMs = 0;
        }

        var roller = new DiceRoller();
        var animation = new DiceRollAnimation();
        var renderer = new ConsoleRenderer();
        var session = new GameSession(roller, animation, renderer, capacity, spinCount, delayMs);
        session.Run();
    }
}
