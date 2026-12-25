namespace Ithaca.Core;

public enum Move { Slash, Shoot, Guard, Dodge, Smash, Approach, Retreat }

public sealed class Battle
{
    readonly Random rng;
    readonly int[] dice = new int[5];
    int retreatReady = 1, moves;
    public int Seed { get; }
    public IReadOnlyList<int> Dice { get; }
    public int Hp { get; private set; } = 48;
    public int Enemy { get; private set; } = 29;
    public int Distance { get; private set; } = 2;
    public int Turn { get; private set; }
    public int Actions { get; private set; }
    public int Shield { get; private set; }
    public bool Mark { get; private set; }
    public bool HeavyUsed { get; private set; }
    public int Flow { get; }
    public bool Over => Hp == 0 || Enemy == 0;
    public int Intent => Over ? 0 : (Turn%3==0?9:6)+(Distance>=2?4:0);
    public int Loss => Math.Max(0,Intent-Shield);
    public string Report { get; private set; } = "先选一颗骰，再点亮起的招式。重击可合计多颗骰。";
    public Battle(int seed)
    {
        Seed=seed;
        rng=new Random(seed);
        Flow=rng.Next(-1,2);
        Dice=Array.AsReadOnly(dice);
        Roll();
    }
    void Roll()
    {
        Turn++; Actions=3; moves=Shield=0; Mark=HeavyUsed=false;
        for(int i=0;i<5;i++) dice[i]=rng.Next(1,7);
    }
    public int Threshold(Move m)=>3+(m==Move.Approach?2:-2)*Flow;
    public int Power(Move m)=>m switch {
        Move.Slash=>Mark?10:7, Move.Shoot=>Distance>=2?8:5,
        Move.Guard=>5, Move.Dodge=>3, Move.Smash=>20,_=>0};
    public string Reason(Move m,params int[] ids)
    {
        if(Over)return "战斗结束";
        if(Actions==0)return "行动点用尽";
        if(!Enum.IsDefined(m))return "未知操作";
        if(m==Move.Smash&&HeavyUsed)return "本回合已用";
        if(m is Move.Slash or Move.Smash && Distance!=0)return "需要贴船";
        if(m==Move.Shoot&&Distance>3)return "超出射程";
        if(m is Move.Retreat or Move.Approach){
            if(moves>=2)return "操船次数用尽";
            if(m==Move.Retreat?Distance==4:Distance==0)return "已到边界";
        }
        if(ids.Any(i=>i<0||i>=5||dice[i]==0)||ids.Distinct().Count()!=ids.Length)return "无效骰子";
        if(ids.Length==0)return "请选骰";
        if(m==Move.Smash)return ids.Sum(i=>dice[i])>=11?"":"合计不足 11";
        if(ids.Length!=1)return "只选一颗";
        var n=dice[ids[0]];
        bool ok=m switch{
            Move.Slash=>n is 4 or 5, Move.Shoot=>n is 4 or 6,
            Move.Guard=>n is 2 or 3, Move.Dodge=>n is 1 or 2,
            _=>n>=Threshold(m)};
        return ok?"":"点数不符";
    }
    public bool Play(Move m,params int[] ids)
    {
        if(Reason(m,ids)!="")return false;
        Actions--;
        foreach(int i in ids)dice[i]=0;
        int value=Power(m);
        if(m is Move.Retreat or Move.Approach){
            moves++; Distance+=m==Move.Retreat?1:-1;
            Report=$"距离变为 {Distance} 格　·　还可操船 {2-moves} 次";
        }else if(m is Move.Guard or Move.Dodge){
            Shield+=value; Report=$"护盾 +{value}　·　本回合共 {Shield} 盾";
        }else{
            int dealt=Math.Min(Enemy,value);
            Enemy-=dealt;
            if(m==Move.Shoot)Mark=true;
            if(m==Move.Slash)Mark=false;
            if(m==Move.Smash)HeavyUsed=true;
            Report=$"刺鳍兽失去 {dealt} 生命"+(m==Move.Shoot?"　·　本回合下一次挥砍 +3":"");
        }
        return true;
    }
    public void End()
    {
        if(Over)return;
        int incoming=Intent,loss=Math.Min(Hp,Loss),blocked=Math.Min(Shield,Intent);
        Hp-=loss;
        Report=$"射刺 {incoming}　·　挡下 {blocked}　·　失去 {loss} 生命";
        if(Hp==0)return;
        if(Distance<2&&Turn>=retreatReady){
            Distance++;retreatReady=Turn+2;Report+="　·　刺鳍兽后撤 1 格";
        }
        Roll();
    }
}

