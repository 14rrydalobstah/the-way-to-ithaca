using Ithaca.Core;
for (int seed = 0; seed < 1000; seed++)
{
    var r = new DiceRound(seed);
    r.Roll();
    var copy = new DiceRound(seed);
    copy.Roll();
    if (!r.Values.SequenceEqual(copy.Values)) throw new Exception("seed");
    int expected = Math.Min(3, r.Values.Count(n => n is 2 or 3));
    for (int i = 0; i < 5; i++)
    {
        if (r.Values[i] is < 1 or > 6) throw new Exception("range");
        r.Block(i);
        if (r.Block(i)) throw new Exception("reuse");
    }
    if (r.Actions != 3-expected || r.Shield != 5*expected) throw new Exception("block");
    r.Roll();
    if (r.Actions != 3 || r.Shield != 0) throw new Exception("reset");
}
Console.WriteLine("1000 seeds passed");
