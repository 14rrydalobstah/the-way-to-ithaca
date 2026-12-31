using Godot;

public partial class Meander : Control
{
    static readonly Vector2[] Tile = {new(0,1),new(9,1),new(9,5),new(3,5),new(3,3),new(7,3)};
    public override void _Draw(){
        var ink=new Color("e68b49");
        DrawRect(new Rect2(Vector2.Zero,Size),new Color("1b1210"));
        if(Size.X<=0 || Size.Y<=0)return;
        int count=Mathf.Max(1,Mathf.RoundToInt(Size.X/25));
        float step=Size.X/count;
        for(int i=0;i<count;i++){
            Vector2 P(Vector2 a)=>new((i+a.X/10)*step,Size.Y*(1+a.Y)/10f);
            for(int j=1;j<Tile.Length;j++)DrawLine(P(Tile[j-1]),P(Tile[j]),ink,Size.Y*.11f);
            DrawLine(P(new(1,3)),P(new(1,7)),ink,Size.Y*.11f);
            DrawLine(P(new(1,7)),P(new(10,7)),ink,Size.Y*.11f);
            DrawLine(P(new(10,7)),P(new(10,1)),ink,Size.Y*.11f);
        }
    }
}
