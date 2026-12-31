using Godot;
public partial class MourningVeil : Node2D
{
    public override void _Draw(){
        var ink=new Color("080506");
        var gold=new Color("ecc47d");
        for(int i=0;i<=22;i++){
            float u=i/22f;
            var a=new Vector2(-23,Mathf.Lerp(-18,30,u));
            var b=new Vector2(258,235);
            var line=new Vector2[33];
            for(int j=0;j<=32;j++)
                line[j]=a.BezierInterpolate(new(95,52*u),new(-30+80*u,216),b,j/32f);
            DrawPolyline(line,ink,6,true);
        }
        foreach(float u in new[]{0f,.64f,1f}){
            var line=new Vector2[33];
            for(int j=0;j<=32;j++)
                line[j]=new Vector2(-23,Mathf.Lerp(-18,30,u)).BezierInterpolate(new(95,52*u),new(-30+80*u,216),new(258,235),j/32f);
            DrawPolyline(line,gold,3,true);
        }
    }
}
