using Godot;

public partial class DieFace : Control
{
    public int Value;
    public override void _Draw()=>Paint(this,Size/2,Size.X,Value,0);
    public static void Paint(Control c,Vector2 center,float width,int n,float angle){
        Color ink=new("142532");
        if(n==0||n>6){
            c.DrawString(ThemeDB.FallbackFont,center+new Vector2(-width/2,width*.16f),n==0?"–":n.ToString(),HorizontalAlignment.Center,width,(int)(width*.45f),ink);
            return;
        }
        void Dot(int x,int y)=>c.DrawCircle(center+new Vector2(x,y).Rotated(angle)*width*.239f,width*.068f,n==1?new Color("af422d"):ink,true,-1,true);
        if(n%2==1)Dot(0,0);
        if(n>=2){Dot(-1,-1);Dot(1,1);}
        if(n>=4){Dot(-1,1);Dot(1,-1);}
        if(n==6){Dot(-1,0);Dot(1,0);}
    }
}
