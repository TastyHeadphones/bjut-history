using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

public sealed partial class Lot {
    // South-facing dorm rooms have their gallery on the north side.
    public bool Reverse=>!Wing&&kind=="dorm";
    public float LeftRoom=>Turn?CarX+1.56f:-X+(Stairs?4.28f:.29f);
    public float RightRoom=>Turn?X-.32f:CarX-1.56f;
    public int Bays=>Max(1,FloorToInt((RightRoom-LeftRoom)/(kind=="dorm"||kind=="hotel"?5.18f:kind=="class"?9.41f:7.58f)));
    public float BayWidth=>(RightRoom-LeftRoom)/Bays;
    public float RoomCentre(int i)=>LeftRoom+(i+.5f)*BayWidth;
    // An adjoining wing leaves no balcony clearance at the west end of
    // Dorm 09. Test the whole projecting slab, including the return rails.
    public bool HasDeck(int i) {
        if(!Reverse||i<0||i>=Bays)return false;
        var p=World(RoomCentre(i),0,Z+.57f);
        foreach(var w in wings)
            if(Abs(p.x-w.Origin.x)<2.07f+w.Width/2&&Abs(p.z-w.Origin.z)<.63f+w.Depth/2)return false;
        return true;
    }
    public bool OnDeck(Vector3 eye) {
        if(!Reverse||eye.y<Clear||eye.y>Roof)return false;
        var p=Local(eye-Origin);
        if(p.z<Z-.04f||p.z>Z+1.29f||p.x<LeftRoom||p.x>RightRoom)return false;
        int i=FloorToInt((p.x-LeftRoom)/BayWidth);
        return HasDeck(i)&&Abs(p.x-RoomCentre(i))<2.12f;
    }
}
public sealed partial class Present {
    public static float Curtain(Lot b) {
        if(b.Wing||b.Reverse)return 0;
        if(b.index>=34&&b.index<=36)return b.Width*.496f;
        float x=b.Width*.5f;
        return b.kind switch {
            "library"=>.84f*x,"humanities"=>.72f*x,"studio"=>.49f*x,
            "tower" or "theatre" or "hotel"=>.47f*x,
            _=>x>11?2.8f:0
        };
    }

