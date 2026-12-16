using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

[Serializable] public class Citation { public string id,url;public string[] title; }
[Serializable] public class Entry {
    public string[] name,place,text,note;
    public string refs;
    public float x,y,z,px,py,pz,yaw,tilt;
    public Vector3 Position=>V(x,y==0?1.55f:y,z);
    public Vector3 Arrival=>V(px,py+.12f,pz);
}
[Serializable] public class Broadcast { public string clip;public string[] caption; }
[Serializable] public class Archive {
    public Citation[] sources;
    public Entry[] entries,recent;
    public Broadcast[] broadcasts,messages;
    public string broadcastSource,printSource;
}

[RequireComponent(typeof(Campus))]
public partial class Walk : MonoBehaviour
{
    enum ScreenMode { Title, Walk, Map, Leaf, End, Guide, Board, Lift, Car }
    ScreenMode page, previous;
    const int Count=8;
    const float TitlePitch=-14.6f,ModernPitch=-20.2f,ModernYaw=-22.3f;
    Archive book;
    Camera eye;
    Lightbox film;
    Transform walker;
    CharacterController body;
    Campus campus;
    Soundscape audioGuide;
    Transform[] cranes, leaves;
    Transform flock;
    int lang,bits,focus,near=-1,selected;
    bool muted,year,hidden,justFinished,touchHints;
    float yaw,pitch,dy,bob,foot,nextCull,tutorial,flash;
    Vector3 lastMouse;
    bool drag;
    int lookFinger=-1, moveFinger=-1;
    Vector2 origin,stick;
    bool modern;
    // An explicit link overrides the saved preference for this session.
    // With no preference, the present opens in daylight and the archive
    // keeps its original film treatment.
    int lookChoice;
    bool Realistic=>lookChoice<0?modern:lookChoice==1;
    void Style(bool real,bool remember=true) {
        if(remember) {
            lookChoice=real?1:0;
            PlayerPrefs.SetInt("visualStyle",lookChoice);
            PlayerPrefs.Save();
        }
        campus.Style(real);
        film.Style(real);
    }
    int Era=>modern?2:year?1:0;
    int Offset=>modern?10:0;
    Entry[] Entries=>modern?book.recent:book.entries;
    Broadcast[] Programmes=>modern&&!audioGuide.oldSignal?book.messages:book.broadcasts;
    float signal;
    bool Receiver() {
        if(!modern)return false;
        var p=eye.transform.position;
        var b=campus.now.RoomAt(p);
        return b!=null&&(b.kind=="radio"||(b.kind=="tower"&&!b.Wing&&b.Floor(p.y)==b.n-1));
    }
    void Tune(){
        audioGuide.Tune(!audioGuide.oldSignal,true);
        flash=.6f;
    }
    string DateLabel=>modern?"2024":year?"1961":"1960";
    string Decade=>T("2020年代","2020年代","2020s");
    int Total {
        get {int n=0;for(int i=0;i<Count;i++)if(Has(i))n++;return n;}
    }
    bool Has(int i)=>(bits&(1<<(Offset+i)))!=0;
    bool Done=>Total==Count;
    int Next {
        get {for(int i=0;i<(year?10:Count);i++)if(!Has(i))return i;return -1;}
    }
    string T(string cn,string jp,string en)=>lang==0?cn:lang==1?jp:en;
#if UNITY_WEBGL && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")]
    static extern void CampusTouch();
#endif
    void Start() {
#if UNITY_WEBGL && !UNITY_EDITOR
        CampusTouch();
#endif
        UnityEngine.Random.InitState(196010);
        Application.targetFrameRate=60;
        book=JsonUtility.FromJson<Archive>(Resources.Load<TextAsset>("Archive").text);
        lang=PlayerPrefs.GetInt("locale",Application.systemLanguage==SystemLanguage.Japanese?1:
            Application.systemLanguage.ToString().StartsWith("Chinese")?0:2);
        bits=PlayerPrefs.GetInt("pages",0);
        muted=PlayerPrefs.GetInt("quiet",0)==1;
        InitPrint();
        walker=new GameObject("Reader").transform;
        body=walker.gameObject.AddComponent<CharacterController>();
        body.radius=.229f;body.height=1.71f;body.center=V(0,.893f,0);
        body.skinWidth=.027f;body.stepOffset=.267f;body.slopeLimit=45;
        eye=new GameObject("16 mm").AddComponent<Camera>();
        eye.tag="MainCamera";
        eye.transform.SetParent(walker,false);
        eye.gameObject.AddComponent<AudioListener>();
        film=eye.gameObject.AddComponent<Lightbox>();
        film.Expose();
        campus=GetComponent<Campus>();
        film.campus=campus;
        campus.Build(film);
        FoldPaper();
        audioGuide=new Soundscape(eye.gameObject,campus.site.root.transform,book.broadcasts,book.messages);
        int start=Clamp(PlayerPrefs.GetInt("period",0),0,2);
        lookChoice=Clamp(PlayerPrefs.GetInt("visualStyle",-1),-1,1);
        string url=Application.absoluteURL??"";
        int q=url.IndexOf('?');
        if(q>=0)foreach(var field in url.Substring(q+1).Split('#')[0].Split('&')){
            if(field=="style=realistic")lookChoice=1;
            if(field=="style=dreamcore")lookChoice=0;
            if(field=="era=1960")start=0;
            if(field=="era=1961")start=1;
            if(field=="era=2024"||field=="era=2020s")start=2;
        }
        SelectEra(start,true);
    }
    // A single scene and controller share the two independent collections.
    void SelectEra(int era,bool title) {
        SetDirectory(false);
        modern=era==2;year=era==1;
        if(PlayerPrefs.GetInt("period",0)!=era){
            PlayerPrefs.SetInt("period",era);PlayerPrefs.Save();
        }
        campus.SetEra(modern,year);
        Style(Realistic,false);
        audioGuide.Era(modern?campus.now:null);
        reset=false;justFinished=false;
        for(int i=0;i<cranes.Length;i++){
            cranes[i].gameObject.SetActive(false);
            if(i<Entries.Length)cranes[i].position=Entries[i].Position;
        }
        if(title){Title();return;}
        int target=year?(Has(8)&&!Has(9)?9:8):Max(0,Next);
        Travel(target);
        page=ScreenMode.Map;
    }
    void FoldPaper() {
        cranes=new Transform[Entries.Length];
        for(int i=0;i<cranes.Length;i++){
            var m=campus.site.Child("Fold "+(i+1),Entries[i].Position);
            for(int k=-1;k<=1;k+=2) {
                m.Triangle(V(-.18f,0,0),V(.15f,.022f,0),V(-.08f,.21f,k*.305f),0xffeba9,Lit);
                m.Triangle(V(-.17f,.02f,0),V(.19f,.04f,0),V(.06f,-.079f,.035f*k),0xed965e,Lit);
            }
            m.Triangle(V(-.104f,0,0),V(-.223f,.237f,0),V(-.193f,.017f,0),0xffe5bc,Lit);
            m.Triangle(V(-.223f,.237f,0),V(-.32f,.119f,0),V(-.205f,.168f,0),0xf78b56,Lit);
            m.Triangle(V(.045f,.01f,0),V(.34f,.203f,0),V(.194f,.002f,0),0xffc876,Lit);
            cranes[i]=m.Finish(false).transform;
        }
        var birds=campus.site.Child("Returning",Vector3.zero);
        for(int j=0;j<30;j++){
            var p=V(R(-21,21),R(-2,3),R(-6,6));
            for(int k=-1;k<=1;k+=2)birds.Triangle(p,p+V(0,0,.27f),p+V(k*.61f,R(.03f,.232f),.15f),0x30282a,Pigeon,0);
        }
        flock=birds.Finish(false).transform;
        leaves=new Transform[64];
        for(int j=0;j<leaves.Length;j++){
            var m=campus.site.Child("Autumn",Vector3.zero);
            float w=R(.03f,.12f);
            m.Quad(V(-w,0,0),V(0,.019f,w*.56f),V(w,.028f,0),V(0,0,-w*.53f),Pick(0xffad52,0xef7042,0xffde8b),Lit);
            leaves[j]=m.Finish(false).transform;
        }
    }
    void Save() {
        PlayerPrefs.SetInt("pages",bits);PlayerPrefs.SetInt("locale",lang);
        PlayerPrefs.SetInt("quiet",muted?1:0);PlayerPrefs.Save();
    }
    void Title() {
        page=ScreenMode.Title;
        audioGuide.Tune(false,false);audioGuide.Stop();
        if(modern)MoveTo(Present.At(679,1397)+Vector3.up*.16f,ModernYaw,ModernPitch);
        else if(year)MoveTo(V(120,.19f,-3),333,TitlePitch);
        else MoveTo(V(-51.2f,.17f,1.7f),156,TitlePitch);
        eye.fieldOfView=modern?56:53;
    }
    void MoveTo(Vector3 p,float heading,float tilt) {
        body.enabled=false;
        walker.position=p;yaw=heading;pitch=tilt;
        dy=0;bob=0;foot=0;body.enabled=true;drag=false;
        Look();
        campus.Cull(eye.transform.position);
        near=-1;stick=Vector2.zero;lookFinger=moveFinger=-1;
    }
    void Look() {
        walker.rotation=Quaternion.Euler(0,yaw,0);
        eye.transform.localRotation=Quaternion.Euler(pitch,0,0);
        eye.transform.localPosition=V(0,1.61f+Sin(bob)*.026f,0);
    }
    void Begin() {
        reset=false;
        audioGuide.Begin(!muted);
        campus.SetEra(modern,year);
        tutorial=Time.time+10;
        Travel(year&&!Has(8)?8:year&&!Has(9)?9:Next<0?(modern?0:5):Next);
    }
    void Travel(int i) {
        var e=Entries[i];
        if(!modern&&i>=Count){year=true;PlayerPrefs.SetInt("period",1);}
        campus.future.SetActive(year);
        MoveTo(e.Arrival,e.yaw,e.tilt);
        eye.fieldOfView=64;
        page=ScreenMode.Walk;hidden=false;
        selected=i;
        flash=.73f;
        FindNear();
    }
    void FindNear() {
        near=-1;
        float best=9;
        for(int i=0;i<(year?10:Count);i++) {
            var e=Entries[i];
            Vector3 d=e.Position-eye.transform.position;
            if(Abs(d.y)>1.46f)continue;
            float length=d.magnitude;
            if(length<best && length<(modern?7.5f:i==5?8.8f:i==0?6.5f:5.1f) &&
               (!Physics.Linecast(eye.transform.position,e.Position)||Vector3.Distance(walker.position,e.Arrival)<1.2f)) {
                near=i;best=length;
            }
        }
    }
    void Read(int i,bool fromMap=false) {
        if(i<0||i>=Entries.Length||fromMap&&!Has(i))return;
        focus=i;
        previous=page;
        page=ScreenMode.Leaf;
        justFinished=!Has(i)&&i<Count&&Total==Count-1;
        bits|=1<<(Offset+i);Save();audioGuide.Note(i);
    }
    void Close() {
        drag=false;
        if(page==ScreenMode.Leaf&&justFinished) {
            justFinished=false;page=ScreenMode.End;
            audioGuide.Bell();flash=1;return;
        }
        if(page==ScreenMode.Leaf||page==ScreenMode.Guide)page=previous;
        else if(page==ScreenMode.Walk)Title();
        else page=ScreenMode.Walk;
    }
    void OpenMap() {
        SetDirectory(false);
        page=ScreenMode.Map;reset=false;
        selected=Next>=0?Next:0;
        drag=false;
    }
    void HelpSheet(){previous=page;page=ScreenMode.Guide;drag=false;}
    void ChangeLanguage(int n){lang=n;Save();}
    void Sound(){muted=!muted;audioGuide.Enable(!muted);Save();}
    void Update() {
        float t=Time.time;
        float dt=Min(.061f,Time.deltaTime);
        if(Input.touchCount>0)touchHints=true;
        else if(Input.GetMouseButtonDown(0))touchHints=false;
        flash=MoveTowards(flash,0,dt*1.6f);
        film.pulse=flash;
        if(audioGuide.oldSignal&&!Receiver())audioGuide.Tune(false,false);
        signal=modern?MoveTowards(signal,audioGuide.oldSignal?1:0,dt*.86f):0;
        Shader.SetGlobalFloat("_Rewind",signal);
        float dusk=page==ScreenMode.Title?(modern?.64f:.60f):(modern?.21f:.13f)+Total*(modern?.096f:.098f);
        Shader.SetGlobalFloat("_Dusk",Lerp(dusk,.97f,signal));
        int action=SearchKey();
        if(page==ScreenMode.Map&&directory&&typing){
            BrowseLots(action);
            audioGuide.Listen(eye.transform.position,film.indoors,year,false,Total);
            Atmosphere(t);return;
        }
        if(Input.GetKeyDown(KeyCode.C)&&(page==ScreenMode.Walk||page==ScreenMode.Title||page==ScreenMode.Guide))Style(!Realistic);
        if(Input.GetKeyDown(KeyCode.L))ChangeLanguage((lang+1)%3);
        if(Input.GetKeyDown(KeyCode.B))Sound();
        bool confirm=Input.GetKeyDown(KeyCode.E)||Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.Space);
        bool back=Input.GetKeyDown(KeyCode.Escape);
        if(page==ScreenMode.Title){
            yaw=(modern?ModernYaw:year?333:156)+Sin(t*.082f)*2.1f;
            pitch=(modern?ModernPitch:TitlePitch)+Sin(t*.16f)*.45f;
            Look();
            if(Input.GetKeyDown(KeyCode.T))SelectEra((Era+1)%3,true);
            else if(confirm)Begin();
            else if(Input.GetKeyDown(KeyCode.G))HelpSheet();
        }else if(page==ScreenMode.Map&&directory)BrowseLots();
        else if(page==ScreenMode.Car)RideUpdate(Min(.12f,Time.deltaTime),back,confirm);
        else if(page==ScreenMode.Lift)LiftKeys(back,confirm);
        else if(back)Close();
        else if(page==ScreenMode.Walk) {
            if(Input.GetKeyDown(KeyCode.M))OpenMap();
            else if(modern&&Input.GetKeyDown(KeyCode.V)) {
                var b=campus.now.RoomAt(eye.transform.position);
                if(b!=null)OpenFloors(b,b.Floor(eye.transform.position.y));
            }
            else if(Input.GetKeyDown(KeyCode.H))hidden=!hidden;
            else if(Input.GetKeyDown(KeyCode.R))audioGuide.Request();
            else if(Input.GetKeyDown(KeyCode.G))HelpSheet();
            else if(Input.GetKeyDown(KeyCode.I))OpenBoard();
            else if(confirm&&near>=0)Read(near);
            else if(modern&&(Input.GetKeyDown(KeyCode.K)||(confirm&&AtElevator(campus.now.RoomAt(eye.transform.position)))))
                CallCar(campus.now.RoomAt(eye.transform.position));
            else if(confirm&&Receiver())Tune();
            else Control(dt);
        }else if(page==ScreenMode.Map) {
            if(Input.GetKeyDown(KeyCode.M))Close();
            else if(Input.GetKeyDown(KeyCode.G))HelpSheet();
            else if(Input.GetKeyDown(KeyCode.T))SelectEra((Era+1)%3,false);
            else if(confirm)Travel(selected);
            else if(Input.GetKeyDown(KeyCode.DownArrow))selected=(selected+1)%(year?10:8);
            else if(Input.GetKeyDown(KeyCode.UpArrow))selected=(selected+(year?9:7))%(year?10:8);
        }else if(page==ScreenMode.Board){
            if(confirm||Input.GetKeyDown(KeyCode.I))Close();
            else if(Input.GetKeyDown(KeyCode.LeftArrow))TurnBoard(-1);
            else if(Input.GetKeyDown(KeyCode.RightArrow))TurnBoard(1);
        }else if(page==ScreenMode.Guide) {
            if(confirm||Input.GetKeyDown(KeyCode.G))Close();
            else if(previous!=ScreenMode.Title&&Input.GetKeyDown(KeyCode.R))NextBroadcast();
        }else if(confirm)Close();
        if(t>nextCull){nextCull=t+.27f;campus.Cull(eye.transform.position);}
        if(modern&&page==ScreenMode.Walk)campus.now.car?.Approach(eye.transform.position,Time.deltaTime);
        audioGuide.Listen(eye.transform.position,film.indoors,year,page==ScreenMode.Walk,Total);
        Atmosphere(t);
    }
    void Control(float dt) {
        float x=(Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0);
        float z=(Input.GetKey(KeyCode.W)?1:0)-(Input.GetKey(KeyCode.S)?1:0);
        yaw+=dt*93*((Input.GetKey(KeyCode.RightArrow)?1:0)-(Input.GetKey(KeyCode.LeftArrow)?1:0));
        pitch+=dt*69*((Input.GetKey(KeyCode.DownArrow)?1:0)-(Input.GetKey(KeyCode.UpArrow)?1:0));
        Vector2 delta=Vector2.zero;
        if(Input.touchCount>0){
            for(int j=0;j<Input.touchCount;j++){
                var touch=Input.GetTouch(j);
                if(touch.phase==TouchPhase.Began) {
                    if(touch.position.x<Screen.width*.39f&&touch.position.y<Screen.height*.66f){
                        moveFinger=touch.fingerId;origin=touch.position;
                    }else lookFinger=touch.fingerId;
                }
                if(touch.fingerId==moveFinger)stick=Vector2.ClampMagnitude((touch.position-origin)/(Screen.height*.14f),1);
                if(touch.fingerId==lookFinger)delta=touch.deltaPosition;
                if(touch.phase==TouchPhase.Ended||touch.phase==TouchPhase.Canceled) {
                    if(touch.fingerId==moveFinger){moveFinger=-1;stick=Vector2.zero;}
                    if(touch.fingerId==lookFinger)lookFinger=-1;
                }
            }
        }else{
            stick=Vector2.zero;
            if(Input.GetMouseButtonDown(0)){drag=true;lastMouse=Input.mousePosition;}
            if(!Input.GetMouseButton(0))drag=false;
            if(drag){delta=Input.mousePosition-lastMouse;lastMouse=Input.mousePosition;}
        }
        yaw+=delta.x*138/Screen.height;
        pitch=Clamp(pitch-delta.y*122/Screen.height,-78,80);
        var dir=Vector2.ClampMagnitude(new Vector2(x,z)+stick,1);
        bool sprint=Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift);
        float speed=sprint?(modern?13.2f:8.4f):4.64f;
        Look();
        var start=walker.position;
        dy=body.isGrounded?-4:Max(-18,dy-24*dt);
        body.Move((walker.rotation*V(dir.x*speed,dy,dir.y*speed))*dt);
        // Count travel after collision resolution. Walking into a wall, turning
        // on the spot and jumping between map markers make no footsteps.
        var moved=walker.position-start;
        moved.y=0;
        float distance=moved.magnitude;
        if(distance>.002f && body.isGrounded) {
            bool run=speed>6;
            float stride=run?2.5f:1.94f;
            bob+=PI*distance/stride;
            if(foot<=0)foot=.33f;
            foot-=distance;
            if(foot<=0){
                audioGuide.Footstep(walker.position,film.indoors,year,run);
                foot+=stride;
            }
        }else if(distance<=.002f){bob=0;foot=0;}
        if(walker.position.y< -1.2f)Travel(0);
        eye.fieldOfView=Lerp(eye.fieldOfView,Input.GetMouseButton(1)?37:64,dt*9);
        FindNear();
    }
    void Atmosphere(float t) {
        Vector3 p=eye.transform.position;
        if(modern&&Realistic)campus.now.SlideDoors(p,Time.deltaTime);
        flock.position=(modern?V(p.x,4,p.z):Vector3.zero)+V(-37+Sin(t*.071f)*48,24+3*Sin(t*.29f),22+Cos(t*.071f)*76);
        flock.rotation=Quaternion.Euler(0,90+t*4.068f,0);
        for(int i=0;i<cranes.Length;i++){
            bool show=i<Entries.Length&&(i<Count||year)&&!Has(i)&&page!=ScreenMode.Title&&!hidden;
            if(cranes[i].gameObject.activeSelf!=show)cranes[i].gameObject.SetActive(show);
            if(!show)continue;
            cranes[i].position=Entries[i].Position+Vector3.up*(.122f*Sin(t*2+i));
            cranes[i].rotation=Quaternion.Euler(0,t*35,6*Cos(t*2+i));
        }
        bool shelter=modern&&campus.now.RoomAt(p)!=null;
        for(int j=0;j<leaves.Length;j++) {
            var leaf=leaves[j];
            float age=Repeat(t*.145f+j*.4816f,1);
            float u=Repeat(j*7.982f-p.x+age*4,28)-14;
            float v=Repeat(j*9.2921f-p.z,26)-13;
            leaf.position=V(p.x+u+.41f*Cos(j+t),8-age*8,p.z+v+.4f*Sin(t+j));
            leaf.rotation=Quaternion.Euler(t*86+j*50,j+t*50,t*132);
            float size=(modern?shelter:Inside(leaf.position))?.14f:1;
            if(Realistic)size=(size<1||j%3!=0)?0:.44f;
            leaf.localScale=Vector3.one*size;
        }
    }
    bool Inside(Vector3 p)=> (p.x>-96&&p.x<0&&p.z> -49&&p.z< -6) ||
        ((Abs(p.x+48)<45||(year&&Abs(p.x-94)<45))&&(Abs(p.z-27)<8||Abs(p.z-62)<8)) ||
        (Abs(p.x-27)<18&&Abs(p.z-40)<21);
}
