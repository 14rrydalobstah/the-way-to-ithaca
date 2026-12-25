using Godot;
using Ithaca.Core;
using System.Collections.Generic;
using System.Linq;

public partial class Main : Control
{
    Battle battle;
    readonly List<int> selected=new();
    readonly Button[] dice=new Button[5], skills=new Button[7];
    readonly string[] titles={"挥砍","射击","格挡","闪避","重击","前进","后撤"};
    Label hp,enemy,intent,info,report,turn,selection,finish;
    ColorRect health,life;
    TextureRect ship,beast;
    Button multi,end;
    Control result;
    bool combine;
    double time;
    static readonly Color Gold=new("ffda98"),Mint=new("94eee0"),Paper=new("f6e9ce");
    T Put<T>(T item,int x,int y,int w,int h,Control parent=null) where T:Control
    {
        (parent??this).AddChild(item);
        item.Position=new(x,y);item.Size=new(w,h);return item;
    }
    ColorRect Rect(string hex,int x,int y,int w,int h,Control parent=null)=>
        Put(new ColorRect{Color=new Color(hex),MouseFilter=MouseFilterEnum.Ignore},x,y,w,h,parent);
    Label Line(string text,int size,Color color,int x,int y,int w,int h,Control parent=null)
    {
        var l=Put(new Label{Text=text,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center},x,y,w,h,parent);
        l.AddThemeColorOverride("font_color",color);l.AddThemeFontSizeOverride("font_size",size);
        return l;
    }
    Button Key(string text,int x,int y,int w,int h,System.Action action,int size=16,Control parent=null)
    {
        var b=Put(new Button{Text=text,FocusMode=FocusModeEnum.None},x,y,w,h,parent);
        b.AddThemeFontSizeOverride("font_size",size);
        foreach(var state in new[]{"normal","hover","pressed","disabled"}){
            var style=new StyleBoxFlat{BgColor=new Color(state=="disabled"?"12242f":state=="normal"?"19434b":"276363"),BorderColor=new Color(state=="disabled"?"25404a":"639c99")};
            style.SetBorderWidthAll(1);style.SetCornerRadiusAll(7);b.AddThemeStyleboxOverride(state,style);
        }
        b.AddThemeColorOverride("font_disabled_color",new Color("93a8af"));
        b.AddThemeColorOverride("font_color",Paper);b.Pressed+=action;
        return b;
    }
    TextureRect Art(string file,int x,int y,int w,int h)=>Put(new TextureRect{
        Texture=GD.Load<Texture2D>("res://Art/"+file+".png"),
        ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,
        StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered},x,y,w,h);
    public override void _Ready()
    {
        Rect("081923",0,0,1100,680);
        Art("aegean",0,0,1100,325).StretchMode=TextureRect.StretchModeEnum.KeepAspectCovered;
        ship=Art("galley",50,65,410,245);beast=Art("ram",640,95,292,205);
        Rect("041725e9",0,0,1100,72);
        hp=Line("",18,Mint,20,7,300,34);enemy=Line("",18,Gold,780,7,300,34);
        Rect("344651",30,48,280,9);Rect("344651",790,48,280,9);
        health=Rect("57cfb4",30,48,280,9);life=Rect("ee8863",790,48,280,9);
        intent=Line("",19,Gold,310,5,480,30);
        Line("蓄刺  ·  距离 ≥ 2 格时，射刺伤害更高",15,Paper,310,35,480,29);
        Rect("041725d9",0,290,1100,35);
        info=Line("",17,Paper,0,290,1100,35);
        report=Line("",17,Gold,0,329,1100,32);
        turn=Line("",17,Mint,10,373,245,68);
        for(int i=0;i<5;i++){
            int j=i;dice[i]=Key("",281+85*i,377,72,65,()=>SelectDie(j),29);
        }
        multi=Key("组合选骰",730,378,135,60,()=>{combine=!combine;selected.Clear();Refresh();});
        end=Key("结束回合",883,378,187,60,()=>{battle.End();ResetSelection();});
        selection=Line("",15,Mint,0,448,1100,29);
        for(int i=0;i<7;i++){
            int j=i;skills[i]=Key("",25+i*151,486,143,102,()=>Act((Move)j),15);
        }
        Line("归  航    /    刺鳍兽海战       ·       每招消耗 1 行动点，重击每回合一次，操船最多两次。护盾在敌人行动后清空。",15,new Color("a5bec4"),0,610,1100,44);
        result=Put(new Control(),0,0,1100,680);
        Rect("03121ae8",0,0,1100,680,result);
        finish=Line("",25,Gold,40,150,1020,220,result);
        Key("同一局再战",325,400,210,62,()=>Restart(battle.Seed),19,result);
        Key("新海战",560,400,210,62,()=>Restart(System.Environment.TickCount),19,result);
        Restart(System.Environment.TickCount);
        GD.Print("ITHACA_READY"); if(OS.GetCmdlineUserArgs().Contains("--smoke")) Smoke();
    }
    async void Smoke()
    {
        Restart(17);
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        GetViewport().GetTexture().GetImage().SavePng("user://battle.png");
        for(int i=0;i<10&&!battle.Over;i++)end.EmitSignal(Button.SignalName.Pressed);
        if(battle.Hp!=0||!result.Visible){GetTree().Quit(1);return;}
        result.GetChild<Button>(2).EmitSignal(Button.SignalName.Pressed);
        for(int t=0;t<30&&!battle.Over;t++){
            foreach(int skill in new[]{1,2,3})
                for(int j=0;j<5&&!battle.Over;j++){
                    if(dice[j].Disabled)continue;
                    dice[j].EmitSignal(Button.SignalName.Pressed);
                    if(!skills[skill].Disabled)skills[skill].EmitSignal(Button.SignalName.Pressed);
                    else dice[j].EmitSignal(Button.SignalName.Pressed);
                }
            if(!battle.Over)end.EmitSignal(Button.SignalName.Pressed);
        }
        bool ok=battle.Enemy==0&&result.Visible;
        GD.Print("SMOKE ",ok);
        GetTree().Quit(ok?0:1);
    }
    void Restart(int seed)
    {
        battle=new Battle(seed);ResetSelection();beast.Position=new(660,95);
    }
    void ResetSelection(){combine=false;selected.Clear();Refresh();}
    void SelectDie(int i)
    {
        if(!selected.Remove(i)){if(!combine)selected.Clear();selected.Add(i);}
        Refresh();
    }
    void Act(Move m)
    {
        int old=battle.Enemy;
        if(!battle.Play(m,selected.ToArray()))return;
        if(old>battle.Enemy){
            beast.Modulate=new Color(1.8f,.55f,.4f);
            CreateTween().TweenProperty(beast,"modulate",Colors.White,.32);
        }
        ResetSelection();
    }
    void Refresh()
    {
        var b=battle;
        result.Visible=b.Over;
        if(b.Over)finish.Text=(b.Hp>0?"海战胜利":"船队覆没")+$"\n第 {b.Turn} 回合　·　剩余生命 {b.Hp}\n{b.Report}";
        hp.Text=$"奥德修斯   {b.Hp} / 48     护盾 {b.Shield}";
        enemy.Text=$"刺鳍兽    {b.Enemy} / 29";
        health.Size=new(280*b.Hp/48f,9);life.Size=new(280*b.Enemy/29f,9);
        intent.Text=$"射刺  {b.Intent} 点   ·   结束回合预计失血 {b.Loss}";
        info.Text=$"距离  {b.Distance} 格   /   4     ·     洋流 "+(b.Flow==0?"平静":b.Flow<0?"顺流前进":"顺流后撤")+(b.Mark?"     ·     已标记":"");
        report.Text=b.Report;
        turn.Text=$"第 {b.Turn} 回合\n行动点   {b.Actions} / 3";
        multi.Text=combine?"退出组合":"组合选骰";
        end.Text=b.Actions==0?"行动已尽 · 结束":"结束回合";
        var ids=selected.ToArray();
        selection.Text=ids.Length==0?(combine?"选多颗骰子凑足 11 点，再点重击":"单击换骰，再点取消。重击需先点「组合选骰」。"):"已选 "+string.Join(" + ",ids.Select(i=>b.Dice[i]))+"    合计 "+ids.Sum(i=>b.Dice[i]);
        for(int i=0;i<5;i++){
            var die=dice[i];die.Text=b.Dice[i]==0?"—":b.Dice[i].ToString();
            die.Disabled=b.Dice[i]==0||b.Actions==0;
            die.Position=new(die.Position.X,selected.Contains(i)?367:377);
            die.SelfModulate=selected.Contains(i)?new Color(2.8f,2f,1f):Colors.White;
        }
        string[] rules={"4 或 5","4 或 6","2 或 3","1 或 2","合计 ≥ 11","单骰 ≥ "+b.Threshold(Move.Approach),"单骰 ≥ "+b.Threshold(Move.Retreat)};
        for(int i=0;i<7;i++){
            Move m=(Move)i;
            string why=b.Reason(m,ids);
            string effect=i>=5?"移动 1 格":(i==2||i==3?"护盾 +":"伤害 ")+b.Power(m);
            skills[i].Text=titles[i]+"  "+effect+"\n"+rules[i]+"\n"+(why==""?"发动":why);
            skills[i].Disabled=why!="";
        }
        skills[1].TooltipText="射程 0～3 格。距离 ≥ 2 伤害 +3。标记使本回合下次挥砍伤害 +3。";
    }
    public override void _Process(double delta)
    {
        time+=delta;
        ship.Position=new(50,65+(float)System.Math.Sin(time*2)*4);
        beast.Position=new(Mathf.Lerp(beast.Position.X,410+125*battle.Distance,Mathf.Min(1,(float)delta*7)),95+(float)System.Math.Cos(time*2)*5);
    }
}

