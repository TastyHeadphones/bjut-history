using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

// Faces in the same order as Windows. The first is the visitor approach
// shown in the directory. Distances here and in the controller are metres.
public sealed partial class Lot {
    public string Entrances=>Wing?"":string.IsNullOrEmpty(doors)?"S":doors;
    public static int Face(char c)=>"SNWE".IndexOf(c);
    public int Primary=>Face(Entrances[0]);
    public bool HasDoor(int face)=>Entrances.Contains("SNWE"[face]);
    public static float Heading(int face)=>face switch {1=>180,2=>90,3=>-90,_=>0};
    public static Vector3 Into(int face)=>face switch {
        1=>Vector3.back,2=>Vector3.right,3=>Vector3.left,_=>Vector3.forward
    };
    public bool Raised(int face)=>face==0&&kind=="library";
    public float Approach(int face)=>Raised(face)?20.8f:2.38f;
    public Vector3 Door(int face)=>Origin-Into(face)*((face<2?Depth:Width)/2)+
        Vector3.up*(Raised(face)?Clear:0);
    public Vector3 Arrival {
        get {
            var p=Door(Primary)-Into(Primary)*Approach(Primary);
            p.y=.13f;return p;
        }
    }
}

public sealed partial class Present {
    // Side entrances have the same local axes as the main vestibule.
    // This keeps the portal, step, sliding leaves and approach in agreement.
    static void Portals(Model shell,Lot b) {
        foreach(char entry in b.Entrances) {
            int face=Lot.Face(entry);
            var m=shell.Child("Entrance "+entry,b.Door(face)-b.Origin,Lot.Heading(face));
            float x=(face<2?b.Width:b.Depth)*.5f;
            float door=Opening(b);
            if(b.Raised(face)) {
                LibrarySteps(m,b);
            }else if(b.kind=="tower"||b.kind=="humanities"||b.kind=="studio"||b.kind=="theatre") {
                float span=Min(15.4f,x*1.51f);
                m.Box(0,3.56f,-1.68f,span,.16f,3.65f,Steel);
                m.Box(0,3.454f,-3.42f,span,.06f,.07f,Ice,Lit);
                m.Box(0,3.18f,-3.37f,7.96f,.53f,.1f,Ink);
                m.Sign(b.name,0,3.18f,-3.44f,.38f,White);
            }else{
                m.Box(0,3.48f,-1.12f,Min(12,x*2),.24f,2.86f,Steel);
                m.Box(0,3.36f,-2.47f,Min(12,x*2),.055f,.11f,Ice,Lit);
                Entrance(m,b,door,x);
            }
            for(int k=-1;k<=1;k+=2) {
                m.Box(k*door,1.56f,.65f,.09f,3.12f,1.37f,0x76b6cb,Glass);
                m.Box(k*door,1.23f,1.25f,.076f,.56f,.055f,White);
            }
            m.Finish();
        }
    }

    // Reference [W] and BJUT's south book-return notice place this entrance
    // on 2F. The fan of steps leads to a flat landing before the glass wall.
    static void LibrarySteps(Model m,Lot b) {
        float h=b.Clear;
        const float half=11.72f, start=18.23f, end=3.96f;
        m.Block(0,-h/2+.075f,-end/2,half*2,h,end+.08f,Stone,Granite);
        for(int j=0;j<34;j++) {
            float y=-h*(33-j)/34+.078f;
            float z=-start+(start-end)*(j+.5f)/34;
            m.Box(0,y-.137f,z,half*2,.274f,(start-end)/34+.012f,0xbfb8a7,Granite);
            m.Box(0,y-.012f,z-.205f,half*2,.035f,.042f,0xe8e5da);
        }
        m.Collision(V(-half,.074f-h,-start),V(-half,.074f,-end),V(half,.074f,-end),V(half,.074f-h,-start));
        for(int k=-1;k<=1;k+=2) {
            float x=k*half;
            var a=V(x,.076f-h,-start);var c=V(x,.076f,-end);
            Rail(m,a,c);
            Rail(m,c,V(x,.076f,-.29f));
            m.Quad(a,c,V(x,.074f-h,-end),V(x,-h,-start),Stone);
            m.Beam(a,c,.3f,Concrete);
            // Raised parapets curl away from the broad south stair.
            Vector3 Side(float t)=>V(k*(half+1.1f+t*20),1.03f-h*t*t,-end-5.18f*(1-Cos(t*PI*.54f)));
            for(int j=0;j<25;j++) {
                var u=Side(j/25f);var v=Side((j+1)/25f);
                var l=V(u.x,-h,u.z);var r=V(v.x,-h,v.z);
                m.Quad(l,u,v,r,White,Cladding);
                m.Beam(u,v,.31f,White);
                m.Collision(l,u,v,r);m.Collision(r,v,u,l);
            }
        }
        m.Box(0,3.31f,-1.33f,18.3f,.193f,2.94f,Steel);
        m.Box(0,3.006f,-2.64f,7.21f,.55f,.11f,Ink);
        m.Sign("逸 夫 图 书 馆",0,3.006f,-2.72f,.35f,White);
        m.Box(7.6f,1.13f,-1.02f,1.96f,2.13f,.95f,Steel);
        m.Box(7.6f,1.57f,-1.52f,.83f,.44f,.09f,0x6abccf,Lit);
        m.Box(7.6f,1.05f,-1.54f,1.22f,.18f,.1f,Ink);
        m.Sign("24 h",7.6f,1.984f,-1.53f,.18f,White);
    }
}
