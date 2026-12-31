using Godot;
public partial class RollTray : Control
{
    public int[] Values;
    public bool Sailing;
    float elapsed;
    bool started;
    public override void _GuiInput(InputEvent e){
        if(e is InputEventMouseButton{Pressed:true,ButtonIndex:MouseButton.Left}){
            AcceptEvent();elapsed=Mathf.Max(elapsed,.87f);
        }
    }
    public override void _Process(double delta){
        if(!started){started=true;return;}
        elapsed+=(float)delta;
        if(elapsed>=1.04f){QueueFree();return;}
        Modulate=new Color(1,1,1,Mathf.Clamp((1.04f-elapsed)/.14f,0,1));
        QueueRedraw();
    }
    void Caption(string text,int y,int size,Color color)=>DrawString(ThemeDB.FallbackFont,new(0,y),text,HorizontalAlignment.Center,1100,size,color);
    public override void _Draw(){
        DrawRect(new Rect2(Vector2.Zero,Size),new Color("061521"));
        var dim=new Color("ba995642");
        for(int i=0;i<3;i++)DrawArc(new(550,339),211+i*7,0,Mathf.Tau,144,dim,1,true);
        for(int i=0;i<64;i++){
            var d=Vector2.Right.Rotated(Mathf.Tau*i/64);
            DrawLine(new Vector2(550,339)+d*225,new Vector2(550,339)+d*(i%8==0?246:231),dim,1.4f,true);
        }
        Color gold=new("ffce83");
        Caption(Sailing?"风 向 已 定    /    航 行 骰":"命 运 之 骰",90,24,gold);
        Caption(elapsed<.78f?"点击可跳过":Sailing?"可航行 "+Values[0]+" 格":"分配骰子，选择战技",474,18,gold);
        float w=Mathf.Min(Sailing?112:81,575f/Values.Length);
        for(int i=0;i<Values.Length;i++){
            float t=Mathf.Clamp((elapsed-.018f*i)/.63f,0,1),u=1-t;
            float z=4*Mathf.Pi*u*u*(i%2==0?1:-1);
            float tilt=u*8.9f;
            var p=new Vector2(550+(i-(Values.Length-1)*.5f)*w*1.81f+u*u*42,349-110*u*u-28*u*Mathf.Abs(Mathf.Sin(10*t)));
            DrawCircle(new(p.X,355+w*.5f),w*.45f,new Color("00000060"));
            var basis=Basis.FromEuler(new Vector3(tilt,u*5,z));
            for(int axis=0;axis<3;axis++){
                var normal=basis[axis];if(Mathf.Abs(normal.Z)<.001f)continue;
                var a=basis[(axis+1)%3];var b=basis[(axis+2)%3];
                Vector2 Project(float x,float y){
                    var v=normal*Mathf.Sign(normal.Z)+a*x+b*y;
                    return p+new Vector2(v.X,v.Y)*w*.5f;
                }
                Vector2[] corners={Project(-1,-1),Project(1,-1),Project(1,1),Project(-1,1)};
                DrawColoredPolygon(corners,new Color("ffe7b9").Darkened(.43f*(1-Mathf.Abs(normal.Z))));
                for(int j=0;j<4;j++)DrawLine(corners[j],corners[(j+1)%4],new Color("be8e52"),2,true);
                int face=axis==2&&normal.Z>0?Values[i]:1+(axis*2+i+(normal.Z<0?1:0))%6;
                if(face>6){
                    if(normal.Z>.85f)DieFace.Paint(this,p,w,face,0);
                    continue;
                }
                void Dot(int x,int y)=>DrawCircle(Project(x*.49f,y*.49f),w*.066f*Mathf.Sqrt(Mathf.Abs(normal.Z)),face==1?new Color("b74936"):new Color("142532"),true,-1,true);
                if(face%2!=0)Dot(0,0);
                if(face>=2){Dot(-1,-1);Dot(1,1);}
                if(face>=4){Dot(-1,1);Dot(1,-1);}
                if(face==6){Dot(-1,0);Dot(1,0);}
            }
        }
    }
}
