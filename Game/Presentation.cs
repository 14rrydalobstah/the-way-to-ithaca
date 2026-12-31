using Ithaca.Core;using Godot;
using System.Linq;
using System.Text.Json.Nodes;
using System.Collections.Generic;

public partial class Main
{
    static readonly Color Bronze=new("cf9c62"), Ink=new("101e29"), Fog=new("a5bec6");
    static readonly string[] SeaNames={"特洛伊余波","双险海峡","伊萨卡近海","全程总览"};
    static readonly string[] Shades={"72deb9","c9a4f9","cee4e9","87c6ff","fac069","ec8974","ffe29b","ff6156","f1c988","ed96e0","ff927c"};
    static void Accent(Button b)=>Clay(b,true);
    void Header(JsonNode v,string notice){
        Rect(v["battle"]!=null?"140f10ce":"140f10fa",0,0,1100,50,page);
        Rect("d28449",0,49,1100,1,page);
        var home=Key("归  航",10,0,89,48,()=>TitleScreen(true),22,page);
        home.Flat=true;home.TooltipText="返回主菜单，保留当前进度";
        Line(notice==""?(string)v["title"]:notice,15,Paper,98,0,465,48,page);
        int x=579;
        foreach(var item in v["top"].AsArray()){
            Item(item,x,9,104,31,page).Flat=true;x+=108;
        }
        Key("保存",800,9,75,31,()=>Storage(false),14,page).Flat=true;
        var load=Key("读档",880,9,75,31,()=>Confirm("读取上次保存的远征？当前未保存的进度会丢失。",()=>Storage(true)),14,page);
        load.Flat=true;load.Disabled=!System.IO.File.Exists(savePath);
        Key("新远征",970,8,110,33,()=>Confirm("重新启航？当前未保存的进度会丢失。",()=>{run=new Expedition(System.Environment.TickCount);Render();}),14,page);
    }
    bool ChartRow(JsonNode v,Control body,int i,ref int y){
        var m=v["map"];
        var row=v["rows"][i].AsArray();
        bool live=(bool)m["live"];
        if(i==0){
            for(int j=0;j<4;j++){
                bool active=j==(int)m["stage"];
                int id=(int)row[j]["id"];
                var tab=Key((j<3?new[]{"Ⅰ   ","Ⅱ   ","Ⅲ   "}[j]:"")+SeaNames[j],9+j*266,y,250,43,()=>Click(id),active?20:16,body);
                if(active)Accent(tab);

            }
            y+=51;return true;
        }
        if(live&&i==1)return true;
        if(live&&i==2){
            Rect("261b19",10,y,1045,66,body);
            DiceKey(body,26,y+7,51,(int)m["rolled"],false,-1);
            Line("航行骰    "+m["rolled"]+" 点",18,Gold,88,y+3,153,32,body);
            Line("本次航行 "+m["steps"]+" 格",14,Fog,88,y+33,153,24,body);
            for(int j=0;j<4;j++)Item(row[j],256+j*198,y+12,186,42,body);
            y+=74;return true;
        }
        if(row.Count!=0){
            if(row.Count==1 && (int)row[0]["id"]==-2){
                string text=(string)row[0]["text"];
                var pair=text.Split('\n');
                if(pair.Length==2){
                    Rect("251b1b",11,y,1042,42,body);
                    Line(pair[0],14,Bronze,11,y,255,42,body);
                    Line(pair[1],14,Paper,268,y,775,42,body);
                    y+=46;return true;
                }
            }
            return false;
        }
        var chart=Put(new NauticalChart{Data=m,ClipContents=true},10,y,1045,330,body);
        activeChart=chart;chart.Picked=Click;
        y+=338;
        string[] keys={"补给","祭坛","未知","休整","遗宝","战斗","终港","精英","商港","险地","首领"};
        int col=0;
        foreach(int k in new[]{5,7,2,3,0,1,4,8,10}){
            Icon(body,Emblem.MapSymbols[k],32+col*116,y+3,21,new Color(Shades[k]));
            Line(keys[k],15,new Color(Shades[k]),51+col++*116,y,55,28,body);
        }
        y+=32;
        if(live){
            Line("选择金色落点启航    ·    仅落点触发遭遇    ·    首领必停"+((string)v["rows"][1][0]["text"]).Split('。').Last(),15,Gold,0,y,1065,31,body);
            y+=36;
            string unknownHint=(string)m["unknownHint"];
            if(!string.IsNullOrEmpty(unknownHint)){
                Line(unknownHint,15,Fog,0,y,1065,28,body);
                y+=32;
            }
        }
        return true;
    }
    void DiceKey(Control body,int x,int y,int size,int value,bool on,int id,string mark=""){
        var b=Key("",x,y,size,size,()=>Click(id),16,body);
        b.Disabled=id<0;
        var tone=mark=="雷"?new Color("ffe197"):mark=="盾"?Mint:Paper;
        foreach(string state in new[]{"normal","pressed","disabled","hover"}){
            var s=new StyleBoxFlat{BgColor=value==0?Ink:on?Gold:state=="hover"?Colors.White:tone,BorderColor=on?Colors.White:Bronze,ShadowColor=new Color("00000099"),ShadowSize=3,ShadowOffset=new(0,3)};
            s.SetBorderWidthAll(on?3:1);s.SetCornerRadiusAll(8);s.CornerDetail=1;b.AddThemeStyleboxOverride(state,s);
        }
        b.AddChild(new DieFace{Size=new(size,size),Value=value,MouseFilter=MouseFilterEnum.Ignore});
    }
    void FloatingHud(JsonNode v){
        var battle=v["battle"];
        var rows=v["rows"].AsArray();
        int controls=(int)battle["controls"],helm=(int)battle["helm"];
        Label Text(string t,int x,int y,int w,int h,int size=15){
            var l=Line("",size,Paper,x,y,w,h,page);
            l.MouseFilter=MouseFilterEnum.Stop;
            l.AddThemeColorOverride("font_outline_color",Colors.Black);
            l.AddThemeConstantOverride("outline_size",5);
            l.ClipText=true;l.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;
            l.Text=t;l.TooltipText=t;return l;
        }
        Text((string)rows[0][0]["text"],56,98,988,24);
        var msg=(string)rows[1][0]["text"];
        if(!msg.StartsWith("回合"))Text(msg,150,122,800,25,14);
        for(int i=2;i<controls;i++){
            if(rows[i].AsArray().Count==2){
                for(int k=0;k<2;k++)Item(rows[i][k],k==0?28:872,409,200,36,page);
            }else Text((string)rows[i][0]["text"],10,151,250,90,14).AutowrapMode=TextServer.AutowrapMode.WordSmart;
        }
        var info=((string)rows[controls][0]["text"]).Split("   ");
        Text(info[0]+"   "+info[1],8,457,236,30,16);
        Text(info[2]+" · "+info[3],859,457,231,30,16);
        if(bow==null)Text((string)rows[^2][0]["text"],238,457,624,30,14);
        else Text((string)rows[^2][0]["text"],162,494,776,23,14);
        var actions=rows[helm].AsArray();
        if(actions.Count>2)Item(actions[2],850,408,235,36,page);
        for(int j=0;j<2;j++)Item(actions[j],j==0?14:850,523,235,40,page);
        Item(rows[controls][1],14,567,111,35,page);
        Accent(Item(rows[controls][2],850,567,235,35,page));
        var extra=Put(new Control(),0,0,1100,680,page);
        extra.MouseFilter=MouseFilterEnum.Ignore;
        extra.Visible=false;
        Key("补给 / 重掷",129,567,120,35,()=>extra.Visible=!extra.Visible,14,page);
        for(int k=0;k<4;k++)Item(rows[^1][k],14,349+k*42,235,40,extra);
        int n=battle["values"].AsArray().Count;
        int stride=Mathf.Min(73,588/Mathf.Max(1,n));
        int size=Mathf.Min(51,stride-6);
        for(int j=0;j<n;j++){
            var c=rows[controls+1+j/8][j%8];
            bool on=(bool)c["on"];
            int x=550-n*stride/2+j*stride;
            int value=(int)battle["values"][j];
            bool locked=(bool)c["locked"];
            string mark=(string)c["mark"];
            DiceKey(page,x+(stride-size)/2,on?517:524,size,value,on,(int)c["id"],mark);
            var label=Text((string)c["label"]+mark,x,577,stride,24,13);
            if(locked)label.AddThemeColorOverride("font_color",Bronze);
        }
        scroll=Put(new ScrollContainer{HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled},10,606,1085,72,page);
        var body=new Control();
        scroll.AddChild(body);
        int count=battle["skills"].AsArray().Count;
        body.CustomMinimumSize=new(1060,((count+4)/5)*72);
        for(int k=0;k<count;k++){
            var c=rows[helm+1+k/5][k%5];
            int id=(int)c["id"];
            string text=(string)c["text"];
            var key=Key("",k%5*212+6,k/5*72,204,68,()=>Click(id),15,body);
            key.Disabled=id<0;key.TooltipText=text;
            Medal(key,SkillIcon((int)battle["skills"][k]),6,7,36);
            if(id>=0)key.AddThemeStyleboxOverride("normal",Vessel("43271c","ffcc72",2));
            void Caption(string t,int y,int size,Color tone){
                int x=y<44?42:3;
                var l=Line("",size,tone,x,y,201-x,21,key);
                l.MouseFilter=MouseFilterEnum.Ignore;l.ClipText=true;l.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;
                l.Text=t;l.AddToGroup("combat_caption");
            }
            Caption((string)c["title"],3,17,id<0?Paper:Gold);
            Caption((string)c["cost"],23,13,Bronze);
            string reason=(string)c["reason"];
            Caption(reason is "" or "请选择骰子"?(string)c["detail"]:reason,44,13,id<0?Fog:Gold);
        }
        if(count>5)Key("战技 ↕",14,492,110,30,()=>scroll.ScrollVertical=(scroll.ScrollVertical+72)%(((count+4)/5)*72),14,page);
        page.MoveChild(extra,-1);
    }
    string rollKey="";
    void RollIfNeeded(JsonNode v,string notice){
        string phase=(string)v["phase"];
        if(phase!="fight"&&phase!="chart")return;
        if(v["battle"]==null&&v["map"]?["live"]?.GetValue<bool>()!=true)return;
        string key=$"{v["seed"]}/{v["stop"]}/{phase}/{v["battle"]?["round"]}";
        if(key==rollKey)return;
        rollKey=key;
        if(notice!="")return;
        int[] values=v["battle"]!=null?v["battle"]["values"].AsArray().Select(n=>(int)n).Where(n=>n>0).ToArray():new[]{(int)v["map"]["rolled"]};
        if(values.Length>0)Put(new RollTray{Values=values,Sailing=phase=="chart"},0,0,1100,680,page);
    }
}
