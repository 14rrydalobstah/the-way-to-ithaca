using Godot;
using System.Text.Json.Nodes;
using System.Collections.Generic;
using System.Linq;

public partial class Main
{
    Control journalLeaf;
    readonly SystemFont logFont=new(){FontNames=new[]{"Microsoft YaHei","Noto Sans CJK SC","SimHei"}};
    void Journal(JsonNode data,int chapter,int number){
        if(IsInstanceValid(journalLeaf)){journalLeaf.GetParent()?.RemoveChild(journalLeaf);journalLeaf.QueueFree();}
        journalLeaf=Put(new Control(),0,0,1100,680,page);
        Rect("0a121d",0,0,1100,680,journalLeaf);
        Put(new TextureRect{Texture=ArtLibrary.Journal,ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize},0,30,1100,619,journalLeaf);
        foreach(bool shadow in new[]{true,false}){
            Put(new TextureRect{Texture=ArtLibrary.Vellum,ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,
                Modulate=shadow?new Color("02070999"):Colors.White,MouseFilter=MouseFilterEnum.Ignore},
                shadow?447:451,shadow?65:59,630,559,journalLeaf);
        }
        var dark=new Color("2c211c");
        var rust=new Color("873e23");
        string[] chapters={"远征概况","船队战技","命运骰面","航行记录"};
        Label Write(string t,int x,int y,int w,int h,int size,Color ink,bool left=false){
            var l=Line(t,size,ink,x,y,w,h,journalLeaf);
            l.AddThemeFontOverride("font",logFont);
            if(left)l.HorizontalAlignment=HorizontalAlignment.Left;
            l.MouseFilter=MouseFilterEnum.Ignore;
            return l;
        }
        void Link(string t,int x,int y,int w,int h,int size,Color ink,System.Action action,bool enabled=true){
            var key=Key(t,x,y,w,h,action,size,journalLeaf);
            foreach(string state in new[]{"normal","hover","pressed","disabled","hover_pressed"})
                key.AddThemeStyleboxOverride(state,new StyleBoxEmpty());
            key.AddThemeColorOverride("font_hover_color",new Color("ac3d14"));
            key.AddThemeColorOverride("font_pressed_color",dark);
            key.Flat=true;key.Disabled=!enabled;
            key.AddThemeFontOverride("font",logFont);
            key.AddThemeColorOverride("font_color",ink);
            key.AddThemeColorOverride("font_disabled_color",new Color("89765b"));
            key.MouseDefaultCursorShape=enabled?CursorShape.PointingHand:CursorShape.Arrow;
        }
        var rose=new ShaderMaterial{Shader=ArtLibrary.TitleInk};
        rose.SetShaderParameter("ink_only",true);
        var heading=Write("S H I P ’ S   L O G",483,79,400,36,24,rust,true);
        heading.AddThemeFontOverride("font",new SystemFont{FontNames=new[]{"Georgia","Cambria","Times New Roman"}});
        Link("‹  返回远征",910,80,137,40,16,rust,()=>Click((int)data["top"][0]["id"]));
        for(int i=0;i<4;i++){
            int j=i;
            int x=476+144*i;
            if(chapter==i){
                Put(new TextureRect{Texture=new AtlasTexture{Atlas=ArtLibrary.Title,Region=ArtLibrary.LaurelRegion},
                    Material=rose,Modulate=new Color("8c643f"),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,MouseFilter=MouseFilterEnum.Ignore},x,142,24,24,journalLeaf);
                Rect("883e21",x+17,179,110,2,journalLeaf);
            }
            Link(chapters[i],x+20,131,111,45,18,chapter==i?rust:dark,()=>Journal(data,j,0));
        }
        Rect("75412680",483,180,564,1,journalLeaf);
        string sub=chapter switch{1=>"已装备 "+data["slots"],2=>"按骰面顺序排列，首尾互为背面",3=>"最新记录在前",_=>"远征种子  "+data["seed"]};
        Write(sub,486,187,545,29,15,rust,true);
        var pages=new List<List<string[]>>{new()};
        int taken=0;
        foreach(var entry in data["journal"][chapter].AsArray()){
            var parts=new List<string>();
            foreach(string line in ((string)entry).Split('\n')){
                string current="";
                foreach(char ch in line){
                    if(logFont.GetStringSize(current+ch,HorizontalAlignment.Left,-1,17).X>521){
                        if("，。！？；：、）】".Contains(ch)&&current.Length>1){
                            parts.Add(current[..^1]);current=current[^1].ToString();
                        }else{parts.Add(current);current="";}
                    }
                    current+=ch;
                }
                parts.Add(current);
            }
            for(int n=0;n<parts.Count;n+=12){
                var group=parts.Skip(n).Take(12).ToArray();
                int h=group.Length*24+17;
                if(taken+h>333){pages.Add(new());taken=0;}
                pages[^1].Add(group);taken+=h;
            }
        }
        int top=222;
        if(pages[number].Count==0)Write("海风初起，尚无记录。",480,300,550,36,22,rust);
        foreach(var group in pages[number]){
            Icon(journalLeaf,"gem",485,top+7,11,rust);
            foreach(var line in group){
                Write(line,507,top,535,24,17,dark,true);
                top+=24;
            }
            Rect("633e2538",483,top+8,560,1,journalLeaf);
            top+=17;
        }
        Link("‹ 上一页",478,555,124,40,17,dark,()=>Journal(data,chapter,number-1),number>0);
        Link("下一页 ›",919,555,124,40,17,dark,()=>Journal(data,chapter,number+1),number+1<pages.Count);
        Write($"{number+1}  /  {pages.Count}",687,555,154,40,17,dark);
    }
}
