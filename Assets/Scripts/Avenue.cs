using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

public sealed partial class Present
{
    void Landscape(Model site) {
        // A reflected view of Moon Lake, with a narrow stone lip.
        var water=site.Child("Moon Lake",Lake);
        water.root.layer=Garden.WaterLayer;
        var garden=site.Child("Willows and poplars",Vector3.zero);
        Vector3 Edge(int i,float r)=>V(Sin(i*PI/36)*r,.082f,Cos(i*PI/36)*r);
        for(int i=0;i<72;i++) {
            water.Triangle(V(0,.082f,0),Edge(i,13.85f),Edge(i+1,13.85f),0x44918c,Water);
            var a=Edge(i,13.98f)+Lake;var b=Edge(i+1,13.98f)+Lake;
            garden.Beam(a,b,.36f,0xc5b9a7);
            garden.Beam(a+Vector3.up*.18f,b+Vector3.up*.18f,.143f,White);
            garden.Quad(Edge(i,14)+Lake,Edge(i+1,14)+Lake,Edge(i+1,17)+Lake,Edge(i,17)+Lake,0xb7a88b,Granite);
            if(i%5==0&&Abs(i-36)>6) {
                var q=Edge(i,19.09f)+Lake;
                Tree(garden,q,R(8.8f,12.5f),false,true);
                for(int j=-6;j<7;j++){
                    var p=Edge(i+j,13.25f)+Lake;
                    var r=V(.061f,0,.11f);
                    garden.Quad(p-r,p+r,p+r*.45f+Vector3.up*R(.29f,.73f),p+Vector3.up*.59f,0x487d56,Reed);
                }
            }
        }
        LakeGarden(garden);
        water.Finish(false);
        FinishGrove(garden);
        // The avenue is the brightest band of yellow in the modern view.
        for(int group=0;group<9;group++) {
            var m=site.Child("Ginkgo Avenue "+group,Vector3.zero);
            for(int j=0;j<6;j++) {
                float x=410+group*119.4f+j*19.9f;
                if(Abs(x-670)<15||Abs(x-1020)<15||Abs(x-1181)<15)continue;
                foreach(int k in new[]{-1,1}) {
                    var p=At(x,657+k*16.48f);
                    Tree(m,p,R(10.98f,15.37f),true);
                    m.Box(p.x,.076f,p.z,1.37f,.036f,1.39f,0x47483c);
                    for(int t=-3;t<=3;t++)m.Box(p.x+.17f*t,.101f,p.z,.085f,.023f,1.24f,0x847459);
                    var bed=p+V(3.46f,0,-k*1.71f);
                    bool rack=k<0 && x>712 && x<747;
                    if(j%2==0 && !rack && Free(bed,2.26f) && !DoorPath(bed,2.36f))FlowerBox(m,bed,4.3f,1.12f);
                    for(int n=0;n<97;n++){
                        float z=R(-1,1)*R(0,1)*5.91f;
                        var u=p+V(R(-4,4),Abs(z)<1.63f?.104f:.068f,z);
                        Fan(m,u,R(.057f,.143f));
                    }
                }
            }
            FinishGrove(m);
        }
        void Row(float x,float y,float x2,float y2,int count) {
            var m=site.Child("Tree walk",Vector3.zero);
            for(int i=0;i<count;i++)Tree(m,Vector3.Lerp(At(x,y),At(x2,y2),i/(count-1f)),R(7.02f,13.5f),false);
            FinishGrove(m);
        }
        Plantings(site);
        Row(454,276,919,276,23);Row(700,377,911,377,10);
        Row(681,390,681,633,11);Row(469,386,469,280,6);
        Row(1025,670,1025,1045,15);Row(1194,385,1194,635,13);
        Row(433,91,433,989,39);Row(379,106,379,1404,43);
        Row(1266,715,1366,992,12);Row(1438,1206,1510,1386,8);
        Row(1034,1385,1151,1392,6);Row(1265,1399,1418,1399,8);
        Row(883,108,492,108,16);Row(735,1084,994,1084,11);
        Row(782,1289,782,1363,6);Row(799,1048,949,1048,8);
        for(int k=-1;k<=1;k+=2) {
            Row(671+k*73,1213,671+k*73,1390,9);
            Row(672+k*81,758,672+k*81,936,10);
            Row(672+k*69,961,672+k*69,1043,5);
            Row(671+k*39,1231,671+k*39,1325,5);
        }
    }
    static void Sports(Model site) {
        foreach(var center in new[]{At(1097,501),At(1152,897)}) {
            var m=site.Child("Running track",center);
            Vector3 Edge(float theta,float r,float height)=>V(r*Sin(theta),height,r*Cos(theta)+(Cos(theta)>0?23:-23));
            for(int i=0;i<74;i++) {
                float a=(i-.5f)*2*PI/74,b=(i+.5f)*2*PI/74;
                m.Triangle(V(0,.053f,0),Edge(a,27,.053f),Edge(b,27,.053f),0xc94e3e);
                m.Triangle(V(0,.062f,0),Edge(a,19.5f,.062f),Edge(b,19.5f,.062f),0x438d51);
                for(int j=0;j<=7;j++){
                    float r=19.6f+j*1.016f;
                    m.Quad(Edge(a,r,.069f),Edge(a,r+.081f,.069f),Edge(b,r+.081f,.069f),Edge(b,r,.069f),White);
                }
            }
            Pitch(m);
            m.Box(0,.081f,0,36,.013f,.127f,White);
            for(int k=-1;k<=1;k+=2) {
                m.Box(k*18,.081f,0,.125f,.012f,60,White);
                m.Box(0,.081f,30*k,36,.012f,.138f,White);
                for(int j=-1;j<=1;j+=2)m.Box(j*3.16f,1.1f,30*k,.126f,2.2f,.136f,White);
                m.Box(0,2.2f,30*k,6.42f,.143f,.141f,White);
            }
            for(int i=0;i<9;i++)m.Block(-28-i*.688f,.24f*(i+1),0,.77f,.48f*(i+1),56,i%3==0?White:Screen);
            m.Box(-30,9,0,11,.256f,57,White);
            for(int i=-3;i<=3;i++){
                m.Beam(V(-33,7.16f,i*9),V(-25,8.81f,i*9),.183f,Steel);
                m.Box(-28,8.773f,i*9,6.14f,.084f,.188f,Ice,Lit);
            }
            m.Box(-24.41f,8.83f,0,.12f,.614f,57,0xb34132);
            for(int i=-3;i<=3;i++)m.Box(-33,4.5f,i*9,.29f,9,.29f,Stone);
            m.Finish();
        }
        var c=site.Child("Courts and nets",Vector3.zero);
        for(int j=0;j<11;j++) {
            var p=j<5?At(1057+30*j,725):At(1050+(j-5)*47,1122);
            c.Box(p.x,.05f,p.z,11,.05f,20,j<5?0x2d9687:0xb75d49);
            c.Box(p.x,.08f,p.z,10,.01f,.082f,White);
            for(int k=-1;k<=1;k+=2){
                c.Box(p.x+5*k,.08f,p.z,.08f,.01f,19,White);
                c.Box(p.x,.08f,p.z+9.5f*k,10,.01f,.08f,White);
                c.Box(p.x,1.55f,p.z+k*9.38f,.126f,3.1f,.117f,Jade);
                c.Box(p.x,3.34f,p.z+k*9.18f,1.95f,1.12f,.113f,White);
                c.Box(p.x,3.04f,p.z+k*8.83f,.54f,.076f,.51f,Scarlet);
            }
        }
        c.Finish();
    }
    static void Pitch(Model m) {
        Vector3 Arc(int n)=>V(6.72f*Cos(n*PI/24),.084f,6.72f*Sin(n*PI/24));
        for(int i=0;i<48;i++)m.Beam(Arc(i),Arc(i+1),.088f,White,0,.013f);
        for(int i=0;i<11;i++)m.Box(0,.068f,-28+i*5.6f,35.87f,.009f,2.81f,0x3d8558);
        for(int k=-1;k<=1;k+=2){
            m.Box(0,.081f,k*20,19,.018f,.11f,White);
            m.Box(0,.081f,k*26,10,.018f,.11f,White);
            for(int j=-1;j<=1;j+=2){
                m.Box(j*9.5f,.081f,k*25,.11f,.018f,10,White);
                m.Box(j*5,.081f,k*28,.11f,.018f,4,White);
                var p=V(j*21.1f,0,k*39);
                m.Tube(p,p+Vector3.up*14,.166f,.099f,Steel);
                m.Box(p.x,14.322f,p.z,2.77f,1.499f,.29f,Steel);
                for(int a=-2;a<=2;a++)for(int v=0;v<2;v++){
                    m.Box(p.x+a*.53f,14.022f+v*.64f,p.z-k*.165f,.425f,.467f,.084f,Ice,Lit);
                }
                m.Glow(p+V(0,14.299f,-k*.22f),2.68f);
            }
            for(int j=-14;j<=14;j++)m.Beam(V(j*.223f,2.189f,k*30),V(j*.223f,.084f,k*31.78f),.014f,White);
            for(int j=0;j<10;j++)m.Box(0,2.189f-j*.209f,k*(30+j*.169f),6.27f,.018f,.018f,White);
        }
        m.Box(0,5.92f,48.2f,11.6f,3.84f,.413f,0x192e35);
        m.Sign("北 京 工 业 大 学",0,7.05f,47.96f,.64f,White);
        m.Sign("16 : 10",0,5.489f,47.96f,1.53f,Amber);
        for(int k=-1;k<=1;k+=2)m.Box(k*4.39f,2,48.2f,.28f,4,.281f,Steel);
    }

