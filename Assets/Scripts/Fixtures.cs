using UnityEngine;
using static Model;
using static UnityEngine.Mathf;

public static class Fixtures
{
    const int Mahogany=0x793e29, Oak=0xae7041, Steel=0x364443, Paper=0xfff0c8, Jade=0x247468;
    public static void Light(Model m,float x,float y,float z) {
        m.Box(x,y+.16f,z,1.59f,.105f,.28f,0x687470);
        m.Box(x,y+.086f,z,1.45f,.089f,.195f,0xffe7a2,Lit);
        for(int k=-1;k<=1;k+=2)m.Box(x+k*.58f,y+.34f,z,.025f,.32f,.025f,Steel);
    }
    public static void Board(Model m,float x,float z,float yaw,float width,string title) {
        var b=m.Child("Writing board",V(x,0,z),yaw);
        b.Box(0,1.96f,0,width,1.67f,.12f,Mahogany,Wood);
        b.Box(0,1.96f,-.07f,width-.135f,1.52f,.035f,0x204942,Chalk);
        Keepsakes.Clock(b,0,3.109f,-.03f,.264f);
        b.Box(0,1.13f,-.115f,width+.04f,.09f,.28f,Oak,Wood);
        b.Box(.67f,1.23f,-.18f,.19f,.11f,.113f,0x864028);
        for(int i=0;i<7;i++)b.Box(R(-.6f,.5f),1.2f,-.18f,.08f,.024f,.021f,Paper);
        b.Sign(title,-width*.24f,2.38f,-.11f,.268f,0xffeabc);
        b.Sign("十 月",-width*.405f,2.607f,-.108f,.106f,0xc9d5b9);
        b.Sign("y = a sin ωt     T = 2π / ω\nx² + y²  =  r²",-width*.24f,1.81f,-.11f,.194f,0xc7dbc1);
        b.Beam(V(.21f,1.95f,-.116f),V(width*.44f,1.95f,-.116f),.012f,Paper);
        b.Beam(V(.49f,1.38f,-.116f),V(.49f,2.59f,-.116f),.012f,Paper);
        Vector3 Wave(float t)=>V(.48f+t*(width*.416f-.46f),1.95f+Sin(t*PI*3.2f)*.44f,-.116f);
        for(int i=0;i<45;i++)b.Beam(Wave(i/45f),Wave((i+1)/45f),.018f,0xffd591);
        for(int i=0;i<9;i++){
            float a=.49f+i*(width*.392f-.51f)/8;
            b.Box(a,1.95f,-.124f,.01f,.064f,.013f,Paper);
        }
        b.Sign("0",.37f,1.83f,-.117f,.118f,Paper);
        b.Sign("t",width*.438f,1.827f,-.117f,.118f,Paper);
        b.Sign("y",.36f,2.564f,-.117f,.118f,Paper);
        b.Finish();
    }
    public static void Desk(Model m,float x,float z,float yaw,bool draft,bool pair=false) {
        bool side=yaw!=0;float turn=yaw<0?-1:1;
        void Part(float u,float y,float v,float w,float h,float d,int c) {
            m.Box(x+(side?turn*v:u),y,z+(side?-turn*u:v),side?d:w,h,side?w:d,c,Wood);
        }
        m.Shade(x,.0f,z,side?1.36f:1.93f,side?1.93f:1.37f,.72f);
        m.Shade(x-(side?.465f*turn:0),0,z-(side?0:.465f),side?.78f:(pair?1.68f:.87f),side?(pair?1.68f:.87f):.78f,.57f);
        Part(0,.785f,0,1.24f,.077f,.64f,Pick(Oak,0xad6a42,0xbd8458));
        Part(0,.622f,.21f,1.18f,.26f,.067f,Mahogany);
        for(int k=-1;k<=1;k+=2) {
            for(int j=-1;j<=1;j+=2)
                Part(k*.523f,.389f,j*.234f,.083f,.778f,.08f,0x794129);
            Part(k*.523f,.2f,0,.068f,.063f,.51f,0x91502b);
            Part(k*.523f,.687f,0,.082f,.153f,.51f,0x81432d);
        }
        Part(0,.59f,.017f,1.052f,.046f,.479f,0x70412c);
        int chairs=pair?2:1;
        for(int i=0;i<chairs;i++) {
            float cx=pair?i*.632f-.316f:0;
            for(int k=-1;k<=1;k+=2) {
                Part(cx+k*.207f,.239f,-.348f,.053f,.476f,.055f,0x78402b);
                Part(cx+k*.207f,.489f,-.629f,.053f,.974f,.055f,0x78402b);
                Part(cx+k*.207f,.193f,-.492f,.046f,.043f,.299f,0x995231);
            }
            Part(cx,.46f,-.488f,.514f,.064f,.369f,Oak);
            Part(cx,.892f,-.659f,.513f,.163f,.051f,0x99562e);
            Part(cx,.716f,-.658f,.513f,.083f,.048f,0x85472e);
        }
        if(draft){
            Part(0,.835f,.013f,.756f,.015f,.482f,Paper);
            Part(.055f,.857f,0,.874f,.02f,.05f,Mahogany);
            Part(.48f,.856f,0,.048f,.022f,.5f,Oak);
            Part(-.24f,.86f,-.125f,.196f,.014f,.013f,0x412823);
        }
        if(draft) {
            for(int b=-1;b<=1;b+=2) {
                Part(0,.844f,b*.185f,.666f,.002f,.004f,0x675c49);
                Part(b*.33f,.844f,0,.004f,.002f,.369f,0x675c49);
                Part(b*.079f,.844f,.07f,.005f,.002f,.108f,Steel);
                Part(0,.844f,.07f+b*.056f,.164f,.002f,.004f,Steel);
            }
            for(int j=0;j<=24;j++)Part(-.351f+j*.033f,.868f,.014f,.004f,.003f,j%4==0?.026f:.013f,Paper);
        }
        if(pair && (int)Abs(x*7+z*3)%3==0)
            Keepsakes.ExerciseBook(m,x+.255f,.829f,z,z>0?Jade:0x9b4e32);
        if(!pair && (int)Abs(x*7+z*3)%3==1)
            Keepsakes.ExerciseBook(m,x-(side?.103f*turn:.497f),.829f,z+(side?.489f*turn:.103f),0x8eae95);
        m.Barrier(x,.43f,z,side?.65f:1.2f,.85f,side?1.2f:.65f);
    }
    static void Bottle(Model m,float x,float y,float z) {
        int enamel=Pick(0xcc4434,0x27786e,0xe9bc73);
        m.Tube(V(x,y,z),V(x,y+.32f,z),.076f,.072f,enamel,Enamel,14);
        for(int j=0;j<2;j++) {
            var ring=V(x,y+.024f+j*.261f,z);
            m.Tube(ring,ring+Vector3.up*.019f,.079f,.079f,0xe5bf78,Enamel,12,false);
        }
        for(int j=0;j<6;j++) {
            var p=V(x+.027f*Cos(j*PI/3),y+.184f+.031f*Sin(j*PI/3),z-.073f);
            m.Tube(p,p+Vector3.back*.006f,.016f,.016f,Paper,0,6);
        }
        m.Tube(V(x,y+.32f,z),V(x,y+.37f,z),.073f,.031f,0xcdcbbb);
        m.Tube(V(x,y+.37f,z),V(x,y+.4f,z),.037f,.037f,Mahogany);
        m.Box(x+.1f,y+.205f,z,.024f,.183f,.036f,enamel);
        for(int j=-1;j<=1;j+=2)m.Box(x+.083f,y+.205f+j*.09f,z,.063f,.022f,.037f,enamel);
    }
    static void Books(Model m,float x,float z,float width) {
        m.Shade(x,0,z,width+.69f,1.37f);
        m.Barrier(x,1.13f,z,width,2.26f,.46f);
        for(int k=-1;k<=1;k+=2)m.Box(x+k*(width/2-.04f),1.17f,z,.076f,2.34f,.46f,Steel);
        m.Box(x,1.16f,z,width,2.24f,.028f,0x533729);
        for(int j=0;j<7;j++){
            float y=.14f+j*.35f;
            m.Box(x,y,z,width,.045f,.48f,0x8e6140,Wood);
            if(j==6)break;
            for(float a=-width/2+.09f;a<width/2-.16f;){
                float h=R(.202f,.314f),w=R(.054f,.121f);
                m.Box(x+a+w/2,y+.023f+h/2,z,w,h,.40f,Pick(0xbc4d35,0xe9b269,0xe3cca1,0x2c635e,0x60777b,0x996a38,0xcaaa84));
                if(w>.074f) {
                    m.Box(x+a+w/2,y+.076f,z-.207f,w*.835f,.031f,.016f,Paper);
                    m.Box(x+a+w/2,y+.028f+h*.86f,z-.205f,w*.872f,.009f,.013f,0xd6a15e);
                }
                a+=w+.005f;
            }
            m.Box(x+R(-width*.36f,width*.36f),y-.041f,z-.251f,.14f,.156f,.01f,Paper);
        }
        for(int j=0;j<4;j++)m.Box(x+.33f,2.28f+j*.05f,z,.31f,.042f,.21f,Pick(Paper,Oak,Jade));
    }
    static void Reading(Model m,bool stacks) {
        if(stacks){
            for(int j=-1;j<=1;j++)for(int i=0;i<2;i++)Books(m,-3.2f+i*2.39f,j*1.81f,2.36f);
            for(int j=-1;j<=1;j++)Desk(m,1.97f,j*1.7f,0,true);
            Books(m,5.2f,2.47f,2.09f);
            m.Sign("借 阅 处",3.7f,2.35f,-2.9f,.41f,0x773020,180);
        }else {
            for(int i=-1;i<=1;i++)Books(m,i*2.72f,3.22f,2.56f);
            for(int i=-2;i<=1;i++)for(int j=0;j<2;j++)Desk(m,i*1.76f,j*1.97f-1.48f,0,true);
            Bottle(m,.45f,.826f,-1.42f);
        }
        Keepsakes.Library(m,stacks);
        Light(m,0,3.13f,0);
    }
    static void Bunk(Model m,float x,float z,int dye) {
        m.Barrier(x,1.06f,z,.886f,2.13f,2);
        for(int k=-1;k<=1;k+=2)for(int j=-1;j<=1;j+=2)
            m.Box(x+.417f*k,1.11f,z+.972f*j,.065f,2.22f,.064f,Mahogany,Wood);
        for(int j=0;j<2;j++) {
            float y=.37f+j*1.24f;
            m.Box(x,y,z,.93f,.12f,2.09f,Oak,Wood);
            m.Box(x,y+.11f,z,.828f,.099f,1.89f,0xe6ceb0,Check);
            m.Box(x,y+.172f,z-.149f,.793f,.048f,1.229f,dye,Check);
            m.Box(x,y+.22f,z+.65f,.635f,.165f,.31f,0xffeccb);
            for(int f=0;f<3;f++)m.Box(x,y+.225f+f*.095f,z-.58f,.725f,.09f,.56f,dye,Check);
            m.Box(x,y+.47f,z+.97f,.9f,.065f,.072f,Mahogany);
        }
        for(int i=0;i<4;i++)m.Box(x,.58f+i*.26f,z-.99f,.76f,.042f,.051f,Oak);
    }
    static void Room(Model m,int style,bool later) {
        if(style==2) {
            m.Dust(V(0,1.78f,0),V(2.95f,2.67f,6.1f),49);
            Keepsakes.Curtains(m,0,2.827f,1.86f,0xb8c7ac);
            Keepsakes.Calendar(m,1.635f,1.95f,.38f,90,1961);
            Keepsakes.Cup(m,.401f,.831f,-.431f);
            for(int j=-1;j<=1;j+=2) {
                m.Block(j*.97f,.54f,1.62f,1.04f,.16f,2.19f,Paper);
                m.Box(j*.97f,.66f,1.67f,.94f,.13f,1.64f,0xc8dbcd,Check);
                m.Box(j*.97f,.768f,2.211f,.713f,.16f,.353f,Paper);
                m.Shade(j*.97f,0,1.62f,1.51f,2.83f);
                for(int k=-1;k<=1;k+=2)m.Box(j*.97f,.48f,1.62f+k*1.07f,.91f,.94f,.078f,Steel);
            }
            Desk(m,0,-.56f,0,true);
            m.Box(0,2.35f,2.93f,2.21f,.54f,.048f,Paper,Wood);
            m.Sign("医 务 室",0,2.35f,2.89f,.32f,0x9c3826);
            m.Box(-.58f,1.052f,-.48f,.2f,.408f,.114f,Paper);
            m.Box(-.58f,1.065f,-.55f,.128f,.036f,.018f,0xc64b33);
            m.Box(-.58f,1.065f,-.55f,.036f,.128f,.018f,0xc64b33);
        }else if(style==1) {
            Books(m,0,2.68f,2.71f);
            for(int k=-1;k<=1;k+=2)Desk(m,.52f*k,.92f*k,0,true);
            Bottle(m,.94f,.825f,1);
            Keepsakes.Calendar(m,-1.617f,1.89f,.32f,-90,1961);
        }else {
            for(int k=-1;k<=1;k+=2)for(int j=-1;j<=1;j+=2)
                Bunk(m,k*1.16f,1.45f*j,Pick(0x467e6b,0x9a684c,0x275d5d,0x5b7695,0x8a904f));
            m.Block(0,.77f,.5f,.73f,.09f,2.13f,Oak,Wood);
            for(int k=-1;k<=1;k+=2)m.Box(0,.37f,.5f+k*.91f,.64f,.74f,.057f,Mahogany,Wood);
            Bottle(m,.18f,.82f,1.31f);
            for(int j=0;j<4;j++)m.Box(-.13f,.837f+.036f*j,.67f,.289f,.034f,.224f,j%2==0?Paper:Jade);
            m.Box(0,.83f,-.21f,.48f,.02f,.345f,Paper);
            m.Box(-.12f,.85f,-.26f,.019f,.019f,.19f,0x9b372e);
        }
        if(style==0) {
            Keepsakes.SleepingRoom(m,later);
            Keepsakes.LightOver(m,0,3.162f,.4f);
        } else Light(m,0,3.12f,.4f);
    }
    static void Studio(Model m,int type) {
        Keepsakes.Study(m,type==1);
        Board(m,5.07f,0,90,5.93f,type==1?"无 线 电":"工 程 制 图");
        for(int k=-1;k<=1;k++)for(int j=0;j<4;j++) {
            Desk(m,-3.35f+j*1.86f,k*1.83f,90,true);
            if(type==1) {
                m.Box(-3.16f+j*1.86f,1.027f,k*1.83f,.32f,.38f,.51f,0x445650);
                m.Box(-3.34f+j*1.86f,1.061f,k*1.83f,.031f,.17f,.37f,0xd2ba81);
                for(int q=-1;q<=1;q++) {
                    var a=V(-3.326f+j*1.86f,.919f,k*1.83f+.146f*q);
                    m.Tube(a,a+Vector3.left*.055f,.037f,.035f,0x231e19,Enamel,10);
                    m.Box(a.x-.059f,a.y+.013f,a.z,.01f,.016f,.008f,Paper);
                }
                for(int q=0;q<7;q++)m.Box(-3.357f+j*1.86f,1.123f,k*1.83f-.146f+.05f*q,.01f,.033f,.008f,Steel);
                m.Tube(V(-3.18f+j*1.86f,1.22f,k*1.83f+.21f),V(-3.18f+j*1.86f,1.91f,k*1.83f+.24f),.014f,.006f,Steel);
            }
        }
        Light(m,-2.63f,3.12f,0); Light(m,2.63f,3.12f,0);
    }
    // Share room meshes. Only rooms by the player need their furniture rendered.
    public static void Furnish(Model shell,int id) {
        bool school=id==0;
        var rooms=new GameObject[7];
        for(int f=0;f<5;f++)for(int k=-1;k<=1;k+=2)for(int s=-1;s<=1;s+=2) {
            for(int j=0;j<(school?3:10);j++){
                float room=school?10.5f:3.5f;
                var center=V(s*(5.25f+(j+.5f)*room),f*Buildings.Storey,k*(school?5.33f:4.83f));
                bool library=id==2&&f==0&&k==-1&&s==-1&&j<4;
                if(library&&j>0)continue;
                if(library)center.x=-12.25f;
                int style=school?(f==0&&k==1&&s==-1&&j==0?5:3+(j+f)%2):
                    library?5:id==4&&f<2?(f==0&&j<3?2:1):(id==3&&f==0&&j<2?1:0);
                if(school && f==0 && k==1 && s==-1 && j==1)style=6;
                GameObject o;
                if(!rooms[style]){
                    var m=shell.Child("Room "+style,Vector3.zero);
                    if(school||style==5)m.Dust(V(0,1.78f,0),V(10,2.67f,6.1f),112);
                    if(style==6)Keepsakes.Preparation(m);
                    else if(style==5)Reading(m,library);
                    else if(school)Studio(m,style-3);
                    else Room(m,style,id>=3);
                    rooms[style]=o=m.Finish();
                }else o=Object.Instantiate(rooms[style],shell.root.transform);
                o.transform.localPosition=center;
                o.transform.localRotation=Quaternion.Euler(0,k<0?180:0,0);
                shell.root.GetComponentInParent<Campus>().furniture.Add(o);
            }
        }
    }
    public static void Supper(Model m) {
        Keepsakes.Counter(m);
        for(int j=-4;j<=3;j++)for(int i=-2;i<=2;i++) {
            if(i==0||j==0)continue;
            float x=i*5.6f,z=j*3.81f;
            m.Shade(x,0,z,4.65f,2.92f,.56f);
            m.Block(x,.81f,z,3.57f,.096f,.87f,Oak,Wood);
            for(int k=-1;k<=1;k+=2){
                m.Box(x+1.48f*k,.39f,z,.112f,.78f,.75f,Mahogany);
                m.Box(x,.47f,z+.84f*k,3.39f,.098f,.352f,0x9f5132,Wood);
                for(int s=-1;s<=1;s+=2)m.Box(x+s*1.28f,.24f,z+k*.84f,.15f,.48f,.31f,0x663c26);
            }
            for(int b=-1;b<=1;b++){
                m.Tube(V(x+b,.86f,z),V(x+b,.98f,z),.072f,.143f,Paper,Enamel,12,false);
                m.Tube(V(x+b,.967f,z),V(x+b,.981f,z),.145f,.147f,0x244773,Enamel,12,false);
                m.Shade(x+b,.86f,z,.341f,.35f,.38f);
                m.Tube(V(x+b,.978f,z),V(x+b,.99f,z),.127f,.13f,0x9f7046,0,9);
                for(int k=0;k<2;k++)m.Box(x+b+.22f+.025f*k,.877f,z,.014f,.025f,.28f,Mahogany);
            }
            m.Box(x+.51f,.863f,z-.164f,.161f,.005f,.099f,0xd27551);
            for(int k=-2;k<=2;k++)m.Box(x+.51f+.021f*k,.868f,z-.164f,.012f,.006f,.04f,Mahogany);
            if(Random.value<.51f)Bottle(m,x-1.39f,.867f,z);
        }
        m.Block(0,.52f,16,24,1.04f,1.2f,0x5c9d8d,Tile);
        for(int j=-3;j<=3;j++){
            m.Tube(V(j*3,1.04f,16),V(j*3,1.46f,16),.31f,.48f,Steel,0,12);
            m.Tube(V(j*3,1.46f,16),V(j*3,1.48f,16),.46f,.46f,0xb9884a,0,12);
            m.Box(j*3,3.34f,16,2.15f,.73f,.125f,0x843528);
            m.Sign((j+4)+" 号",j*3,3.33f,15.91f,.38f,Paper);
        }
    }
    public static void Stage(Model m) {
        Keepsakes.Proscenium(m);
        m.Block(0,.095f,16,24,.185f,7,0x884a2d,Wood);
        for(int j=-42;j<=42;j++){
            bool side=Abs(j)>25;
            float height=side?4.38f:.89f+.18f*Cos(.38f*j);
            m.Box(j*.30f,4.57f-height/2,18.94f+.13f*Sin(j*1.68f),.35f,height,.33f,
                j%2==0?0x981f1c:0xbf3f25);
        }
        m.Block(0,.75f,13.84f,1.42f,1.22f,.68f,Mahogany,Wood);
        m.Box(0,1.41f,13.84f,1.63f,.11f,.86f,Oak,Wood);
        m.Tube(V(0,1.47f,13.84f),V(0,1.83f,13.93f),.016f,.012f,Steel);
        m.Tube(V(0,1.83f,13.9f),V(0,1.83f,14.04f),.062f,.044f,Steel);
        for(int a=-3;a<=3;a++)for(int b=-7;b<=6;b++) {
            if(a==0)continue;
            float x=a*2.41f,z=b*1.51f;
            m.Shade(x,0,z,2.58f,.87f);
            m.Block(x,.43f,z,1.95f,.095f,.36f,Oak,Wood);
            for(int k=-1;k<=1;k+=2)m.Box(x+.73f*k,.207f,z,.08f,.41f,.29f,Mahogany);
        }
    }
}
