using UnityEngine;
using static UnityEngine.Mathf;

// Short original sounds synthesized once, including the eight-note route.
public class Soundscape
{
    const int Rate=22050;
    readonly AudioSource music, interior, effects;
    readonly AudioClip step, ending;
    readonly AudioClip[] notes=new AudioClip[10];
    static AudioClip Sound(string name,float seconds,System.Func<float,float> synth) {
        int n=(int)(seconds*Rate);
        var data=new float[n];
        for(int j=0;j<n;j++)data[j]=synth(j/(float)Rate)*Clamp01(Min(j,n-j)/144f);
        var clip=AudioClip.Create(name,n,1,Rate,false);
        clip.SetData(data,0);
        return clip;
    }
    static float Tone(float t,float f) {
        if(t<0)return 0;
        float u=2*PI*t*f;
        return (Sin(u)+.34f*Sin(u*2.01f)+.16f*Sin(u*4.05f))*Exp(-2.33f*t)*Clamp01(t*160);
    }
    public Soundscape(GameObject go) {
        music=go.AddComponent<AudioSource>();
        effects=go.AddComponent<AudioSource>();
        float a=0,b=0;
        music.clip=Sound("Wind beyond the windows",22,t=>{
            a=Lerp(a,Random.value-.5f,.031f);
            b=Lerp(b,a,.005f);
            float chime=Tone(t-2,587)+Tone(t-3.66f,740)+Tone(t-10.3f,440)+Tone(t-11,293.66f)+Tone(t-16.4f,494);
            float s=t%7.36f;
            float bird=s<.6f?Sin(2*PI*(1814*s+91*s*s)+7*Sin(s*47))*Pow(Max(0,Sin(s*36)),3)*.014f:0;
            return (a-b)*(.29f+.155f*Sin(t*1.1f))+bird+.048f*chime+.015f*(Sin(922*t)+Sin(923*t)+.61f*Sin(1382.3f*t));
        });
        music.loop=true;
        // A quiet room tone. Each note emerges twice through a pair of
        // slightly detuned loudspeakers. Loop endpoints share the same hum.
        interior=go.AddComponent<AudioSource>();
        float hiss=0;
        float[] bells={440,587.33f,493.88f,369.99f,293.66f};
        float[] strikes={1.4f,2.12f,3.58f,5.04f,12.9f};
        interior.clip=Sound("Across the empty hall",19,t=>{
            float line=2*PI*50*t;
            hiss=Lerp(hiss,Random.value-.5f,.15f);
            float bed=.008f*Sin(line*2)+.004f*Sin(line*3)+.024f*hiss;
            float ring=0;
            for(int j=0;j<strikes.Length;j++) {
                float u=t-strikes[j];
                if(u<0||u>5)continue;
                float note=bells[j];
                ring+=Tone(u*.65f,note/.65f)+.45f*Tone((u-.175f)*.47f,note/.469f)
                     +.28f*Tone((u-.416f)*.38f,note/.381f);
            }
            return bed+.054f*ring;
        });
        interior.loop=true;
        interior.volume=0;
        float[] tune={293.66f,369.99f,440,493.88f,587.33f,739.99f,659.25f,587.33f,440,293.66f};
        for(int i=0;i<tune.Length;i++)notes[i]=Sound("Paper "+i,2.41f,t=>.29f*Tone(t,tune[i])+.099f*Tone(t-.31f,tune[i]));
        ending=Sound("School bell",7.5f,t=>{
            float bell=.19f*Tone(t*.45f,651.5f)+.13f*Tone((t-2.7f)*.45f,651.5f);
            for(int j=0;j<8;j++)bell+=.14f*Tone(t-.43f*j,tune[j]);
            return bell;
        });
        step=Sound("Step",.22f,t=>{
            a=Lerp(a,Random.value-.5f,.27f);
            return (.52f*a+.13f*Sin(386*t))*Exp(-23*t);
        });
    }
    public void Enable(bool on) {
        music.mute=effects.mute=interior.mute=!on;
        if(on&&!music.isPlaying)music.Play();
        if(on&&!interior.isPlaying)interior.Play();
    }
    public void RoomTone(float inside) {
        interior.volume=Mathf.MoveTowards(interior.volume,inside,Time.deltaTime*.92f);
        music.volume=1-.85f*interior.volume;
    }
    public void Footstep()=>effects.PlayOneShot(step,.63f);
    public void Note(int i)=>effects.PlayOneShot(notes[i]);
    public void Bell()=>effects.PlayOneShot(ending);
}
