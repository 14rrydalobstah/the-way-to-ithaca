using Godot;
using System.Text.Json.Nodes;

public partial class CombatCue : Control
{
    public BowView Bow;
    bool pull;
    public JsonObject Data;
    public Sprite2D Ship, Beast;
    public int MaxHp, Before, Health;
    public System.Action Done;
    public System.Action<float> Strike;
    Vector2 home, target;
    public BattleSounds Sound;
    float elapsed, duration;
    bool sword,eelAttack,biteAttack;
    public System.Func<float,bool,Vector2> EelPose;
    Vector2 mouth;
    Texture2D bolt;
    float contact=.23f;
    bool dead,lost,heavy,attack;
    int hp,enemy,armor,shield,block,step;
    string effect;
    static readonly Color Gold=new("ffd491"), Blue=new("81f4ed"), Red=new("ff9777");

    public override void _Ready(){
        home=Ship.Position;target=Beast.Position;
        dead=(bool)Data["dead"];lost=(bool)Data["lost"];heavy=(bool)Data["heavy"];
        attack=(bool)Data["attack"];effect=(string)Data["effect"];
        hp=(int)Data["hp"];enemy=(int)Data["enemy"];armor=(int)Data["armor"];
        shield=(int)Data["shield"];block=(int)Data["block"];step=(int)Data["step"];
        eelAttack=attack && EelPose!=null;
        biteAttack=eelAttack && Foe==4;
        pull=Bow!=null && Foe==8 && (bool?)Data["enemyTurn"]==true && step<0;
        if(eelAttack){
            contact=biteAttack?.51f:.72f;duration=lost?1.52f:1.16f;
            if(!biteAttack)bolt=GD.Load<Texture2D>("res://Art/Relief/eel_parts.png");
        }else duration=dead||lost?1.08f:attack||enemy!=0||hp!=0?.64f:.38f;
        if(Bow!=null){
            sword=Foe==30 && attack;
            if(sword){
                if(!Bow.LegacyRig)ProcessPriority=-1;
                contact=Bow.LegacyRig?BowView.Contact:LegionRig.Contact;
                duration=Bow.LegacyRig?(lost?1.45f:1.15f):LegionRig.Duration;
            }
            if(pull)duration=Mathf.Max(duration,1.04f);
            else if(step!=0)duration=Mathf.Max(duration,.61f);
        }
    }
    public override void _GuiInput(InputEvent e){
        if(e is InputEventMouseButton{Pressed:true,ButtonIndex:MouseButton.Left}){
            AcceptEvent();
            if(elapsed>.14f)elapsed=elapsed<contact?contact-.001f:duration;
        }
    }
    public override void _Process(double delta){
        float prior=elapsed;
        elapsed+=(float)delta;
        if(prior<contact&&elapsed>=contact){
            if(block>0||shield>0)Sound.Hit(true);
            else if(enemy<0||armor<0||hp<0)Sound.Hit(false);
        }
        if(elapsed>=duration){
            SetProcess(false);
            if(Bow!=null)Bow.Swing=0;
            Ship.Position=home;Beast.Position=target+new Vector2(step*92,0);
            Ship.Modulate=Beast.Modulate=Colors.White;
            Ship.Rotation=0;Strike?.Invoke(0);
            Done();return;
        }
        float wind=Mathf.Sin(Mathf.Pi*Mathf.Clamp(elapsed/.43f,0,1));
        float impact=Mathf.Clamp((elapsed-contact)/.28f,0,1);
        float recoil=Mathf.Sin(impact*Mathf.Pi);
        float sink=Mathf.SmoothStep(.39f,1.04f,elapsed);
        float move=Mathf.SmoothStep(0,duration,elapsed);
        if(Bow!=null){
            float t=elapsed/duration;
            Bow.Travel=step*Mathf.SmoothStep(pull?.29f:0,.92f,t);
            Bow.Brace=pull?Mathf.SmoothStep(0,.29f,t)-Mathf.SmoothStep(.29f,.55f,t):0;
            Bow.Surge=pull?Mathf.SmoothStep(.28f,.55f,t)-Mathf.SmoothStep(.55f,1,t):step!=0?.48f*Mathf.Sin(move*Mathf.Pi):attack?wind*.55f:0;
            Bow.Impact=enemy<0?recoil:0;
            Bow.Sink=dead?sink:0;Bow.Wreck=lost?sink:0;
            if(sword){
                Bow.Swing=elapsed;
                Bow.Surge=-.56f*recoil;
                Bow.Wreck=lost?Mathf.SmoothStep(contact,1.41f,elapsed):0;
            }
            QueueRedraw();return;
        }
        Beast.Position=target+new Vector2(step*92*move+(enemy<0||armor<0?recoil*22:0)-(attack?wind*42:0),dead?122*sink:0);
        Ship.Position=home+new Vector2((effect=="slash"?wind*22:0)-(hp<0?recoil*14:0),lost?130*sink:0);
        if(eelAttack){
            float bite=biteAttack?Mathf.SmoothStep(.29f,.48f,elapsed)-Mathf.SmoothStep(.57f,.98f,elapsed):0;
            Beast.Position=target+new Vector2(step*92*move-109*bite,28*bite);
            var origin=EelPose(elapsed,biteAttack);
            if(elapsed<.46f || mouth==Vector2.Zero)mouth=GetGlobalTransform().AffineInverse()*origin;
            sink=Mathf.SmoothStep(contact,1.48f,elapsed);
            Ship.Position=home+new Vector2(-14*recoil,lost?130*sink:0);
        }else if(attack && !dead)Strike?.Invoke(wind);
        if(dead)Beast.Rotation=.87f*sink;
        if(lost)Ship.Rotation=-.51f*sink;
        Beast.Modulate=new Color(1,1-recoil*(enemy<0?.7f:0),1-recoil*(enemy<0?.7f:0),dead?1-sink:1);
        Ship.Modulate=new Color(1,1-recoil*(hp<0?.6f:0),1-recoil*(hp<0?.6f:0),lost?1-sink:1);
        QueueRedraw();
    }
    void FloatText(string text,Vector2 p,Color color){
        var at=p+new Vector2(-75,-55*(elapsed-contact));
        DrawStringOutline(ThemeDB.FallbackFont,at,text,HorizontalAlignment.Center,150,25,6,Colors.Black);
        DrawString(ThemeDB.FallbackFont,at,text,HorizontalAlignment.Center,150,25,color);
    }
    public override void _Draw(){
        float t=Mathf.Clamp(elapsed/contact,0,1);
        var a=home+new Vector2(122,-9);
        var b=target+new Vector2(-55,-15);
        if(Bow!=null){a=new(550,376);b=new(550,255);}
        if(t<1){
            if(sword)return;
            if(eelAttack){
                if(biteAttack || elapsed<.35f)return;
                float f=Mathf.Clamp((elapsed-.46f)/(contact-.46f),0,1);
                var pos=mouth.Lerp(a,f);
                float size=.22f*Mathf.SmoothStep(.35f,.49f,elapsed);
                DrawSetTransform(pos,(mouth-a).Angle(),Vector2.One*size);
                DrawTextureRectRegion(bolt,new(-377+320*f,-160,758,330),new(778,640,758,330));
                DrawSetTransform(Vector2.Zero);
                return;
            }
            if((attack&&!pull)||effect=="arrow"&&(enemy<0||armor<0)){
                if(attack && !pull && MythicAttack(a,t))return;
                var from=attack?b:a;var to=attack?a:b;
                var tip=from.Lerp(to,t)+Vector2.Up*155*t*(1-t);
                var d=(to-from+Vector2.Up*155*(1-2*t)).Normalized();
                var n=d.Orthogonal()*5;
                var color=attack?Red:Gold;
                DrawLine(tip-d*42,tip,color,3,true);
                DrawColoredPolygon(new[]{tip+d*4,tip-d*10+n,tip-d*10-n},color);
            }
            if(effect=="slash"&&(enemy<0||armor<0))DrawArc(b,64,-2.6f,-2.6f+t*4,32,Gold,heavy?11:5,true);
            if(shield>0)DrawArc(Bow!=null?a:home+new Vector2(67,0),115,-1.3f,1.3f,40,Blue,5,true);
            return;
        }
        float progress=Mathf.SmoothStep(contact,Mathf.Min(contact+.23f,duration),elapsed);
        void Bar(int x,int before,int change,int max,Color tint){
            if(change==0)return;
            float old=216f*before/max;
            float current=216f*(before+change*progress)/max;
            DrawRect(new Rect2(x,82,216,6),new Color("385665"));
            DrawRect(new Rect2(x,82,old,6),Gold);
            DrawRect(new Rect2(x,82,current,6),tint);
        }
        Bar(796,Before,enemy,MaxHp,new Color("ee8863"));
        Bar(88,Health,hp,48,new Color("ce7748"));
        if(enemy!=0)FloatText(enemy>0?"恢复 +"+enemy:enemy.ToString(),b,enemy>0?Blue:heavy?Gold:Red);
        if(armor!=0)FloatText(armor>0?"岩甲 +"+armor:"削甲 "+(-armor),b+Vector2.Down*34,Gold);
        if(hp!=0)FloatText(hp>0?"+"+hp:hp.ToString(),a,hp>0?Blue:Red);
        if(block>0||shield>0)FloatText(block>0?"挡下 "+block:"护盾 +"+shield,a+Vector2.Down*34,Blue);
    }
}
