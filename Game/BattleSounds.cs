using Godot;

// Short non-musical impact Foley, generated once on startup.
public partial class BattleSounds : AudioStreamPlayer
{
    readonly AudioStreamWav wood=Impact(false), bronze=Impact(true);
    public void Hit(bool guard){
        Stream=guard?bronze:wood;
        VolumeDb=-14;
        Play();
    }
    static AudioStreamWav Impact(bool guard){
        const int rate=22050;
        var bytes=new byte[rate/2];
        var noise=new System.Random(9);
        float low=0;
        for(int i=0;i<bytes.Length/2;i++){
            float t=i/(float)rate;
            float sample=(float)noise.NextDouble()*2-1;
            low+=.14f*(sample-low);
            float transient=sample*Mathf.Exp(-140*t)*.43f;
            float body=guard?
                (.22f*Mathf.Sin(6943*t)+.15f*Mathf.Sin(10234*t)+.18f*sample)*Mathf.Exp(-24*t):
                (low+.49f*Mathf.Sin(770*t/(1+5*t)))*Mathf.Exp(-30*t);
            short pcm=(short)(Mathf.Clamp(body+transient,-1,1)*32000);
            bytes[2*i]=(byte)pcm;bytes[2*i+1]=(byte)(pcm>>8);
        }
        return new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=rate,Data=bytes};
    }
}
