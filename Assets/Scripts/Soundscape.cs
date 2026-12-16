using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

// Web builds have no effect filters. The two prints of each transmission
// (horn and reflected sound) let distance and walls change its colour.
public sealed class Soundscape
{
    readonly List<AudioSource> channels=new();
    readonly AudioSource wind,canal,lamps,flute,insects,horn,echo,bell,birds,room,feet,cranes,avenue;
    readonly AudioClip[] notes=new AudioClip[10], calls=new AudioClip[2], details=new AudioClip[4];
    AudioClip[] direct,returns;
    readonly AudioClip[] past,oldEcho,today,newEcho;
    Present modern;
    readonly AudioClip ending,arrival,sliding;
    enum Ground { Plank, Gravel, Grass, Tile, Stair }
    readonly AudioClip[,] steps=new AudioClip[5,4];
    readonly System.Random random=new(410);
    bool active,paused,requested;
    int next,playing=-1,side,call,lastRoom;
    float inside,duck,airIn,bellIn,birdIn,detailIn,endingFor,elapsed;
    public int Caption=>playing>=0 && elapsed>.82f && elapsed<direct[playing].length-.76f?playing:-1;
    float Between(float low,float high)=>Lerp(low,high,(float)random.NextDouble());

    static AudioClip Load(string name)=>Resources.Load<AudioClip>("Sound/"+name);
    public Soundscape(GameObject ear,Transform site,Broadcast[] lines,Broadcast[] second) {
        AudioSource Channel(GameObject obj) {
            var s=obj.AddComponent<AudioSource>();
            s.playOnAwake=false;
            channels.Add(s);
            return s;
        }
        AudioSource Loop(string name) {
            var s=Channel(ear);
            s.clip=Load(name);s.loop=true;s.volume=0;
            return s;
        }
        AudioSource Point(string name,Vector3 position,float blend) {
            var o=new GameObject(name);
            o.transform.SetParent(site,false);o.transform.position=position;
            var s=Channel(o);
            // Keep direction, but control gain below. Map travel must not bend pitch.
            s.dopplerLevel=0;s.spatialBlend=blend;s.maxDistance=600;s.minDistance=350;
            return s;
        }
        wind=Loop("Poplars");canal=Loop("Canal");insects=Loop("Crickets");
        lamps=Loop("Lamps");flute=Loop("FourTen");
        horn=Point("Crossroads loudspeakers",Yard.Horns,.79f);
        echo=Channel(ear);
        bell=Point("Bell over the teaching yard",new Vector3(-48,13,-29),.72f);
        birds=Point("Across the bank",new Vector3(-26,9,79),.86f);
        birds.clip=Load("Sparrows");
        room=Channel(ear);feet=Channel(ear);cranes=Channel(ear);
        avenue=Loop("Avenue");
        arrival=Sound("Arrival",1.47f,t=>.128f*Tone(t,784)+.142f*Tone(t-.212f,622.25f));
        sliding=Sound("Sliding doors",.63f,t=>Sin(PI*t/.63f)*(.034f*Sin(571*t)+.018f*Sin(1213*t+3*Sin(t*39))));
        direct=past=new AudioClip[lines.Length];returns=oldEcho=new AudioClip[lines.Length];
        today=new AudioClip[second.Length];newEcho=new AudioClip[second.Length];
        for(int i=0;i<second.Length;i++){
            today[i]=Load(second[i].clip+"Horn");
            newEcho[i]=Load(second[i].clip+"Return");
        }
        details[3]=Load("Keyboard");
        for(int i=0;i<lines.Length;i++){
            direct[i]=Load(lines[i].clip+"Horn");
            returns[i]=Load(lines[i].clip+"Return");
        }
        calls[0]=Load("Yard");calls[1]=Load("Recess");
        details[0]=Load("Paper");details[1]=Load("Slate");details[2]=Load("Bowls");
        for(int i=0;i<steps.GetLength(0);i++)
            for(int j=0;j<4;j++)steps[i,j]=Load(((Ground)i).ToString()+j);
        ending=Score(notes);
    }

