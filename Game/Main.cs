using Godot;
using Ithaca.Core;
using System.Linq;
using System.Text.Json.Nodes;
using System.Collections.Generic;

public partial class Main : Control
{
    Expedition run;
    Sprite2D ship,beast;
    TextureRect coast,breakers,sea;
    ShaderMaterial reduction;
    void FitInitialWindow(){
        var window=GetWindow();
        if(DisplayServer.GetName()=="headless" || window.Mode!=Window.ModeEnum.Windowed ||
           window.Size!=new Vector2I(1100,680) || OS.GetCmdlineUserArgs().Contains("--smoke") ||
           OS.GetCmdlineArgs().Contains("--resolution"))return;
        var screen=DisplayServer.ScreenGetUsableRect(window.CurrentScreen);
        // Leave room for window decorations. Keep the original aspect ratio.
        int unit=Mathf.Min(32,Mathf.Min((screen.Size.X-56)/55,(screen.Size.Y-86)/34));
        if(unit<=20)return;
        window.Size=new Vector2I(55,34)*unit;
        window.Position=screen.Position+(screen.Size-window.Size)/2;
    }
    static Texture2D Layer(string name)=>GD.Load<Texture2D>($"res://Art/Relief/{name}.png");
    TextureRect Horizon(string name,int y,int height){
        var layer=Art(Layer(name),0,y,1100,height);
        layer.StretchMode=TextureRect.StretchModeEnum.Scale;
        layer.Material=reduction;
        layer.MouseFilter=MouseFilterEnum.Ignore;
        layer.Visible=false;
        return layer;
    }
    Control page;
    ScrollContainer scroll;
    double time;
    int distance;
    readonly BattleSounds sounds=new();
    CombatCue cue;
    BowView bow;
    public override void _UnhandledKeyInput(InputEvent e){
        if(legionFixture!=null && cue==null && bow?.Kind==30 &&
           e is InputEventKey{Pressed:true,Echo:false,Keycode:Godot.Key.Space}){
            bow.PreviewCut();
            GetViewport().SetInputAsHandled();
            return;
        }
        if(legionFixture!=null && cue==null && bow?.Kind==30 &&
           e is InputEventKey{Pressed:true,Echo:false,Keycode: Godot.Key.Left or Godot.Key.Right} key){
            ShowLegion(Mathf.Clamp(distance+(key.Keycode==Godot.Key.Left?-1:1),0,4));
            GetViewport().SetInputAsHandled();
            return;
        }
        if(e is InputEventKey{Pressed:true,Echo:false,Keycode:Godot.Key.F11}){
            var win=GetWindow();
            win.Mode=win.Mode==Window.ModeEnum.Fullscreen?Window.ModeEnum.Windowed:Window.ModeEnum.Fullscreen;
            GetViewport().SetInputAsHandled();
        }
    }
    NauticalChart activeChart;
    Tween sailing;
    void Sail(JsonArray path){
        var mask=Put(new Control(),0,0,1100,680,page);
        sailing=CreateTween();
        sailing.TweenMethod(Callable.From<float>(t=>activeChart.Travel(path,t)),0f,1f,.23+.13*path.Count)
            .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
        sailing.Finished+=()=>{sailing=null;Render();};
        mask.GuiInput+=e=>{
            if(e is InputEventMouseButton{Pressed:true,ButtonIndex:MouseButton.Left}&&sailing!=null){
                mask.AcceptEvent();sailing.Kill();sailing=null;Render();
            }
        };
    }
    JsonNode previousBattle;
    string lastPage="";
    static bool LegionPreview=>OS.GetCmdlineUserArgs().Contains("--legion-preview");
    readonly string savePath=ProjectSettings.GlobalizePath(LegionPreview?"user://legion-preview.json":"user://voyage-1.json");
    static readonly Color Gold=new("ffda98"),Mint=new("94eee0"),Paper=new("f6e9ce");
    Sprite2D Actor(Texture2D texture,float w,float h)
    {
        var sprite=new Sprite2D{Texture=texture,Material=reduction,TextureFilter=TextureFilterEnum.Linear};
        var size=sprite.Texture.GetSize();
        sprite.Scale=Vector2.One*Mathf.Min(w/size.X,h/size.Y);
        AddChild(sprite);
        return sprite;
    }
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
        Clay(b);
        b.Pressed+=action;
        return b;
    }
    TextureRect Art(Texture2D texture,int x,int y,int w,int h)=>Put(new TextureRect{
        Texture=texture,
        ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,
        StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered},x,y,w,h);
    public override void _Ready()
    {
        FitInitialWindow();
        reduction=new ShaderMaterial{Shader=GD.Load<Shader>("res://Art/reduction.gdshader")};
        Rect("081923",0,0,1100,680);
        Art(ArtLibrary.NightSea,0,0,1100,680).StretchMode=TextureRect.StretchModeEnum.KeepAspectCovered;
        coast=Horizon("sky",0,385);
        coast.Size=new(2000,385);coast.Position=new(-820,0);
        sea=Horizon("sea",380,305);
        sea.Size=new(1124,305);
        ship=Actor(Layer("ship"),420,248);
        ship.Position=new(255,324);
        beast=Actor(ArtLibrary.HornedBeast,310,188);
        breakers=Horizon("surf",384,301);
        breakers.Size=new(1124,301);
        AddChild(sounds);
        var glaze=Put(new ColorRect{MouseFilter=MouseFilterEnum.Ignore,ZIndex=8},0,0,1100,680);
        glaze.Material=new ShaderMaterial{Shader=GD.Load<Shader>("res://Art/clay.gdshader")};
        run=new Expedition(OS.GetCmdlineUserArgs().Contains("--smoke") || LegionPreview?17:System.Environment.TickCount);
        if(LegionPreview){
            PreviewLegion();
            return;
        }
        TitleScreen();
        GD.Print("ITHACA_READY");
        if(OS.GetCmdlineUserArgs().Contains("--capture")){
            var folder=ProjectSettings.GlobalizePath("user://preview");
            System.IO.Directory.CreateDirectory(folder);
            int frame=0;
            RenderingServer.FramePostDraw+=Capture;
            void Capture(){
                if(!IsInsideTree()){RenderingServer.FramePostDraw-=Capture;return;}
                GetViewport().GetTexture().GetImage().SavePng($"{folder}/{frame++:D4}.png");
            }
        }
        if(OS.GetCmdlineUserArgs().Contains("--smoke"))Smoke();
    }
    async void Smoke()
    {
        try{await CheckScenes();}
        catch(System.Exception error){GD.PushError(error.ToString());GetTree().Quit(1);}
    }
    async System.Threading.Tasks.Task CheckScenes()
    {
        await CaptureScreen("menu");
        TitleScreen(true);
        await ToSignal(GetTree().CreateTimer(.18),SceneTreeTimer.SignalName.Timeout);
        await CaptureScreen("continue");
        Settings();
        await CaptureScreen("settings");
        Render();
        await ToSignal(GetTree().CreateTimer(.32),SceneTreeTimer.SignalName.Timeout);
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        GetViewport().GetTexture().GetImage().SavePng(beast.Visible?"user://rolling.png":"user://sailing.png");
        await ToSignal(GetTree().CreateTimer(.87),SceneTreeTimer.SignalName.Timeout);
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        GetViewport().GetTexture().GetImage().SavePng("user://chart.png");
        for(int n=0;n<20;n++){
            var v=run.View();
            if((string)v["phase"]=="fight")break;
            var c=v["map"]!=null?v["map"]["nodes"].AsArray().First(x=>(int)x["id"]>=0):
                v["rows"].AsArray().SelectMany(x=>x.AsArray()).Last(x=>(int)x["id"]>=0);
            Click((int)c["id"]);
            if(sailing!=null){
                await ToSignal(GetTree().CreateTimer(.28),SceneTreeTimer.SignalName.Timeout);
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                GetViewport().GetTexture().GetImage().SavePng("user://route.png");
                while(sailing!=null)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            }
        }
        await ToSignal(GetTree().CreateTimer(.32),SceneTreeTimer.SignalName.Timeout);
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        GetViewport().GetTexture().GetImage().SavePng(beast.Visible?"user://rolling.png":"user://sailing.png");
        await ToSignal(GetTree().CreateTimer(.87),SceneTreeTimer.SignalName.Timeout);
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        GetViewport().GetTexture().GetImage().SavePng("user://battle.png");
        var fixture=JsonNode.Parse(run.Save())!;
        var g=fixture["g"];
        bool review=OS.GetCmdlineUserArgs().Contains("--sword-review");
        foreach(var id in review?new[]{4,7,30}:new[]{1,2,4,20,22,25,26,13,8,19,27,28,29,30,31,12}){
            var scene=fixture.DeepClone();
            var state=scene["g"];
            state["route"][(int)state["level"]]=id;
            if(id>=27 || id is 12 or 13 or 8 or 26 or 19){
                var node=state["ocean"][(int)state["position"]];
                node["stop"]=true;node["boss"]=id;
            }
            if(review && id is 4 or 7){state["dist"]=id==4?0:2;state["origin"]=id==4?0:2;state["round"]=id==4?1:2;}
            if(id==13){state["heads"]=JsonNode.Parse("[43,43]");state["focus"]=0;}
            run.Load(scene.ToJsonString());Render();
            state["enemy"]=(int)run.View()["battle"]["max"];
            run.Load(scene.ToJsonString());Render();
            if(id>=27 || id is 12 or 13 or 8 or 26 or 19)while(page.GetChildren().Any(child=>child is RollTray))await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            await CaptureScreen($"enemy-{id}");
            if(id>=27 || id is 12 or 13 or 8 or 26 or 19){
                if(bow==null)throw new System.Exception("Missing bow");
                if(ruler!=(id switch{12=>5,13=>6,8=>7,26=>8,19=>9,_=>id-27}))throw new System.Exception("Wrong atlas cell");
                foreach(int d in new[]{0,4}){
                    state["dist"]=d;state["origin"]=d;
                    state["round"]=id switch{27 or 26=>2,8=>3,_=>1};
                    run.Load(scene.ToJsonString());Render();
                    while(page.GetChildren().Any(child=>child is RollTray))await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                    beast.Position=new(564+92*d,338);
                    await CaptureScreen($"ruler-{id}-{d}");
                    var end=run.View()["rows"].AsArray().SelectMany(r=>r.AsArray()).First(c=>(string)c["text"]=="结束回合");
                    Click((int)end["id"]);
                    if(review){
                        for(int i=0;i<39;i++)await CaptureScreen($"warrior-{d}-{i:D2}");
                        if(d==4){GetTree().Quit();return;}
                        continue;
                    }
                    await ToSignal(GetTree().CreateTimer(id==8?.49:.095),SceneTreeTimer.SignalName.Timeout);
                    if(id==8 && d==4 && (bow.Travel>=0 || bow.Surge<=0))throw new System.Exception("No suction");
                    if(id!=8 && bow.Brace!=0)throw new System.Exception("Unexpected suction "+id);
                    if(id==30 && bow.Swing<=0)throw new System.Exception("Missing sword pose");
                    await CaptureScreen($"strike-{id}-{d}");
                    while(cue!=null)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                }
            }
            if(review && id is 4 or 7){
                while(page.GetChildren().Any(child=>child is RollTray))await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                var end=run.View()["rows"].AsArray().SelectMany(r=>r.AsArray()).First(c=>(string)c["text"]=="结束回合");
                beast.Position=new(564+92*distance,338);
                Click((int)end["id"]);
                for(int i=0;i<39;i++)await CaptureScreen($"eel{id}-{i:D2}");
                while(cue!=null)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            }
            if(id==22)foreach(int d in new[]{0,4}){
                state["dist"]=d;
                run.Load(scene.ToJsonString());Render();
                beast.Position=new(564+92*d,338);
                await CaptureScreen($"mourner-{d}");
            }
        }
        var lockedSample=fixture.DeepClone();
        var audit=lockedSample["g"];
        audit["sealed"]=2;
        lockedSample["backs"]=JsonNode.Parse("[null,6,4,null,null,null]");
        audit["pool"]=JsonNode.Parse("""[null,[1,""],[3,"雷"],null,null,[3,""]]""");
        audit["deck"]=JsonNode.Parse("[33,34,35,36,38]");
        run.Load(lockedSample.ToJsonString());Render();
        while(page.GetChildren().Any(child=>child is RollTray))await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        await CaptureScreen("combat-labels");
        void CheckCaptions(){
            var captions=GetTree().GetNodesInGroup("combat_caption").OfType<Label>().ToArray();
            if(captions.Length==0 || captions.Any(l=>l.Position.X+l.Size.X>l.GetParent<Control>().Size.X || l.Position.Y+l.Size.Y>l.GetParent<Control>().Size.Y))
                throw new System.Exception("Combat caption outside skill");
        }
        CheckCaptions();
        fixture["backs"]=JsonNode.Parse("[3,6,5,4,2,null,null]");
        g["slots"]=11;
        g["enemy"]=1;
        g["shell"]=0;
        g["dist"]=1;
        g["deck"]=JsonNode.Parse("[0,1,2,3,4,33,34,35,36,37,38]");
        g["pool"]=JsonNode.Parse("[[4,\"\"],[1,\"\"],[2,\"\"],[3,\"\"],[5,\"\"],[6,\"雷\"],[4,\"盾\"]]");
        run.Load(fixture.ToJsonString());Render();
        var before=run.View();
        Click((int)before["rows"][(int)before["battle"]["controls"]+1][0]["id"]);
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        GetViewport().GetTexture().GetImage().SavePng("user://seven.png");
        scroll.ScrollVertical=500;
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        GetViewport().GetTexture().GetImage().SavePng("user://expanded.png");
        CheckCaptions();
        var selected=run.View();
        int shoot=(int)selected["rows"][(int)selected["battle"]["helm"]+1][1]["id"];
        if(shoot<0)throw new System.Exception("Shoot disabled");
        Click(shoot);
        var once=run.Save();
        Click(shoot);
        if(cue==null||run.Save()!=once)throw new System.Exception("Duplicate input");
        await ToSignal(GetTree().CreateTimer(.71),SceneTreeTimer.SignalName.Timeout);
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        GetViewport().GetTexture().GetImage().SavePng("user://defeat.png");
        await ToSignal(GetTree().CreateTimer(.52),SceneTreeTimer.SignalName.Timeout);
        bool ok=cue==null&&(string)run.View()["phase"]=="loot";
        if(ok){
            await CaptureScreen("loot");
            var loot=run.Save();
            var view=run.View();
            Click((int)view["rows"][(int)view["prize"]["row"]][1]["id"]);
            await CaptureScreen("selected");
            var pick=run.View();
            Click((int)pick["rows"].AsArray().Last()[0]["id"]);
            ok &= (string)run.View()["phase"]=="chart";
            foreach(int skill in new[]{35,36,37}){
                var sample=JsonNode.Parse(loot)!;
                sample["g"]["offers"][0]=JsonNode.Parse($"[\"skill\",{skill}]");
                run.Load(sample.ToJsonString());Render();
                await CaptureScreen($"loot-{skill}");
                foreach(Label label in GetTree().GetNodesInGroup("reward_description")){
                    ok &= label.Position.Y+label.Size.Y<=label.GetParent<Control>().Size.Y && label.Position.X+label.Size.X<=label.GetParent<Control>().Size.X &&
                        label.GetVisibleLineCount()==label.GetLineCount();
                }
            }
            var forge=JsonNode.Parse(loot)!;
            forge["g"]["offers"][2]=JsonNode.Parse("""["数字"]""");
            run.Load(forge.ToJsonString());Render();
            var forgeView=run.View();
            Click((int)forgeView["rows"][(int)forgeView["prize"]["row"]][2]["id"]);
            for(int k=0;k<2;k++)Click((int)run.View()["rows"].AsArray().Last()[0]["id"]);
            scroll.SetDeferred("scroll_vertical",2000);
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            await CaptureScreen("forge");
            foreach(var name in new[]{"camp","shop","event","won","lost","harbor"}){
                var test=JsonNode.Parse(loot)!;
                test["g"]["phase"]=name;test["g"]["slots"]=11;
                test["g"]["event"]=JsonNode.Parse("""["海上祭坛","祭火随浪摇曳。","下战每回合 +3 盾","命运 +1",{"ward":true},{"fp":1}]""");
                run.Load(test.ToJsonString());Render();
                await CaptureScreen(name);
            }
            Click((int)run.View()["top"][0]["id"]);
            await CaptureScreen("book");
            Journal(run.View(),1,0);
            await CaptureScreen("skills");
            Journal(run.View(),1,1);
            await CaptureScreen("second");
            Journal(run.View(),2,0);
            await CaptureScreen("faces");
            Journal(run.View(),3,0);
            await CaptureScreen("history");
            var preserved=run.Save();
            Click((int)run.View()["top"][0]["id"]);
            ok &= preserved==run.Save() && run.View()["journal"]==null;
        }
        GD.Print("SMOKE ",ok);
        GetTree().Quit(ok?0:1);
    }
    async System.Threading.Tasks.Task CaptureScreen(string name){
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        GetViewport().GetTexture().GetImage().SavePng("user://"+name+".png");
    }
    void Confirm(string text,System.Action yes)
    {
        var modal=Rect("050810d9",0,0,1100,680,page);
        modal.MouseFilter=MouseFilterEnum.Stop;
        modal.MouseForcePassScrollEvents=false;
        Panel(modal,245,215,610,228);
        Line("归  航",24,Gold,245,232,610,43,modal);
        Line(text,16,Paper,245,283,610,45,modal);
        Key("取消",325,356,200,52,modal.QueueFree,17,modal);
        Accent(Key("确定",575,356,200,52,()=>{modal.QueueFree();yes();},17,modal));
    }
    void Storage(bool read)
    {
        try{
            if(read){
                var replacement=new Expedition(1);
                replacement.Load(System.IO.File.ReadAllText(savePath));
                replacement.View();
                run=replacement;
                lastPage="";
                scroll=null;
            }else{
                System.IO.File.WriteAllText(savePath+".tmp",run.Save());
                System.IO.File.Move(savePath+".tmp",savePath,true);
            }
            Render(read?"已读档":"已保存");
        }catch(System.Exception e){
            GD.PrintErr(e.Message);
            if(lastPage=="title")Line("存档无法读取",16,Gold,90,585,275,35,page);
            else Render("存档操作失败");
        }
    }
    void Click(int id)
    {
        if(cue!=null||sailing!=null)return;
        if(legionFixture!=null && IsInstanceValid(bow))bow.StopPreview();
        var data=run.Click(id);
        if(data==null){Render();return;}
        if(data["path"] is JsonArray path){Sail(path);return;}
        cue=Put(new CombatCue{EelPose=currentForm==Form.Eel && bow==null ? (t,bite)=>PoseEel(t,(float)time,bite):null,Bow=bow,Foe=(int)previousBattle["kind"],ThrowStone=(int)previousBattle["round"]%2==0,Data=data,Ship=ship,Beast=beast},0,0,1100,680,page);
        cue.Sound=sounds;
        cue.Strike=EnemyStrike;
        cue.MaxHp=(int)previousBattle["max"];
        cue.Before=(int)previousBattle["enemy"];
        cue.Health=(int)previousBattle["hp"];
        cue.Done=()=>{cue=null;Render();};
    }
    Button Item(JsonNode item,int x,int y,int w,int h,Control parent)
    {
        int id=(int)item["id"];
        var b=Key("",x,y,w,h,()=>Click(id),15,parent);
        b.Disabled=id<0;
        b.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        b.ClipText=true;b.Text=(string)item["text"];b.Size=new(w,h);
        b.TooltipText=b.Text;
        if((bool?)item["on"]==true)Accent(b);
        return b;
    }
    void Render(string notice="")
    {
        var v=run.View();
        var battle=v["battle"];
        var map=v["map"];
        string mode=battle!=null?"fight":map!=null?"map":(string)v["section"]+"list";
        int offset=mode==lastPage&&scroll!=null?scroll.ScrollVertical:0;
        if(page!=null){RemoveChild(page);page.QueueFree();}
        page=Put(new Control(),0,0,1100,680);
        sea.Visible=breakers.Visible=coast.Visible=false;
        ship.Visible=beast.Visible=battle!=null;
        if(v["journal"]!=null){
            lastPage="journal";scroll=null;
            Journal(v,0,0);return;
        }
        bow=null;
        bool front=(bool?)battle?["boss"]==true;
        if(front)bow=Put(new BowView{MouseFilter=MouseFilterEnum.Ignore,Clock=(float)(Time.GetTicksMsec()*.001)},0,0,1100,680,page);
        Header(v,notice);
        int start=50;
        if(battle!=null){
            DrawFight(battle);
            FloatingHud(v);
            if(offset>0)scroll.SetDeferred("scroll_vertical",offset);
            lastPage=mode;
            RollIfNeeded(v,notice);
            return;
        }
        Rect(map!=null?"0b1526de":"081121bf",0,start,1100,680-start,page);
        if(map==null&&battle==null){
            Put(ArtLibrary.Border(),0,50,1100,16,page);
            Put(ArtLibrary.Border(),0,664,1100,16,page);
            start=70;
        }
        scroll=Put(new ScrollContainer{HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled},8,start+4,1088,672-start,page);
        if(map==null&&battle==null)scroll.Size-=new Vector2(0,15);
        var body=new Control();
        scroll.AddChild(body);
        int y=0;
        int index=0;
        foreach(var r in v["rows"].AsArray()){
            int row=index++;
            if(map==null&&battle==null&&SceneRow(v,body,row,ref y))continue;
            if(map!=null && ChartRow(v,body,row,ref y))continue;
            var cells=r.AsArray();
            if(cells.Count==0)continue;
            int w=1064/cells.Count;
            int h=0;
            foreach(var c in cells){
                string text=(string)c["text"];
                int lines=text.Split('\n').Sum(t=>System.Math.Max(1,(t.Length+System.Math.Max(1,(w-14)/16)-1)/System.Math.Max(1,(w-14)/16)));
                h=System.Math.Max(h,lines*23+((int)c["id"]==-2?4:13));
            }
            int x=3;
            foreach(var c in cells){
                if((int)c["id"]==-2){
                    var label=Line((string)c["text"],16,y==0?Gold:Paper,x,y,w-6,h,body);
                    label.AutowrapMode=TextServer.AutowrapMode.WordSmart;
                }else Item(c,x,y,w-6,h,body);
                x+=w;
            }
            y+=h+5;
        }
        body.CustomMinimumSize=new(1065,y+8);
        if(offset>0)scroll.SetDeferred("scroll_vertical",offset);
        lastPage=mode;
        RollIfNeeded(v,notice);
    }
    void DrawFight(JsonNode b)
    {
        previousBattle=b;
        distance=(int)b["dist"];
        int hp=(int)b["hp"],enemy=(int)b["enemy"];
        if(lastPage!="fight")beast.Position=new(564+92*distance,338);
        Portrait(ship.Texture,new Rect2(245,221,93,93),8);
        CastEnemy((string)b["name"],(int)b["kind"]);
        sea.Visible=breakers.Visible=coast.Visible=bow==null;
        if(bow!=null){
            ship.Visible=beast.Visible=false;
            bow.Kind=(int)b["kind"];bow.Range=distance;
            bow.Sky=Layer("sky");bow.Water=Layer("sea");bow.Foam=Layer("surf");
            if(bow.Kind==30 && !bow.LegacyRig)bow.SetLegionStage();
        }
        if(currentForm==Form.Mourner && OS.GetCmdlineUserArgs().Contains("--fresco-preview")){
            // Preserve the original middle panel, including its painted wave line.
            var fresco=Put(new TextureRect{
                Texture=new AtlasTexture{Atlas=ArtLibrary.OriginalPanels,Region=new Rect2(0,420,1254,411),FilterClip=true},
                ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode=TextureRect.StretchModeEnum.Scale,
                MouseFilter=MouseFilterEnum.Ignore},0,50,1100,274,page);
            page.MoveChild(fresco,0);
        }
        Panel(page,76,52,240,43);
        Panel(page,784,52,240,43);
        Panel(page,343,54,414,36);

        Line($"奥德修斯   {hp}/48   护盾 {b["guard"]}",16,Gold,76,49,240,32,page);
        Line((string)b["plan"],17,Gold,300,49,500,40,page);
        Line($"{b["name"]}   {enemy}/{b["max"]}",16,Gold,784,49,240,32,page);
        Rect("385665",88,82,216,6,page);Rect("385665",796,82,216,6,page);
        Rect("ce7748",88,82,216*hp/48,6,page);Rect("ee8863",796,82,Mathf.Clamp(216*enemy/Mathf.Max(1,(int)b["max"]),0,216),6,page);
    }
    public override void _Process(double delta)
    {
        if(ship==null||!ship.Visible)return;
        time+=delta;
        float t=(float)time;
        sea.Position=new(-12+9*Mathf.Sin(t*.86f),380);
        breakers.Position=sea.Position+new Vector2(0,3.69f);
        if(cue!=null)return;
        ship.Position=new(255+2*Mathf.Cos(t*1.4f),324+3*Mathf.Sin(t*1.8f));
        ship.Rotation=.016f*Mathf.Sin(t*1.8f+.9f);
        float x=Mathf.Lerp(beast.Position.X,564+92*distance,1-Mathf.Exp(-8*(float)delta));
        beast.Position=new(x,338+4*Mathf.Cos(t*2.15f));
        IdleEnemy(t);
    }
}
