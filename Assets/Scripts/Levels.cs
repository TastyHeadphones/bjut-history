using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using static Model;

// Dimensions are in the local frame of the long corridor. Floors are zero based.
public sealed partial class Lot {
    [System.NonSerialized] public Lot main;
    [System.NonSerialized] public readonly List<Lot> parts=new();
    [System.NonSerialized] public GameObject skin;
    [System.NonSerialized] public int part,index;
    [System.NonSerialized] public bool annex;
    public bool Wing=>part!=0;
    public bool Turn=>!annex&&Depth>Width*1.22f&&(Wing||kind!="tower")&&kind!="library";
    public float X=>(Turn?Depth:Width)/2;
    public float Z=>(Turn?Width:Depth)/2;
    public float Bearing=>Turn?90:Reverse?180:0;
    public bool Stairs=>!annex&&!Wing&&Clear<8;
    public float Run=>kind=="library"?4.34f:3.44f;
    public float Start=>2.68f-Z;
    public float CoreX=>2.27f-X;
    public bool Core(float x,float z,float pad) {
        if(ServiceSpace(x,z,pad))return true;
        if(!Stairs)return false;
        Vector3 p=Local(V(x,0,z));
        return Abs(p.x-CoreX)<1.83f+pad && p.z<Start+Run+1.55f+pad;
    }
    public float Level(int f) {
        if(f==0)return 0;
        if(Round)return 4.42f+(f-1)*3.46f;
        if(kind=="business"&&f<4)return f*3.36f;
        if(kind=="business")return Clear+(f-4)*3.46f;
        return Clear+(f-1)*Typical;
    }
    public float Roof=>Level(n);
    public int Floor(float eyeY) {
        for(int i=n-1;i>0;i--)
            if(eyeY>=Level(i)+.32f)return i;
        return 0;
    }
    public Vector3 Local(Vector3 delta)=>Turn?V(-delta.z,delta.y,delta.x):Reverse?V(-delta.x,delta.y,-delta.z):delta;
    public Vector3 World(float x,float y,float z)=>Origin+(Turn?V(z,y,-x):Reverse?V(-x,y,-z):V(x,y,z));
    public Vector3 Landing(int f,out float yaw) {
        yaw=Bearing+87;
        float y=Level(f)+.16f;
        if(Round&&f>0) {yaw=0;return World(0,y,-Z*.835f);}
        if(kind=="business"&&f>0&&f<4) {yaw=0;return World(0,y,-Z+2);}
        if(f>0&&kind=="tower"&&!Wing&&f==n-1){yaw=90;return World(-5.09f,y,0);}
        if(f>0&&kind=="library"){yaw=0;return World(0,y,-26.31f);}
        if(f==0&&!Wing) {
            int face=kind=="library"?1:Primary;
            yaw=Heading(face);
            return Door(face)+Into(face)*1.26f+Vector3.up*y;
        }
        if(Wing) return World(1-X,y,-Z+Min(Z*.43f,1.42f));
        return World(-X+(Stairs?3.12f:1.67f),y,-Z+1.5f);
    }
}

public sealed partial class Present {
    Model interior;
    Lot loaded;
    int current=-1;
    readonly Dictionary<int,GameObject> storeys=new();
    // Each floor owns just its own procedural meshes. Shared fonts, shaders
    // and the persistent outdoor model stay alive on changing buildings.
    static void Release(GameObject go) {
        go.SetActive(false);
        foreach(var mf in go.GetComponentsInChildren<MeshFilter>())Object.Destroy(mf.sharedMesh);
        foreach(var mc in go.GetComponentsInChildren<MeshCollider>())Object.Destroy(mc.sharedMesh);
        Object.Destroy(go);
    }
    void Stream(Vector3 eye) {
        var lot=RoomAt(eye);
        bool inside=lot!=null;
        // Stage the room while approaching the doorway. Keep the outdoor
        // facade visible until the camera actually crosses the threshold.
        if(!inside&&eye.y<9.2f) {
            float best=19*19;
            foreach(var b in places)foreach(char entrance in b.Entrances) {
                int face=Lot.Face(entrance);
                var approach=eye-b.Door(face);
                if(Vector3.Dot(approach,Lot.Into(face))>.1f)continue;
                float d=approach.sqrMagnitude;
                if(d<best&&(b.annex||d<12*12)){lot=b;best=d;}
            }
        }
        int f=lot==null?-1:lot.Floor(eye.y);
        if(lot!=null&&lot.skin&&lot.skin.activeSelf==inside)lot.skin.SetActive(!inside);
        if(loaded==lot&&current==f)return;
        if(loaded!=lot) {
            car?.Dispose();
            car=lot!=null&&lot.HasCar?new Elevator(interior,lot,f):null;
        }
        if(loaded!=null&&loaded!=lot&&loaded.skin)loaded.skin.SetActive(true);
        bool gallery=lot!=null&&(lot.Round||lot.kind=="business"||lot.kind=="library");
        int lo=gallery?0:Max(0,f-1), hi=gallery?lot.n-1:lot==null?-1:Min(lot.n-1,f+1);
        for(int i=0;i<(loaded?.n??0);i++) {
            if(loaded==lot&&i>=lo&&i<=hi)continue;
            if(storeys.TryGetValue(i,out var old)){Release(old);storeys.Remove(i);}
        }
        loaded=lot;current=f;
        if(lot==null)return;
        var state=Random.state;
        for(int i=lo;i<=hi;i++){
            if(storeys.ContainsKey(i))continue;
            Random.InitState(161000+lot.index*1000+lot.part*50+i);
            var m=interior.Child(lot.main.name+" "+lot.part+" / "+(i+1)+"F",lot.World(0,lot.Level(i),0),lot.Bearing);
            if(i==0&&!lot.Wing) {
                if(lot.annex)Annex(m,lot);
                else {
                    Foyer(m,lot);
                    if(!lot.Stairs&&!lot.Round)Slab(m,lot,lot.Clear,false,true);
                }
            } else if(lot.Round)Balcony(m,lot,i);
            else if(lot.kind=="business"&&i<4)Atrium(m,lot,i);
            else {
                Envelope(m,lot,i);
                if(lot.Wing)Annex(m,lot,i);
                else Upper(m,lot,i);
            }
            if(lot.Stairs)Stair(m,lot,i);
            if(i==0&&lot.kind=="library")LibraryLobby(m,lot);
            storeys.Add(i,m.Finish());
        }
        Random.state=state;
    }

