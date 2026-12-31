using Godot;

public partial class Main
{
    enum Form { Ram, Wreck, Temple, Eel, Eye, Scythes, Arm, Mourner, Ruler }
    int ruler=-1;
    static readonly Rect2[] Faces={new(100,84,176,176),new(625,69,179,179),new(1150,64,166,166),new(133,573,180,180),new(636,538,214,214),new(1160,595,171,171),new(138,34,253,253),new(763,172,380,380),new(163,801,276,276),new(648,746,350,350)};
    static readonly Rect2[] Abyss={new(26,18,584,598),new(632,58,614,558),new(7,638,610,570),new(625,685,626,504)};
    static readonly Rect2[] FrontFaces={
        new(158,107,196,196),new(675,48,186,186),new(1170,35,220,220),
        new(159,590,194,194),new(656,570,224,224),new(1180,575,200,200),
        new(208,0,210,210),new(693,70,490,490),new(124,735,380,380),new(713,760,454,454)
    };
    Form currentForm;
    Sprite2D amphora,wreath;
    Polygon2D train;
    Sprite2D Pendant(string name,float x,float y){
        var tex=Layer(name);
        var part=new Sprite2D{Texture=tex,Material=reduction,Position=new(x,y),Offset=new(0,tex.GetHeight()/2f)};
        beast.AddChild(part);
        return part;
    }
    static readonly Rect2[] Pieces={
        new(),new(0,814,617,436),new(18,388,596,423),new(1060,52,460,435),
        new(618,388,624,423),new(623,814,623,436),new(1064,528,448,468),new(32,0,583,387)
    };
    static Texture2D Sheet(Form f)=>f is Form.Eel or Form.Arm?ArtLibrary.SeaParts:ArtLibrary.Omens;
    static AtlasTexture Piece(Form form)=>new(){Atlas=Sheet(form),Region=Pieces[(int)form],FilterClip=true};
    void CastEnemy(string name,int kind){
        int slot=kind switch{>=27 and <=31=>kind-27,12=>5,13=>6,8=>7,26=>8,19=>9,_=>-1};
        var form=slot>=0?Form.Ruler:name switch{
            "噬舟残骸" or "潮汐猎手" or "礁湾幼兽" or "巨颚"=>Form.Wreck,
            "三面沉殿" or "镜鳞巨兽"=>Form.Temple,
            "巨型雷鳗" or "雷脊巨兽"=>Form.Eel,
            "缠桨百手" or "百腕海魔" or "深渊之眼" or "卡律布狄斯"=>Form.Eye,
            "沉海哀悼者" or "缚咒海巫"=>Form.Mourner,
            "双镰悲面"=>Form.Scythes,
            "赤潮水螅"=>Form.Arm,
            _=>Form.Ram
        };
        if(amphora==null){
            train=new Polygon2D{ShowBehindParent=true,Color=new Color("100e11"),
                Polygon=new Vector2[]{new(367,-123),new(411,-81),new(428,-24),new(444,69),new(479,150),new(554,212),new(630,242),new(355,235)}};
            beast.AddChild(train);
            amphora=Pendant("amphora",-342.5f,-1.5f);
            wreath=Pendant("wreath",-266f,-12.5f);
        }
        if(currentForm!=form || ruler!=slot){
            ruler=slot;
            currentForm=form;
            beast.Texture=slot>=0?new AtlasTexture{Atlas=Layer(slot>=6?"abyss":"rulers"),Region=slot>=6?Abyss[slot-6]:new Rect2(slot%3*512,slot/3*512,512,512),FilterClip=true}:form==Form.Ram?ArtLibrary.HornedBeast:form==Form.Mourner?Layer("oracle"):Piece(form);
            beast.Offset=Vector2.Zero;
            train.Visible=amphora.Visible=wreath.Visible=form==Form.Mourner;
            SetupEel(form==Form.Eel);
            IdleEnemy((float)time);
        }
        if(bow!=null && slot>=0){
            if(slot==3){
                bow.Monster=Layer("legion_cutout");
                Portrait(bow.Monster,new Rect2(736,68,302,302),1027);
                return;
            }
            if(slot<6){
                var plate=Layer(slot switch{0=>"drowned",1=>"eclipse_dive",5=>"lament",_=>"omens4"});
                Rect2[] regions={new(0,0,1086,724),new(0,0,2172,724),new(780,0,756,444),new(1086,0,1086,724),new(735,447,801,577),new(0,0,1536,1024)};
                Rect2[] heads={new(446,85,266,266),new(975,105,224,224),new(973,72,256,256),new(1480,61,288,288),new(1020,466,270,270),new(575,70,350,350)};
                bow.Monster=new AtlasTexture{Atlas=plate,Region=regions[slot],FilterClip=true};
                Portrait(plate,heads[slot],1027);
                return;
            }
            if(slot is 6 or 7){
                var art=Layer(slot==6?"scylla":"charybdis");
                bow.Monster=art;
                int crop=(int)(art.GetHeight()*(slot==6?.43f:.95f));
                Portrait(art,new Rect2((art.GetWidth()-crop)/2,0,crop,crop),1027);
                return;
            }
            var sheet=Layer("front_abyss");
            int col=2,cell=slot-6,edge=sheet.GetWidth()/col;
            bow.Monster=new AtlasTexture{Atlas=sheet,Region=new Rect2(cell%col*edge,cell/col*edge,edge,edge),FilterClip=true};
            Portrait(sheet,FrontFaces[slot],1027);
        }
        else if(slot>=0)Portrait(Layer(slot>=6?"abyss":"rulers"),Faces[slot],1027);
        else if(form==Form.Ram)Portrait(beast.Texture,new Rect2(160,72,610,610),1027);
        else if(form==Form.Mourner)Portrait(beast.Texture,new Rect2(385,113,219,219),1027);
        else if(form==Form.Eel)Portrait(Layer("eel_parts"),new Rect2(825,170,304,304),1027);
        else Portrait(Sheet(form),Pieces[(int)form],1027);
    }
    void EnemyStrike(float wind){
        IdleEnemy((float)time);
        float pitch=currentForm switch{Form.Temple=>.05f,Form.Wreck=>.13f,Form.Eel=>.26f,Form.Mourner=>.035f,_=>.12f};
        if(ruler>=0)pitch=ruler switch{6=>.17f,7=>-.24f,8=>.1f,9=>.155f,0=>.19f,1 or 5=>-.075f,2=>.115f,3=>.065f,_=>.09f};
        beast.Rotation-=pitch*wind;
        if(currentForm==Form.Mourner){
            amphora.Rotation+=wind*.25f;
            wreath.Rotation+=wind*.19f;
        }
    }
    void IdleEnemy(float t){
        float speed=currentForm switch{Form.Temple=>1.3f,Form.Wreck=>1.85f,Form.Eel=>3.7f,Form.Scythes=>2.7f,_=>2.15f};
        float wave=Mathf.Sin(speed*t);
        float sway=currentForm switch{Form.Eel=>.105f,Form.Wreck=>.043f,Form.Temple=>.012f,_=>.024f};
        beast.Rotation=sway*wave;
        if(currentForm==Form.Eel){PoseEel(0,t);return;}
        var size=beast.Texture.GetSize();
        float scale=Mathf.Min(310/size.X,178/size.Y);
        beast.Scale=new Vector2(1,1+.019f*wave)*scale;
        if(ruler>=0){
            float pulse=Mathf.Sin(t*(1.25f+ruler*.13f));
            if(ruler>=6){
                scale=Mathf.Min(274/size.X,208/size.Y);
                beast.Scale=new Vector2(1-.012f*pulse,1+.025f*pulse)*scale;
                beast.Offset=new(0,-8/scale);
                beast.Rotation=(ruler==7?.068f:.025f)*pulse;
                return;
            }
            beast.Scale=new Vector2(.413f,.413f+(.003f*pulse));
            beast.Offset=new(0,-19);
            beast.Rotation=(ruler==3?.008f:.026f)*pulse;
            return;
        }
        if(currentForm!=Form.Mourner)return;
        beast.Scale=Vector2.One*.326f;
        beast.Offset=new(0,-36);
        amphora.Rotation=.09f*Mathf.Sin(t*1.62f);
        wreath.Rotation=.12f*Mathf.Sin(t*1.84f+.3f);
    }
}
