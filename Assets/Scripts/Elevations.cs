using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

public sealed partial class Present
{
    // Upper detail travels with the opaque shell. The streamed floors take
    // over at the threshold, including windows seen from the inside.
    static void Elevation(Model m,Lot b) {
        float w=b.Width,d=b.Depth,x=w/2,z=d/2,top=b.Cornice;
        bool tower=b.kind=="tower",housing=b.kind=="dorm",school=b.kind=="class";
        int trim=housing?0xf1dfbe:school?0xeee0c5:0xb6b9b5;
        int color=Wall(b);
        float low=b.Wing?0:b.Clear;
        for(int side=-1;side<=1;side+=2) {
            m.Box(0,top+.39f,side*z,w+.34f,.51f,.19f,trim);
            m.Box(side*x,top+.39f,0,.19f,.51f,d,trim);
            for(int f=1;f<b.n;f++) {
                float y=b.Level(f);
                if(y<low||y>=top)continue;
                m.Box(0,y+.027f,side*(z+.114f),w+.46f,housing?.21f:.146f,.37f,trim);
                m.Box(side*(x+.114f),y+.027f,0,.375f,.145f,d+.39f,trim);
                if(tower||school)
                    m.Box(0,y+.293f,side*(z+.057f),w,.311f,.126f,tower?0x8f3a29:color,Cladding);
            }
            if(b.Wing)continue;
            float high=top-low;
            m.Box(side*(x-.27f),top-high/2,-z-.136f,.63f,high,.439f,color,Cladding);
            m.Box(side*(x+.28f),top-high/2,z*.746f,.162f,high,.145f,0x858886);
            if(school||b.kind=="lab") {
                m.Box(side*(x+.12f),top-high/2,0,.486f,high,Min(3.46f,z),color,Cladding);
                m.Box(side*(x+.38f),top-high/2,0,.12f,high,Min(1.86f,z),0x405057,Mirror);
                for(float u=5.4f;u<x-1;u+=6.28f)
                    m.Box(u*side,top-high/2,-z-.29f,.245f,high,.517f,trim);
            }
            if(tower){
                m.Box(side*.5f*x,top/2,-z-.34f,.9f,top,.94f,0xa44c39,Cladding);
                m.Box(side*(x-.94f),top/2,-z-.34f,.59f,top,.8f,0xbc5944,Cladding);
                m.Box(side*(x-.94f),top/2,-z-.758f,.082f,top,.038f,Amber,Lit);
                for(int j=-2;j<=2;j++)m.Box(side*(x+.22f),top-high/2,j*7,.52f,high,.53f,color,Cladding);
            }
        }
        if(b.Wing)return;
        if(housing)Balconies(m,b);
        if(b.kind=="theatre") {
            for(int j=-4;j<=4;j++) {
                if(j==0||Abs(j*w*.091f)<3.34f||!b.HasDoor(0))continue;
                m.Box(j*w*.091f,b.Clear*.5f,-z-1.53f,.57f,b.Clear,.81f,White,Cladding);
                m.Box(j*w*.091f,b.Clear*.5f,-z-1.96f,.09f,b.Clear,.044f,0xd7fffc,Lit);
            }
            m.Box(0,top+.63f,0,w+2.79f,.289f,d+2.79f,White);
            m.Box(0,top+.78f,0,w+1.81f,.28f,d+1.81f,Steel);
        }
        if(b.kind=="library"||b.kind=="tower"||b.Third)return;
        // Extract vents, shade slats and aerials break up the roof line.
        m.Box(x*.49f,top+1.3f,z*.47f,3.53f,1.8f,2.57f,Steel);
        for(int j=0;j<6;j++)m.Box(x*.49f,top+.55f+.29f*j,z*.47f-1.34f,3.68f,.123f,.176f,Stone);
        m.Box(-x*.45f,top+2.01f,z*.44f,w*.243f,.18f,d*.258f,Concrete);
        if(b.index%3==0) {
            m.Box(-x*.45f,top+3.24f,z*.44f,.092f,3.2f,.09f,Steel);
            m.Box(-x*.45f,top+4.91f,z*.44f,.142f,.23f,.143f,0xff5035,Lit);
        }
    }

