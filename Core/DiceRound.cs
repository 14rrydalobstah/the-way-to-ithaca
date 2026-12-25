namespace Ithaca.Core;

public sealed class DiceRound(int seed)
{
    private readonly Random random = new(seed);
    public int[] Values { get; } = new int[5];
    public int Actions { get; private set; }
    public int Shield { get; private set; }
    public int Turn { get; private set; }

    public void Roll()
    {
        Turn++;
        Actions = 3;
        Shield = 0;
        for (int i = 0; i < Values.Length; i++)
            Values[i] = random.Next(1, 7);
    }

    public bool Block(int index)
    {
        if (index < 0 || index >= Values.Length || Actions == 0 || Values[index] is not (2 or 3))
            return false;
        Actions--;
        Shield += 5;
        Values[index] = 0;
        return true;
    }
}
