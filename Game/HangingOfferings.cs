using Godot;

// Local coordinates on the puppeteer's fingertips. The line lengths differ
// so the offerings can be read against the water even when the wrist turns.
public partial class HangingOfferings : Node2D
{
    public float Swing;
    public override void _Draw(){
        var copper=new Color("ffb653");
        var ink=new Color("160e0a");
        void Chain(Vector2 start,float length,bool anchor){
            DrawSetTransform(start,Swing);
            DrawLine(Vector2.Zero,new(0,length),ink,6,true);
            DrawLine(Vector2.Zero,new(0,length),copper,2,true);
            var end=new Vector2(0,length);
            DrawCircle(end,16,ink,true,-1,true);
            DrawCircle(end,15,copper,false,3,true);
            if(!anchor)return;
            DrawLine(end,end+new Vector2(0,64),copper,7,true);
            DrawLine(end+new Vector2(-19,24),end+new Vector2(19,24),copper,6,true);
            DrawArc(end+new Vector2(0,32),32,.23f,Mathf.Pi-.23f,24,copper,7,true);
        }
        Chain(new(-521,169),99,false);
        Chain(new(-428,185),119,true);
        Chain(new(-347,166),70,false);
    }
}