    public bool oldSignal {get;private set;}
    // A receiver at the radio desk and in the last classroom can play
    // the bridge programme without touching the player's era or collection.
    public void Tune(bool pastSignal,bool immediately) {
        if(oldSignal==pastSignal||modern==null)return;
        oldSignal=pastSignal;
        horn.Stop();echo.Stop();
        direct=oldSignal?past:today;
        returns=oldSignal?oldEcho:newEcho;
        playing=-1;paused=false;next=oldSignal?2:0;
        requested=immediately;airIn=Between(18,26);
    }
    public void Era(Present plan) {
        if(modern==plan)return;
        modern=plan;oldSignal=false;
        bool now=plan!=null;
        direct=now?today:past;returns=now?newEcho:oldEcho;
        horn.Stop();echo.Stop();room.Stop();bell.Stop();birds.Stop();cranes.Stop();
        requested=paused=false;playing=lastRoom=-1;next=0;airIn=1.4f;endingFor=0;
        horn.transform.position=now?Present.At(798,657)+Vector3.up*5:Yard.Horns;
        bell.transform.position=now?Present.At(564,358)+Vector3.up*13:new Vector3(-48,13,-29);
        birds.transform.position=now?Present.Lake+Vector3.up*7:new Vector3(-26,9,79);
    }
    public void Begin(bool on) {
        Stop();
        active=true;Enable(on);
        airIn=1.45f;bellIn=11.8f;birdIn=.32f;lastRoom=-1;
        inside=0;duck=1;next=call=0;
        foreach(var s in channels)if(s.loop){s.volume=0;s.Play();}
    }
    public void Enable(bool on) {
        foreach(var s in channels)s.mute=!on;
    }
    public void Stop() {
        foreach(var s in channels)s.Stop();
        active=paused=requested=false;playing=-1;endingFor=0;
    }
    // Allow a visitor to tune in straight away, including on a muted walk
    // where the same six notices are still available as captions.
    public void Request()=>requested=true;
    void BroadcastNext() {
        playing=next;
        next=(next+1)%direct.Length;
        horn.clip=direct[playing];echo.clip=returns[playing];
        elapsed=0;requested=paused=false;
        horn.Play();echo.Play();
        airIn=Between(42,64);
        bellIn=Max(bellIn,horn.clip.length+2.6f);
    }
    void Programme(bool walking,float dt) {
        // Hold a notice at the current word while a page covers its caption.
        if(playing>=0 && walking==paused){
            paused=!walking;
            if(paused){horn.Pause();echo.Pause();}
            else {horn.UnPause();echo.UnPause();}
        }
        if(!walking)return;
        if(playing>=0) {
            elapsed+=dt;
            if(elapsed>=horn.clip.length)playing=-1;
        }
        airIn-=dt;bellIn-=dt;birdIn-=dt;
        if((requested || airIn<=0) && endingFor<=0) {
            if(playing<0 || horn.volume+echo.volume<.01f)BroadcastNext();
        }
        if(bellIn<=0 && playing<0 && endingFor<=0) {
            bell.clip=calls[call];call=1-call;bell.Play();
            bellIn=Between(29,48);airIn=Max(airIn,9);
        }
        if(birdIn<=0 && inside<.2f) {
            birds.pitch=Between(.77f,1.07f);birds.Play();
            birdIn=Between(19,34);
        }
    }
    // The glazed curved gallery extends past the rectangular lighting volume.
    static bool Gallery(Vector3 p,bool year) {
        float dx=p.x-(p.x>0?53.75f:-88.25f);
        float dz=p.z-(p.z>44?62:27);
        return (p.x<0||year) && p.y<4*Buildings.Storey && dx*dx+dz*dz<25;
    }
    static bool Hall(Vector3 p)=>p.x>8 && p.x<46 && p.z>17;

