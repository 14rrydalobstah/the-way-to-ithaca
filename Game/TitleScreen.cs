using Godot;
using Ithaca.Core;

public partial class Main
{

    void TitleScreen(bool resume=false){

        if(page!=null){RemoveChild(page);page.QueueFree();}
        page=Put(new Control(),0,0,1100,680);
        lastPage="title";
        sea.Visible=breakers.Visible=coast.Visible=beast.Visible=ship.Visible=false;
        Rect("081322",0,0,1100,680,page);
        var source=ArtLibrary.Title;
        var shader=ArtLibrary.TitleInk;
        GetViewport().GuiReleaseFocus();
        var background=Put(new TextureRect{Texture=source,Material=new ShaderMaterial{Shader=shader},
            ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,MouseFilter=MouseFilterEnum.Ignore},0,30,1100,619,page);
        var pigment=new ShaderMaterial{Shader=shader};
        pigment.SetShaderParameter("ink_only",true);
        TextureRect Detail(Rect2 region){
            const float k=1100f/1672;
            var piece=new TextureRect{Texture=new AtlasTexture{Atlas=source,Region=region},Material=pigment,
                MouseFilter=MouseFilterEnum.Ignore,ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize};
            background.AddChild(piece);
            piece.Position=region.Position*k;piece.Size=region.Size*k;
            return piece;
        }
        var leaf=Detail(ArtLibrary.LaurelRegion);
        bool canRead=resume||System.IO.File.Exists(savePath);
        System.Action[] commands={
            ()=>{if(resume)Render();else Storage(true);},
            ()=>{
                void Fresh(){run=new Expedition(System.Environment.TickCount);Render();}
                if(resume)Confirm("开始新的远征？未保存的进度会丢失。",Fresh);else Fresh();
            }, Settings,
            ()=>{if(resume)Confirm("退出游戏？未保存的进度会丢失。",()=>GetTree().Quit());else GetTree().Quit();}
        };
        int[] centers={456,555,650,744};
        var words=new TextureRect[4];
        Tween move=null;
        void Select(int index){
            move?.Kill();
            move=leaf.CreateTween().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
            move.TweenProperty(leaf,"position:y",(centers[index]-32)*1100f/1672,.13);
            for(int j=0;j<4;j++)words[j].Modulate=j==0&&!canRead?new Color(1,1,1,.52f):j==index?new Color(1.3f,1.32f,1.25f):Colors.White;
        }
        for(int i=0;i<4;i++){
            int j=i;
            words[i]=Detail(new Rect2(234,centers[i]-39,286,78));
            if(i<3)Rect("d78c4d",161,30+(int)(new[]{503,604,696}[i]*1100f/1672),171,1,page);
            var hit=Put(new Button{Flat=true,Disabled=i==0&&!canRead,FocusMode=FocusModeEnum.All,
                MouseDefaultCursorShape=CursorShape.PointingHand},103,30+centers[i]*1100/1672-28,249,56,page);
            foreach(var state in new[]{"normal","hover","pressed","focus","disabled"})hit.AddThemeStyleboxOverride(state,new StyleBoxEmpty());
            hit.Pressed+=commands[i];
            hit.FocusEntered+=()=>Select(j);
            hit.MouseEntered+=()=>{if(!hit.Disabled)hit.GrabFocus();};
            if(i==0&&!canRead)hit.TooltipText="尚无存档，请开始新的远征";
        }
        int first=canRead?0:1;
        leaf.Position=new(leaf.Position.X,(centers[first]-32)*1100f/1672);
        Select(first);
        foreach(var node in page.GetChildren())if(node is Button key&&!key.Disabled){key.GrabFocus();break;}
    }
    void Settings(){
        GetViewport().GuiReleaseFocus();
        var mask=Rect("060a12ed",0,0,1100,680,page);
        mask.MouseFilter=MouseFilterEnum.Stop;
        foreach(var n in page.GetChildren())if(n is Button btn)btn.FocusMode=FocusModeEnum.None;
        Panel(mask,300,143,500,389);
        Line("游戏设置",26,Gold,320,172,460,45,mask);
        void Redraw(){mask.QueueFree();Settings();}
        bool muted=AudioServer.IsBusMute(0);
        bool fullscreen=GetWindow().Mode==Window.ModeEnum.Fullscreen;
        Key(muted?"音效   ·   已关闭":"音效   ·   已开启",375,240,350,50,()=>{
            AudioServer.SetBusMute(0,!muted);Redraw();
        },17,mask);
        Key(fullscreen?"切换至窗口":"切换至全屏",375,309,350,50,()=>{
            GetWindow().Mode=fullscreen?Window.ModeEnum.Windowed:Window.ModeEnum.Fullscreen;Redraw();
        },17,mask);
        Line("本次启动期间生效",14,Bronze,350,368,400,32,mask);
        Accent(Key("返回",425,426,250,52,()=>{
            mask.QueueFree();
            foreach(var n in page.GetChildren())if(n is Button btn)btn.FocusMode=FocusModeEnum.All;
        },17,mask));
    }
    void Portrait(Texture2D tex,Rect2 region,int x){
        Panel(page,x,53,65,65);
        Put(new TextureRect{Material=reduction,Texture=new AtlasTexture{Atlas=tex,Region=region},
            ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter=MouseFilterEnum.Ignore},x+5,58,55,55,page);
    }
}
