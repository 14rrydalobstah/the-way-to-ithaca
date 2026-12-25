using Godot;
using Ithaca.Core;

public partial class Main : Control
{
    private readonly DiceRound round = new(System.Environment.TickCount);
    private readonly Button[] dice = new Button[5];
    private Label status;
    private Label hint;

    public override void _Ready()
    {
        var sea = new TextureRect { Texture = GD.Load<Texture2D>("res://Art/aegean.png"),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered };
        AddChild(sea);
        sea.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        var veil = new ColorRect { Color = new Color("031623af") };
        AddChild(veil);
        veil.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        var box = new VBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        AddChild(box);
        box.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        box.AddThemeConstantOverride("separation", 20);
        Label TextLine(string text, int size, string color)
        {
            var label = new Label { Text = text, HorizontalAlignment = HorizontalAlignment.Center };
            label.AddThemeColorOverride("font_color",new Color(color));
            label.AddThemeFontSizeOverride("font_size",size);
            box.AddChild(label);
            return label;
        }
        TextLine("T H E   W A Y   T O   I T H A C A", 16, "f1cf95");
        TextLine("归  航", 65, "ffedca");
        TextLine("甲板演练   /   格挡", 22, "94ded9");
        status = TextLine("",22,"ffffff");
        var row = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        row.AddThemeConstantOverride("separation",16);
        box.AddChild(row);
        for(int i=0;i<5;i++)
        {
            int index=i;
            var die = dice[i] = new Button { CustomMinimumSize = new Vector2(92,96) };
            die.AddThemeFontSizeOverride("font_size",34);
            die.Pressed += () => { if(round.Block(index)) Refresh(); };
            row.AddChild(die);
        }
        hint = TextLine("",18,"ffedca");
        var next = new Button {Text="下一回合   ·   重新投骰", CustomMinimumSize=new Vector2(260,52),SizeFlagsHorizontal=SizeFlags.ShrinkCenter};
        next.Pressed += Next;
        box.AddChild(next);
        Next();
        GD.Print("ITHACA_READY");
    }

    private void Next(){ round.Roll(); Refresh(); }
    private void Refresh()
    {
        status.Text = $"第 {round.Turn} 回合     ·     行动点 {round.Actions}/3     ·     护盾 {round.Shield}";
        bool canBlock=false;
        for(int i=0;i<5;i++)
        {
            int n=round.Values[i];
            dice[i].Text=n==0?"—":n.ToString();
            dice[i].Disabled=round.Actions==0 || n is not (2 or 3);
            canBlock |= !dice[i].Disabled;
            dice[i].SelfModulate = new Color(dice[i].Disabled?"97afb8":"ffce80");
        }
        hint.Text=canBlock?"点击 2 或 3 点骰格挡。每次消耗 1 行动点，获得 5 护盾。":"本回合无法继续格挡。进入下一回合后护盾清零。";
    }
}
