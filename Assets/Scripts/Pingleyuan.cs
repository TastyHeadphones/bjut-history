using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

// The square's fan, ellipse and planted approaches follow the roof view.
// Stone courses and the school-name lettering use the local BJUT photos.
public sealed partial class Present {
    void Rixin(Model site) {
        var o=At(674,1302);
        var m=site.Child("日新广场",o);
        walks.Add(new Rect(o.x-43,o.z-15,86,64));
        Vector3 Polar(float a,float r,float y)=>V(Sin(a)*r,y,Cos(a)*r*.797f);
        for(int j=0;j<96;j++) {
            float a=j*PI/48,b=(j+1)*PI/48;
            for(int k=0;k<8;k++) {
                float r=3.11f*k;
                if(k==0)m.Triangle(V(0,.044f,0),Polar(a,3.11f,.044f),Polar(b,3.11f,.044f),Stone,Granite);
                else m.Quad(Polar(a,r,.044f),Polar(a,r+3.11f,.044f),Polar(b,r+3.11f,.044f),Polar(b,r,.044f),k%2==1?0x817f77:0xbcb7a9,Granite);
                m.Beam(Polar(a,r+3.08f,.058f),Polar(b,r+3.08f,.058f),.127f,0xe6d3ab,0,.021f);
            }
            m.Quad(Polar(a,24.88f,.035f),Polar(a,29,.035f),Polar(b,29,.035f),Polar(b,24.88f,.035f),0xd2c5ad,Granite);
            float c=(j-48)*PI/96,d=c+PI/96;
            Vector3 Fan(float angle,float r)=>V(Sin(angle)*r,.032f,Cos(angle)*r);
            m.Quad(Fan(c,24),Fan(c,55),Fan(d,55),Fan(d,24),0xd7c7ad,Granite);
            foreach(float r in new[]{31f,36f,41f,46f,51f,54f})
                m.Beam(Fan(c,r),Fan(d,r),.14f,Stone,0,.029f);
            if(j%6==0)m.Beam(Fan(c,25),Fan(c,54),.083f,Stone,0,.024f);
        }
        m.Box(0,.018f,-37,24,.024f,41,0xbba47f,Granite);
        for(int k=-1;k<=1;k+=2)for(int i=0;i<16;i++) {
            float t=i*.1f;
            var p=V(k*Cos(t)*18.8f,.28f,-34-Sin(t)*11.7f);
            m.Box(p.x,p.y,p.z,1.62f,.52f,.42f,0x999082,Granite);
        }
        m.Finish(false);
    }
    // A raised centre with a roof terrace over each red shoulder. The
    // fictional classroom remains accessible from both stair and elevator.
    static void Penthouse(Model m,Lot b,float y,float height,bool outside) {
        float x=b.X,z=b.Z,edge=x*.674f;
        if(outside)m.Box(0,y-.11f,0,2*x,.149f,2*z,Stone);
        for(int k=-1;k<=1;k+=2) {
            if(outside) {
                m.Panel(V(-k*edge,y,k*z),V(k*edge,y,k*z),height,31,13,Mirror,Steel);
                continue;
            }
            m.Barrier(0,height*.5f,k*z,2*x,height,.17f);
            m.Barrier(k*x,height*.5f,0,.17f,height,2*z);
            m.Box(0,height*.5f,k*(z-.071f),2*edge,height,.087f,Ice,Glass);
            for(int i=-15;i<=15;i++)m.Box(i*edge/15,height*.5f,k*(z-.13f),.117f,height,.125f,Steel);
            for(int end=-1;end<=1;end+=2){
                float reach=z-1.66f;
                m.Block(k*edge,height/2,end*(z-reach/2),.191f,height,reach,Steel,Cladding);
            }
        }
    }
    static void Terrace(Model m,Lot b) {
        float x=b.X,z=b.Z,edge=x*.674f,y=b.Cornice;
        for(int k=-1;k<=1;k+=2) {
            float u=k*(edge+x)/2;
            m.Box(k*x,y+.553f,0,.173f,1.17f,2*z,0xa9513e,Cladding);
            for(int j=-1;j<=1;j+=2)m.Box(k*edge,y+2,j*(z+1.66f)/2,.209f,4,z-1.66f,0x824a39,Cladding);
            m.Box(k*edge,y+3.41f,0,.228f,1.18f,3.33f,0x824a39,Cladding);
            // Leave the central door in the streamed partition clear.
            for(int j=-1;j<=1;j+=2)
                m.Box(u,y+.553f,j*z,x-edge,1.17f,.201f,0xab513e,Cladding);
            float core=k<0?b.CoreX:b.CarX;
            m.Box(core,y+3.79f,4.11f-z,4.13f,.24f,8.2f,Stone);
            m.Box(core,y+1.83f,-z,4.13f,3.7f,.16f,Steel);
        }
    }
    static void Landmark(Model m,Lot b) {
        float x=b.Width/2,z=b.Depth/2,h=b.Clear,top=b.Roof;
        if(b.kind=="tower") {
            Terrace(m,b);
            CrownRoof(m,x,z,top);
            // Dark central screen, red stepped shoulders and the high plant room.
            m.Box(0,top+2.05f,.6f,x*1.12f,4.1f,z*1.41f,0x854236,Cladding);
            for(int i=-10;i<=10;i++) {
                // Align the projecting pressure caps to the 1.56 m curtain bays.
                float u=i*Curtain(b)/10;
                float lower=Abs(i)<3?h-.99f:0;
                m.Box(u,(top+lower)*.5f,-z-.45f,.259f,top-lower,.94f,0x37414c);
                m.Box(u,(top+lower)*.5f,-z-.94f,.056f,top-lower,.051f,0xaaa5a3);
            }
            for(int k=-1;k<=1;k+=2) {
                float cornice=b.Cornice;
                m.Box(k*x*.518f,cornice*.5f,-z-.51f,.91f,cornice,1.2f,0x914538,Cladding);
                // Two solid bands separate groups of punched window bays.
                foreach(int column in new[]{4,8}) {
                    float a=k*x*(.47f+.053f*column);
                    m.Box(a,cornice*.5f,-z-.14f,.717f,cornice,.36f,0xb05b46,Cladding);
                }
                m.Box(k*(x+.11f),cornice-7.14f,-z*.41f,.379f,14.28f,9.49f,0x7b4538,Cladding);
                m.Sign("科\n学\n楼",k*(x+.33f),cornice-7.15f,-z*.41f,3.126f,Paper,-90*k);
                m.Box(k*x*.747f,1.417f,-z-.359f,x*.415f,2.82f,.56f,0xa09991,Granite);
                for(int j=0;j<6;j++) {
                    float a=k*(9.16f+j*1.54f);
                    m.Beam(V(a,h*.811f,-z-4.94f),V(a,11.89f,-z-.94f),.091f,Steel);
                }
            }
            m.Box(0,h*.79f,-z-2.953f,36.4f,.216f,4.67f,0x48616b,Glass);
            m.Box(0,h*.79f,-z-5.295f,36.64f,.196f,.129f,Steel);
            for(int k=-1;k<=1;k+=2){
                // Ventilated screens, flashing and aerials on the two roof shoulders.
                float rx=k*x*.895f;
                m.Box(rx,b.Cornice+1.46f,1,4.88f,2.91f,9,0x354048,Enamel);
                for(int l=0;l<11;l++)m.Box(rx,b.Cornice+.88f+l*.189f,-3.57f,4.95f,.066f,.203f,0x89939b,Enamel);
                m.Tube(V(rx,b.Cornice+2,0),V(rx,b.Cornice+5.19f,0),.073f,.037f,Steel,Enamel,5);
                m.Tube(V(21.6f*k,top,-z),V(21.6f*k,top+5.15f,-z),.072f,.034f,0xaab0b2,Enamel,5);
            }
            // The exposed rails below the glass canopy are visible on approach.
            for(int i=-8;i<=8;i++) {
                m.Box(i*2.14f,h*.79f-.124f,-z-2.93f,.068f,.139f,4.64f,Steel,Enamel);
                if(i%2==0)m.Box(i*2.14f,h*.79f-.222f,-z-4.74f,.307f,.061f,.143f,0xffefbd,Lit);
            }
            m.Sign("北 京 工 业 大 学",0,top-2.36f,-z-1.595f,3.38f,0xff3720);
            return;
        }
        if(b.kind=="library") {
            // The deep eave continues past the fins to frame the outer piers.
            m.Box(0,top-.074f,-z-1.99f,b.Width+3,.689f,5.87f,White,Cladding);
            for(int i=-24;i<=24;i++) {
                float u=x*.811f*i/24;
                float lower=Abs(u)<11.57f?h+3.51f:h-.11f;
                m.Box(u,(lower+top)/2,-z-1.47f,.314f,top-lower,2.98f,White,Cladding);
                m.Box(u,(lower+top)/2,-z-2.97f,.131f,top-lower,.033f,0xdddcd2);
            }
            for(int k=-1;k<=1;k+=2) {
                m.Box(k*x*.911f,top/2,-z-1.54f,.178f*x,top,3.64f,White,Cladding);
                for(int j=-1;j<=1;j+=2)m.Box(k*x,top/2,j*(z-.58f),.62f,top,1.16f,White);
                for(float a=-z;a<z;a+=2.06f)
                    m.Box(k*(x+.447f),top/2,a,1.07f,top,.201f,White,Cladding);
            }
            m.Box(-x*.868f,top*.59f,-z-3.427f,3.61f,top*.66f,.165f,0xd1cfc1,Cladding);
            m.Sign("逸\n夫\n图\n书\n馆",-x*.868f,top*.594f,-z-3.562f,1.86f,Steel);
            return;
        }
        if(b.kind=="humanities") {
            // Deep red portal, suspended stone reading block and exposed beams.
            float width=x*.737f;
            for(int k=-1;k<=1;k+=2) {
                float a=k*(x+width)/2;
                m.Box(a,top/2,-z-3.04f,x-width,top,6.12f,0xb94f37,Cladding);
                for(int i=-1;i<=1;i++)m.Box(a+i*1.57f,top*.53f,-z-6.13f,.56f,top*.822f,.26f,0x314651);
                m.Tube(V(k*8.92f,0,-z-3.41f),V(k*8.92f,8.76f,-z-3.41f),.73f,.73f,White,0,16);
            }
            m.Box(0,top-1.51f,-z-5.67f,x*2,3.04f,1.07f,0xb94f37,Cladding);
            for(int i=-6;i<=6;i++)m.Box(i*width/6f,top-.86f,-z-2.88f,.51f,1.73f,5.74f,0x9e422c,Cladding);
            m.Box(0,8.58f,-z-1.98f,x*1.05f,.59f,3.85f,Stone);
            for(int j=-5;j<=5;j++) {
                float a=x*.094f*j;
                m.Box(a,.5f*(top+7.36f),-z-1.814f,2.048f,top-9.54f,3.69f,0xa29a90,Granite);
            }
            return;
        }
        if(b.kind=="studio") {
            m.Box(0,top-1.74f,-z-.84f,x*1.53f,3.64f,2.74f,White,Cladding);
            m.Sign("艺 术 楼",0,top-1.672f,-z-2.28f,1.9f,Steel);
            for(int i=0;i<32;i++)
                m.Box(-x*.07f,5.87f+i*(top-9.2f)/32,-z-2.32f,x*1.416f,.231f,4.41f,0x524b49);
            m.Box(x*.71f,top*.435f,-z-1.977f,x*.46f,top*.87f,4.01f,0x963925,Cladding);
            return;
        }
        if(b.kind=="theatre") {
            for(int k=-1;k<=1;k+=2)m.Box(-x-3,top*.5f,k*(z-1.54f),6.39f,top,3.19f,White,Cladding);
            m.Box(-x-3,top-1.07f,0,6.75f,2.17f,z*2.06f,White,Cladding);
            for(int i=-4;i<=4;i++)if(i!=0)m.Box(-x-3.92f,top*.466f,i*3.63f,.379f,top*.924f,.389f,Steel);
            return;
        }
        if(b.index==30) {
            // West end of Teaching Building 4 overlooks the courts.
            for(int k=-1;k<=1;k+=2)m.Box(-x-1.63f,top*.5f,k*(z-.79f),3.87f,top,1.58f,0xb43523,Cladding);
            m.Box(-x-1.76f,top-.52f,0,3.78f,1.04f,z*2,0xb43523,Cladding);
            for(int i=1;i<b.n;i++){
                float y=b.Level(i);
                m.Box(-x-1.73f,y,0,3.63f,.298f,z*1.87f,White);
                m.Box(-x-3.43f,y+.98f,0,.085f,.065f,z*1.84f,Steel);
                for(int j=-13;j<=13;j++)m.Box(-x-3.43f,y+.47f,j*.781f,.044f,.95f,.052f,Steel);
            }
            m.Sign(b.name,-x-3.788f,top-2.1f,0,1.02f,White,90);
        }
        if(b.index>=34&&b.index<=36)Wave(m,b);
        if(b.kind=="dining"&&b.index==3) {
            m.Box(0,top+.73f,0,39,.9f,39,Concrete);
            for(int i=0;i<9;i++)m.Box(i*3.28f-13.12f,top+1.47f,0,3.19f,.599f,29.56f,0x78a1af,Glass);
        }
    }
    // Three rippling ribbons along the southern edge of Moon Lake.
    static void Wave(Model m,Lot b) {
        float x=b.Width/2,z=b.Depth/2;
        for(int k=-1;k<=1;k+=2) {
            Vector3 Arc(int i,float y) {
                float t=i/30f;
                return V((2*t-1)*x,y,k*(z+2.64f)+2.53f*Sin(t*PI*2-.72f));
            }
            for(int i=0;i<30;i++) {
                for(int f=1;f<=b.n;f++) {
                    float y=b.Level(f);
                    var a=Arc(i,y);var c=Arc(i+1,y);
                    m.Beam(a,c,f==b.n?.72f:.389f,0xbb654b,Cladding);
                    m.Quad(a,c,V(c.x,y,k*z),V(a.x,y,k*z),f==b.n?0x56827b:Stone);
                }
                if(i%2==0)m.Beam(Arc(i,b.Clear),Arc(i,b.Roof),.214f,0xd69e7e);
            }
        }
    }
}
