using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

public sealed partial class Present
{
    static void Desk(Model m,float x,float z,int type) {
        bool canteen=type==1,pc=type==2,lib=type==3;
        m.Block(x,.82f,z,2.02f,.079f,.87f,canteen?White:0xd3b084,Wood);
        for(int k=-1;k<=1;k+=2) {
            m.Box(x+k*.84f,.419f,z,.094f,.828f,.61f,Steel);
            float a=x+k*.51f;
            int c=canteen?0xd48837:pc?Steel:Jade;
            m.Box(a,.506f,z-.739f,.437f,.092f,.44f,c);
            m.Box(a,.737f,z-.945f,.435f,.422f,.059f,c);
            m.Box(a,.27f,z-.735f,.081f,.45f,.081f,Steel);
            m.Box(a,.113f,z-.735f,.396f,.059f,.364f,Steel);
            if(lib) {
                m.Box(a,1.08f,z+.324f,.033f,.46f,.034f,Jade);
                m.Box(a,1.33f,z+.223f,.57f,.069f,.21f,Jade);
                m.Box(a,1.29f,z+.218f,.53f,.024f,.15f,0xffeac5,Lit);
                m.Box(a,.876f,z,.42f,.033f,.275f,White);
                m.Box(a,.895f,z,.012f,.003f,.26f,Stone);
                if(k>0) {
                    m.Box(a,.91f,z,.465f,.024f,.291f,Steel);
                    m.Box(a,1.067f,z+.143f,.465f,.304f,.023f,Steel);
                    m.Box(a,1.066f,z+.129f,.427f,.265f,.01f,0x83c3cc,Lit);
                    m.Box(a,1.108f,z+.122f,.241f,.049f,.008f,White);
                }
            }else if(pc) {
                m.Box(a,1.13f,z+.22f,.054f,.56f,.092f,Steel);
                m.Box(a,1.28f,z+.21f,.75f,.45f,.064f,Steel);
                m.Box(a,1.286f,z+.171f,.69f,.382f,.018f,Pick(0x508ead,0x264868,0x30776e),Lit);
                m.Box(a-.22f,1.33f,z+.16f,.12f,.213f,.008f,0xdbddd1,Lit);
                m.Box(a+.09f,1.26f,z+.16f,.31f,.158f,.009f,0xeb8659,Lit);
                m.Box(a,.89f,z-.135f,.41f,.048f,.16f,Steel);
            }else if(canteen) {
                m.Box(a,.886f,z,.47f,.048f,.336f,0x8baab2,Enamel);
                m.Tube(V(a,.92f,z),V(a,1.045f,z),.067f,.133f,White,Enamel,10);
                m.Box(a+.174f,.92f,z,.019f,.018f,.252f,Steel);
            }else {
                m.Box(a,.879f,z,.35f,.04f,.257f,Pick(White,Screen,0xbd5951));
                m.Box(a,.907f,z,.34f,.021f,.251f,White);
            }
        }
        m.Shade(x,.09f,z-.34f,3.3f,2.83f);
    }
    static void Stacks(Model m,float x,float z) {
        m.Block(x,1.31f,z,2.69f,2.56f,.46f,0x8b5944,Wood);
        for(int j=0;j<6;j++) {
            float y=.17f+.396f*j;
            m.Box(x,y,z,2.73f,.051f,.57f,0xcb9f6f,Wood);
            for(float a=-1.25f;a<1.19f;) {
                float w=R(.064f,.19f),h=R(.251f,.352f);
                m.Box(x+a+w*.5f,y+h*.5f+.021f,z-.25f,w-.009f,h,.045f,Pick(0x306677,0xab5241,0xd9bd75,White,0x537664,0x4a486a));
                m.Box(x+a+w*.5f,y+.097f,z-.276f,w-.02f,.042f,.016f,White);
                a+=w;
            }
        }
        m.Box(x,2.56f,z-.31f,1.31f,.267f,.059f,Jade);
    }
    static void InsideRoom(Model m,Lot lot) {
        float x=lot.Width/2,z=lot.Depth/2,h=lot.Clear;
        bool cafe=lot.kind=="dining",lib=lot.kind=="library",pc=lot.kind=="studio"||lot.kind=="lab";
        int accent=lot.kind=="studio"?0xd35b37:lib?0x218f81:cafe?0xce6a28:Screen;
        for(int k=-1;k<=1;k+=2){
            m.Box(k*(x-.24f),1.45f,0,.066f,.14f,2*z-.44f,accent);
            m.Box(k*(x-.235f),.18f,0,.068f,.17f,2*z-.42f,Steel);
        }
        m.Box(0,.66f,z-.27f,2*x-.48f,1.12f,.18f,0xb29472,Wood);
        for(float a=-x+2.5f;a<x-.8f;a+=4.65f) {
            m.Box(a,h-.25f,0,.118f,.22f,2*z-.34f,Stone);
            for(float b=-z+2.5f;b<z-.7f;b+=4.46f) {
                m.Box(a,h-.39f,b,.56f,.123f,2.84f,Steel);
                m.Box(a,h-.47f,b,.49f,.086f,2.75f,lib?0xfff4c9:Ice,Lit);
            }
        }
        if(x>11&&z>8)for(int k=-1;k<=1;k+=2)for(float b=-z+4;b<z-1;b+=9.22f) {
            m.Block(k*(x-3.3f),h/2,b,.54f,h,.54f,White);
            m.Box(k*(x-3.3f),1.63f,b,.55f,.24f,.55f,accent);
        }
        m.Dust(V(0,h*.42f,-z+2),V(x*1.52f,h*.68f,3),48);
        if(lot.kind=="business") {
            // Open four-storey gallery around a diamond of red and grey tile.
            for(int k=0;k<4;k++) {
                float a=5.13f-k*1.08f;
                m.Cuboid(V(0,.101f+k*.016f,0),V(a,0,a),V(0,.015f,0),V(-a,0,a),k%2==0?Scarlet:Stone);
            }
            for(int j=1;j<=3;j++)for(int k=-1;k<=1;k+=2) {
                float y=j*3.36f;
                m.Box(0,y,k*(z-2),x*2,.31f,4,White);
                m.Box(k*(x-2),y,0,4,.31f,z*2,White);
                m.Box(0,y+.8f,k*(z-4),x*2-8,.91f,.07f,0x57717c,Glass);
                m.Box(k*(x-4),y+.8f,0,.07f,.91f,z*2-8,0x57717c,Glass);
                m.Box(0,y+1.28f,k*(z-4),x*2-8,.08f,.11f,Scarlet);
                m.Box(k*(x-4),y+1.28f,0,.11f,.08f,z*2-8,Scarlet);
            }
            return;
        }
        if(lot.kind=="court"){
            Badminton(m,0,0);return;
        }
        if(lot.kind=="swim") {
            m.Box(0,.1f,0,x*1.56f,.03f,z*1.64f,0x3386b8,Pool);
            for(int i=-4;i<=4;i++)m.Box(0,.165f,i*1.86f,x*1.56f,.096f,.11f,Pick(Amber,Screen));
            return;
        }
        if(cafe) {
            for(int j=-2;j<=2;j++) {
                float a=j*3.7f;
                if(Abs(a)+1.9f>x)continue;
                m.Block(a,.586f,z-2,3.5f,1.05f,.85f,0xd1ad82,Wood);
                m.Box(a,1.11f,z-2,3.55f,.065f,.92f,Steel);
                m.Box(a,1.49f,z-2,3.53f,.747f,.08f,0x98babc,Glass);
                m.Box(a+.9f,1.24f,z-2.34f,.25f,.246f,.126f,Steel);
                m.Box(a+.9f,1.26f,z-2.41f,.21f,.155f,.018f,Ice,Lit);
                m.Box(a,2.64f,z-2,3.55f,.991f,.25f,Pick(Scarlet,Jade,Screen),Lit);
                m.Sign(new[]{"面食","家常菜","米饭","饺子","热汤"}[j+2],a,2.65f,z-2.14f,.56f,White);
                for(int k=-2;k<=2;k++)m.Box(a+.52f*k,1.17f,z-2,.403f,.083f,.462f,Pick(0xdf8e37,0xfdd278,0x649844));
            }
        }
        if(lot.kind=="class"||lot.kind=="theatre"||pc) {
            float span=Min(x*1.3f,10);
            m.Box(0,2.27f,z-.29f,span,2.61f,.15f,0x164645,Chalk);
            m.Box(0,2.35f,z-.41f,span*.59f,2.41f,.11f,0x699aaf,Lit);
            m.Box(0,3.41f,z-.49f,span*.59f,.24f,.06f,Screen);
            m.Sign(lot.kind=="studio"?"设计  /  2024":"北京工业大学",0,2.66f,z-.49f,.413f,Screen);
            for(int i=0;i<4;i++)m.Box(-.32f,2.23f-.159f*i,z-.489f,span*(.29f-.029f*i),.047f,.02f,0x538895);
            m.Block(-1.69f,.617f,z-1.44f,1.14f,1.16f,.625f,0x966546,Wood);
            m.Box(0,h-.713f,-.3f,.56f,.253f,.403f,White);
            m.Box(0,h-.47f,-.3f,.073f,.51f,.076f,Steel);
        }
        if(lib) {
            for(int k=-1;k<=1;k+=2) {
                for(int i=0;i<5;i++)Stacks(m,k*(2.88f+3.28f*i),z-1.45f);
                for(int i=0;i<5;i++)for(int j=0;j<3;j++)Stacks(m,k*(7.7f+3.39f*j),-23+i*11.8f);
                for(int j=-2;j<=2;j++) {
                    float a=k*4.32f,b=j*13;
                    m.Box(a,3.49f,b,.98f,.73f,.1f,Jade);
                    m.Box(a,5.05f,b,.018f,2.86f,.028f,Steel);
                    m.Sign("A 0"+(j+3),a,3.48f,b-.061f,.32f,White);
                }
            }
        }
        if(cafe||lib||pc||lot.kind=="class"||lot.kind=="theatre") {
            int type=cafe?1:lib?3:pc?2:0;
            for(int k=-1;k<=1;k+=2)
            for(float a=2.57f;a<Min(lib?6.7f:11.8f,x-1.2f);a+=3.27f)
            for(float b=-z+2.74f;b<z-(cafe?3.67f:2.46f);b+=lib?4.25f:cafe?3.52f:2.61f)
                Desk(m,a*k,b,type);
            return;
        }
        // Parcel lockers in residential entrances and service counters in the public halls.
        if(lot.kind=="dorm") {
            for(int k=-1;k<=1;k+=2)for(int j=0;j<Min(8,(x-2.7f)/.68f);j++) {
                float a=k*(2.57f+j*.68f);
                m.Box(a,1.21f,z-.66f,.66f,2.31f,.661f,j%4==0?Jade:White);
                for(int i=1;i<=4;i++){
                    m.Box(a,i*.44f,z-1,.65f,.016f,.018f,Steel);
                    m.Box(a+.22f,i*.44f+.14f,z-1,.09f,.056f,.021f,Screen);
                }
            }
            m.Sign("快递柜",0,1.93f,z-.36f,.42f,Steel);
        }else{
            m.Block(0,.596f,z-1.77f,Min(x*1.21f,6),1.031f,.985f,0xa17858,Wood);
            m.Box(0,1.11f,z-1.77f,Min(x*1.21f,6),.105f,1.015f,White);
            m.Box(0,1.4f,z-1.74f,.83f,.492f,.12f,Steel);
        }
        for(int k=-1;k<=1;k+=2) {
            m.Block(k*(x-1),.376f,0,.84f,.61f,3.24f,accent);
            m.Box(k*(x-1),.7f,0,.9f,.14f,3.24f,Stone);
            m.Box(k*(x-.61f),.91f,0,.123f,.57f,3.24f,accent);
        }
    }
}