    public void Listen(Vector3 p,float covered,bool year,bool walking,int collected) {
        if(!active)return;
        float dt=Time.unscaledDeltaTime;
        inside=MoveTowards(inside,modern==null&&Gallery(p,year)?1:covered,dt*1.45f);
        endingFor=Max(0,endingFor-dt);
        Programme(walking,dt);
        float level=endingFor>0?.33f:!walking?.56f:playing>=0?.65f:1;
        duck=MoveTowards(duck,level,dt*1.52f);
        float outside=1-inside;
        float bank=1-SmoothStep(0,1,(Abs(p.z-Garden.CanalZ)-5)/19);
        if(modern!=null)bank=1-SmoothStep(0,1,(Vector3.Distance(p,Present.Lake)-13)/22);
        float late=SmoothStep(0,1,(collected-2)/6f);
        avenue.volume=modern!=null?duck*(.051f+outside*.47f):0;
        wind.volume=duck*(.13f+.77f*outside);
        canal.volume=duck*bank*outside*.83f;
        insects.volume=duck*late*outside*.83f;
        birds.volume=duck*outside*(.98f-.83f*late);
        lamps.volume=duck*inside*.87f;
        flute.volume=duck*(.12f+inside*.78f+late*.25f);

        float yard=1-Clamp01(Vector3.Distance(p,bell.transform.position)/168);
        bell.volume=(.47f+yard*.47f)*(1-inside*.57f)*(playing>=0?.26f:1);
        float near=1-Clamp01(Vector3.Distance(p,horn.transform.position)/146);
        float fade=requested?0:1;
        horn.volume=MoveTowards(horn.volume,fade*(.47f+.28f*near)*(1-.78f*inside),dt*6);
        echo.volume=MoveTowards(echo.volume,fade*(.38f-.15f*near+.26f*inside),dt*6);

        int here=inside<.55f?-1:p.z<0?1:Hall(p)?2:0;
        if(modern!=null&&here>=0)here=modern.RoomAt(p)?.kind switch {
            "dining" or "tea"=>2,"studio" or "lab" or "radio" or "print"=>3,"class" or "court" or "arena"=>1,_=>0};
        if(here!=lastRoom) {
            lastRoom=here;detailIn=Between(1.46f,3.26f);
            if(here>=0)room.clip=details[here];
        }
        room.volume=duck*inside*(here==2?.88f:.71f);
        if(walking && here>=0 && (detailIn-=dt)<=0) {
            room.pitch=Between(.89f,1.06f);room.Play();
            detailIn=Between(12,24);
        }
    }

    public void Footstep(Vector3 p,float covered,bool year,bool run) {
        Ground surface;
        if(modern!=null) {
            var b=modern.RoomAt(p);
            if(b!=null){
                var u=p-b.Origin;
                surface=b.Stairs&&!b.ServiceSpace(u.x,u.z,0)&&b.Core(u.x,u.z,0)&&b.Local(u).z>b.Start?Ground.Stair:Ground.Tile;
            }else surface=modern.Paved(p)?Ground.Gravel:Ground.Grass;
        }
        else if(covered>.44f || Gallery(p,year)){
            float x=Hall(p)?41.65f:p.x>0?96.88f:-45.12f;
            float z=Hall(p)?40:p.z<0?-40:p.z>44?62:27;
            bool stair=Abs(p.x-x)<1.24f && Abs(p.z-z)<5.1f;
            surface=stair?Ground.Stair:Ground.Tile;
        }else if(Abs(p.x-3.3f)<3.9f && Abs(p.z-Garden.CanalZ)<5.68f)surface=Ground.Plank;
        else surface=Garden.OnGravel(p)?Ground.Gravel:Ground.Grass;
        int take=(side^=1)+2*random.Next(2);
        feet.pitch=Between(.94f,1.07f)*(run?1.055f:1);
        float gain=Between(.64f,.79f)*(run?1.15f:1)*(playing>=0?.74f:1);
        feet.PlayOneShot(steps[(int)surface,take],gain);
    }
    public void Arrive(){feet.PlayOneShot(arrival);feet.PlayOneShot(sliding);}
    public void DoorSlide()=>feet.PlayOneShot(sliding);
    public void Note(int i)=>cranes.PlayOneShot(notes[i]);
    public void Bell(){
        horn.Stop();echo.Stop();bell.Stop();
        playing=-1;requested=paused=false;
        cranes.PlayOneShot(ending);
        endingFor=ending.length;
        // After the last bell, the clock still reads ten past four.
        next=0;airIn=endingFor+2.4f;bellIn=airIn+17;
    }

    // A crane gives one pitch from the same scale as the courtyard call.
    const int Rate=22050;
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
    static AudioClip Score(AudioClip[] notes) {
        float[] tune={293.66f,369.99f,440,493.88f,587.33f,739.99f,659.25f,587.33f,440,293.66f};
        for(int i=0;i<tune.Length;i++)notes[i]=Sound("Paper "+i,2.41f,t=>.235f*Tone(t,tune[i])+.083f*Tone(t-.31f,tune[i]));
        return Sound("School bell",7.5f,t=>{
            float bell=.16f*Tone(t*.45f,651.5f)+.13f*Tone((t-2.7f)*.45f,651.5f);
            for(int j=0;j<8;j++)bell+=.14f*Tone(t-.43f*j,tune[j]);
            return bell;
        });
    }
}
