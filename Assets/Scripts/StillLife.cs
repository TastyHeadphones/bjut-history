using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

public sealed partial class Present {
    static void Lantern(Model m,float x,float y,float z,float r,float hook=3.34f) {
        Vector3 P(float up)=>V(x,y+up*r,z);
        m.Box(x,(y+hook)/2,z,.021f,hook-y,.026f,Ink);
        for(int j=-3;j<3;j++) {
            float a=j*.248f;
            m.Tube(P(a),P(a+.248f),r*Cos(a*1.29f),r*Cos((a+.248f)*1.29f),j%2==0?0xff4b19:0xd83216,Lit,14,false);
        }
        for(int k=-1;k<=1;k+=2)m.Tube(P(k*.71f),P(k*.89f),r*.54f,r*.52f,Amber,Lit,12);
        m.Tube(P(-.88f),P(-1.6f),r*.068f,r*.167f,Vermilion,Linen);
        m.Glow(P(0),r*3);
    }
    static void Washers(Model m,float x,float z,bool laundry) {
        for(int j=-1;j<=1;j++){
            float u=x+j*.834f;
            m.Block(u,.554f,z,.816f,.953f,.811f,White,Enamel);
            m.Box(u,1.021f,z,.822f,.059f,.824f,0xbac7c6);
            m.Box(u,.913f,z-.415f,.763f,.133f,.046f,Steel);
            m.Box(u+.184f,.912f,z-.441f,.231f,.076f,.022f,0x5fc9d3,Lit);
            if(laundry){
                for(int a=0;a<3;a++){
                    float r=.291f-a*.048f;
                    m.Tube(V(u,.529f,z-.407f-a*.035f),V(u,.529f,z-.442f-a*.035f),r,r,
                        a==0?Stone:a==1?Steel:0x386075,Enamel,18);
                }
                if(j==1)Bottle(m,u,1.055f,z,Scarlet);
            }else for(int i=0;i<3;i++){
                m.Box(u,.254f+i*.211f,z-.419f,.78f,.193f,.053f,Aqua);
                m.Box(u,.277f+i*.211f,z-.454f,.32f,.037f,.055f,Ink);
            }
        }
        m.Shade(x,.09f,z,3.68f,1.824f);
    }
    static void Display(Model m,float x,float z,float w,string name,bool glow) {
        m.Block(x,1.77f,z,w,1.97f,.182f,0xa67347,Wood);
        for(int k=-1;k<=1;k+=2)m.Box(x+k*w*.39f,.431f,z,.077f,.85f,.112f,Ink);
        m.Box(x,1.76f,z-.114f,w-.17f,1.792f,.073f,glow?0x5d969d:0x1c5141,glow?Lit:Chalk);
        m.Sign(name,x,2.074f,z-.171f,.344f,Paper);
        for(int i=0;i<4;i++) m.Box(x,1.681f-.148f*i,z-.165f,w*(.41f-i*.063f),.021f,.012f,0xffdec3);
        m.Box(x,1.028f,z-.198f,w,.052f,.213f,0xc7af89);
    }
    static void Stall(Model m,float x,float z,int j,int ink) {
        m.Block(x,.598f,z,3.52f,1.03f,.871f,ink,Tile);
        m.Box(x,1.15f,z,3.65f,.083f,.938f,Paper,Enamel);
        m.Box(x,2.461f,z,3.476f,.692f,.222f,Vermilion);
        m.Sign(new[]{"炸酱面","饺 子","盖浇饭","馄 饨","豆 浆"}[j%5],x,2.46f,z-.14f,.35f,Paper);
        for(int k=-1;k<=1;k+=2)m.Box(x+1.526f*k,1.628f,z,.076f,2.07f,.046f,Steel);
        m.Box(x,1.998f,z,3.067f,.049f,.39f,Amber,Lit);
        m.Box(x,1.695f,z-.148f,3.086f,.621f,.042f,Ice,Glass);
        for(int i=-2;i<=2;i++) {
            float a=x+i*.53f;
            m.Box(a,1.214f,z,.486f,.059f,.559f,0xbac9cd,Enamel);
            m.Box(a,1.27f,z,.426f,.084f,.477f,Pick(0xd54d2b,Amber,0xf8dc9b,0x759e31));
            for(int n=0;n<5;n++)m.Box(a+R(-.163f,.154f),1.334f,z+R(-.178f,.162f),.064f,.05f,.078f,0xfaac50);
        }
        for(int i=0;i<5;i++)m.Tube(V(x+1.489f,1.19f+.04f*i,z),V(x+1.489f,1.301f+.04f*i,z),.109f,.176f,White,Enamel,10);
    }
    static void Instrument(Model m,float x,float z) {
        m.Block(x,.574f,z,2.04f,.985f,1.04f,0x8ab8b5,Enamel);
        m.Box(x,1.076f,z,2.13f,.127f,1.079f,Steel);
        m.Box(x-.331f,1.416f,z,.993f,.613f,.658f,White);
        m.Box(x-.477f,1.436f,z-.34f,.56f,.399f,.019f,0x063446,Lit);
        for(int i=0;i<22;i++) {
            float y=1.436f+.109f*Sin(i*.756f);
            m.Box(x-.715f+i*.023f,y,z-.357f,.022f,.033f,.013f,0x5afed1,Lit);
        }
        for(int i=0;i<3;i++)m.Tube(V(x-.082f,1.27f+i*.155f,z-.31f),V(x-.082f,1.27f+i*.155f,z-.407f),.057f,.057f,Ink);
        for(int i=0;i<4;i++)m.Box(x+.527f,1.169f+i*.057f,z,.519f,.05f,.451f,Pick(Teal,White,Screen));
        m.Tube(V(x+.771f,1.14f,z+.29f),V(x+.771f,1.955f,z+.29f),.037f,.032f,Steel);
        m.Box(x+.551f,1.971f,z+.29f,.536f,.08f,.162f,Ice,Lit);
    }
    static void Easel(Model m,float x,float z,int design) {
        m.Barrier(x,1,z,1.03f,1.92f,.705f);
        for(int k=-1;k<=1;k+=2)m.Beam(V(x+k*.525f,.074f,z-.24f),V(x+k*.11f,2.296f,z+.13f),.068f,0xaf7642,Wood);
        m.Beam(V(x,.1f,z+.62f),V(x,2.14f,z),.063f,0x96623b,Wood);
        m.Box(x,1.433f,z-.14f,1.012f,1.29f,.073f,Paper);
        m.Box(x,1.453f,z-.181f,.914f,1.15f,.026f,design%2==1?0x549991:0xe99d64);
        m.Tube(V(x+.139f,1.66f,z-.196f),V(x+.139f,1.66f,z-.218f),.218f,.218f,design%2==1?Amber:Vermilion,Lit,24);
        for(int j=0;j<6;j++) {
            float a=x-.46f+.14f*j,level=1.27f+.294f*Cos(design+j*1.53f);
            m.Triangle(V(a-.24f,.87f,z-.224f),V(a+.08f,level,z-.224f),V(a+.33f,.87f,z-.224f),j%2==1?0x244154:Teal);
        }
        m.Box(x,.762f,z-.162f,1.228f,.066f,.283f,0xb78448,Wood);
        for(int i=-2;i<=2;i++)m.Box(x+.161f*i,.824f,z-.252f,.089f,.072f,.124f,Pick(Scarlet,Screen,White,Amber,Teal));
        m.Shade(x,.09f,z,1.68f,1.87f);
    }
    static void PaperBird(Model m,Vector3 p,float s,int c) {
        for(int k=-1;k<=1;k+=2) {
            m.Triangle(p,p+V(-.23f,.16f,k*.18f)*s,p+V(.125f,.55f,k*.68f)*s,c,PaperLeaf);
            m.Triangle(p,p+V(-.23f,.16f,k*.18f)*s,p+V(.449f,.306f,0)*s,Paper,PaperLeaf);
        }
        m.Triangle(p,p+V(-.516f,.58f,0)*s,p+V(-.386f,.202f,0)*s,c,PaperLeaf);
        m.Triangle(p+V(-.516f,.58f,0)*s,p+V(-.619f,.415f,0)*s,p+V(-.406f,.486f,0)*s,Paper,PaperLeaf);
    }
    static void Sculpture(Model m,float x,float z,int c) {
        m.Block(x,.594f,z,1.017f,1.025f,1.009f,White);
        m.Box(x,1.133f,z,1.073f,.064f,1.07f,Ink);
        PaperBird(m,V(x,1.565f,z),1.31f,c);
        m.Glow(V(x,1.67f,z),.859f);
    }
}
