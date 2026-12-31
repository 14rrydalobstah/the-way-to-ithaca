using Godot;

public partial class BowView : Control
{
    public Texture2D Monster, Sky, Water, Foam;
    public int Kind, Range;
    public float Travel, Surge, Brace, Impact, Sink, Wreck, Clock;
    readonly Texture2D prow=GD.Load<Texture2D>("res://Art/Relief/prow.png");
    readonly Texture2D trim=GD.Load<Texture2D>("res://Art/Relief/border.png");
    readonly Texture2D leaf=new AtlasTexture{Atlas=ArtLibrary.Title,Region=ArtLibrary.LaurelRegion,FilterClip=true};
    TextureRect pointer;
    public override void _Ready(){
        Material=new ShaderMaterial{Shader=GD.Load<Shader>("res://Art/Relief/cutout.gdshader")};
        var pigment=new ShaderMaterial{Shader=ArtLibrary.TitleInk};
        pigment.SetShaderParameter("ink_only",true);
        pointer=new TextureRect{Texture=leaf,Material=pigment,MouseFilter=MouseFilterEnum.Ignore,
            ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,Size=new(36,37)};
        AddChild(pointer);
    }
    public override void _Process(double dt){
        Clock+=(float)dt;
        if(Kind==30 && !LegacyRig){
            if(demoTime>=0){
                demoTime+=(float)dt;
                Surge=-.56f*Mathf.Sin(Mathf.Pi*Mathf.Clamp((demoTime-LegionRig.Contact)/.28f,0,1));
                if(demoTime>LegionRig.Duration)demoTime=-1;
            }
            UpdateLegion();
        }
        QueueRedraw();
    }
    void Deck(float z,float bob){
        float deckY=Kind==30 && !LegacyRig?380:315;
        DrawSetTransform(new(550,deckY+6*z+bob+Surge*12-Brace*8+Wreck*115),.009f*Mathf.Sin(Clock*2)+Wreck*.4f,Vector2.One);
        DrawTextureRect(prow,new(-615,-405,1230,810),false);
        DrawSetTransform(Vector2.Zero);
    }
    public override void _Draw(){
        float z=Mathf.Clamp(Range+Travel,0,4),near=1-z/4, bob=Mathf.Sin(Clock*1.9f);
        if(Kind==30 && !LegacyRig){
            Deck(z,bob*2);
            Sounding(z);
            return;
        }
        DrawTextureRect(Sky,new(-820,0,2000,389),false);
        // Keep the full viewport covered even when recoil drives Surge below zero.
        float oceanW=Mathf.Max(1124,1140+160*Surge), oceanH=Mathf.Max(300,304+32*Surge);
        float oceanX=(1100-oceanW)/2+9*bob;
        DrawTextureRect(Water,new(oceanX,381,oceanW,oceanH),false);
        bool maw=Kind==8;
        float h=(maw?268+215*near*near:258+115*near)*(1+.012f*bob+.07f*Surge-.045f*Brace);
        float w=maw?h*2.95f:h*Monster.GetWidth()/Monster.GetHeight();
        float foot=409+80*near*near+3*bob+Sink*180-12*Brace;
        if(!maw)foot=Mathf.Max(foot,136+h);
        if(Kind==28){
            h=(302+144*near)*(1+.029f*bob+.11f*Surge);
            w=h*3;
            foot=109+h+Sink*185+8*bob;
        }else if(Kind==29 || Kind==12){
            foot-=12+9*Mathf.Sin(Clock*1.65f);
        }
        var r=new Rect2(550-w/2,foot-h,w,h);
        var tint=new Color(1,1-Impact*.68f,1-Impact*.68f,1-Sink);
        if(Kind==30)Warrior(h,foot,tint,false);
        else DrawTextureRect(Monster,r,false,tint);
        DrawTextureRect(Foam,new(oceanX,381+oceanH*3/248,oceanW,oceanH*245/248),false);
        Deck(z,bob*2);
        if(Kind==30)Warrior(h,foot,tint,true);
        Sounding(z);
    }
    void Sounding(float z){
        var gold=new Color("ffcb83");
        DrawSetTransform(new(1050,157),Mathf.Pi/2,Vector2.One);
        DrawTextureRectRegion(trim,new(-10,-5,224,10),new(0,0,784,35));
        DrawSetTransform(Vector2.Zero);
        void Caption(string t,int x,int y,int size,Color tone){
            var pos=new Vector2(x-40,y);
            DrawStringOutline(ThemeDB.FallbackFont,pos,t,HorizontalAlignment.Center,80,size,6,Colors.Black);
            DrawString(ThemeDB.FallbackFont,pos,t,HorizontalAlignment.Center,80,size,tone);
        }
        for(int i=0;i<5;i++)Caption(i.ToString(),1071,367-i*51,18,Mathf.Abs(z-i)<.5f?Colors.White:gold);
        Caption("远海",1050,137,14,gold);
        Caption("贴船",1050,402,14,gold);
        pointer.Position=new(1007,343-51*z);
    }
}