    static void Balconies(Model m,Lot b) {
        float z=-b.Depth/2;
        for(int f=1;f<b.n;f++){
            float y=b.Level(f);
            for(int jBay=0;jBay<b.Bays;jBay++) {
                if(!b.HasDeck(jBay))continue;
                float u=-b.RoomCentre(jBay);
                m.Block(u,y,z-.567f,4.058f,.196f,1.162f,White);
                m.Barrier(u,y+1.16f,z-1.109f,4.06f,2.32f,.12f);
                for(int k=-1;k<=1;k+=2) {
                    m.Barrier(u+1.975f*k,y+1.13f,z-.533f,.098f,2.26f,1.12f);
                    m.Box(u+1.975f*k,y+.54f,z-.533f,.058f,.96f,1.07f,0x488d9b,Glass);
                    m.Box(u+1.975f*k,y+1.083f,z-.533f,.079f,.074f,1.08f,Steel);
                }
                m.Box(u,y+.586f,z-1.072f,4.02f,.906f,.093f,0x488d9b,Glass);
                m.Box(u,y+1.083f,z-1.08f,4.04f,.072f,.094f,Steel);
                for(int j=-1;j<=1;j++)m.Box(u+j*1.96f,y+.57f,z-1.08f,.066f,1.072f,.075f,Steel);
                m.Box(u+2.53f,y+.663f,z-.272f,.891f,.64f,.512f,White);
                m.Tube(V(u+2.53f,y+.663f,z-.535f),V(u+2.53f,y+.663f,z-.57f),.244f,.244f,0x565956,0,9);
                int seed=RoundToInt((u+60)*3)+f*11;
                if(seed%3!=0)continue;
                m.Box(u,y+2.232f,z-.95f,3.809f,.044f,.042f,Steel);
                for(int j=0;j<3;j++){
                    float x=u-1.733f+j*.631f;
                    var down=V(0,-1.31f+(j%2)*.37f,-.18f);
                    var p=V(x,y+2.228f,z-.969f);var q=p+V(.582f,0,0);
                    m.Quad(p+down,q+down,q,p,((seed+j)%4) switch{0=>White,1=>0x5e98ad,2=>0xe79986,_=>0x788e84},Linen,.38f,1);
                }
            }
        }
    }

    static void CrownRoof(Model m,float x,float z,float top) {
        // A curved shade flies above the red lettering on the Science Building.
        Vector3 Edge(int j,float offset) {
            float t=j/12f;
            return V(t*x*.804f,top+1.69f+3.01f*(1-t*t),-z-2.32f+offset);
        }
        for(int j=-12;j<12;j++) {
            var a=Edge(j,0);var b=Edge(j+1,0);
            for(int l=0;l<6;l++) {
                float t=l/6f;
                m.Beam(Vector3.Lerp(a,b,t),Vector3.Lerp(Edge(j,5.34f),Edge(j+1,5.34f),t),.071f,0x69767a);
            }
            m.Beam(Edge(j,2.89f),Edge(j+1,2.89f),.19f,Steel);
            m.Beam(a,b,.144f,White);
            m.Beam(a,Edge(j,5.34f),.142f,Steel);
            m.Beam(a,V(a.x,top,-z-.83f),.101f,Steel);
        }
        for(int j=0;j<13;j++){
            float h=5.8f+j*4;
            m.Box(0,h,-z-.888f,x*.99f,.219f,.43f,0x324455);
            if(j%3==0)m.Box(0,h+.137f,-z-.95f,x*.96f,.061f,.174f,0xffcf83,Lit);
        }
        m.Box(0,top-2.39f,-z-1.241f,26.56f,3.64f,.215f,0x283c44);
        for(int k=-1;k<=1;k+=2){
            m.Box(k*6.34f,2.32f,-z-1.96f,.513f,4.64f,1.25f,0xb3553e,Cladding);
            m.Box(k*6.34f,2.32f,-z-2.61f,.087f,4.64f,.07f,Amber,Lit);
        }
        m.Box(0,4.71f,-z-1.91f,14.44f,.344f,3.67f,Steel);
        m.Box(0,4.51f,-z-3.74f,14.44f,.088f,.12f,Amber,Lit);
    }