    // Only the distant glazing is exchanged on entry. The trim, balconies,
    // fins and roof stay in place. Both resolutions share these exact bays.
    static void Outside(Model shell,Lot b) {
        var glass=shell.Child("Window reflections",Vector3.zero);
        for(int f=b.Wing?0:1;f<b.n;f++) {
            if(!b.Wing&&b.Level(f)<b.Clear)continue;
            Windows(glass,b,f,true);
        }
        b.skin=glass.Finish();
        Elevation(shell,b);
    }
    static void Windows(Model m,Lot b,int f,bool outside) {
        float x=b.Width/2,z=b.Depth/2;
        bool ground=f==0&&!b.Wing;
        float h=ground?b.Clear:b.Level(f+1)-b.Level(f),y=outside?b.Level(f):0;
        if(b.Tower&&f==b.n-1) {
            Penthouse(m,b,y,h,outside);
            return;
        }
        int color=Wall(b);
        // Geometry here uses the compass axes even when the corridor turns.
        for(int face=0;face<4;face++) {
            bool opening=b.HasDoor(face)&&f==(b.Raised(face)?1:0);
            bool end=face>1;
            float sign=face%2==0?-1:1,half=end?z:x,extent=end?x:z;
            Vector3 P(float u,float v,float inset=0)=>end?V(sign*(extent-inset),y+v,u):V(u,y+v,sign*(extent-inset));
            void Piece(float u,float v,float width,float height,float depth,int dye,int mat=0,float inset=.1f) {
                if(width<=.001f||height<=.001f)return;
                var c=P(u,v,inset);
                m.Box(c.x,c.y,c.z,end?depth:width,height,end?width:depth,dye,mat);
            }
            void Barrier(float a,float d) {
                if(outside||d<=a)return;
                var c=P((a+d)/2,h/2,.085f);
                m.Barrier(c.x,c.y,c.z,end?.17f:d-a,h,end?d-a:.17f);
            }
            void Solid(float l,float r) {
                Piece((l+r)/2,h/2,r-l,h,.22f,outside?color:0xe2e1d3,Cladding);
            }
            void Span(float l,float r,bool glass) {
                if(r-l<.08f)return;
                int n=Max(1,RoundToInt((r-l)/(glass?1.56f:3.14f)));
                if(b.Tower&&face==0&&!opening)n=glass?20:10;
                if(outside) {
                    var a=P(l,0);var d=P(r,0);
                    if(face==0||face==3)(a,d)=(d,a);
                    m.Panel(a,d,h,n,f,glass?Mirror:Facade,color);
                    // Project the sill, head and drip edge beyond the brickwork.
                    // The streamed wall uses these same bay and sill dimensions.
                    if(!glass && !b.Wing && (face==b.Primary||b.Tower||b.kind=="class")){
                        float step=(r-l)/n;
                        float outerSill=h*.187f;
                        for(int j=0;j<n;j++){
                            float lo=l+(j+.125f)*step,hi=l+(j+.875f)*step;
                            m.Quad(P(lo,outerSill),P(hi,outerSill),P(hi,outerSill-.023f,-.184f),P(lo,outerSill-.023f,-.184f),
                                0xd4cfbc,Cladding);
                            m.Quad(P(lo,outerSill-.023f,-.184f),P(hi,outerSill-.023f,-.184f),
                                P(hi,outerSill-.103f,-.184f),P(lo,outerSill-.103f,-.184f),0xb5ac99,Cladding);
                            m.Quad(P(lo,outerSill-.103f,-.184f),P(hi,outerSill-.103f,-.184f),
                                P(hi,outerSill-.103f),P(lo,outerSill-.103f),0x6f6258);
                            float outerHead=h*.813f;
                            m.Quad(P(lo,outerHead),P(hi,outerHead),P(hi,outerHead,-.098f),P(lo,outerHead,-.098f),0x74544b);
                        }
                    }
                    return;
                }
                float pitch=(r-l)/n;
                float sill=glass?.092f:h*.187f,head=glass?h-.092f:h*.813f;
                if(ground&&!glass){sill=.92f;head=h-.54f;}
                float mid=(l+r)/2,span=r-l;
                Piece(mid,sill/2,span,sill,.225f,glass?Steel:color,Cladding);
                Piece(mid,h-(h-head)*.5f,span,h-head,.225f,glass?Steel:color,Cladding);
                if(!glass)Piece(mid,sill,span,.06f,.35f,Stone);
                Piece(mid,glass?h*.5f:head-.31f*(head-sill),span,.059f,.136f,Steel);
                m.Quad(P(l,sill,.083f),P(l,head,.083f),P(r,head,.083f),P(r,sill,.083f),0x84bacc,Glass);
                for(int i=0;i<=n;i++) {
                    float u=l+i*pitch;
                    float post=glass?.069f:.32f*pitch;
                    if(i==0||i==n)post*=.5f;
                    Piece(u+(i==0?post/2:i==n?-post/2:0),h/2,post,h,.244f,glass?Steel:color,Cladding);
                    if(glass||i==n)continue;
                    for(int k=0;k<4;k++)Piece(u+pitch*(.16f+.68f*k/3),.5f*(head+sill),.048f,head-sill,.147f,Steel);
                    if(!ground&&(i+f)%3==1) {
                        Piece(u+pitch/2,head-.2f,pitch*.683f,.396f,.034f,0xd8d7c4,Linen,.195f);
                        Piece(u+pitch/2,head-.399f,pitch*.683f,.029f,.04f,Steel,0,.202f);
                    }
                }
            }
            if(opening) {
                float gap=Opening(b);
                float glazed=b.kind=="library"&&face==0?.84f*half:half;
                Barrier(-half,-gap);Barrier(gap,half);
                Span(-glazed,-gap,true);Span(gap,glazed,true);
                if(glazed<half){Solid(-half,-glazed);Solid(glazed,half);}
                continue;
            }
            if(!ground&&face==0&&b.Reverse) {
                Solid(-x,-b.RightRoom);Solid(-b.LeftRoom,x);
                Barrier(-x,-b.RightRoom);Barrier(-b.LeftRoom,x);
                for(int j=0;j<b.Bays;j++) {
                    float u=-b.RoomCentre(j),halfRoom=b.BayWidth*.5f;
                    if(!b.HasDeck(j)) {
                        Span(u-halfRoom,u+halfRoom,false);
                        Barrier(u-halfRoom,u+halfRoom);
                        continue;
                    }
                    Solid(u-halfRoom,u-1.68f);Solid(u+1.68f,u+halfRoom);
                    if(outside) {
                        m.Panel(P(u+1.68f,0),P(u-1.68f,0),h,3,f,Mirror,color);
                    }else{
                        for(int k=-1;k<=1;k+=2) {
                            float c=u+1.13f*k;
                            m.Quad(P(c-.55f,.08f),P(c+.55f,.08f),P(c+.55f,2.55f),P(c-.55f,2.55f),Ice,Glass);
                            Piece(c,1.13f,1.12f,.061f,.12f,Steel);
                            Piece(u+.587f*k,1.32f,.069f,2.57f,.183f,Steel);
                            Barrier(Min(u+.575f*k,u+halfRoom*k),Max(u+.575f*k,u+halfRoom*k));
                        }
                        Piece(u,2.57f,3.36f,.115f,.183f,Steel);
                        Piece(u,(h+2.56f)/2,3.36f,h-2.56f,.205f,color);
                        Piece(u,.088f,1.16f,.026f,.265f,Steel);
                    }
                }
                continue;
            }
            Barrier(-half,half);
            float centre=face==0&&!ground?Curtain(b):0;
            if(centre>0) {
                Span(-centre,centre,true);
                if(b.kind=="library"||b.kind=="humanities"){
                    Solid(-half,-centre);Solid(centre,half);
                }else{Span(-half,-centre,false);Span(centre,half,false);}
            } else Span(-half,half,b.kind=="library"||b.kind=="business");
        }
    }
}