    void FurnishGrounds(Model site) {
        Evening(site);
        var m=site.Child("Four ten",Vector3.zero);
        void Gate(float x,float y,float yaw) {
            var g=site.Child("Gate",At(x,y),yaw);
            for(int k=-1;k<=1;k+=2) {
                g.Block(k*12.45f,1.18f,0,11,2.36f,1.54f,Stone,Masonry);
                g.Block(k*6.67f,1.99f,0,.98f,4,.98f,Steel);
                g.Box(k*12.45f,2.47f,0,11,.21f,1.78f,White);
                g.Sign("北京工业大学",k*12.45f,1.528f,-.79f,1.083f,0xce2e1a);
                g.Sign("BEIJING UNIVERSITY OF TECHNOLOGY",k*12.45f,.68f,-.796f,.224f,Steel);
                g.Box(k*12.45f,.187f,-.843f,11,.37f,.28f,0x554f4b);
                g.Box(k*6.67f,4.11f,0,1.21f,.259f,1.2f,White);
                g.Box(k*6.67f,3.77f,0,1.046f,.14f,1.04f,Amber,Lit);
                g.Box(k*5.96f,3.861f,0,1.78f,.098f,.063f,Steel);
                Lantern(g,k*5.29f,3.242f,0,.49f,3.87f);
                g.Spill(k*5.29f,0,.68f);
                for(int j=-2;j<=2;j++){
                    float u=k*(12.45f+j*1.86f);
                    g.Box(u,.28f,-1.29f,.38f,.27f,.32f,Steel);
                    g.Box(u,.424f,-1.29f,.351f,.033f,.3f,Amber,Lit);
                    g.Glow(V(u,.53f,-1.29f),.862f);
                }
            }
            g.Finish();
        }
        Gate(670,1413,0);Gate(979,99,180);Gate(399,451,90);
        var court=site.Child("South Gate court",At(670,1413));
        var oldState=Random.state;
        for(int k=-1;k<=1;k+=2) {
            FlowerBox(court,V(k*12.51f,0,-2.39f),9.73f,1.34f);
            for(int j=0;j<6;j++){
                float x=k*(4.33f+j*2.34f);
                court.Tube(V(x,.02f,-5.82f),V(x,.764f,-5.82f),.111f,.092f,Steel);
                court.Tube(V(x,.56f,-5.82f),V(x,.66f,-5.82f),.117f,.114f,Amber,Lit);
            }
            for(int j=0;j<2;j++) {
                float x=k*(18.69f+j*7.4f);
                court.Box(x,3.51f,-1.78f,.131f,7,.145f,Steel);
                court.Box(x,7.02f,-1.78f,2.04f,.122f,.138f,Steel);
                for(int d=-1;d<=1;d+=2)Lantern(court,x+d*.79f,6.31f,-1.78f,.477f,7);
            }
        }
        Random.state=oldState;
        Detail(court.Finish().GetComponent<MeshRenderer>(),119);
        for(int i=0;i<Boards.Length;i++) {
            var p=Boards[i];
            m.Block(p.x,1.13f,p.z,2.28f,2.26f,.24f,Steel);
            m.Box(p.x,1.36f,p.z-.13f,2.09f,1.57f,.03f,0x135478,Lit);
            m.Spill(p.x,p.z-.56f,.37f);
            m.Sign("校园资讯    "+(i+1).ToString("00"),p.x,1.92f,p.z-.161f,.207f,White);
            m.Sign("16 : 10",p.x,1.41f,p.z-.161f,.44f,White);
            m.Sign("平乐园    2024",p.x,.853f,p.z-.161f,.165f,Ice);
        }
        for(int i=0;i<68;i++){
            var p=i<24?At(480+i*37,636):i<40?At(1032,692+42*(i-24)):i<56?At(454+(i-40)*40,1050):At(619+(i%2)*101,1214+(i-56)/2*30);
            if(!Free(p,1.1f)||DoorPath(p,.26f))continue;
            m.Tube(p,p+Vector3.up*5.69f,.114f,.06f,Steel);
            m.Box(p.x,5.73f,p.z-.76f,.32f,.146f,1.71f,Steel);
            m.Box(p.x,5.645f,p.z-1,.285f,.065f,1.08f,Ice,Lit);
            m.Glow(p+V(0,5.5f,-1),1.89f);
            m.Spill(p.x,p.z-1,.68f);
            if(i>=24&&i<56&&i%2==0)FestivalPole(m,p,0);
        }
        for(int i=0;i<15;i++) {
            var p=At(489+i*43,680);
            if(!Free(p,1.72f)||DoorPath(p,1.43f))continue;
            m.Block(p.x,.311f,p.z,2.88f,.46f,.71f,0xab7042,Wood);
            m.Box(p.x,.805f,p.z-.33f,2.86f,.44f,.083f,0x895134,Wood);
        }
        for(int j=0;j<3;j++)for(int i=0;i<8;i++){
            var p=j==0?At(725+i*2.56f,635):j==1?At(621+i*2.72f,949):At(581+i*2.66f,379);
            if(DoorPath(p,1.21f))continue;
            Detail(Yard.Bicycle(m,p.x,p.z,60+R(-6,6),true),78);
        }
        var sign=At(790,642);
        m.Box(sign.x,1.73f,sign.z,.11f,3.46f,.11f,Steel);
        m.Box(sign.x,3.12f,sign.z,3.72f,.911f,.147f,Screen);
        m.Sign("银 杏 大 道",sign.x,3.21f,sign.z-.083f,.391f,White);
        m.Sign("G I N K G O    A V E",sign.x,2.89f,sign.z-.083f,.172f,White);
        m.Finish();
    }
}
