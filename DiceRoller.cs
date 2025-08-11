namespace D_D_Ch;

public class DiceRoller
{
    private readonly Random _random = new();

    public List<int> Roll(int diceCount)
    {
        var rolls = new List<int>(diceCount);
        for (int i = 0; i < diceCount; i++)
            rolls.Add(_random.Next(1, 7));
        return rolls;
    }
}