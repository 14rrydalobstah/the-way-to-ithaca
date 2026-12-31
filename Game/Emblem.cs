using Godot;

// Engraved symbols drawn in a shared 64-unit square.
public partial class Emblem : Control
{
    public static readonly string[] MapSymbols={"cross","gift","unknown","moon","gem","blade","helm","axe","temple","danger","crown"};
    public string Motif;
    public Color Pigment;
    public override void _Draw(){
        Paint(this,Vector2.Zero,Size,Motif,Pigment);
    }
    public static void Paint(Control canvas,Vector2 origin,Vector2 size,string motif,Color pigment){
        canvas.DrawSetTransform(origin,0,size/64);
        var c=pigment;
        void Stroke(float x,float y,float u,float v,float w=3)=>canvas.DrawLine(new(x,y),new(u,v),c,w,true);
        void Fill(params Vector2[] p)=>canvas.DrawColoredPolygon(p,c);
        void Ring(float r)=>canvas.DrawCircle(new(32,32),r,c,false,2,true);
        void Arc(float x,float y,float radius,float start,float end,float w=3)=>canvas.DrawArc(new(x,y),radius,start,end,34,c,w,true);
        switch(motif){
            case "cross":Stroke(7,32,57,32,9);Stroke(32,7,32,57,9);break;
            case "unknown":
                Arc(31,19,13,-3.14f,1.5f,6);Stroke(32,30,32,42,6);canvas.DrawCircle(new(32,53),4,c);break;
            case "gem":Fill(new(32,3),new(57,32),new(32,61),new(7,32));break;
            case "danger":Stroke(32,6,32,40,8);canvas.DrawCircle(new(32,53),5,c);break;
            case "crown":
                Fill(new(3,12),new(19,27),new(32,6),new(45,27),new(61,12),new(52,45),new(12,45));
                Stroke(12,52,52,52,5);break;
            case "blade":
                Fill(new(18,39),new(48,9),new(59,5),new(55,16),new(25,46));
                Stroke(9,55,24,40,5); Stroke(11,33,31,53,4);
                canvas.DrawCircle(new(8,56),4,c);break;
            case "bow":
                Arc(14,49,40,-1.65f,.08f,4);Stroke(10,9,9,53,2);Stroke(9,53,54,52,2);
                Stroke(6,57,55,8);Fill(new(58,5),new(45,10),new(53,18));break;
            case "shield":
                Fill(new(32,4),new(55,13),new(51,39),new(44,49),new(32,60),new(20,49),new(13,39),new(9,13));
                canvas.DrawPolyline(new Vector2[]{new(32,10),new(48,17),new(45,37),new(32,52),new(19,37),new(16,17),new(32,10),new(32,52)},new Color("332321"),2,true);break;
            case "wing":
                Fill(new(7,52),new(18,42),new(28,17),new(59,6),new(53,16),new(31,25),new(49,21),new(43,29),new(27,34),new(38,34),new(32,41),new(22,46),new(20,55));
                Stroke(7,59,23,59);break;
            case "axe":
                Stroke(13,56,44,9,6);
                Fill(new(28,5),new(55,24),new(60,21),new(55,37),new(41,45),new(43,32),new(21,17));break;
            case "temple":
                Fill(new(2,20),new(32,4),new(62,20));Stroke(8,24,56,24);
                for(int x=13;x<55;x+=13)Stroke(x,28,x,48,5);
                Stroke(7,52,57,52);Stroke(3,58,61,58);break;
            case "dice":
                canvas.DrawPolyline(new Vector2[]{new(32,3),new(58,17),new(58,46),new(32,61),new(6,46),new(6,17),new(32,3)},c,3,true);
                Stroke(6,17,32,31);Stroke(32,31,58,17);Stroke(32,31,32,61);
                foreach(var p in new Vector2[]{new(32,17),new(14,31),new(23,46),new(41,45),new(46,38),new(51,31)})canvas.DrawCircle(p,3,c);break;
            case "moon":
                Fill(new(36,3),new(24,13),new(21,26),new(27,40),new(43,47),new(58,42),new(49,54),new(33,60),new(17,55),new(6,41),new(6,23),new(16,10));break;
            case "gift":
                for(int j=0;j<8;j++){
                    var d=Vector2.Up.Rotated(j*Mathf.Pi/4);
                    var o=new Vector2(32,32);
                    Fill(o+d*8+d.Orthogonal()*4,o+d*(j%2==0?31:21),o+d*8-d.Orthogonal()*4);
                }
                Ring(7);break;
            case "laurel":
                for(int side=-1;side<=1;side+=2){
                    Vector2 prev=new(32,57);
                    for(int j=0;j<8;j++){
                        float a=j*.29f;
                        var q=new Vector2(32+side*21*Mathf.Sin(a),34+23*Mathf.Cos(a));
                        Stroke(prev.X,prev.Y,q.X,q.Y,1.5f);
                        var leaf=new Vector2(side*10,-5).Rotated(-side*a*.55f);
                        Fill(q,q+leaf*.45f+leaf.Orthogonal()*.23f,q+leaf,q+leaf*.5f-leaf.Orthogonal()*.18f);
                        prev=q;
                    }
                }
                break;
            default:
                Ring(20);Ring(15);Ring(5);
                for(int j=0;j<8;j++){
                    var d=Vector2.Up.Rotated(j*Mathf.Pi/4);
                    canvas.DrawLine(new Vector2(32,32)+d*5,new Vector2(32,32)+d*29,c,3,true);
                }
                break;
        }
        canvas.DrawSetTransform(Vector2.Zero);
    }
}
