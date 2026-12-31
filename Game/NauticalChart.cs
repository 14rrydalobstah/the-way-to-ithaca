using Godot;
using System.Linq;
using System.Text.Json.Nodes;
using System.Collections.Generic;

public partial class NauticalChart : Control
{
    public JsonNode Data;
    public System.Action<int> Picked;
    readonly Dictionary<int,Vector2> points=new();
    readonly Dictionary<int,JsonNode> nodes=new();
    readonly HashSet<(int,int)> trail=new(), routes=new();
    bool overview;
    int hover=-1;
    Vector2? sailing;
    public void Travel(JsonArray path,float progress){
        float index=progress*(path.Count-1);
        int j=Mathf.Min(path.Count-2,(int)index);
        var a=points[(int)path[j]];
        var b=points[(int)path[j+1]];
        var bend=new Vector2((b.X-a.X)*.55f,0);
        sailing=a.BezierInterpolate(a+bend,b-bend,b,index-j);
        QueueRedraw();
    }
    void DrawBoat(Vector2 p){
        DrawCircle(p,15,Mint,true,-1,true);
        DrawCircle(p,19,Mint,false,1.5f,true);
        DrawColoredPolygon(new[]{p+new Vector2(-10,4),p+new Vector2(10,4),p+new Vector2(5,9),p+new Vector2(-6,9)},Sea);
        DrawColoredPolygon(new[]{p+new Vector2(0,-11),p+new Vector2(0,2),p+new Vector2(-9,2)},Sea);
        DrawColoredPolygon(new[]{p+new Vector2(2,-8),p+new Vector2(2,2),p+new Vector2(8,2)},Sea);
    }
    static readonly Color Gold=new("ffcd79"),Sea=new("101d30"),Mint=new("8ee5ce");
    static readonly string[] Palette={"72deb9","c9a4f9","cee4e9","87c6ff","fac069","ec8974","ffe29b","ff6156","f1c988","ed96e0","ff927c"};
    public override void _Ready(){
        overview=(int)Data["stage"]==3;
        void Add(JsonArray a,HashSet<(int,int)> set){
            for(int j=1;j<a.Count;j++)set.Add(((int)a[j-1],(int)a[j]));
        }
        Add(Data["trail"].AsArray(),trail);
        foreach(var way in Data["ways"].AsArray())Add(way.AsArray(),routes);
        foreach(var n in Data["nodes"].AsArray()){
            int id=(int)n["i"];nodes[id]=n;
            points[id]=new Vector2(10+(float)n["x"]*(overview?.235f:.697f),Mathf.Clamp(8+(float)n["y"]*.57f,20,310));
        }
        MouseExited+=()=>{hover=-1;QueueRedraw();};
    }
    public override void _GuiInput(InputEvent e){
        if(e is not InputEventMouse m)return;
        int near=-1;float best=overview?8:19;
        foreach(var pair in points){
            float d=pair.Value.DistanceTo(m.Position);
            if(d<best){best=d;near=pair.Key;}
        }
        if(near!=hover){
            hover=near;TooltipText=near<0?"":(string)nodes[near]["tip"];
            MouseDefaultCursorShape=near>=0&&(int)nodes[near]["id"]>=0?CursorShape.PointingHand:CursorShape.Arrow;
            QueueRedraw();
        }
        if(near>=0&&e is InputEventMouseButton{Pressed:true,ButtonIndex:MouseButton.Left}&&(int)nodes[near]["id"]>=0){
            AcceptEvent();Picked((int)nodes[near]["id"]);
        }
    }
    void Text(string t,Vector2 p,int size,Color c){
        DrawString(ThemeDB.FallbackFont,p+new Vector2(-85,size*.36f),t,HorizontalAlignment.Center,170,size,c);
    }
    public override void _Draw(){
        DrawRect(new Rect2(Vector2.Zero,Size),Sea);
        var chart=ArtLibrary.Journal;
        float height=chart.GetWidth()*Size.Y/Size.X;
        DrawTextureRectRegion(chart,new Rect2(Vector2.Zero,Size),
            new Rect2(0,(chart.GetHeight()-height)/2,chart.GetWidth(),height),new Color(1,1,1,.39f));
        var focus=new HashSet<(int,int)>();
        if(hover>=0)foreach(var way in Data["ways"].AsArray()){
            var path=way.AsArray();
            if(path.Count==0||(int)path[path.Count-1]!=hover)continue;
            for(int t=1;t<path.Count;t++)focus.Add(((int)path[t-1],(int)path[t]));
        }
        if(overview)for(int j=1;j<3;j++)DrawLine(new(350*j,0),new(350*j,330),Gold);
        foreach(var (i,n) in nodes){
            foreach(var k in n["next"].AsArray()){
                int j=(int)k;if(!points.ContainsKey(j))continue;
                var a=points[i];var b=points[j];var bend=new Vector2((b.X-a.X)*.55f,0);
                bool hot=routes.Contains((i,j)),past=trail.Contains((i,j));
                var last=a;
                for(int s=1;s<=14;s++){
                    var point=a.BezierInterpolate(a+bend,b-bend,b,s/14f);
                    if(focus.Contains((i,j))){
                        DrawLine(last,point,new Color("ffa82950"),10,true);
                        DrawLine(last,point,new Color("fff5bb"),4,true);
                    }else if(hot||past||s%2==1)DrawLine(last,point,hot?Gold:past?Mint:new Color("d19867"),hot||past?2.7f:1.3f,true);
                    last=point;
                }
            }
        }
        foreach(var (i,n) in nodes){
            int kind=(int)n["kind"];var p=points[i];
            bool here=(bool)n["here"],hot=(int)n["id"]>=0,boss=kind==10&&(string)n["name"]!="入口";
            var ink=here?Mint:hot?Gold:kind<0?Mint:new Color(Palette[kind]);
            float r=overview?4:boss?17:hot||here?15:11;
            if(hover==i)DrawCircle(p,r+7,Gold,false,2,true);
            if(hot||here||hover==i||boss)DrawCircle(p,r+4,ink,false,1,true);
            DrawCircle(p,r,hot||here||overview?ink:new Color("1f1716"),true,-1,true);
            DrawCircle(p,r,ink,false,1.3f,true);
            if(overview)continue;
            if(here){
                if(!sailing.HasValue)DrawBoat(p);
            }else if(kind<0||(string)n["name"]=="入口")Text("◇",p,15,ink);
            else {
                var extent=Vector2.One*r*1.47f;
                Emblem.Paint(this,p-extent/2,extent,Emblem.MapSymbols[kind],hot?Sea:ink);
            }
            if(boss)Text((string)n["name"],p+new Vector2(0,34),14,ink);
        }
        if(sailing.HasValue)DrawBoat(sailing.Value);
        DrawRect(new Rect2(Vector2.Zero,Size),new Color("cb854a"),false,1);
    }
}
