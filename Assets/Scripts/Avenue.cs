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
            garden.Quad(Edge(i,14)+Lake,Edge(i+1,14)+Lake,Edge(i+1,17)+Lake,Edge(i,17)+Lake,0xaf9e85,Tile);
            if(i%5==0&&Abs(i-36)>6) {
                var q=Edge(i,19.51f)+Lake;
                Tree(garden,q,R(6.8f,10.5f),false);
                for(int j=-6;j<7;j++){
                    var p=Edge(i+j,13.25f)+Lake;
                    var r=V(.061f,0,.11f);
                    garden.Quad(p-r,p+r,p+r*.45f+Vector3.up*R(.29f,.73f),p+Vector3.up*.59f,0x487d56,Reed);
                }
            }
        }
        water.Finish(false);
        garden.Finish();
        // The avenue is the brightest band of yellow in the modern view.
        for(int group=0;group<9;group++) {
            var m=site.Child("Ginkgo Avenue "+group,Vector3.zero);
            for(int j=0;j<6;j++) {
                float x=472+group*108+j*18;
                if(Abs(x-670)<15||Abs(x-1020)<15||Abs(x-1181)<15)continue;
                foreach(int k in new[]{-1,1}) {
                    var p=At(x,657+k*15.69f);
                    Tree(m,p,R(9.28f,13.66f),true);
                    for(int n=0;n<44;n++){
                        var u=p+V(R(-3,3),.053f,-k*R(0,4));
                        m.Triangle(u,u+V(.086f,.01f,.05f),u+V(-.03f,.016f,.138f),Pick(0xffcd3d,0xf89f23,0xdd9230));
                    }
                }
            }
            m.Finish();
        }
        void Row(float x,float y,float x2,float y2,int count) {
            var m=site.Child("Tree walk",Vector3.zero);
            for(int i=0;i<count;i++)Tree(m,Vector3.Lerp(At(x,y),At(x2,y2),i/(count-1f)),R(7.02f,13.5f),false);
            m.Finish();
        }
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
    void Tree(Model m,Vector3 p,float h,bool gold) {
        // Keep branches outside newly accessible wings. Clip only the side
        // facing a nearby wall so the tree still arches over the road.
        float west=-40,east=40,south=-40,north=40;
        foreach(var b in sections) {
            var r=b.Origin-p;
            float dx=Abs(r.x)-b.Width*.5f,dz=Abs(r.z)-b.Depth*.5f;
            if(dx>h||dz>h)continue;
            if(Max(dx,dz)<.82f)return;
            if(dx>dz) {
                if(r.x>0)east=Min(east,dx-.47f);else west=Max(west,.47f-dx);
            } else {
                if(r.z>0)north=Min(north,dz-.47f);else south=Max(south,.47f-dz);
            }
        }
        Vector3 Trim(Vector3 v)=>V(p.x+Clamp(v.x-p.x,west,east),v.y,p.z+Clamp(v.z-p.z,south,north));
        var axis=Vector3.up*h;
        int c=gold?Pick(0xffc62d,0xfbbf35,0xf29c1d):Pick(0x46754d,0x818941,0xbd641d,0x53803e,0x789039);
        m.Tube(p,p+axis*.88f,.198f,.059f,0x514039,Wood,6,false);
        m.Tube(p,p+Vector3.up*1.14f,.21f,.191f,White,0,6,false);
        m.Barrier(p.x,1,p.z,.32f,2,.32f);
        m.Shade(p.x,.056f,p.z,4.6f,3.74f,.48f);
        for(int i=0;i<(gold?14:8);i++){
            float a=i*2.4f,t=R(.48f,.94f);
            var dir=V(Sin(a),0,Cos(a));
            var tip=p+axis*t+dir*h*(1.19f-t)*R(.27f,.53f);
            m.Beam(p+axis*(t-.222f),Trim(tip),.064f,0x584438,Wood);
            for(int j=0;j<(gold?7:4);j++){
                var b=tip+Random.insideUnitSphere*.78f;
                float s=R(.72f,1.54f)*h*.135f;
                var u=V(Sin(j*1.2f),R(-.48f,.48f),Cos(j*1.2f))*s;
                var v=V(Cos(j*1.2f),R(.65f,1.39f),-Sin(j*1.2f))*s;
                m.Quad(Trim(b-u),Trim(b-v),Trim(b+u),Trim(b+v),gold&&j%3==0?0xffdf52:c,Crown,.4f,1);
            }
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
            m.Box(0,.081f,0,36,.013f,.127f,White);
            for(int k=-1;k<=1;k+=2) {
                m.Box(k*18,.081f,0,.125f,.012f,60,White);
                m.Box(0,.081f,30*k,36,.012f,.138f,White);
                for(int j=-1;j<=1;j+=2)m.Box(j*3.16f,1.1f,30*k,.126f,2.2f,.136f,White);
                m.Box(0,2.2f,30*k,6.42f,.143f,.141f,White);
            }
            for(int i=0;i<9;i++)m.Block(-28-i*.688f,.24f*(i+1),0,.77f,.48f*(i+1),56,i%3==0?White:Screen);
            m.Box(-30,9,0,11,.256f,57,White);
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
    void FurnishGrounds(Model site) {
        var m=site.Child("Four ten",Vector3.zero);
        void Gate(float x,float y,float yaw) {
            var g=site.Child("Gate",At(x,y),yaw);
            for(int k=-1;k<=1;k+=2) {
                g.Block(k*12.45f,1.18f,0,11,2.36f,1.54f,Stone,Masonry);
                g.Block(k*6.67f,1.99f,0,.98f,4,.98f,Steel);
                g.Box(k*12.45f,2.47f,0,11,.21f,1.78f,White);
                g.Sign("北京工业大学",k*12.45f,1.32f,-.79f,1.12f,Scarlet);
            }
            g.Finish();
        }
        Gate(670,1413,0);Gate(979,99,180);Gate(399,451,90);
        for(int i=0;i<Boards.Length;i++) {
            var p=Boards[i];
            m.Block(p.x,1.13f,p.z,2.28f,2.26f,.24f,Steel);
            m.Box(p.x,1.36f,p.z-.13f,2.09f,1.57f,.03f,0x135478,Lit);
            m.Sign("校园资讯    "+(i+1).ToString("00"),p.x,1.92f,p.z-.161f,.207f,White);
            m.Sign("16 : 10",p.x,1.41f,p.z-.161f,.44f,White);
            m.Sign("平乐园    2024",p.x,.853f,p.z-.161f,.165f,Ice);
        }
        for(int i=0;i<68;i++){
            var p=i<24?At(480+i*28,641):i<40?At(1032,692+42*(i-24)):i<56?At(454+(i-40)*40,1050):At(619+(i%2)*101,1214+(i-56)/2*30);
            if(RoomAt(p,1.1f)!=null)continue;
            m.Tube(p,p+Vector3.up*5.69f,.114f,.06f,Steel);
            m.Box(p.x,5.73f,p.z-.76f,.32f,.146f,1.71f,Steel);
            m.Box(p.x,5.645f,p.z-1,.285f,.065f,1.08f,Ice,Lit);
            m.Glow(p+V(0,5.5f,-1),.94f);
        }
        for(int i=0;i<15;i++) {
            var p=At(489+i*43,674);
            m.Block(p.x,.311f,p.z,2.88f,.46f,.71f,0xab7042,Wood);
            m.Box(p.x,.805f,p.z-.33f,2.86f,.44f,.083f,0x895134,Wood);
        }
        for(int j=0;j<3;j++)for(int i=0;i<8;i++){
            var p=j==0?At(741+i*2.56f,644):j==1?At(621+i*2.72f,949):At(581+i*2.66f,379);
            Yard.Bicycle(m,p.x,p.z,60+R(-6,6),true);
        }
        var sign=At(790,642);
        m.Box(sign.x,1.73f,sign.z,.11f,3.46f,.11f,Steel);
        m.Box(sign.x,3.12f,sign.z,3.72f,.911f,.147f,Screen);
        m.Sign("银 杏 大 道",sign.x,3.21f,sign.z-.083f,.391f,White);
        m.Sign("G I N K G O    A V E",sign.x,2.89f,sign.z-.083f,.172f,White);
        m.Finish();
    }
}