    // The moving leaves run behind the jambs. Use the same opening as the
    // walk mesh and measure from either side, including after fast travel.
    sealed class SlidingDoor {
        public Vector3 centre;
        public float width,travel;
        public Quaternion local;
        public Transform left,right;
    }
    readonly System.Collections.Generic.List<SlidingDoor> doors=new();
    public GameObject glazing { get; private set; }
    public void SlideDoors(Vector3 eye,float dt) {
        foreach(var door in doors) {
            Vector3 r=door.local*(eye-door.centre);
            bool near=r.y>0&&r.y<3.18f && Abs(r.x)<door.width+.64f && Abs(r.z)<3.75f;
            if(!near && door.travel==0)continue;
            float t=MoveTowards(door.travel,near?1:0,dt*(near?1.85f:1.09f));
            // Cover sprinting, side approaches and landing in a doorway.
            if(near)t=Max(t,Clamp01(1.64f-Abs(r.z)*.63f));
            if(t==door.travel)continue;
            door.travel=t;
            Vector3 offset=Vector3.right*(door.width+.035f)*SmoothStep(0,1,t);
            door.left.localPosition=-offset;
            door.right.localPosition=offset;
        }
    }
    static float Opening(Lot b)=>b.kind=="library"?3.42f:Min(Min(b.Width,b.Depth)*.23f,2.64f);
    void GlazeEntrances(Model site) {
        var group=site.Child("Realistic • vestibules",Vector3.zero);
        glazing=group.root;
        foreach(var b in places)foreach(char entry in b.Entrances) {
            bool arena=b.Round;
            int face=Lot.Face(entry);
            float w=arena?Sin(PI/40)*b.Width*.5f:Opening(b);
            float top=arena?3.54f:3.36f,h=b.annex?2.41f:2.57f;
            var centre=b.Door(face)+Lot.Into(face)*.21f;
            var m=group.Child(b.name+" • entrance "+entry,centre,Lot.Heading(face));
            var door=new SlidingDoor{centre=centre,width=w,local=Quaternion.Euler(0,-Lot.Heading(face),0)};
            const int alloy=0x9fa7a7,seal=0x273134;
            int stripe=b.kind switch {
                "dorm"=>0x285d54,"shop" or "dining"=>0x96372c,_=>0x204762
            };
            m.Box(0,(top+h)*.5f,0,2*w,top-h,.04f,0x718e9b,Glass);
            for(int j=-2;j<=2;j++)m.Box(j*.5f*w,(top+h)*.5f,0,.062f,top-h,.127f,alloy,Enamel);
            float lintel=arena?4.18f:b.Raised(face)?b.Typical:b.Clear;
            m.Box(0,(lintel+top)*.5f,0,2*w,lintel-top,.056f,0x759eb2,Glass);
            for(int j=-2;j<=2;j++)
                m.Box(j*.5f*w,(lintel+top)*.5f,0,.062f,lintel-top,.127f,Steel);
            for(float y=top;y<lintel;y+=1.66f)m.Box(0,y,0,w*2,.11f,.164f,Steel);
            m.Box(0,h,0,w*2,.181f,.213f,alloy,Enamel);
            m.Box(0,h-.081f,0,w*2,.032f,.229f,seal);
            m.Box(0,h,-.144f,.268f,.091f,.112f,seal);
            m.Box(-.071f,h,-.204f,.022f,.019f,.012f,0x84ed99,Lit);
            m.Box(0,.084f,-1.07f,w*1.77f,.023f,1.63f,0x393a37,Asphalt);
            for(int i=0;i<15;i++)m.Box(0,.098f,-1.81f+.106f*i,w*1.72f,.008f,.021f,0x696d67,Enamel);
            m.Box(0,.085f,0,2*w,.015f,.204f,alloy,Enamel);
            for(int k=-1;k<=1;k+=2) {
                var leaf=m.Child(k<0?"Left":"Right",Vector3.zero);
                float x=w*k*.5f;
                leaf.Box(x,h*.5f,0,w-.063f,h-.203f,.028f,0x759eb2,Glass);
                leaf.Box(k*.029f,h*.5f,0,.057f,h-.156f,.077f,seal);
                leaf.Box(k*(w-.034f),h*.5f,0,.065f,h-.156f,.084f,alloy,Enamel);
                leaf.Box(x,.183f,0,w,.171f,.074f,alloy,Enamel);
                leaf.Box(x,h-.119f,0,w,.068f,.07f,Steel);
                leaf.Box(x,1.223f,0,w,.124f,.036f,stripe);
                leaf.Box(x,1.127f,0,w,.019f,.037f,White);
                for(int i=0;i<4;i++)
                    leaf.Box(x+(i-1.5f)*.089f,1.223f,0,.043f,.044f,.039f,White);
                Detail(leaf.Finish().GetComponent<MeshRenderer>(),125);
                if(k<0)door.left=leaf.root.transform;else door.right=leaf.root.transform;
            }
            doors.Add(door);
            Detail(m.Finish().GetComponent<MeshRenderer>(),125);
        }
    }

