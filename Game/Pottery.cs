using Godot;
using System.Text.Json.Nodes;
using System.Linq;

public partial class Main
{
    static StyleBoxFlat Vessel(string bg,string edge,int thickness=2){
        var s=new StyleBoxFlat{BgColor=new Color(bg),BorderColor=new Color(edge),ShadowSize=2,ShadowOffset=new(0,2),ShadowColor=new Color("05050666")};
        s.SetCornerRadiusAll(10);s.CornerDetail=1;s.SetBorderWidthAll(thickness);s.SetContentMarginAll(3);
        return s;
    }
    static void Clay(Button b,bool accent=false){
        foreach(var state in new[]{"normal","hover","pressed","disabled","hover_pressed"}){
            bool dim=state=="disabled",hot=state!="normal"&&!dim;
            string bg=dim?"19161ae8":accent?(hot?"ffdf97":"efb15b"):hot?"522c1e":"211817";
            string edge=dim?"936041":accent?"ffdf92":hot?"ffd58a":"d38850";
            b.AddThemeStyleboxOverride(state,Vessel(bg,edge,dim?1:2));
            b.AddThemeColorOverride("font_"+(state=="normal"?"":state+"_")+"color",
                new Color(dim?"b49a84":accent?"23140e":hot?"ffdd9b":"f7cb92"));
        }
    }
    void Panel(Control parent,int x,int y,int w,int h){
        var panel=Put(new Godot.Panel{MouseFilter=MouseFilterEnum.Ignore},x,y,w,h,parent);
        panel.AddThemeStyleboxOverride("panel",Vessel("1d1617ef","ca7942"));
    }
    void Icon(Control parent,string motif,int x,int y,int size,Color ink)=>
        Put(new Emblem{Motif=motif,Pigment=ink,MouseFilter=MouseFilterEnum.Ignore},x,y,size,size,parent);
    static string SkillIcon(int id)=>id switch{
        0 or 5 or 9 or 10 or 12 or 17 or 26 or 31=>"blade",
        1 or 7 or 15 or 18 or 30 or 32=>"bow",
        2 or 6 or 8 or 16 or 20 or 22 or 25=>"shield",
        3=>"wing",4 or 11 or 21 or 23 or 24=>"axe",
        >=33=>"dice",_=>"gift"
    };
    void Heading(Control body,string text,int y){
        Line(text,31,Gold,150,y,765,55,body);
        for(int side=0;side<2;side++){
            int x=side==0?93:771;
            Rect("ac6839",x,y+28,196,1,body);
            Icon(body,"gift",side==0?298:737,y+15,26,Bronze);
        }
    }
    Label Inscription(Control parent,string text,int x,int y,int w,int h,int font,Color ink){
        // Set wrapping before assigning text so Godot never expands the initial width.
        var label=Line("",font,ink,x,y,w,h,parent);
        label.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        label.ClipText=true;label.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;
        label.Text=text;
        label.MouseFilter=MouseFilterEnum.Ignore;
        return label;
    }
    void Medal(Control parent,string motif,int x,int y,int size){
        int index=motif switch{
            "blade"=>0,"bow"=>1,"shield"=>2,"wing"=>3,"axe"=>4,
            "helm"=>5,"warrior"=>6,"gift"=>7,_=>8
        };
        var material=new ShaderMaterial{Shader=GD.Load<Shader>("res://Art/medal.gdshader")};
        material.SetShaderParameter("center",new Vector2(.165f+index%3*.331f,.163f+(index/3)*.326f));
        Put(new TextureRect{TextureFilter=CanvasItem.TextureFilterEnum.LinearWithMipmaps,Texture=ArtLibrary.Medallions,Material=material,
            ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,MouseFilter=MouseFilterEnum.Ignore},x,y,size,size,parent);
    }
    void Tablet(Control parent,JsonNode c,int x,int y,int w,int h,string motif,string category,string title,string info){
        bool chosen=(bool?)c["on"]==true;
        int id=(int)c["id"];
        var b=Key("",x,y,w,h,()=>Click(id),16,parent);
        b.Disabled=id<0;b.TooltipText=(string)c["text"];
        var hue=id<0?new Color("947862"):chosen?Gold:new Color("f7a763");
        if(chosen)b.AddThemeStyleboxOverride("normal",Vessel("4b2c18","ffce70",3));
        var inner=Put(new Godot.Panel{MouseFilter=MouseFilterEnum.Ignore},6,6,w-12,h-12,b);
        inner.AddThemeStyleboxOverride("panel",Vessel("00000000",chosen?"efae61":"855032",1));
        Inscription(b,chosen?"◆  已选 · "+category:category,12,12,w-24,23,15,hue);
        Medal(b,motif,(w-80)/2,35,80);
        Inscription(b,title,12,115,w-24,34,22,id<0?Fog:Gold);
        Rect("97552f",w/2-58,152,116,1,b);
        var description=Inscription(b,info.Replace("。例：","。\n例："),16,155,w-32,h-165,info.Length>55?14:15,id<0?Fog:Paper);
        description.AddThemeConstantOverride("line_spacing",0);
        description.AddToGroup("reward_description");
    }
    bool SceneRow(JsonNode v,Control body,int index,ref int y){
        var cells=v["rows"][index].AsArray();
        string section=(string)v["section"];
        string first=(string)cells[0]["text"];
        if(index==0){
            bool eventPage=section=="event";
            if(section is "won" or "lost" or "harbor" or "event" or "shop"){
                y=20;
                Icon(body,section switch{"lost"=>"moon","event"=>"gift","shop"=>"temple",_=>"laurel"},494,y,78,Bronze);
                y+=84;
            }
            Heading(body,section switch{
                "loot"=>"海战胜利","book"=>"船队与航行日志","camp"=>"泊船整备","shop"=>"斐亚基人的商港",
                "harbor"=>"伊萨卡在望","lost"=>"船队覆没","won"=>"归  航",_=>first},y);
            y+=59;
            if(eventPage||section=="lost")return true;
            string subtitle=section switch{
                "camp"=>"先调整战技，再选择休整或精修一招","shop"=>"潮水将转，仅可完成一笔交易",
                "won"=>"奥德修斯终于回到了伊萨卡",_=>first};
            Inscription(body,subtitle,50,y,965,35,17,Paper);
            y+=43;
            return true;
        }
        if(section=="loot" && index==(int)v["prize"]["row"]){
            Line("选 择 一 件 战 利 品",20,Gold,0,y,1065,40,body);
            y+=47;
            for(int j=0;j<cells.Count;j++){
                var c=cells[j];var text=(string)c["text"];
                string type=(string)v["prize"]["types"][j];
                var lines=text.Split('\n');
                var title=lines[0].Split("  ")[0];
                string category=type switch{"skill"=>"战 技","gift"=>"神 赐",_=>"命 运 工 坊"};
                string info=type=="skill"?lines[0][title.Length..].Trim()+"\n"+lines.Last():lines.Last();
                Tablet(body,c,43+j*332,y,314,269,type switch{"skill"=>"warrior","gift"=>"gift",_=>"dice"},category,title,info);
            }
            y+=285;
            if((int)v["prize"]["selected"]<0)Line("选中后可查看领取方式",15,Bronze,0,y,1065,30,body);
            return true;
        }
        if(v["summary"] is JsonNode recap && index==1){
            Line(first,19,Paper,0,y,1065,36,body);y+=54;
            string[] stats={"航行 "+recap["steps"]+" 格","战技 "+recap["moves"]+" 项","骰子 "+recap["dice"]+" 颗"};
            for(int j=0;j<3;j++){
                Panel(body,119+j*280,y,265,75);
                Icon(body,new[]{"helm","blade","dice"}[j],140+j*280,y+15,44,Bronze);
                Line(stats[j],18,Gold,188+j*280,y,175,75,body);
            }
            y+=96;
            foreach(string field in new[]{"bosses","boons"}){
                var entries=recap[field].AsArray();
                string names=entries.Count==0?"无":string.Join("  ·  ",entries.Select(n=>(string)n));
                int h=30+24*(names.Length/45);
                Inscription(body,(field=="bosses"?"击败首领    ":"获得神赐    ")+names,90,y,885,h,16,Paper);
                y+=h;
            }
            y+=25;return true;
        }
        if(section=="shop"){
            for(int j=0;j<3;j++){
                var split=((string)cells[j]["text"]).Split(" · ");
                Tablet(body,cells[j],52+j*325,y,305,208,new[]{"helm","shield","dice"}[j],"港 口 交 易",split[0],split[1]);
            }
            y+=228;Item(cells[3],402,y,260,48,body);y+=65;return true;
        }
        if((int)cells[0]["id"]==-2){
            int h=first.Split('\n').Sum(t=>Mathf.Max(1,(t.Length+50)/51))*26+12;
            if(section=="book"&&index%2==0)Rect("221915ad",45,y,975,h,body);
            Inscription(body,first,60,y,945,h,16,section=="book"?Paper:Gold);
            y+=h+4;return true;
        }
        int cols=cells.Count;
        int span=cols==1?Mathf.Clamp(90+first.Length*17,310,910):990/cols;
        int height=section=="camp"&&cols>1?121:section=="event"?70:50;
        if(section is "won" or "lost")span=320;
        int lineCount=cells.Max(c=>((string)c["text"]).Split('\n').Sum(t=>Mathf.Max(1,Mathf.CeilToInt(t.Length*16f/(span-30)))));
        height=Mathf.Max(height,lineCount*22+12);
        for(int j=0;j<cols;j++){
            var c=cells[j];int id=(int)c["id"];
            var b=Item(c,(1065-span*cols)/2+j*span+6,y,span-12,height,body);
            b.TooltipText=(string)c["text"];
            if(cols==1&&id>=0&&!first.Contains("离开")||j==1&&v["summary"]!=null)Accent(b);
        }
        y+=height+13;
        return true;
    }
}

