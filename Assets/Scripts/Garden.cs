using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

public static class Garden
{
    public const float Waterline=-.6675f, CanalZ=92.5f;
    public const int WaterLayer=4;
    const int Bark=0x5f4134, Stone=0xc6ac8c, Rust=0x873427, Sun=0xffd984;
    // A young pole trunk with a leader and uneven forks. The heaviest leaf
    // clusters sit at the ends, leaving light and air between the boughs.
    static void Tree(Model m,float x,float z,float h,bool distant=false) {
        var p=V(x,0,z);
        var up=Vector3.up;
        int palette=Random.Range(0,5);
        bool slender=palette==2||h>10;
        int[] light={0xf1a835,0xecc542,0xcdc54f,0xff7432,0xcc9037};
        int[] dark={0xb44523,0x9d681c,0x4b7540,0x912f1b,0x79421e};
        if(distant) {
            m.Tube(p,p+up*h,.21f,.031f,Bark,Wood,5,false);
            for(int i=0;i<12;i++) {
                var a=V(Sin(i*2.4f),0,Cos(i*2.4f))*h*.156f;
                var end=p+up*h*R(.53f,.892f);
                m.Quad(end-a,end-up*h*.29f,end+a,end+up*h*.243f,dark[palette],Leaf,.51f,1);
            }
            return;
        }
        float r=Clamp(h*.0137f,.062f,.166f);
        m.Barrier(x,1,z,2*r,2,2*r);
        var lean=V(R(-.47f,.47f),0,R(-.42f,.42f));
        Vector3 Core(float t)=>p+up*t*h+lean*t*t+V(.117f*Sin(t*5),0,.137f*Sin(t*2.9f));
        m.Shade(x,.018f,z,2.89f,2.13f,.413f);
        for(int j=0;j<6;j++) {
            m.Tube(Core(j/6f),Core((j+1)/6f),r*(1-j*.15f),r*(.86f-j*.15f),Bark,Wood,7,false);
        }
        m.Tube(p,Core(Min(.242f,1.14f/h)),r*1.23f,r*1.099f,0xe4d8bc,0,8,false);
        if(h<7.42f) {
            for(int j=0;j<3;j++){
                var foot=V(Sin(j*2.094f),0,Cos(j*2.094f));
                m.Tube(p+foot*.552f,Core(.196f)+foot*r,.038f,.029f,0x936438,Wood,5,false);
            }
            m.Tube(Core(.182f),Core(.216f),r*1.57f,r*1.56f,0x75412c,Wood,8,false);
        }
        int limbs=slender?14:12;
        float radius=h*(slender?.141f:.237f);
        for(int j=0;j<limbs;j++){
            float t=.393f+j*.537f/limbs+R(-.056f,.056f);
            float a=j*2.399f+R(-.23f,.23f);
            var axis=V(Sin(a),0,Cos(a));
            var turn=V(-axis.z,0,axis.x);
            float length=radius*Sqrt(Max(.061f,1-Pow((t-.57f)*2.21f,2)))*R(.68f,1.08f);
            var joint=Core(t-.028f)+axis*length*.55f;
            var start=Core(t-.168f);
            m.Tube(start,joint,.041f,.023f,Bark,Wood,5,false);
            for(int k=-1;k<=1;k+=2) {
                var tip=joint+axis*length*.523f+turn*k*length*.273f+up*h*R(.047f,.153f);
                m.Tube(joint,tip,.024f,.009f,0x724832,Wood,4,false);
                float cap=Min(.944f,h*R(.076f,.139f));
                int dye=t>.66f||Random.value>.578f?light[palette]:dark[palette];
                for(int f=0;f<16;f++) {
                    var c=tip+Vector3.Scale(Random.insideUnitSphere,V(cap,cap*.92f,cap));
                    float b=R(0,2*PI),sz=R(.27f,.58f)*cap;
                    var u=V(Cos(b),R(-.48f,.48f),Sin(b))*sz;
                    var v=V(-Sin(b),R(.46f,1.41f),Cos(b))*sz*.856f;
                    m.Quad(c-u,c-v,c+u,c+v,f%5==0?light[palette]:dye,Leaf,.46f,1);
                    // A small pointed spray breaks up the silhouette.
                    var stem=c+u*.891f;
                    var l=turn*R(.051f,.121f);
                    var v2=V(u.z,R(.035f,.18f),-u.x)*.813f;
                    m.Quad(stem,stem+l+v2*.472f,stem+v2,stem-l+v2*.48f,f%3==0?dye:light[palette],AutumnLeaf,.62f,.98f);
                }
            }
        }
    }
    static void Meadow(Model m,float x,float z,float w,float d,int n) {
        for(int i=0;i<n;i++){
            float px=x+R(-.5f,.5f)*w,pz=z+R(-.5f,.5f)*d;
            float h=R(.15f,.54f)*(.49f+PerlinNoise(px*.354f,pz*.43f));
            int c=Pick(0x858c4a,0xc09542,0x507048,0xd2ae58,0x8f8935);
            if(PerlinNoise(px*.29f,pz*.21f)<.42f)c=Pick(0x4c7756,0x798847,0x5d7246);
            for(int j=0;j<4;j++) {
                float a=R(-PI,PI);
                var p=V(px+R(-.24f,.24f),.006f,pz+R(-.24f,.24f));
                var u=V(Cos(a),0,Sin(a));
                var lean=V(.126f+u.x*.16f,h*R(.63f,1.38f),.092f+u.z*.14f);
                m.Triangle(p-u*.041f,p+u*.041f,p+lean,c,Grass,.13f);
            }
            if(i%8==0){
                var v=V(px,h*1.53f,pz);
                m.Triangle(v,V(px-.019f,0,pz),V(px+.019f,0,pz),0x6d8336);
                int tint=Pick(0xf3e1bb,0xee8a68,0xffc449,0xe98979);
                for(int j=0;j<5;j++){
                    float a=1.2566f*j;
                    var u=V(Sin(a),R(-.1f,.9f),Cos(a))*.067f;
                    var l=V(-u.z,0,u.x)*.51f;
                    m.Triangle(v,v+u-l,v+u+l,tint);
                }
            }
        }
    }
    static void Field(Model m,float x,float z,float w,float d) {
        m.Box(x,-.043f,z,w,.095f,d,0x966d40,Dirt);
        for(float q=-w*.5f+.45f;q<w*.5f;q+=1.16f) {
            int green=Pick(0x81953c,0x648445,0x9b9f46,0x5b7536);
            m.Box(x+q,.046f,z,.71f,.126f,d-.4f,green,Dirt);
            for(float j=-d*.5f+.44f;j<d*.5f;j+=.84f) {
                var a=V(x+q+R(-.13f,.13f),.1f,z+j);
                m.Triangle(a+V(-.4f,.38f,-.24f),a+V(.26f,.48f,.23f),a,green,Leaf);
                m.Triangle(a+V(.33f,.43f,-.26f),a+V(-.36f,.33f,.31f),a,green,Leaf);
            }
        }
    }
    // The gravel mesh and the sounds underfoot share the same path plan.
    static readonly (float x,float z,float w,float d)[] roads={
        (3.3f,64,8,273),(-3,5,236,8),(-46,-14,6,39),
        (-47,44.4f,104,6),(-48,44.4f,4.6f,26),(-48,15,5,12),
        (-48,76,5,12), (-45,77,96,4),
        (27,13,7,15),(28,74,5,24), (8,40,7,5),
        (-4.5f,-1,4,13),(-99,38,4,72),
        (-6,27,16,4),(-6,62,16,4),(-6,-40,16,4),
        (50,37,5,63),(27,65,48,5),(55,27,10,4),(55,62,10,4),
        (-48,-57,5,18), (-10,-64,105,5),
    };
    public static bool OnGravel(Vector3 p) {
        if(Abs(p.x+48)<=12.5f && Abs(p.z+25)<=6.5f)return true;
        foreach(var r in roads)
            if(Abs(p.x-r.x)<=r.w*.5f && Abs(p.z-r.z)<=r.d*.5f)return true;
        return false;
    }
    public static void Grow(Model site) {
        var m=site.Child("Pan Dao Miao fields",Vector3.zero);
        m.Box(0,-.25f,-108,580,.5f,390,0x9b9e50,Dirt);
        m.Box(0,-.25f,197,580,.5f,198,0x9b9e50,Dirt);
        m.Barrier(0,-.25f,-28,355,.5f,230);
        m.Barrier(0,-.25f,123,355,.5f,50);
        var canal=site.Child("Irrigation canal",V(0,Waterline,CanalZ));
        canal.Quad(V(-290,0,-5.5f),V(-290,0,5.5f),V(290,0,5.5f),V(290,0,-5.5f),0x5e9290,Water);
        canal.Finish(false).layer=WaterLayer;
        m.Box(0,-.55f,86.9f,560,1.06f,.18f,0x786044,Dirt);
        m.Box(0,-.55f,98.1f,560,1.06f,.18f,0x786044,Dirt);
        void Road(float x,float z,float w,float d) {
            m.Box(x,.007f,z,w,.015f,d,0xc4a57e,Gravel);
            bool ew=w>d;
            for(float j=-(ew?w:d)/2;j<(ew?w:d)/2;j+=.84f) {
                foreach(int k in new[]{-1,1}) {
                    float a=(ew?d:w)*k/2;
                    float t=R(.1f,.81f);
                    m.Box(x+(ew?j:a),.013f,z+(ew?a:j),ew?1:t,.011f,ew?t:1,0xb59c69,Gravel);
                }
            }
        }
        foreach(var r in roads)Road(r.x,r.z,r.w,r.d);
        m.Box(-48,.012f,-25,25,.017f,13,0xc6ae88,Gravel);
        // Irrigation channel and the gravel approach.
        for(int j=0;j<28;j++)m.Box(3.3f,.02f,87+j*.408f,7.75f,.124f,.396f,Pick(0x90704d,0xa37c52),Wood);
        m.Barrier(3.3f,-.122f,92.5f,7.75f,.38f,11.26f);
        for(int k=-1;k<=1;k+=2){
            m.Block(3.3f+k*3.77f,.79f,92.53f,.14f,.14f,12,Bark,Wood);
            for(int j=0;j<7;j++)m.Box(3.3f+k*3.77f,.32f,86.5f+j*2,.21f,1.53f,.21f,Bark,Wood);
            for(float i=0;i<145;i+=7) {
                float x=3+k*(i+7);
                m.Box(x,.87f,82,.126f,1.74f,.13f,Bark,Wood);
                for(int j=0;j<6;j++)m.Box(x+k*3.51f,.19f+j*.281f,82,7.02f,.023f,.022f,0x554d41);
            }
            m.Barrier(3+k*76,1,82,139,2,.12f);
            m.Block(3.3f+k*3.8f,1.62f,81.9f,.32f,3.24f,.32f,0x825637,Wood);
        }
        m.Box(-.6f,1.66f,81.66f,.65f,2.68f,.107f,0xffedc0,Wood);
        m.Sign("北\n京\n工\n业\n大\n学",-.6f,1.66f,81.59f,.338f,0x442e28);
        m.Box(-.6f,1.66f,82.11f,.65f,2.68f,.107f,0xffedc0,Wood);
        m.Sign("北\n京\n工\n业\n大\n学",-.6f,1.66f,82.19f,.338f,0x442e28,180);
        m.Barrier(0,1,115,430,2,1);m.Barrier(0,1,-102,430,2,1);
        m.Barrier(-144,1,0,1,2,260);m.Barrier(146,1,0,1,2,260);
        m.Finish();
        var horizon=site.Child("Industry",Vector3.zero);
        for(int i=0;i<180;i++){
            float a=R(0,PI*2),d=R(200,275);
            float x=Cos(a)*d,z=Sin(a)*d,h=R(4,14);
            horizon.Box(x,h/2,z,22,h,17,0x777677);
            if(i%7==0) {
                float high=R(27,72);
                horizon.Tube(V(x,0,z),V(x,high,z),2.65f,.92f,0x834633,Brick,10);
                horizon.Tube(V(x,high-6,z),V(x,high-3,z),1.28f,1.25f,0xf3c4a0);
                horizon.Tube(V(x,high-.82f,z),V(x,high,z),1.31f,1.31f,0x623931);
            }
            if(i%3==0)Tree(horizon,x*.77f,z*.77f,R(10,18),true);
        }
        horizon.Finish(false);
        var farms=site.Child("Vegetables",Vector3.zero);
        Field(farms,-41,-82,99,26);Field(farms,64,-31,81,47);
        Field(farms,-125,-12,26,108);Field(farms,53,115,84,28); Field(farms,-55,113,87,26);
        farms.Finish();
        for(int s=-1;s<=1;s+=2) {
            var g=site.Child("Courtyard",Vector3.zero);
            Meadow(g,-48+s*17,-11,27,22,2400);
            Meadow(g,-48+s*20,14,30,7,900);
            Meadow(g,-48+s*14,-26,6,6,350);
            for(int j=0;j<5;j++) {
                if(j!=2)Tree(g,-48+s*(9+j*5.45f),-3+R(-.85f,.85f),R(4.6f,8));
                if(j%2==0)Tree(g,-48+s*(8+j*6.36f),13,R(4,8));
                if(j%2==0)Tree(g,-48+s*(9+j*6.35f),37.157f,R(4,7));
                if(j%2==1)Tree(g,-48+s*(9+j*6.35f),73,R(4,6));
            }
            for(int j=0;j<3;j++){
                if(j!=1)Tree(g,-48+s*8.6f,-10-j*6,R(5.3f,7.49f));
                Tree(g,-48+s*28,-9-j*8,R(5,8));
            }
            g.Finish();
        }
        var edges=site.Child("Poplars",Vector3.zero);
        for(int j=0;j<13;j++){
            float z=-65+j*11.3f;
            // Keep the eastern lecture wing clear, including the crowns.
            if(Abs(z-5)>5 && Abs(z-40)>4) Tree(edges,z < -4 && z > -53 ? 14.1f : -2.32f,z,R(7,13));
            Tree(edges,-104,z,R(9,17));
            if(z<15 || z>70)Tree(edges,56,z,R(8,11));
            Tree(edges,-103+j*11,-56,R(7,14));
        }
        Meadow(edges,-2.38f,40,2.5f,75,2400);
        Meadow(edges,13.5f,-31,3,58,1800);
        Meadow(edges,32,13,31,6,1400);
        Meadow(edges,17,73,13,16,800);
        Meadow(edges,-46,79,83,5,1150);
        edges.Finish();
        var shore=site.Child("On the banks",Vector3.zero);
        foreach(int k in new[]{-1,1})for(int j=0;j<6;j++) {
            Tree(shore,3.3f+k*(13+j*18.24f),j%2==0?84.241f:99.477f,R(5,9.8f));
        }
        shore.Finish();
        Yard.Build(site);
        Roadside.Grow(site);
        Courts.Build(site);
        Updraft.Build(site);
    }
}
