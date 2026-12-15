using UnityEngine;
using static Model;
using static UnityEngine.Mathf;

// Modelled as additions to the existing shell. Doors, sills and the
// walkable bays line up with the interior plan used by the notebook.
public static class Frontage
{
    const int Stone=0xe3c497, White=0xffe6b3, Pine=0x486057, Iron=0x433c33,
              Red=0x97362a, BrickRed=0xaf6241, Warm=0xffca70;
    public static void Reveal(Model m,float x,float z,int side,float gap,float top) {
        float h=top-.91f;
        float front=z+side*.19f;
        m.Box(x,top+.04f,front,gap+.382f,.159f,.173f,0xc48c64,Masonry);
        m.Box(x,top+.126f,z+side*.239f,gap+.586f,.078f,.261f,Stone,Brick);
        m.Box(x,.794f,front,gap+.105f,.13f,.129f,0x956648,Masonry);
        foreach(int s in new[]{-1,1}){
            m.Box(x+s*(gap*.5f+.052f),.91f+h*.5f,front,.131f,h,.122f,Stone);
            m.Box(x+s*(gap*.5f-.054f),.91f+h*.5f,z+side*.117f,.055f,h,.031f,Pine,Wood);
        }
        m.Box(x,top-.5f,z+side*.086f,gap-.095f,.044f,.059f,Pine,Wood);
        // A few high fanlights are propped open.
        if(Sin(x*8.37f+z*1.49f+m.root.transform.localPosition.y*3.27f)>.72f) {
            float w=gap*.277f;
            var a=V(x,top-.048f,z+side*.104f);
            var b=V(x,top-.415f,z+side*.41f);
            for(int s=-1;s<=1;s+=2) {
                var q=Vector3.right*(s*w*.5f);
                m.Beam(a+q,b+q,.044f,Pine,Wood);
                m.Beam(b+q,V(x+q.x,top-.505f,z+side*.11f),.017f,Iron);
            }
            var r=Vector3.right*w*.5f;
            m.Quad(a-r,a+r,b+r,b-r,0x527d7a,Glass);
            m.Box(x,b.y,b.z,w,.063f,.058f,Pine,Wood);
        }
    }
    public static void Courses(Model m,float width,float z,int side,float h,int floors,int brick) {
        float surface=z+side*.198f;
        float open=h>4?3.23f:1.52f;
        for(int k=-1;k<=1;k+=2) {
            float span=width*.5f-open;
            float x=(open+span*.5f)*k;
            m.Box(x,.317f,surface,span,.629f,.146f,brick,Masonry);
            m.Box(x,.623f,surface+side*.053f,span,.081f,.242f,Stone);
            m.Box(x,.091f,surface,span,.18f,.258f,0x796653,Masonry);
        }
        for(int j=1;j<=floors;j++) {
            float y=j*h;
            m.Box(0,y-.144f,surface,width+.19f,.184f,.181f,brick,Masonry);
            m.Box(0,y-.015f,surface+side*.039f,width+.36f,.082f,.294f,White);
        }
    }
    public static void Bay(Model shell,float x,float z,int k,float tall,bool school) {
        float w=school?.576f:.45f;
        float d=z+k*.217f;
        Pier(.44f,tall-.76f,w,.218f,school?0xe7c28c:0xc58e67,Masonry);
        Pier(0,.61f,w+.279f,.386f,0x8d513e,Masonry);
        Pier(.537f,.148f,w+.404f,.47f,Stone);
        Pier(tall-.63f,.383f,w+.176f,.296f,Stone);
        Pier(tall-.291f,.213f,w+.364f,.411f,White);
        void Pier(float bottom,float h,float span,float depth,int ink,int mat=0) {
            shell.Box(x,bottom+h*.5f,d,span,h,depth,ink,mat);
        }
    }
    public static void Cornice(Model m,float width,float depth,float y) {
        for(int s=-1;s<=1;s+=2) {
            m.Box(0,y-.305f,s*depth*.5f,width+.69f,.219f,.746f,BrickRed,Masonry);
            m.Box(0,y-.227f,s*depth*.5f,width+.94f,.11f,.919f,White);
            m.Box(0,y+.952f,s*depth*.5f,width+.65f,.112f,.436f,Stone);
            m.Box(s*width*.5f,y-.305f,0,.746f,.219f,depth+.58f,BrickRed,Masonry);
            m.Box(s*width*.5f,y-.227f,0,.919f,.11f,depth+.912f,White);
            m.Box(s*width*.5f,y+.952f,0,.436f,.112f,depth+.63f,Stone);
            for(int j=0;j<width/2-1;j++) {
                float x=2*j-width*.5f+1;
                m.Box(x,y-.25f,s*(depth*.5f+.382f),.32f,.376f,.364f,Stone);
            }
        }
    }
    public static void Gate(Model m,float x,float z,int side,float width,bool school) {
        float face=z+side*2.036f;
        m.Shade(x,.018f,z+side*1.392f,width+3,4.177f,.36f);
        m.Box(x,3.015f,z+side*.951f,width+.737f,.108f,2.327f,0xb16640,Masonry);
        m.Box(x,3.392f,z+side*.978f,width+1.367f,.101f,2.91f,White);
        m.Box(x,3.443f,z+side*.978f,width+1.406f,.041f,2.981f,Pine);
        m.Box(x,4.659f,face-side*.105f,width+.193f,.087f,.37f,White);
        for(int k=-1;k<=1;k+=2) {
            float cx=x+(width*.5f-.218f)*k,cz=z+side*1.62f;
            m.Box(cx,1.298f,cz,.502f,2.59f,.529f,0xc67e55,Masonry);
            m.Box(cx,.436f,cz,.61f,.867f,.627f,0x8c5138,Masonry);
            for(int j=0;j<3;j++){
                m.Box(cx,.1f+j*.337f,cz,.677f,.106f,.691f,Stone);
                m.Box(cx,2.684f+j*.103f,cz,.594f+j*.152f,.132f,.614f+j*.146f,Stone);
            }
            m.Box(cx,1.819f,cz+side*.246f,.313f,1.643f,.08f,0xe9d5a8,Brick);
            m.Box(x+k*(width*.5f-.091f),4.033f,face-.023f*side,.038f,1.08f,.022f,Warm);
            float lx=x+1.966f*k;
            m.Glow(V(lx,2.303f,z+side*.745f),1.592f);
            m.Box(lx,2.314f,z+side*.32f,.181f,.36f,.105f,Iron);
            m.Beam(V(lx,2.411f,z+side*.34f),V(lx,2.631f,z+side*.719f),.052f,Iron);
            m.Tube(V(lx,2.503f,z+side*.711f),V(lx,2.65f,z+side*.711f),.258f,.044f,Pine,Enamel,12,false);
            m.Tube(V(lx,2.486f,z+side*.711f),V(lx,2.521f,z+side*.711f),.235f,.246f,Warm,Lit,12);
            m.Tube(V(lx,2.457f,z+side*.711f),V(lx,2.351f,z+side*.711f),.102f,.064f,0xffdb92,Lit,10);
            // Timber panels, brass push bars and reinforcing plates.
            float leaf=x+k*(width>7&&!school?3.125f:1.375f);
            for(int q=-1;q<=1;q+=2) {
                m.Box(leaf,1.643f,z+.42f,.111f,1.22f,.854f,0x395d59);
                m.Box(leaf,1.663f,z+.426f+.329f*q,.13f,1.229f,.065f,0x79442b,Wood);
                m.Box(leaf,1.58f+.386f*q,z+.42f,.164f,.058f,.873f,0x5e3f2e,Wood);
            }
            m.Box(leaf,.542f,z+.42f,.118f,.608f,.775f,0x643323,Wood);
            m.Box(leaf,.136f,z+.42f,.129f,.178f,.914f,0xa08450,Enamel);
            m.Box(leaf-.086f*k,1.081f,z+.424f,.033f,.033f,.756f,0xdeac58,Enamel);
        }
        if(!school)return;
        var centre=V(x,5.02f,face);
        // A small cast relief above the red name board.
        for(int i=0;i<10;i++){
            Vector3 Tip(int j) {
                float a=j*PI/5;
                float r=j%2==0?.51f:.225f;
                return centre+V(Sin(a)*r,Cos(a)*r,0);
            }
            m.Triangle(Tip(i),Tip(i+1),centre+V(0,0,side*.176f),i%2==0?0xe0301b:0xad2014,Enamel);
        }
    }
    public static void Gable(Model m,float half,float depth,int side,int f,string name,bool school) {
        float x=half*side;
        for(int i=-2;i<=2;i++) {
            float z=i*depth/5;
            if(i==0)continue;
            for(int j=-1;j<=1;j+=2) {
                m.Box(x+side*.233f,1.86f,z+j*.787f,.166f,2.04f,.102f,0xbd936c,Masonry);
                m.Box(x+side*.24f,1.86f+j*.967f,z,.344f,.152f,1.93f,Stone);
            }
            m.Box(x+side*.212f,1.86f,z,.043f,1.816f,1.439f,0x314346);
            m.Box(x+side*.249f,1.84f,z,.071f,1.794f,.066f,Pine);
            m.Box(x+side*.247f,2.29f,z,.081f,.068f,1.55f,Pine);
            m.Quad(V(x+side*.225f,.94f,z-.738f),V(x+side*.225f,.94f,z+.738f),
                   V(x+side*.225f,2.77f,z+.738f),V(x+side*.225f,2.77f,z-.738f),0x729795,Glass);
        }
        bool gallery=!school&&side<0&&f<4;
        if(gallery)return;
        m.Box(x+side*.18f,3.473f,0,.281f,.132f,depth+.301f,BrickRed,Masonry);
        m.Box(x+side*.203f,3.574f,0,.313f,.092f,depth+.467f,White);
        if(f>0) {
            m.Box(x+side*.189f,1.752f,0,.228f,3.422f,1.381f,0xba7659,Masonry);
            m.Box(x+side*.312f,1.824f,0,.09f,2.461f,.923f,Stone);
            m.Box(x+side*.357f,1.824f,0,.04f,2.27f,.759f,0x975339,Masonry);
            return;
        }
        m.Box(x+side*.894f,2.535f,0,2.06f,.207f,4.377f,Stone);
        m.Box(x+side*.888f,2.683f,0,2.145f,.099f,4.477f,Pine);
        m.Box(x+side*1.736f,3.07f,0,.138f,.727f,3.97f,Red,Wood);
        m.Sign(name,x+side*1.823f,3.068f,0,.454f,0xffedbf,-90*side);
        for(int k=-1;k<=1;k+=2)m.Box(x+side*.41f,1.246f,1.881f*k,.51f,2.492f,.379f,0x935e43,Masonry);
    }
}
