using Godot;

public partial class BowView
{
    public float Swing;
    public const float Contact=.54f;
    // The old joint study is available only in its dedicated developer replay.
    public readonly bool LegacyRig=System.Array.IndexOf(OS.GetCmdlineUserArgs(),"--sword-review")>=0;
    Texture2D warrior,husk;

    void Warrior(float height,float foot,Color tint,bool foreground)
    {
        warrior??=GD.Load<Texture2D>("res://Art/Relief/warrior.png");
        husk??=GD.Load<Texture2D>("res://Art/Relief/husk.png");
        // Pose the shoulder, elbow and wrist in atlas pixels, then project to battle space.
        float Curve(float start,float end)=>Mathf.SmoothStep(start,end,Swing);
        float Pose(float delay,float rest,float lift,float strike,float follow){
            float a=Curve(delay,.31f+delay);
            float b=Curve(.32f+delay,Contact+delay-.055f);
            float c=Curve(Contact+delay-.055f,.64f+delay);
            float d=Curve(.68f+delay,1.06f+delay);
            return rest+(lift-rest)*a+(strike-lift)*b+(follow-strike)*c+(rest-follow)*d;
        }
        float lunge=Curve(.34f,.54f)-Curve(.63f,1.08f);
        float breath=Mathf.Sin(Clock*1.9f);
        float scale=height/970f;
        float lean=.045f*Impact+Pose(0,0,.075f,-.095f,-.08f);
        var root=new Vector2(502,foot-10);
        Vector2 World(Vector2 point)=>root+(point-new Vector2(418,970)).Rotated(lean)*scale;
        void Piece(Rect2 src,Vector2 pivot,Vector2 joint,float angle,float factor){
            DrawSetTransform(joint,angle,Vector2.One*scale*factor);
            DrawTextureRectRegion(warrior,new Rect2(src.Position-pivot,src.Size),src,tint);
        }
        if(!foreground){
            var clay=new Color(.83f,.83f,.83f)*tint;
            float drag=.062f*Mathf.Sin(Clock*1.6f)+Pose(.09f,0,-.09f,.19f,.11f);
            DrawSetTransform(World(new(484,331)),lean+drag,scale*new Vector2(1.95f,1.27f));
            DrawTextureRectRegion(husk,new(-285,-69,566,673),new(970,0,566,673),clay);
            DrawSetTransform(root,lean,Vector2.One*scale);
            DrawTextureRectRegion(husk,new(-418,-970,965,1024),new(0,0,965,1024),clay);
        }
        var shoulder=World(new(135,384));
        float upper=Pose(.01f,0,.29f,-.38f,-.31f)+.022f*breath;
        float lower=Pose(.035f,1.29f,-1.85f,-.23f,.18f)+.036f*breath;
        float blade=Pose(.055f,.13f,-.54f,.18f,.52f)+.045f*breath;
        var elbow=shoulder+new Vector2(-198,270).Rotated(upper)*scale*.88f;
        var wrist=elbow+new Vector2(286,22).Rotated(lower)*scale*.84f;
        if(!foreground){
            Piece(new(1024,0,512,475),new(1290,150),shoulder,upper,.88f);
            float swing=.11f*Mathf.Sin(Clock*2.4f)+Pose(.10f,0,.34f,-.44f,.23f);
            DrawSetTransform(shoulder+new Vector2(-84,64).Rotated(upper)*scale,swing,Vector2.One*scale*.81f);
            DrawTextureRectRegion(husk,new(-118,-14,236,300),new(1110,680,236,300),tint);

        }
        if(foreground==(Swing>=.435f && Swing<.84f)){
            Piece(new(1024,490,420,200),new(1076,583),elbow,lower,.84f);
            Piece(new(867,750,669,238),new(912,842),wrist,blade,.95f+.48f*lunge);
        }
        DrawSetTransform(Vector2.Zero);
    }
}



