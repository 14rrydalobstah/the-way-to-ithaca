using Godot;

public partial class Main
{
    Sprite2D neck,jaw;
    void SetupEel(bool enabled){
        if(neck!=null)neck.Visible=enabled;
        if(!enabled)return;
        var sheet=Layer("eel_parts");
        AtlasTexture Cut(Rect2 region)=>new(){Atlas=sheet,Region=region,FilterClip=true};
        beast.Texture=Cut(new(0,0,740,580));
        if(neck!=null)return;
        neck=new Sprite2D{Material=reduction,Texture=Cut(new(790,90,730,370)),Centered=false,Offset=new(-620,-230)};
        jaw=new Sprite2D{Material=reduction,Texture=Cut(new(110,690,560,245)),Centered=false,Offset=new(-465,-80)};
        beast.AddChild(neck);
        neck.AddChild(jaw);
        jaw.Position=new(-322,32);
    }
    Vector2 PoseEel(float t,float clock,bool bite=false){
        float Rise(float a,float b)=>Mathf.SmoothStep(a,b,t);
        float draw=Rise(0,.32f)-Rise(.32f,.46f);
        float thrust=Rise(.32f,.46f)-Rise(.53f,1.04f);
        float open=Rise(.15f,.4f)-(bite?Rise(.45f,.53f):Rise(.5f,.81f));
        float idle=Mathf.Sin(clock*2.3f);
        beast.Scale=new Vector2(.32f,.32f+.005f*idle);
        beast.Rotation=.075f*draw-.04f*thrust;
        neck.Position=new(174, -160+6*idle);
        neck.Scale=Vector2.One*(.84f-.13f*draw+.1f*thrust);
        neck.Rotation=.22f+.035f*idle+.40f*draw-.29f*thrust;
        jaw.Scale=Vector2.One*.55f;
        jaw.Rotation=-.09f-.035f*idle-.91f*open;
        return neck.ToGlobal(new(-477,99));
    }
}
