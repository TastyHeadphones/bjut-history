using UnityEngine;
using static Model;
using static UnityEngine.Mathf;

// Small outdoor scenes, grouped by activity. The works, vegetable plots
// and bicycle shelter follow accounts B and C. The props are interpretations.
public static class Courts
{
    const int Cedar=0x895233, Umber=0x633a28, Jade=0x1e514b, Metal=0x4a4840,
              Ink=0x393128, Red=0xb32719, Paper=0xffe8ad, Straw=0xc78b47;
    static Vector3 Up=>Vector3.up;
    static void Basket(Model m,Vector3 p,bool full) {
        m.Tube(p,p+Up*.413f,.253f,.359f,0x9c6634,Wood,14);
        for(int j=0;j<7;j++){
            float h=j*.058f,r=.269f+h*.25f;
            m.Tube(p+Up*h,p+Up*(h+.031f),r,r+.007f,Straw,Wood,14,false);
        }
        for(int j=0;j<10;j++){
            float a=j*PI*.2f;
            var u=V(Cos(a),0,Sin(a));
            m.Beam(p+u*.27f,p+u*.371f+Up*.421f,.02f,0xe0a861,Wood);
        }
        for(int k=-1;k<=1;k+=2){
            var v=p+Up*.435f+Vector3.right*(.336f*k);
            m.Box(v.x,v.y+.071f,v.z,.026f,.027f,.265f,Umber,Wood);
            for(int s=-1;s<=1;s+=2)m.Box(v.x,v.y,v.z+s*.128f,.026f,.166f,.028f,Umber,Wood);
        }
        if(!full)return;
        for(int j=0;j<4;j++)Roadside.Cabbage(m,p+V(Cos(1.57f*j)*.182f,.339f,Sin(1.57f*j)*.182f),.211f);
        Roadside.Cabbage(m,p+Up*.49f,.187f);
    }
    public static void Bucket(Model m,Vector3 p,float size) {
        var a=p+Up*(.424f*size);
        m.Tube(p,a,.174f*size,.225f*size,0x74736b,Enamel,14,false);
        m.Tube(p+Up*.26f*size,p+Up*.272f*size,.202f*size,.206f*size,0x284b42,Enamel,14);
        for(int j=0;j<3;j++) {
            var ring=p+Up*(.057f+j*.176f)*size;
            float r=(.197f+j*.024f)*size;
            m.Tube(ring,ring+Up*.023f*size,r,r,Metal,Enamel,14,false);
        }
        Vector3 Grip(float t)=>a+size*V(.23f*Cos(t),.255f*Sin(t)-.051f,0);
        for(int j=0;j<12;j++)m.Beam(Grip(j*PI/12),Grip((j+1)*PI/12),.015f*size,Ink,Enamel);
        m.Shade(p.x,p.y,p.z,.68f*size,.691f*size);
    }
    static void Cart(Model parent,Vector3 position,float heading,bool harvest) {
        var m=parent.Child(harvest?"Winter stores":"Building work",position,heading);
        m.Shade(0,.019f,0,2.09f,3.19f,.49f);
        m.Barrier(0,.495f,0,1.41f,.98f,1.89f);
        for(int k=-1;k<=1;k+=2){
            Vector3 axle=V(k*.765f,.462f,0);
            Vector3 Rim(float a)=>axle+V(0,.433f*Cos(a),.433f*Sin(a));
            for(int j=0;j<24;j++) {
                var a=Rim(j*PI/12);
                m.Beam(a,Rim((j+1)*PI/12),.079f,0x2d2921);
                if(j%2==0)m.Beam(axle,a,.034f,Cedar,Wood);
            }
            m.Tube(axle,axle+Vector3.right*(k*.136f),.105f,.08f,Metal,Enamel,10);
            m.Box(k*.518f,.542f,.592f,.092f,.141f,3.163f,Umber,Wood);
            m.Box(k*.501f,.284f,.808f,.092f,.571f,.091f,Umber,Wood);
            for(int j=-1;j<=1;j++)
                m.Box(k*.627f,.94f,.854f*j,.071f,.698f,.076f,Umber,Wood);
            for(int j=0;j<3;j++){
                m.Box(k*.581f,.811f+j*.164f,0,.056f,.143f,1.827f,Cedar,Wood);
                m.Box(0,.811f+j*.164f,-k*.933f,1.265f,.143f,.045f,0xa2734a,Wood);
            }
        }
        for(int j=-3;j<=3;j++)m.Box(j*.175f,.669f,0,.167f,.098f,1.942f,0xc0844e,Wood);
        if(harvest) {
            for(int k=-1;k<=1;k+=2)Basket(m,V(0,.73f,k*.43f),true);
            Basket(m,V(1.377f,.022f,-.582f),true);
        } else {
            for(int j=0;j<3;j++)for(int i=0;i<4;i++)
                m.Box(.31f-.214f*i,1.211f+j*.106f,-.45f,.197f,.104f,.816f,j==1?0xa65b34:0x804230,Masonry);
            m.Box(0,.951f,-.164f,1.11f,.512f,1.341f,0x7d3a26,Masonry);
        }
        m.Finish();
    }
    static void Works(Model site,float x,float z,float yaw) {
        var m=site.Child("Unfinished services",V(x,0,z),yaw);
        m.Block(0,.398f,0,2.11f,.796f,1.13f,0x994e36,Masonry);
        for(int j=-4;j<=4;j++)for(int k=0;k<=3;k++)
            if((k+j)%3!=0)m.Box(j*.224f,.854f,k*.248f-.412f,.218f,.098f,.231f,k%2==1?0xb16042:0x934630,Masonry);
        for(int i=-1;i<=1;i++) {
            var a=V(-1.83f+.18f*i,.339f,1.312f+i*.667f);
            var b=a+Vector3.right*3.3f;
            m.Tube(a,b,.309f,.307f,0x9f8f75,0,14,false);
            m.Tube(a+Vector3.right*.048f,b-Vector3.right*.046f,.24f,.24f,0x413e32,0,14,false);
            m.Tube(a,a+Vector3.right*.046f,.31f,.236f,0xbbad91,0,14,false);
            m.Tube(b,b-Vector3.right*.046f,.31f,.236f,0xbbad91,0,14,false);
            m.Tube(a+Vector3.right*1.391f,b-Vector3.right*1.392f,.256f,.253f,0x201d1b,0,14);
        }
        m.Barrier(-.166f,.28f,1.312f,3.22f,.564f,1.95f);
        m.Shade(0,.021f,.58f,4.38f,4.82f,.56f);
        m.Finish();
    }
    static void Basin(Model m,Vector3 a) {
        m.Tube(a,a+.147f*Up,.166f,.258f,0xffedc7,Enamel,18,false);
        m.Tube(a+Up*.14f,a+.159f*Up,.261f,.259f,0x26527c,Enamel,18,false);
        m.Tube(a+.053f*Up,a+.067f*Up,.211f,.212f,0x6c9d94,Enamel,18);
        m.Shade(a.x,a.y,a.z,.629f,.719f);
    }
    static void FieldWell(Model parent) {
        var m=parent.Child("Washing in the fields",V(9.65f,0,106.18f),-28);
        m.Block(0,.109f,0,1.548f,.201f,1.53f,0x806550,Masonry);
        m.Tube(V(0,.183f,0),V(0,.831f,0),.675f,.642f,0x995b44,Masonry,16);
        m.Tube(V(0,.812f,0),V(0,.877f,0),.714f,.709f,0xd8b887,0,16);
        m.Tube(V(0,.877f,0),V(0,.887f,0),.492f,.488f,0x1d403d,Enamel,16);
        m.Barrier(0,.48f,0,1.261f,.96f,1.26f);
        for(int k=-1;k<=1;k+=2)m.Box(.788f*k,1.07f,.027f,.113f,2.14f,.135f,Cedar,Wood);
        m.Box(0,2.13f,0,2.1f,.133f,.143f,Cedar,Wood);
        m.Tube(V(-.062f,2.09f,0),V(-.062f,.932f,0),.018f,.018f,Straw);
        Bucket(m,V(-1.074f,.051f,-.433f),1);
        Basin(m,V(.71f,.028f,-1.115f));
        Basin(m,V(1.076f,.038f,-.644f));
        m.Box(.255f,1.928f,0,.312f,.556f,.184f,0xc9bfa9,Check);
        m.Shade(0,.021f,0,2.41f,2.13f);
        m.Finish();
    }
    static void Linen(Model root,Vector3 point,float angle) {
        var m=root.Child("Washing line",point,angle);
        const int count=7;
        Vector3 Wire(float x)=>V(x,2.659f-.366f*Cos(x*PI/10),0);
        for(int k=-1;k<=1;k+=2) {
            m.Tube(V(k*5,0,0),V(k*5,2.821f,0),.073f,.049f,Cedar,Wood);
            m.Barrier(k*5,1.34f,0,.114f,2.68f,.116f);
            m.Beam(V(k*5,2.152f,0),V(k*5.758f,0,0),.083f,Cedar,Wood);
        }
        for(int j=-10;j<10;j++)m.Beam(Wire(j*.5f),Wire((j+1)*.5f),.025f,Umber);
        int[] dyes={0xf0deba,0x7eab9b,0xefdca6,0xffedcb,0xd85934,0xefc3a3,0x428582};
        for(int i=0;i<count;i++){
            float x=1.36f*(i-3),w=i%3==0?1.294f:.792f,h=i%3==0?1.52f:.966f;
            Vector3 At(int j,float v) {
                float t=x+(j/14f-.5f)*w;
                return Wire(t)+V(.073f*v*Sin(i),-v*(h+Sin(j*1.37f)*.028f),(.007f+.085f*v)*Cos(j*1.48f));
            }
            for(int j=0;j<14;j++){
                var a=At(j,1);var b=At(j+1,1);
                m.Quad(a,b,At(j+1,.871f),At(j,.871f),dyes[i],Model.Linen,.458f,.529f);
                m.Quad(At(j,.871f),At(j+1,.871f),At(j+1,.833f),At(j,.833f),i%2==0?0x784934:Paper,Model.Linen,.529f,.548f);
                m.Quad(At(j,.833f),At(j+1,.833f),At(j+1,0),At(j,0),dyes[i],Model.Linen,.548f,1);
            }
            for(int k=-1;k<=1;k+=2){
                var pin=Wire(x+k*w*.392f);
                m.Box(pin.x,pin.y,0,.037f,.165f,.051f,0xaa6231,Wood);
            }
        }
        Basin(m,V(-4.31f,.021f,.651f));Bucket(m,V(-3.781f,.021f,.686f),.96f);
        m.Finish();
    }
    // These are original notice designs, without an invented lecture date.
    public static readonly Vector3[] Boards={V(10.84f,0,79.376f),V(-41.44f,0,51.77f),V(34.14f,0,16.15f),V(-35.29f,0,-21.54f)};
    static void Notices(Model parent,Vector3 p,float yaw,bool arrivals) {
        var m=parent.Child(arrivals?"New arrivals":"Wall newspaper",p,yaw);
        m.Block(0,1.704f,0,4.476f,1.825f,.131f,Cedar,Wood);
        m.Box(0,1.705f,-.082f,4.305f,1.667f,.057f,Jade,Chalk);
        m.Cuboid(V(0,2.749f,0),V(4.981f,0,0),V(0,.111f,0),V(0,.149f,.85f),0x4a5545);
        m.Box(0,2.643f,-.368f,4.985f,.08f,.129f,Red,Wood);
        for(int k=-1;k<=1;k+=2) {
            m.Block(k*1.949f,1.322f,.088f,.128f,2.644f,.151f,0x684331,Wood);
            m.Box(k*1.947f,.162f,.073f,.372f,.324f,.425f,0xb48665,Masonry);
            m.Beam(V(k*1.95f,1.35f,.089f),V(k*1.955f,.064f,.842f),.073f,Cedar,Wood);
        }
        m.Box(0,2.256f,-.119f,3.993f,.432f,.031f,Red);
        m.Sign(arrivals?"欢 迎 新 同 学":"校 园 板 报",0,2.262f,-.148f,.307f,0xffedb9);
        for(int k=-1;k<=1;k+=2) {
            m.Box(k*1.576f,2.255f,-.145f,.67f,.017f,.014f,Paper);
            m.Box(k*1.576f,2.204f,-.145f,.49f,.009f,.014f,Paper);
            for(int j=0;j<5;j++) {
                Vector3 Ray(float n,float r)=>V(k*1.02f+r*Sin(n*PI*.4f),2.256f+r*Cos(n*PI*.4f),-.155f);
                m.Triangle(Ray(j,.126f),Ray(j+.5f,.054f),Ray(j+2,.126f),Paper);
            }
        }
        string[] labels=arrivals?new[]{"机械","电机","无线电","化工","数理"}:new[]{"制图","高数","借阅","化学","自习"};
        for(int j=-2;j<=2;j++) {
            float x=j*.793f,y=1.444f+.048f*Sin(j*6.981f);
            m.Box(x,y,-.133f,.661f,.933f,.021f,j==0?0xe59867:0xf6dbac);
            m.Sign(labels[j+2],x,y+.312f,-.149f,.139f,Red);
            for(int i=0;i<9;i++)
                m.Box(x,y+.154f-i*.057f,-.152f,.37f+.137f*Cos(i*2.58f+j),.011f,.017f,Ink);
            m.Tube(V(x+.172f,y-.341f,-.149f),V(x+.172f,y-.341f,-.163f),.067f,.069f,Red,0,12);
        }
        m.Shade(0,.028f,.03f,5.27f,1.45f,.43f);
        m.Finish();
    }
    public static void Build(Model site) {
        FieldWell(site);
        // The eastern and western plots remain clear of the later dorms.
        Cart(site,V(44.411f,.01f,66.143f),13,true);
        Cart(site,V(10.78f,.02f,76.16f),132,false);
        Cart(site,V(-98.49f,.01f,-18.38f),-43,true);
        Works(site,-11.61f,15.355f,2);
        Works(site,12.11f,81.12f,182);
        Works(site,-80.64f,49.94f,178);
        Works(site,-22.31f,-55.81f,-7);
        Linen(site,V(-23.81f,0,39.82f),-3);
        Linen(site,V(-57.73f,0,49.28f),2);
        Linen(site,V(-25.08f,0,48.48f),5);
        Notices(site,Boards[3],156,false);
        Notices(site,Boards[0],152,true);
        Notices(site,Boards[1],8,false);
        Notices(site,Boards[2],-14,false);
        var m=site.Child("By the first well",V(46.8f,0,63));
        Basin(m,V(1.345f,.043f,.856f));
        Bucket(m,V(.691f,.039f,1.543f),1.12f);
        m.Box(-.83f,1.537f,0,.46f,.874f,.264f,0xfad9a8,Check);
        m.Box(-.83f,1.19f,.134f,.46f,.031f,.023f,Red);
        for(int i=-10;i<=10;i++)m.Tube(V(i*.043f,1.94f,0),V(i*.043f+.036f,1.94f,0),.177f,.171f,0xb47942,Wood,10);
        m.Shade(0,.024f,0,3.874f,3.544f);
        m.Finish();
    }
}
