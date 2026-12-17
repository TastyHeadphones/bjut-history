using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

public sealed partial class Present {
    // Two distinct stadiums. The northern oval is set against the swimming
    // hall. The southern stand and canopy overlook the courts by Rixin Road.
    static void Sports(Model site) {
        Track(site,1097,498,false);
        Track(site,1152,921,true);
        var m=site.Child("Courts",Vector3.zero);
        void Court(float x,float y,bool tennis) {
            var p=At(x,y);
            float w=tennis?13.5f:16.2f,d=tennis?26.4f:29.6f;
            int paint=tennis?0x4b8299:0x396e97;
            m.Box(p.x,.041f,p.z,w+.86f,.063f,d+1.09f,0x387267);
            m.Box(p.x,.078f,p.z,w-1.16f,.021f,d-1,paint);
            m.Box(p.x,.094f,p.z,w-1.9f,.012f,.082f,White);
            for(int k=-1;k<=1;k+=2) {
                float end=p.z+k*(d*.5f-.88f);
                m.Box(p.x+(w*.5f-.91f)*k,.094f,p.z,.08f,.012f,d-1.73f,White);
                m.Box(p.x,.094f,end,w-1.77f,.012f,.08f,White);
                if(tennis) {
                    m.Box(p.x,.098f,p.z+k*6.4f,9.55f,.01f,.081f,White);
                    m.Box(p.x,.098f,p.z+k*3.19f,.076f,.01f,6.43f,White);
                    m.Box(p.x+k*4.75f,.098f,p.z,.081f,.01f,d-1.74f,White);
                    m.Box(p.x+k*6.2f,.58f,p.z,.063f,1.15f,.061f,Steel);
                    continue;
                }
                m.Box(p.x,1.6f,end,.127f,3.12f,.118f,Jade);
                m.Box(p.x,3.34f,end-k*.49f,1.95f,1.12f,.113f,White);
                m.Box(p.x,3.04f,end-k*.812f,.54f,.076f,.51f,Scarlet);
                m.Box(p.x,.09f,end-k*2.86f,4.8f,.012f,5.73f,0x528da3);
                Vector3 Arc(int i)=>V(p.x+6.28f*Cos(i*PI/24),.105f,end-k*(.731f+6.28f*Sin(i*PI/24)));
                for(int i=0;i<24;i++)m.Beam(Arc(i),Arc(i+1),.063f,White,0,.013f);
            }
            if(tennis) {
                m.Box(p.x,.59f,p.z,12.49f,.98f,.032f,0x344854,Glass);
                m.Box(p.x,1.086f,p.z,12.54f,.053f,.038f,Paper);
            }
        }
        for(int j=0;j<6;j++) {
            Court(1048+j*23,699,true);
            Court(1048+j*23,745,true);
        }
        for(int j=0;j<3;j++) {
            Court(1049+j*27,1137,false);
            Court(1049+j*27,1186,false);
            Court(1248,893+46*j,true);
        }
        for(int j=0;j<6;j++)Court(1187+j*27,1139,false);
        for(int j=0;j<4;j++)Court(1241+j*27,1090,false);
        m.Finish(false);
    }
    static void Track(Model site,float u,float v,bool south) {
        var m=site.Child(south?"South field":"North field",At(u,v));
        Vector3 Edge(float a,float r,float y)=>V(r*Sin(a),y,r*Cos(a)+(Cos(a)>0?42:-42));
        for(int i=0;i<98;i++) {
            float a=(i-.5f)*PI/49,b=(i+.5f)*PI/49;
            m.Triangle(V(0,.054f,0),Edge(a,46.6f,.054f),Edge(b,46.6f,.054f),0xb55447);
            m.Triangle(V(0,.062f,0),Edge(a,36.5f,.062f),Edge(b,36.5f,.062f),0x4b834b);
            for(int j=0;j<=8;j++){
                float r=36.58f+j*1.22f;
                m.Quad(Edge(a,r,.07f),Edge(a,r+.081f,.07f),Edge(b,r+.081f,.07f),Edge(b,r,.07f),White);
            }
        }
        for(int i=-6;i<=6;i++)m.Box(0,.068f,i*8.062f,67.75f,.009f,8.09f,i%2==0?0x538844:0x47743e);
        m.Box(0,.081f,0,68,.013f,.131f,White);
        Vector3 Circle(int i)=>V(9.15f*Cos(i*PI/24),.083f,9.15f*Sin(i*PI/24));
        for(int i=0;i<48;i++)m.Beam(Circle(i),Circle(i+1),.116f,White,0,.014f);
        for(int k=-1;k<=1;k+=2) {
            m.Box(k*34,.083f,0,.121f,.012f,105,White);
            m.Box(0,.083f,k*52.5f,68,.012f,.137f,White);
            m.Box(0,.083f,k*36,40.32f,.012f,.124f,White);
            m.Box(0,.083f,k*47,18.32f,.012f,.122f,White);
            for(int j=-1;j<=1;j+=2) {
                m.Box(j*20.16f,.083f,k*44.25f,.119f,.014f,16.5f,White);
                m.Box(j*9.16f,.083f,k*49.75f,.119f,.014f,5.52f,White);
                m.Box(j*3.66f,1.301f,k*52.5f,.126f,2.44f,.136f,White);
                var p=V(j*42,0,k*69);
                m.Tube(p,p+Vector3.up*21,.205f,.157f,Steel);
                for(int a=-3;a<=3;a++)for(int t=0;t<3;t++)
                    m.Box(p.x+a*.59f,20.6f+t*.71f,p.z-k*.17f,.505f,.563f,.45f,Ice,Lit);
                m.Glow(p+V(0,21.3f,-k*.23f),3.43f);
            }
            m.Box(0,2.52f,k*52.5f,7.45f,.134f,.141f,White);
            for(int j=-15;j<=15;j++)m.Beam(V(j*.242f,2.51f,k*52.5f),V(j*.242f,.084f,k*54.21f),.013f,White);
            for(int j=0;j<=10;j++)m.Box(0,2.51f-j*.24f,k*(52.5f+j*.17f),7.32f,.018f,.019f,White);
        }
        for(int i=0;i<9;i++)m.Block(-47-i*.74f,.228f*(i+1),0,.75f,.456f*(i+1),south?82:59,i%3==0?White:Screen);
        float reach=south?32:18;
        // Sawtooth-tensioned white fabric along the west stand in the photos.
        for(int j=-4;j<=4;j++) {
            float z=reach*j/4;
            m.Box(-53.6f,6.26f,z,.236f,12.52f,.24f,Steel);
            m.Beam(V(-53.6f,12.4f,z),V(-42,8.62f,z),.115f,White);
            if(j==4)continue;
            Vector3 Sail(int i,bool east)=>V(east?-42:-54.36f,(east?8.62f:10.83f)-Sin(i*PI/6)*.97f,z+i*reach/24);
            for(int i=0;i<6;i++)m.Quad(Sail(i,true),Sail(i,false),Sail(i+1,false),Sail(i+1,true),0xf2efe4,Linen);
        }
        m.Box(0,5.92f,84,16.6f,4.26f,.47f,0x192e35);
        m.Sign("北 京 工 业 大 学",0,7.06f,83.74f,.76f,White);
        m.Sign("16 : 10",0,5.49f,83.74f,1.53f,Amber);
        for(int k=-1;k<=1;k+=2)m.Box(k*6.49f,2,84,.28f,4,.281f,Steel);
        m.Finish();
    }
}
