using Godot;

public partial class CombatCue
{
    public int Foe;
    public bool ThrowStone;
    bool MythicAttack(Vector2 end,float t){
        var start=Bow!=null?new Vector2(550,245):target+new Vector2(-58,-32);
        var p=start.Lerp(end,t);
        var ink=new Color("100f15");
        var copper=new Color("ee9754");
        switch(Foe){
            case 8:
                for(int j=0;j<5;j++){
                    float a=j*Mathf.Tau/5+t*5;
                    DrawArc(p,55-33*t,a,a+.96f,20,Blue,4,true);
                    DrawArc(p,44-33*t,a+.2f,a+.88f,20,Gold,2,true);
                }
                return true;
            case 13: case 26:
                for(int j=-1;j<=1;j+=2){
                    var path=new Vector2[25];
                    for(int n=0;n<25;n++){
                        float f=n/24f*t;
                        path[n]=start.Lerp(end,f)+Vector2.Down*j*(12+Mathf.Sin(f*Mathf.Tau)*28);
                    }
                    DrawPolyline(path,copper,10,true);
                    DrawPolyline(path,ink,7,true);
                    DrawArc(path[^1],7,1.6f,4.7f,15,Gold,3,true);
                }
                return true;
            case 19:
                for(int j=-1;j<=1;j+=2)
                    for(int n=-3;n<=3;n++){
                        var root=p+new Vector2(n*14,j*(60-36*t-n*n));
                        DrawColoredPolygon(new[]{root+Vector2.Left*6,root+Vector2.Right*6,root-Vector2.Down*j*20},Gold);
                    }
                return true;
            case 27 when ThrowStone:
                var stone=start+new Vector2(98,-30);
                p=stone.Lerp(end,t)+Vector2.Up*120*t*(1-t);
                DrawSetTransform(p,-4*t,Vector2.One);
                Vector2[] outline={new(-21,-5),new(-9,-17),new(12,-15),new(22,1),new(11,15),new(-14,13),new(-21,-5)};
                DrawColoredPolygon(outline[..^1],ink);
                DrawPolyline(outline,copper,2,true);
                DrawPolyline(new Vector2[]{new(-9,-17),new(1,-5),new(-4,1),new(11,15)},copper,2,true);
                DrawSetTransform(Vector2.Zero);
                return true;
            case 28: case 12:
                for(int i=0;i<(Foe==12?5:3);i++){
                    float r=9+31*t+8*i;
                    DrawArc(p,r,2.28f,4.0f,32,Foe==12?Gold:i==1?Gold:Blue,2,true);
                }
                return true;
            case 29:
                for(int i=-1;i<=1;i++){
                    var edge=p+new Vector2(i*10,i*14);
                    DrawArc(edge,7,1.57f,6.1f,20,Gold,2,true);
                    DrawLine(edge+new Vector2(0,7),edge+new Vector2(56,7),Gold,2,true);
                }
                return true;
            case 31:
                for(int i=0;i<7;i++){
                    var u=Vector2.Right.Rotated(t*3+i*Mathf.Tau/7);
                    var v=u.Orthogonal()*5;
                    DrawColoredPolygon(new[]{p,p+u*12+v,p+u*25,p+u*12-v},i%2==0?Gold:copper);
                }
                return true;
            case 27: case 30:
                DrawArc(p,36,2.2f,4.1f,30,copper,7,true);
                DrawArc(p,42,2.45f,3.85f,20,Gold,2,true);
                return true;
            default:return false;
        }
    }
}
