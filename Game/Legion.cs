using Godot;

public partial class BowView
{
    TextureRect legionSea,legionSurf;
    LegionRig legion;
    Sprite2D spray,wash;
    float demoTime=-1;
    float priorStroke,priorDepth,priorX,sprayTime=-1,sprayX;
    bool rising;
    public bool BladeSplash=>spray.Visible && !rising;
    public bool BladeLift=>spray.Visible && rising;
    public void StopPreview(){
        if(demoTime<0)return;
        demoTime=-1;
        Surge=0;
        UpdateLegion();
    }
    public void PreviewCut(){
        if(legion!=null && demoTime<0)demoTime=0;
    }
    public void SetLegionStage(){
        // These layers sit behind the deck and the distance gauge, in tree order.
        TextureRect Layer(Texture2D texture,Rect2 rect,string shader){
            var layer=new TextureRect{
                ShowBehindParent=true,MouseFilter=MouseFilterEnum.Ignore,
                ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,
                Texture=texture,Position=rect.Position,Size=rect.Size,
                Material=new ShaderMaterial{Shader=GD.Load<Shader>("res://Art/"+shader+".gdshader")}
            };
            AddChild(layer);
            return layer;
        }
        var sky=Layer(Sky,new(0,0,1100,384),"Relief/legion_sky");
        sky.FlipH=true;
        legionSea=Layer(Water,new(-20,381,1140,304),"reduction");
        legion=new LegionRig{ShowBehindParent=true};
        AddChild(legion);
        legion.Assemble(Monster,GD.Load<Texture2D>("res://Art/Relief/legion_mantle.png"));
        legionSurf=Layer(Water,new(),"Relief/legion_surf");
        var mist=GD.Load<Texture2D>("res://Art/Relief/blade_spray.png");
        Sprite2D Spray(){
            var puff=new Sprite2D{Texture=mist,Hframes=3,Vframes=2,ShowBehindParent=true,
                Material=legionSea.Material,Visible=false};
            AddChild(puff);
            return puff;
        }
        wash=Spray();
        spray=Spray();
        UpdateLegion();
    }
    void UpdateLegion(){
        float near=1-Mathf.Clamp(Range+Travel,0,4)/4;
        float h=341+73*near, w=h*Monster.GetWidth()/Monster.GetHeight();
        float waterline=436+54*near;
        legion.Scale=Vector2.One*h/Monster.GetHeight();
        legion.Position=new(548-w/2,waterline-h*.90f+Sink*180);
        legion.Modulate=new Color(.89f,.94f*(1-Impact*.68f),1-Impact*.68f,1-Sink);
        float stroke=demoTime>=0?demoTime:Swing;
        legion.Pose(Clock,stroke,Impact,Sink);
        UpdateSpray(stroke,waterline,near);
        float oceanW=Mathf.Max(1124,1140+160*Surge);
        legionSea.Size=new(oceanW,Mathf.Max(300,304+32*Surge));
        legionSea.Position=new((1100-oceanW)/2+9*Mathf.Sin(Clock*1.9f),381);
        legionSurf.Size=legionSea.Size;
        legionSurf.Position=legionSea.Position;
        ((ShaderMaterial)legionSurf.Material).SetShaderParameter("waterline",
            (waterline-legionSea.Position.Y)/legionSea.Size.Y);
    }

    void UpdateSpray(float stroke,float waterline,float near){
        var hand=legion.Transform*legion.Grip;
        var tip=legion.Transform*legion.Tip;
        float level=waterline-10;
        float fraction=Mathf.Clamp((level-hand.Y)/Mathf.Max(1,tip.Y-hand.Y),0,1);
        var edge=hand.Lerp(tip,fraction);
        float depth=Mathf.SmoothStep(-6,14,tip.Y-level);
        wash.Visible=depth>0 && hand.Y<level;
        wash.Position=new(edge.X,level);
        wash.Frame=0;wash.Offset=new(0,-181);
        wash.Scale=Vector2.One*(.24f+.04f*near);
        wash.Modulate=new Color(1,1,1,.67f*depth*(1-Sink));
        // Recover the crossing between rendered frames even on a slow device.
        float signedDepth=tip.Y-level;
        if(stroke<=0 || stroke<priorStroke)sprayTime=-1;
        else if(stroke<.90f && (priorDepth<0)!=(signedDepth<0)){
            float blend=priorDepth/(priorDepth-signedDepth);
            sprayX=Mathf.Lerp(priorX,tip.X,blend);
            sprayTime=Mathf.Lerp(priorStroke,stroke,blend);
            rising=signedDepth<0;
        }
        priorStroke=stroke;priorX=tip.X;priorDepth=signedDepth;
        float age=(stroke-sprayTime)/(rising?.31f:.46f);
        spray.Visible=sprayTime>=0 && age>=0 && age<1;
        if(!spray.Visible)return;
        int frame=rising?(int)(age*6):1+(int)(age*5);
        spray.Frame=frame;
        spray.FlipH=rising;
        spray.Offset=new Vector2(frame switch{2=>56,3=>124,4=>92,_=>0}*(rising?-1:1),frame<3?-181:-159);
        float size=(rising?.16f:.34f)*(.9f+.18f*near);
        spray.Scale=Vector2.One*size;
        spray.Position=new Vector2(sprayX,level);
        spray.Modulate=new Color(1,1,1,(rising?.7f:.95f)*(1-Mathf.SmoothStep(.77f,1,age)));
    }
}
