using Godot;
using System.Linq;
using System.Text.Json.Nodes;

public partial class Main
{
    JsonNode legionFixture;
    void ShowLegion(int d){
        var state=legionFixture["g"];
        state["origin"]=d;state["dist"]=d;
        run.Load(legionFixture.ToJsonString());
        Render("沉军之骸　·　空格挥剑　　← 靠近　　→ 远离");
    }
    async void PreviewLegion(){
        try{
            // Reach combat via the same commands as a normal run, without touching a save.
            for(int n=0;n<20;n++){
                var view=run.View();
                if((string)view["phase"]=="fight")break;
                var c=view["map"]!=null?view["map"]["nodes"].AsArray().First(x=>(int)x["id"]>=0):
                    view["rows"].AsArray().SelectMany(r=>r.AsArray()).Last(x=>(int)x["id"]>=0);
                run.Click((int)c["id"]);
            }
            legionFixture=JsonNode.Parse(run.Save());
            var g=legionFixture["g"];
            g["route"][(int)g["level"]]=30;
            var node=g["ocean"][(int)g["position"]];
            node["stop"]=true;node["boss"]=30;
            g["pool"]=JsonNode.Parse("""[[5,""],[2,""],[4,""],[1,""],[6,""]]""");
            legionFixture["backs"]=JsonNode.Parse("[2,5,3,6,1]");
            run.Load(legionFixture.ToJsonString());
            g["enemy"]=(int)run.View()["battle"]["max"];
            ShowLegion(2);
            GD.Print("LEGION_READY");
            if(!OS.GetCmdlineUserArgs().Contains("--smoke"))return;
            if(OS.GetCmdlineUserArgs().Contains("--legion-motion")){
                foreach(int d in new[]{0,4}){
                    ShowLegion(d);
                    bow.Clock=0;
                    bool lifted=false,landed=false;
                    for(int frame=0;frame<90;frame++){
                        if(frame==23)bow.PreviewCut();
                        await CaptureScreen($"cut-{d}-{frame:D3}");
                        lifted|=bow.BladeLift;
                        landed|=lifted && bow.BladeSplash;
                    }
                    if(!landed || bow.BladeSplash)
                        throw new System.Exception($"Incomplete blade crossing at range {d}");
                    var end=run.View()["rows"].AsArray().SelectMany(r=>r.AsArray()).First(c=>(string)c["text"]=="结束回合");
                    Click((int)end["id"]);
                    bool hit=false;
                    while(cue!=null){
                        hit|=bow.Swing>0 && bow.BladeSplash;
                        await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                    }
                    if(!hit)throw new System.Exception($"Missing combat cut at range {d}");
                }
                GD.Print("LEGION_MOTION_OK");
                GetTree().Quit();return;
            }
            foreach(int d in new[]{0,1,2,3,4}){
                ShowLegion(d);
                if(bow?.Kind!=30 || distance!=d || bow.Monster!=Layer("legion_cutout"))
                    throw new System.Exception("Legion preview is using the wrong encounter or plate");
                if(d==0){
                    using var pixels=bow.Monster.GetImage();
                    if(pixels.GetPixel(100,10).A>.01f || pixels.GetPixel(730,548).A>.01f ||
                       pixels.GetPixel(920,264).A<.95f)
                        throw new System.Exception("Check the sky, broken chest and helmet alpha");
                }
                await CaptureScreen($"legion-{d}");
            }
            GD.Print("LEGION_OK");
            GetTree().Quit();
        }catch(System.Exception error){GD.PushError(error.ToString());GetTree().Quit(1);}
    }
}