    // Cut the same well through the lower ceiling and upper slab.
    static void Slab(Model m,Lot b,float y,bool opening,bool ceiling) {
        float x=b.X,z=b.Z,front=b.Start,back=front+b.Run+1.56f,right=b.CoreX+1.8f;
        void Part(float l,float r,float a,float c) {
            var patch=Rect.MinMaxRect(l,a,r,c);
            Split(patch,b.Well,span=>{
                if(b.kind=="library")Split(span,Lightwell,Place);
                else Place(span);
            });
        }
        void Place(Rect area) {
            float l=area.xMin,r=area.xMax,a=area.yMin,c=area.yMax;
            if(r-l<.01f||c-a<.01f)return;
            if(ceiling)m.Box((l+r)/2,y-.164f,(a+c)/2,r-l,.048f,c-a,0xe2e6d9);
            else m.Block((l+r)/2,y-.034f,(a+c)/2,r-l,.216f,c-a,0xd3ddd3,Tile);
        }
        if(!opening){Part(-x,x,-z,z);return;}
        Part(right,x,-z,z);
        Part(-x,right,-z,front);
        Part(-x,right,back,z);
    }
    static void Split(Rect slab,Rect hole,System.Action<Rect> emit) {
        if(!slab.Overlaps(hole)){emit(slab);return;}
        float l=Max(slab.xMin,hole.xMin),r=Min(slab.xMax,hole.xMax);
        float a=Max(slab.yMin,hole.yMin),b=Min(slab.yMax,hole.yMax);
        if(l>slab.xMin)emit(Rect.MinMaxRect(slab.xMin,slab.yMin,l,slab.yMax));
        if(r<slab.xMax)emit(Rect.MinMaxRect(r,slab.yMin,slab.xMax,slab.yMax));
        if(a>slab.yMin)emit(Rect.MinMaxRect(l,slab.yMin,r,a));
        if(b<slab.yMax)emit(Rect.MinMaxRect(l,b,r,slab.yMax));
    }
    static void Stair(Model m,Lot b,int f) {
        float x=b.CoreX,a=b.Start,d=b.Run,t=a+d,high=b.Level(f+1)-b.Level(f),mid=high/2;
        bool up=f<b.n-1;
        if(f==0)Slab(m,b,high,true,true);
        // Open to the corridor on the south landing. The other sides form
        // an enclosed well with one continuous red rail down the middle.
        m.Block(x+1.74f,high/2,a+(d+1.54f)/2,.154f,high,d+1.54f,0xe3e5d8);
        m.Block(x,high/2,t+1.53f,3.5f,high,.146f,0xbcd4c5);
        m.Box(x+1.83f,1.12f,a+(d+1.54f)/2,.053f,.16f,d+1.54f,Jade);
        m.Box(x,2.61f,a,3.58f,.55f,.18f,Steel);
        m.Sign((f+1)+" F    /    楼 梯",x,2.61f,a-.106f,.297f,White);
        if(!up) {
            m.Block(x-.83f,.56f,a,1.57f,1.06f,.15f,Jade);
            m.Block(x-.08f,.6f,a+d/2,.1f,1.16f,d,Steel);
            return;
        }
        m.Block(x,mid-.021f,t+.741f,3.48f,.19f,1.51f,0xbfbcae,Tile);
        m.Box(x,mid+1.27f,t+1.44f,3.42f,.64f,.07f,Jade);
        m.Sign("平乐园     /     "+(f+2)+" F",x,mid+1.27f,t+1.394f,.29f,White);
        m.Box(x,mid+1.96f,t+1.234f,1.56f,.078f,.154f,Ice,Lit);
        m.Block(x,mid,a+d/2,.112f,high,d,0xc2d2c5);
        for(int k=-1;k<=1;k+=2) {
            float c=x+k*.863f;
            float bottom=k<0?.074f:mid+.074f,from=k<0?a:t;
            int count=CeilToInt(mid/.178f);
            for(int i=0;i<count;i++) {
                float h=bottom+mid*(i+1)/count,z=from-k*d*(i+.5f)/count;
                m.Box(c,h-.124f,z,1.64f,.248f,d/count+.012f,0xc5c6b8,Tile);
                m.Box(c,h+.002f,z+k*d*.41f/count,1.64f,.009f,.041f,0x546968);
            }
            // The invisible ramp avoids controller snagging on tread edges.
            float y0=k<0?bottom:bottom+mid,y1=k<0?bottom+mid:bottom;
            m.Collision(V(c-.84f,y0,a),V(c-.84f,y1,t),V(c+.84f,y1,t),V(c+.84f,y0,a));
            m.Beam(V(x+k*.145f,y0+.92f,a),V(x+k*.145f,y1+.92f,t),.083f,Scarlet);
            for(int j=0;j<=8;j++)m.Box(x+k*.145f,Lerp(y0,y1,j/8f)+.46f,a+d*j/8,.044f,.94f,.044f,Steel);
        }
    }
}
