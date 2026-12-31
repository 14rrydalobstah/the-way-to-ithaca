using Godot;

// Every joint and UV lives in the approved 1536x1024 painting. The contours
// clip the source pixels only; each plate is rigid and turns around its joint.
public partial class LegionRig : Node2D
{
    public const float Contact=.69f, Duration=1.48f;
    public Vector2 Grip {get; private set;}
    public Vector2 Tip {get; private set;}
    Node2D torso,head,shoulder,upper,forearm,fist;
    static readonly Vector2 Hip=new(783,845),Neck=new(863,342),Cap=new(386,304);
    static readonly Vector2 Arm=new(230,365),Elbow=new(141,480),Wrist=new(100,679);
    static readonly Vector2 BladeEnd=new(618,1018);

    public void Assemble(Texture2D approved,Texture2D mantle){
        var finish=new ShaderMaterial{Shader=GD.Load<Shader>("res://Art/reduction.gdshader")};
        torso=new Node2D{Name="Torso",Position=Hip};
        AddChild(torso);
        Polygon2D Part(string name,Texture2D source,Vector2 pivot,params Vector2[] uv){
            var vertices=new Vector2[uv.Length];
            for(int i=0;i<uv.Length;i++)vertices[i]=uv[i]-pivot;
            var piece=new Polygon2D{Name=name,Texture=source,Material=finish,TextureFilter=TextureFilterEnum.Linear,
                Polygon=vertices,UV=uv,Position=pivot-Hip};
            torso.AddChild(piece);
            return piece;
        }
        // A clean backing restores the cloth originally occluded by the blade.
        Part("Mantle",mantle,Hip,new(0,367),new(128,361),new(317,315),new(578,273),
            new(655,295),new(655,1024),new(0,1024));
        Part("CuirassAndStandard",approved,Hip,new(495,208),new(762,242),new(790,298),
            new(850,343),new(898,321),new(988,291),new(1055,303),new(1168,294),
            new(1310,0),new(1536,0),new(1536,1024),new(626,1024),new(623,863),
            new(505,830),new(384,767),new(318,745),new(259,703),new(275,386),new(442,299));
        head=Part("Helmet",approved,Neck,new(741,0),new(1260,0),new(1260,156),
            new(1205,228),new(1141,299),new(929,308),new(900,317),new(884,361),
            new(848,363),new(812,351),new(776,310),new(767,282),new(742,243));
        upper=Part("UpperArm",approved,Arm,new(99,425),new(162,374),new(190,348),
            new(255,359),new(278,386),new(246,433),new(231,485),new(211,514),
            new(167,541),new(125,549),new(92,534),new(72,504),new(69,470));
        shoulder=Part("Pauldron",approved,Cap,new(50,65),new(560,41),new(625,235),
            new(600,251),new(540,257),new(493,286),new(462,317),new(427,330),
            new(403,356),new(393,402),new(351,399),new(320,370),new(282,421),
            new(263,425),new(237,398),new(202,377),new(145,385),new(129,395),
            new(97,445),new(48,446));
        forearm=Part("Bracer",approved,Elbow,new(49,510),new(82,474),new(105,446),
            new(141,439),new(188,467),new(209,500),new(205,547),new(180,568),
            new(147,624),new(149,655),new(174,696),new(105,727),new(55,714),
            new(28,704),new(32,667),new(30,614));
        // The fingers and hilt stay on one plate. The edge follows the holes
        // in the broken blade so the cape never rides along with the sword.
        fist=Part("FistAndBlade",approved,Wrist,new(0,645),new(35,665),new(90,639),
            new(132,649),new(164,682),new(181,714),new(182,741),new(291,792),
            new(382,838),new(433,866),new(503,910),new(554,949),new(619,1019),
            new(559,997),new(504,969),new(451,941),new(418,928),new(399,955),
            new(367,937),new(357,954),new(380,982),new(394,1011),new(360,995),
            new(302,954),new(233,896),new(230,883),new(211,877),new(175,854),
            new(168,818),new(159,800),new(151,789),new(132,777),new(120,805),
            new(0,803));
    }

    public void Pose(float clock,float t,float impact,float sink){
        // Anticipation, raised hold, accelerating cut, follow-through and recovery.
        float PoseKey(float delay,float ready,float high,float hit,float low,float home){
            float Step(float a,float b)=>Mathf.SmoothStep(a+delay,b+delay,t);
            return ready*Step(0,.105f)+(high-ready)*Step(.105f,.44f)+
                (hit-high)*Step(.49f,.685f)+(low-hit)*Step(.685f,.795f)+
                (home-low)*Step(.875f,1.21f)-home*Step(1.21f,1.42f);
        }
        float idle=Mathf.Sin(clock*1.85f);
        float push=Mathf.SmoothStep(.47f,.70f,t)-Mathf.SmoothStep(.82f,1.31f,t);
        torso.Position=Hip+new Vector2(push*28,7*idle+PoseKey(0,8,-13,21,36,-2)-impact*19);
        torso.Rotation=.008f*idle+PoseKey(0,-.012f,.042f,-.048f,-.06f,.009f)+.046f*impact-.17f*sink;
        head.Rotation=.027f*Mathf.Sin(clock*1.85f-.42f)+PoseKey(.025f,.02f,-.095f,.095f,.136f,-.02f)-.13f*impact;
        shoulder.Rotation=.018f*idle+PoseKey(0,-.028f,.19f,-.08f,-.106f,.018f);
        upper.Rotation=.035f*idle+PoseKey(0,-.09f,.76f,-.62f,-.82f,.10f);
        forearm.Rotation=-.065f+.045f*Mathf.Sin(clock*1.85f-.35f)+
            PoseKey(.024f,.08f,-1.21f,-.79f,-.49f,.04f);
        fist.Rotation=-.106f+.042f*Mathf.Sin(clock*1.85f-.80f)+
            PoseKey(.048f,.055f,-1.26f,-.161f,.26f,-.029f);
        forearm.Position=upper.Transform*(Elbow-Arm);
        fist.Position=forearm.Transform*(Wrist-Elbow);
        fist.Scale=Vector2.One*(1+.255f*push);
        var sword=torso.Transform*fist.Transform;
        Grip=sword*Vector2.Zero;
        Tip=sword*(BladeEnd-Wrist);
    }
}