    static void Entrance(Model m,Lot b,float door,float x) {
        float z=0;
        bool small=b.annex;
        int tone=b.kind switch {
            "dining" or "market" or "tea"=>0xba4733,"library" or "class" or "study"=>0x17596c,
            "dorm"=>0x39726b,"studio" or "art" or "radio"=>0xa33327,_=>0x254560
        };
        float width=Min(x-.18f,small?5.3f:5.98f);
        float front=z-(small?3.159f:2.621f),level=small?3.083f:3.657f;
        m.Box(0,level,front,width*2,small?.612f:.742f,.125f,tone);
        m.Box(0,level-(small?.295f:.364f),front-.062f,width*2,.037f,.044f,0xfada9d,Lit);
        m.Sign(b.name,0,level,front-.083f,small?.397f:.488f,White);
        for(int k=-1;k<=1;k+=2){
            if(x>6.12f){
                m.Box(k*(width-.369f),1.63f,z-1.99f,.142f,3.26f,.148f,tone);
                m.Box(k*(width-.369f),1.21f,z-2.07f,.144f,.264f,.017f,Amber,Lit);
            }
            if(small||b.kind=="dining")Lantern(m,k*(width-.794f),2.72f,z-2.37f,.358f);
            for(int j=0;j<4;j++)
                m.Box(k*(.47f+j*.219f)*width,3.31f,z-1.4f,.116f,.063f,1.83f,Amber,Lit);
            m.Box(k*(door+.18f),1.62f,z-.131f,.265f,3.2f,.161f,tone);
            m.Box(k*(door+.18f),1.62f,z-.224f,.042f,3.11f,.026f,Amber,Lit);
            m.Box(k*(x+door)*.5f,1.21f,z-.12f,x-door,.118f,.02f,tone);
            m.Box(k*(x+door)*.5f,1.123f,z-.12f,x-door,.024f,.02f,White);
        }
        m.Spill(0,z-2.139f,.88f);
        float plate=door+.958f;
        m.Box(plate,1.927f,z-.194f,.99f,1.16f,.189f,tone);
        m.Sign((b.index+1).ToString("00"),plate,2.02f,z-.313f,.456f,White);
        m.Sign("平 乐 园",plate,1.639f,z-.313f,.129f,0xffde9c);
        if(small) {
            for(int j=-6;j<=6;j++) {
                float u=width*(j-.5f)/7;
                m.Quad(V(u,3.64f,z-2.11f),V(u+width/7,3.64f,z-2.11f),
                    V(u+width/7,3.24f,z-3.12f),V(u,3.24f,z-3.12f),j%2==0?tone:0xf4d8a4);
                m.Box(j*width/7,3.19f,z-3.11f,width/7,.12f,.026f,j%2==0?tone:0xf4d8a4);
            }
        }
    }
}
