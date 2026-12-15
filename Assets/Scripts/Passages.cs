using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

public sealed partial class Present {
    const int Teal=0x398987, Ink=0x1c414c, Vermilion=0xbb3326, Paper=0xffefc3, Aqua=0xa7d5bd;
    static int Hue(Lot b,int f)=>b.kind switch {
        "studio" or "art"=>0xb4533b, "dorm" or "hotel"=>f%2==0?0x568d97:0x609b81,
        "library" or "books"=>0x247c70,"dining" or "tea"=>0xac5432,
        "tower" when f==b.n-1=>Vermilion, "class"=>0x448d74,_=>0x36637b
    };
    static void Envelope(Model m,Lot b,int f) {
        float x=b.X,z=b.Z,h=b.Level(f+1)-b.Level(f);
        int ink=Hue(b,f);
        Slab(m,b,0,b.Stairs,false);
        Slab(m,b,h,b.Stairs&&f<b.n-1,true);
        for(int k=-1;k<=1;k+=2) {
            m.Block(k*(x-.114f),h/2,0,.224f,h,2*z,0xf7e6c5);
            m.Box(k*(x-.235f),.66f,0,.049f,1.19f,2*z-.3f,Aqua,Tile);
            m.Box(k*(x-.235f),1.26f,0,.069f,.056f,2*z-.3f,ink);
            float a=k*(z-.11f);
            m.Barrier(0,h/2,a,2*x,h,.23f);
            m.Box(0,.481f,a,x*2,.935f,.24f,0xb3d3bd,Tile);
            m.Box(0,.951f,a,x*2,.071f,.49f,0xc5b394,Wood);
            m.Box(0,h-.29f,a,x*2,.58f,.26f,0xf4f0dc);
            m.Box(0,.161f,k*(z-.25f),x*2,.166f,.068f,ink);
            m.Box(0,h-1.08f,a,x*2,.05f,.154f,Steel);
            m.Quad(V(-x,.93f,a),V(-x,h-.55f,a),V(x,h-.55f,a),V(x,.93f,a),0x84bacc,Glass);
            for(float u=-Floor(x/3.5f)*3.5f;u<x;u+=3.5f) {
                m.Box(u,h/2,a,.109f,h,.15f,0x355463);
                for(int j=-1;j<=1;j+=2)if(Abs(u+j*1.75f)<x) {
                    m.Box(u+j*1.75f,h/2,a,.39f,h,.36f,0xe5dcca);
                    m.Box(u+j*1.75f,h*.5f+.19f,a,.211f,h-1.32f,.411f,ink);
                }
                if(Abs(u)+1.32f>x)continue;
                if(k==1||f%2==1) {
                    m.Box(u,h-.464f,a-k*.234f,3.46f,.049f,.064f,Steel);
                    for(int j=0;j<6;j++) {
                        float width=.099f,drop=.26f+R(0,.078f);
                        m.Box(u-1.39f+j*width,h/2+.077f,a-k*(.28f+j%2*.05f),width+.015f,h-.79f-drop,.065f,
                            j%2==0?0x759798:0xb7cebc,Linen);
                    }
                }
            }
        }
        // Ribbed ceiling, luminous strips and bronze thresholds catch the afternoon.
        float gap=b.Wing?4.1f:3.5f;
        for(float u=-Floor((x-1.4f)/gap)*gap;u<x-1;u+=gap) {
            if(b.Stairs&&u<b.CoreX+2.86f)continue;
            m.Box(u,h-.213f,0,.134f,.128f,2*z-.26f,0x9faead);
            for(float a=-z+1.55f;a<z-.82f;a+=4.16f) {
                Strip(m,u,h-.338f,a,2.18f,(f%3==0?0xffe6af:0xc6ffff));
            }
        }
        for(int k=-1;k<=1;k+=2)m.Box(0,.082f,-z+(k>0?2.67f:.53f),x*2,.012f,.059f,ink);
        m.Dust(V(0,1.53f,-z+1.69f),V(2*x,2.7f,2.76f),CeilToInt(6*x));
        m.Dust(V(0,1.58f,z-2),V(2*x,2.77f,3.13f),CeilToInt(5*x));
        if(!b.Wing) {
            float a=-z+1.57f;
            m.Box(x-.255f,1.53f,a,.134f,2.79f,2.44f,ink);
            m.Sign((f+1).ToString("00"),x-.336f,1.75f,a,.89f,Paper,90);
            m.Sign("平 乐 园",x-.336f,.929f,a,.223f,Paper,90);
            m.Box(x-.369f,2.67f,a,.19f,.108f,1.56f,Amber,Lit);
            for(float r=-x+8.3f;r<x-1;r+=10.5f) {
                m.Box(r,2.595f,a,.106f,.433f,1.43f,ink);
                m.Box(r,2.971f,a,.046f,.414f,.061f,Steel);
                m.Sign("安全出口  →",r-.061f,2.61f,a,.193f,0x96ffc9,90);
                m.Sign("←  楼梯间",r+.061f,2.61f,a,.193f,Paper,-90);
            }
        }
    }
    static void Strip(Model m,float x,float y,float z,float span,int c) {
        m.Box(x,y,z,span,.128f,.356f,Steel);
        for(int k=-1;k<=1;k+=2)m.Box(x,y-.072f,z+.084f*k,span-.1f,.062f,.119f,c,Lit);
    }
    static void Clock(Model m,float x,float y,float z,float r) {
        var p=V(x,y,z);
        m.Tube(p,p-Vector3.forward*.112f,r,r,Vermilion,Enamel,40);
        p.z-=.116f;
        m.Tube(p,p-Vector3.forward*.013f,r*.91f,r*.91f,Paper,Lit,40);
        p.z-=.024f;
        Vector3 Hand(float t,float len)=>p+V(Sin(t*PI/6),Cos(t*PI/6),0)*r*len;
        for(int i=0;i<12;i++)m.Beam(Hand(i,.69f),Hand(i,.844f),r*.039f,Steel);
        m.Beam(p,Hand(4+1f/6,.52f),r*.072f,Ink);
        m.Beam(p,Hand(2,.72f),r*.046f,Ink);
        m.Beam(p,Hand(9,.8f),r*.024f,Vermilion);
    }
    static void Fern(Model m,float x,float z,float y=.08f) {
        var p=V(x,y,z);
        m.Tube(p,p+V(0,.349f,0),.142f,.236f,0x985233,Enamel,12);
        m.Tube(p+V(0,.331f,0),p+V(0,.381f,0),.256f,.246f,0xc48352,Enamel,12);
        for(int j=0;j<13;j++) {
            var dir=V(Sin(j*2.4f),0,Cos(j*2.4f));
            var v=Vector3.Cross(dir,Vector3.up)*.09f;
            var a=p+V(0,.366f,0);
            var b=a+dir*R(.135f,.47f)+V(0,R(.31f,.79f),0);
            var c=(a+b)*.5f+V(0,.28f,0);
            int green=Pick(0x276657,0x679549,0xa4b04c);
            m.Quad(a,c-v,b,c+v,green);
        }
        m.Shade(x,y,z,1.23f,1);
    }
    static void Poster(Model m,float x,float z,int f,float y=1.72f) {
        m.Box(x,y,z,1.72f,1.08f,.095f,0x845935,Wood);
        m.Box(x,y,z-.058f,1.591f,.961f,.052f,0x3a6455,Chalk);
        for(int j=0;j<5;j++) {
            float a=x-.55f+j*.28f,b=y+(j%3-1)*.11f;
            m.Box(a,b,z-.093f,.246f,.38f,.016f,j==0?0xffad71:Paper);
            m.Box(a,b+.112f,z-.108f,.184f,.039f,.009f,Vermilion);
            for(int i=0;i<5;i++)m.Box(a,b+.04f-i*.039f,z-.108f,R(.123f,.21f),.013f,.01f,Ink);
            m.Box(a,b+.17f,z-.113f,.034f,.031f,.014f,Scarlet);
        }
        m.Sign(f%2==0?"通 知 栏":"寻 物 启 事",x,y+.667f,z-.071f,.216f,Vermilion);
    }
    static void Foyer(Model m,Lot b) {
        if(b.kind=="arena")return;
        float z=-b.Z, x=b.X;
        if(!b.Turn) {
            float a=Min(x-1.14f,3.68f);
            m.Block(a,1.174f,z+1.25f,1.35f,2.23f,.422f,Ink);
            m.Box(a,1.27f,z+1.023f,1.16f,1.75f,.046f,0x247276,Lit);
            m.Sign("楼 层 指 南",a,1.91f,z+.977f,.186f,Paper);
            m.Sign("01   /   "+b.n.ToString("00"),a,1.436f,z+.977f,.19f,White);
            m.Sign("电 梯   V",a,.906f,z+.977f,.162f,Paper);
            m.Sign("平乐园   2024",a,1.369f,z+1.485f,.18f,Paper,180);
            Fern(m,a+.99f,z+1.41f);
        }
        if(b.kind!="business") {
            Clock(m,0,Min(3.53f,b.Clear-.87f),b.Z-.538f,.39f);
            if(x>9) {
                Poster(m,x-2.01f,b.Z-.41f,b.index);
                Fern(m,x-1.12f,b.Z-1.2f);
            }
        }
        if(b.kind=="dorm"||b.kind=="office"||b.kind=="hotel"||b.kind=="clinic"||b.kind=="tower"||b.kind=="humanities"||b.kind=="shop") {
            for(float a=-x+5.1f;a<x-3.7f;a+=4.8f) {
                if(Abs(a)<3.66f||b.Turn)continue;
                if(b.kind=="dorm"||b.kind=="clinic")Washers(m,a,b.Z-1.568f,b.kind=="dorm");
                else {Desk(m,a,0,b.kind=="shop"?2:3);Fern(m,a+1.59f,.23f);}
                Poster(m,a,b.Z-.41f,b.index);
            }
        }
        if(b.kind=="library"||b.kind=="class"||b.kind=="studio"||b.kind=="tower") {
            m.Box(0,2.98f,z+3.27f,3.11f,.47f,.102f,Ink);
            m.Sign(b.Stairs?"←   楼梯     /     电梯   V":"电梯   V",0,2.979f,z+3.204f,.246f,Paper);
            for(int k=-1;k<=1;k+=2)m.Box(k*1.33f,(3.2f+b.Clear)/2,z+3.27f,.023f,b.Clear-3.19f,.029f,Steel);
        }
    }
}
