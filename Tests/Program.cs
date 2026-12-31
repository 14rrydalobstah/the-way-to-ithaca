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

static void Check(bool ok){if(!ok)throw new Exception("Battle regression");}
int wins=0;
for(int seed=0;seed<1000;seed++){
    var b=new Battle(seed);
    Check(!b.Play(Move.Smash,0,0)&&!b.Play(Move.Slash,0)&&b.Actions==3);
    while(!b.Over && b.Turn<60){
        foreach(var m in new[]{Move.Shoot,Move.Guard,Move.Dodge})
            for(int i=0;i<5;i++)if(b.Play(m,i))Check(b.Dice[i]==0&&!b.Play(m,i));
        int hp=b.Hp,loss=b.Loss;
        b.End();
        Check(b.Hp==Math.Max(0,hp-loss));
    }
    Check(b.Over);if(b.Enemy==0)wins++;
}
Check(wins>0);
var example=Enumerable.Range(0,10000).Select(i=>new Battle(i))
    .First(b=>b.Flow==-1&&b.Dice[2]+b.Dice[3]+b.Dice[4]>=11);
Check(example.Play(Move.Approach,0)&&example.Intent==6&&example.Play(Move.Approach,1));
Check(!example.Play(Move.Smash,2,2,3)&&example.Play(Move.Smash,2,3,4)&&example.Enemy==9);
example.End();Check(example.Distance==1&&example.Actions==3);
Check(example.Play(Move.Approach,0));example.End();Check(example.Distance==0);
Console.WriteLine($"1000 battles completed, {wins} wins");
var journey=new Expedition(17);
var initial=journey.View();
Check((string)initial["phase"]=="chart");
Console.WriteLine(initial["map"]["nodes"].AsArray().Count);
var js=new Jint.Engine();
foreach(string file in new[]{"Rules","Commands"}){
    using var data=typeof(Expedition).Assembly.GetManifestResourceStream("Ithaca.Core."+file+".js");
    using var reader=new StreamReader(data!);
    js.Execute(reader.ReadToEnd());
}
var score=js.Evaluate(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Replay.js"))).ToString();
Console.WriteLine(score);
Check(score=="{\"won\":9,\"lost\":91}");
