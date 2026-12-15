using UnityEngine;
using static Model;
using static UnityEngine.Mathf;

// Small room furnishings. See Documentation/History.md for the sources and
// the distinction between testimony, period analogies and dream imagery.
public static class Keepsakes
{
    const int Ink=0x352926, Paper=0xfce8ba, Red=0xab2821, Cream=0xffefcf,
              Jade=0x306d61, Blue=0x24405e, Oak=0x87452c, Brass=0xdfa852;
    static readonly Vector3 Up=Vector3.up;
    public static void Clock(Model m,float x,float y,float z,float r) {
        // All clocks have stopped at 4:10.
        var c=V(x,y,z);
        var front=Vector3.back;
        m.Tube(c,c+front*.075f,r,r,Ink,Wood,32);
        m.Tube(c+front*.074f,c+front*.087f,r*.94f,r*.92f,Brass,Enamel,32);
        m.Tube(c+front*.087f,c+front*.09f,r*.87f,r*.87f,Cream,0,32);
        c+=front*.097f;
        Vector3 At(float i,float length)=>c+V(Sin(i*PI/6),Cos(i*PI/6),0)*r*length;
        for(int i=0;i<12;i++)m.Beam(At(i,i%3==0?.59f:.70f),At(i,.8f),r*.049f,Ink);
        m.Beam(c,At(2,.7f),r*.046f,Ink);
        m.Beam(c,At(4.17f,.505f),r*.069f,Ink);
        m.Tube(c+front*.007f,c+front*.025f,.084f*r,.084f*r,Red);
    }
    // Each half is gathered on a cord at the waist, with a loose, waving hem.
    public static void Curtains(Model m,float x,float z,float width,int dye=0x78aa98,float h=3.08f) {
        m.Tube(V(x-width*.68f,h+.07f,z),V(x+width*.68f,h+.07f,z),.027f,.027f,Ink,Wood);
        for(int s=-1;s<=1;s+=2) {
            Vector3 Point(int j,int row) {
                float u=j/14f, phase=PI*u*8;
                float y=row==0?.54f+.039f*Sin(phase):row==1?1.52f:h+.062f;
                float w=(row==0?.264f:row==1?.114f:.325f)*width;
                float edge=width*(row==1?.554f:.603f);
                float fold=Cos(phase)*(row==1?.034f:.062f);
                return V(x+s*(edge-w*u),y,z+fold-(row==0?.08f:0));
            }
            for(int j=0;j<14;j++) {
                for(int r=0;r<2;r++) {
                    var a=Point(j,r);var b=Point(j+1,r);
                    m.Quad(a,b,Point(j+1,r+1),Point(j,r+1),j==13?Cream:dye,Veil,r==0?.52f:.91f,r==1?1:.91f);
                }
                if(j%3==0) {
                    var c=Point(j,2);
                    m.Box(c.x,h+.064f,z,.026f,.081f,.058f,Brass);
                }
            }
            m.Box(x+s*width*.497f,1.514f,z-.035f,width*.131f,.06f,.114f,0x953d29);
            m.Beam(V(x+s*width*.49f,1.5f,z-.09f),V(x+s*width*.47f,1.34f,z-.123f),.029f,Red);
        }
    }
    public static void Cup(Model m,float x,float y,float z,int color=Cream) {
        var p=V(x,y,z);
        m.Tube(p,p+.116f*Up,.049f,.051f,color,Enamel,12,false);
        m.Tube(p+.115f*Up,p+.124f*Up,.055f,.055f,Blue,Enamel,12,false);
        m.Tube(p+.096f*Up,p+.101f*Up,.046f,.05f,0x77412a,0,12);
        m.Box(x+.077f,y+.064f,z,.012f,.065f,.014f,color,Enamel);
        for(int s=-1;s<=1;s+=2)m.Box(x+.061f,y+.064f+s*.032f,z,.04f,.012f,.014f,color,Enamel);
        m.Tube(p+V(0,.059f,-.048f),p+V(0,.059f,-.052f),.021f,.021f,Red,Enamel,8);
    }
    public static void ExerciseBook(Model m,float x,float y,float z,int cover) {
        m.Box(x,y+.014f,z,.182f,.028f,.239f,cover);
        m.Box(x+.003f,y+.014f,z,.18f,.02f,.233f,Paper);
        m.Box(x,y+.031f,z+.037f,.101f,.003f,.057f,Paper);
        for(int j=-1;j<=1;j++)
            m.Box(x+j*.026f,y+.033f,z+.041f,.015f,.001f,.014f,Ink);
        m.Box(x,y+.031f,z-.075f,.182f,.002f,.012f,Red);
    }
    public static void Calendar(Model m,float x,float y,float z,float yaw,int year) {
        var sheet=m.Child("October",V(x,y,z),yaw);
        sheet.Box(0,0,0,.59f,.877f,.035f,0xf2d7a0);
        sheet.Box(0,.345f,-.022f,.59f,.19f,.012f,Red);
        sheet.Box(0,.447f,0,.66f,.033f,.073f,Oak,Wood);
        sheet.Sign(year+"    十 月",0,.34f,-.033f,.09f,Cream);
        sheet.Sign("日  一  二  三  四  五  六",0,.185f,-.026f,.05f,Red);
        int day=(int)new System.DateTime(year,10,1).DayOfWeek;
        string dates="";
        for(int i=0;i<day+31;i++){
            if(i!=0 && i%7==0)dates+="\n";
            dates+=i<day?"     ":(i-day+1).ToString("00")+" ";
        }
        sheet.Sign(dates,0,-.117f,-.027f,.052f,Ink);
        for(int s=-1;s<=1;s+=2)sheet.Beam(V(.21f*s,.44f,0),V(0,.589f,0),.009f,Ink);
        sheet.Finish();
    }
    static void Plant(Model m,float x,float y,float z,float size) {
        // A chipped clay pot and long arching leaves.
        var soil=V(x,y,z);
        void Band(float bottom,float top,float r,float s,int dye) {
            m.Tube(soil+Up*bottom*size,soil+Up*top*size,r*size,s*size,dye,0,11);
        }
        Band(0,.215f,.093f,.147f,0xa74025);
        Band(.185f,.226f,.159f,.159f,0xc85b31);
        Band(.226f,.228f,.14f,.14f,0x362923);
        var stalk=soil+Up*.208f*size;
        for(int j=0;j<17;j++) {
            var u=V(Cos(j*2.4f),0,Sin(j*2.4f))*size;
            var v=V(-u.z,0,u.x)*.036f;
            float r=.33f-j*.016f;
            var tip=stalk+u*r+Up*size*(.097f+j*.023f);
            var mid=stalk+u*r*.48f+Up*size*(.283f+j*.006f);
            int dye=j%3==1?0x4f8a42:0x7a9e4b;
            m.Triangle(stalk,mid-v,mid+v,dye,0,.5f);
            m.Triangle(mid+v,mid-v,tip,dye,0,.98f);
        }
    }
    public static void SleepingRoom(Model m,bool later) {
        m.Dust(V(0,1.79f,1.47f),V(2.86f,2.67f,2.61f),33);
        Curtains(m,0,2.827f,1.86f,0xa6cbb5);
        // Newspaper stuffed into the lower window joints, and an open page.
        for(int s=-1;s<=1;s+=2) {
            for(int j=0;j<6;j++)
                m.Box(s*(.791f-.005f*(j%3)),1.02f+j*.075f,3.033f,.081f,.096f,.047f,j%2==0?0xdac7a0:0xffedc9);
            m.Box(s*.59f,1.005f,3,.43f,.064f,.08f,Paper);
            // A banded fibreboard case beneath each lower bunk.
            for(int k=-1;k<=1;k+=2) {
                float u=s*1.14f,v=k*1.45f;
                m.Box(u,.158f,v,.72f,.28f,.94f,s==1?0x603426:0x63613f,Wood);
                m.Box(u,.23f,v,.725f,.026f,.946f,Ink);
                for(int q=-1;q<=1;q+=2){
                    m.Box(u,.153f,v+.301f*q,.741f,.298f,.065f,0x452e21);
                    m.Box(u-.375f*s,.216f,v+.3f*q,.018f,.055f,.072f,Brass,Enamel);
                }
                m.Box(u-.393f*s,.146f,v,.055f,.035f,.21f,Ink);
                m.Shade(u,0,v,1.46f,2.74f);
            }
        }
        for(int i=0;i<2;i++) {
            m.Box(-1.637f,1.357f,.116f+i*.315f,.021f,.455f,.313f,Paper);
            for(int j=0;j<10;j++)
                m.Box(-1.624f,1.36f,.011f+i*.315f+j*.026f,.008f,j%3==1?.33f:.39f,.012f,0x857563);
        }
        Calendar(m,1.642f,2.04f,.092f,90,later?1961:1960);
        Plant(m,.579f,.981f,2.851f,.76f);
        // Draped towels over the ends of the top bunks.
        for(int s=-1;s<=1;s+=2) {
            float x=s*1.08f;
            m.Box(x,1.31f,.439f,.385f,.73f,.044f,s==1?0x8ba6bf:0xd79a7e,Check);
            m.Box(x,1.65f,.51f,.385f,.052f,.159f,Cream,Check);
            for(int j=0;j<2;j++)m.Box(x,.988f+j*.049f,.411f,.39f,.02f,.017f,Cream);
        }
        // Enamel basin on a low stool, with a dark rolled lip.
        var p=V(-.75f,.452f,2.685f);
        m.Box(p.x,.41f,p.z,.414f,.068f,.39f,Oak,Wood);
        for(int i=-1;i<=1;i+=2)m.Box(p.x+i*.149f,.189f,p.z,.045f,.381f,.332f,Oak,Wood);
        m.Tube(p,p+Up*.144f,.153f,.235f,Cream,Enamel,18,false);
        m.Tube(p+Up*.144f,p+Up*.157f,.244f,.238f,Blue,Enamel,18,false);
        m.Tube(p,p+Up*.046f,.15f,.18f,0x64978c,Enamel,18);
        m.Shade(.01f,0,.5f,1.17f,2.91f);
        Cup(m,-.209f,.82f,1.138f);
        ExerciseBook(m,.2f,.82f,.35f,0x9e4c33);
        for(int j=0;j<9;j++)m.Box(.052f,.841f,-.21f+j*.028f,.223f,.002f,.002f,0x5b8b86);
        m.Box(.066f,.842f,-.334f,.255f,.002f,.019f,Red);
    }
    public static void Study(Model m,bool radio) {
        for(int j=-1;j<=1;j++)Curtains(m,j*3.5f,3.336f,2.13f,radio?0xbe805e:0x72a090);
        Calendar(m,-5.11f,1.97f,1.48f,-90,1960);
        for(int j=-1;j<=1;j++) {
            Plant(m,j*3.5f-.468f,.981f,3.452f,j==0?.63f:.99f);
        }
        // Two tall paper notices flanking the blackboard.
        for(int k=-1;k<=1;k+=2){
            m.Box(5.09f,1.932f,k*3.183f,.052f,1.63f,.353f,0x942b1c);
            m.Sign(k<0?"刻\n苦\n钻\n研":"勤\n学\n好\n问",5.054f,1.925f,k*3.183f,.25f,Paper,90);
        }
        m.Block(4.02f,.48f,-.02f,.61f,.96f,1.5f,0x753a27,Wood);
        m.Box(4.02f,.967f,-.02f,.74f,.094f,1.71f,0xb6753f,Wood);
        m.Box(3.707f,.589f,-.02f,.039f,.482f,1.21f,0x995734,Wood);
        m.Shade(4,0,0,1.34f,2.36f);
        Cup(m,4,1.016f,.46f);
        ExerciseBook(m,3.908f,1.016f,-.13f,0x9d4535);
        // A pair of wooden set squares on hooks.
        for(int j=0;j<2;j++) {
            var a=V(.72f+j*1.43f,1.53f,-3.514f);
            var b=a+Up*.973f;var c=a+Vector3.right*(j==0?.614f:.973f);
            m.Beam(a,b,.101f,0xbf7840,Wood);
            m.Beam(b,c,.101f,0xbf7840,Wood);
            m.Beam(c,a,.101f,0xbf7840,Wood);
        }
    }
    public static void Library(Model m,bool stacks) {
        // Folded paper markers and painted subject tabs.
        if(!stacks) {
            for(int j=-1;j<=1;j++) {
                float x=j*2.72f;
                m.Box(x,2.505f,3.15f,1.28f,.349f,.061f,Jade,Wood);
                m.Sign(new[]{"数 学","机 械","化 学"}[j+1],x,2.505f,3.11f,.212f,Cream);
            }
            m.Sign("静",5.112f,2.22f,-.66f,.71f,Red,90);
            m.Box(5.14f,2.22f,-.66f,.041f,.99f,.912f,Paper);
            Calendar(m,-5.108f,2.199f,.16f,-90,1960);
        } else {
            for(int j=-1;j<=1;j++) {
                m.Box(-.808f,2.034f,j*1.81f-.264f,1.14f,.23f,.047f,Red);
                m.Sign(new[]{"工 程","数 理","外 文"}[j+1],-.808f,2.034f,j*1.81f-.293f,.16f,Cream);
            }
            for(int j=0;j<4;j++)Curtains(m,j*3.5f-5.25f,2.84f,1.86f,0xb87d57);
        }
    }
    public static void Preparation(Model m) {
        // Su Jianhua [L] describes six big worktables assembled from
        // two-drawer desks. This room and its contents are interpretive.
        for(int j=-1;j<=1;j++){
            Curtains(m,j*3.5f,3.343f,2.13f,0xb78462);
            LightOver(m,j*3,3.2f,0);
            for(int k=-1;k<=1;k+=2) {
                float x=j*3.04f,z=k*1.588f;
                m.Barrier(x,.39f,z,1.88f,.79f,1.39f);
                m.Shade(x,0,z,2.65f,2.11f);
                for(int s=-1;s<=1;s+=2) {
                    float a=z+.347f*s;
                    m.Box(x,.791f,a,1.89f,.08f,.684f,0xb37444,Wood);
                    m.Box(x,.668f,a,1.753f,.212f,.61f,0x5f3322,Wood);
                    for(int b=-1;b<=1;b+=2){
                        m.Box(x+b*.43f,.661f,a+s*.328f,.824f,.183f,.056f,0x905133,Wood);
                        m.Box(x+b*.43f,.661f,a+s*.37f,.158f,.033f,.048f,Brass,Enamel);
                        m.Box(x+b*.815f,.312f,a,.095f,.626f,.57f,Oak,Wood);
                    }
                    m.Box(x+.195f*s,.835f,a,.427f,.008f,.286f,Paper);
                    for(int q=0;q<3;q++)ExerciseBook(m,x-.49f*s+q*.015f,.834f+q*.033f,a,q==1?Jade:Red);
                    Cup(m,x+.65f*s,.834f,a);
                }
                // A small cluster of stoppered amber teaching bottles.
                for(int l=-2;l<=2;l++){
                    var p=V(x+l*.178f,.838f,z+.033f*Sin(l*7));
                    float h=.195f+.053f*Cos(l*12+j+k);
                    m.Tube(p,p+Up*h,.062f,.062f,l%2==0?0x834121:0x476459,Enamel,10);
                    m.Tube(p+Up*h,p+Up*(h+.041f),.062f,.028f,0x643a22,Enamel,10);
                    m.Tube(p+Up*(h+.041f),p+Up*(h+.089f),.031f,.031f,Ink);
                    m.Tube(p+Up*.056f,p+Up*.117f,.064f,.064f,Paper,0,10,false);
                }
            }
        }
        Fixtures.Board(m,-5.07f,0,-90,5.65f,"备 课 室");
        Calendar(m,5.11f,1.97f,1.45f,90,1960);
    }
    public static void LightOver(Model m,float x,float y,float z) {
        m.Tube(V(x,y,z),V(x,y+.393f,z),.012f,.012f,Ink);
        m.Tube(V(x,y-.14f,z),V(x,y,z),.29f,.071f,Jade,Enamel,16,false);
        m.Tube(V(x,y-.16f,z),V(x,y-.134f,z),.302f,.298f,Ink,Enamel,16,false);
        m.Tube(V(x,y-.151f,z),V(x,y-.171f,z),.282f,.282f,0xffdc96,Lit,16);
        m.Tube(V(x,y-.173f,z),V(x,y-.269f,z),.085f,.047f,0xffeaaf,Lit,10);
    }
    static void Sheet(Model m,Vector3 p,float a,int ink) {
        var u=V(Cos(a),.46f*Sin(a),Sin(a))*.147f;
        var v=V(-Sin(a),Cos(a*2.7f),Cos(a))*.091f;
        var mid=p+Up*.038f;
        m.Quad(p-v-u,p+v-u,mid+v,mid-v,ink,PaperLeaf,.77f);
        m.Quad(mid-v,mid+v,p+v+u,p-v+u,ink,PaperLeaf,.92f);
        for(int j=-2;j<=2;j++) {
            var q=mid+v*(j*.282f);
            var b=u*.71f-Up*.02698f;
            m.Quad(q+Up*.004f,q+b+Up*.004f,q+b+.056f*v+Up*.004f,q+.056f*v+Up*.004f,0x684c3c,PaperLeaf);
        }
    }
    public static void Landing(Model m,int level,bool school) {
        m.Dust(V(0,1.78f,0),V(9,2.84f,15),103);
        m.Dust(V(0,1.78f,0),V(78,2.56f,2.7f),154);
        for(int k=-1;k<=1;k+=2) {
            if(!(school && level==4 && k<0))Plant(m,k*4.49f,0,-4.919f,1.92f);
            for(int j=0;j<11;j++) {
                float t=j*.61f+level;
                Sheet(m,V(k*(8.4f+j*2.74f),1.96f+.29f*Cos(t*1.34f),.976f*Cos(t)),j*1.92f,k*j%4==0?0xb32821:Paper);
            }
            for(int j=0;j<3;j++) {
                float x=k*(11.32f+j*10.5f);
                m.Box(x,2.66f,0,.111f,.406f,1.884f,j==1?0x8b281e:0x1e5950,Wood);
                for(int s=-1;s<=1;s+=2) {
                    m.Box(x,2.875f,s*.581f,.021f,1.05f,.021f,Ink);
                    m.Box(x,2.66f+.173f*s,0,.134f,.018f,1.774f,Brass);
                    string label=school?(j==1?"教 研 室":"教 室"):(j==1?"保 持 安 静":(level+1)+" 层  宿 舍");
                    m.Sign(label,x+.072f*s,2.66f,0,.204f,Cream,-90*s);
                }
            }
        }
        if(school&&level==0) {
            m.Box(-17.6f,2.62f,1.534f,1.41f,.403f,.105f,Red,Wood);
            m.Sign("备 课 室",-17.6f,2.62f,1.464f,.259f,Paper);
        }
        for(int i=-1;i<=1;i+=2) {
            if(school && level==4 && i<0)continue;
            float x=4.98f*i;
            m.Box(x,2.73f,-3.01f,.326f,.473f,.694f,0x70412e,Wood);
            m.Box(x-.178f*i,2.73f,-3.01f,.045f,.389f,.568f,0x332724);
            for(int j=-4;j<=4;j++)
                m.Box(x-.215f*i,2.73f,-3.01f+j*.059f,.048f,.41f,.021f,0xb88051,Wood);
            m.Box(x,1.23f,-3.3f,.163f,.203f,.152f,0xd5ae77);
            m.Tube(V(x,1.24f,-3.31f),V(x,2.72f,-3.31f),.015f,.015f,0x574b3d);
        }
        // A loose sheaf of pages, impossibly suspended over the stairs.
        if(level==4)return;
        for(int i=0;i<14;i++) {
            float t=i/13f;
            float a=t*6.28f+level*2;
            var c=V(2.88f+Sin(a)*.83f,2.014f+t*3.55f+.32f*Cos(i),t*9.16f-4.58f);
            Sheet(m,c,i,i%6==2?0xdc4825:0xffdfa6);
        }
    }
    public static void Proscenium(Model m) {
        for(int j=0;j<25;j++) {
            var c=V(6.4f*Cos(j*2.4f),2.67f+.6f*Sin(j*1.47f),4.3f+8*Sin(j*2.4f));
            Sheet(m,c,j*.704f,j%7==1?0xdc4825:0xffdfa6);
        }
        // A scenic flat of folded mountain ridges under a rising sun.
        m.Box(0,2.225f,18.73f,16,4.14f,.17f,0x81221e);
        for(int j=-16;j<=16;j++) {
            float t=j*.074f;
            Vector3 Horizon(float a)=>V(7.55f*Sin(a),.28f+2.49f*Cos(a),18.58f);
            m.Triangle(V(0,.25f,18.58f),Horizon(t),Horizon(t+.074f),j%2==0?0xbe4c29:0xd6672b);
        }
        m.Tube(V(0,.46f,18.5f),V(0,.46f,18.41f),1.58f,1.58f,0xffb64a,Lit,60);
        int[] layers={0xb24021,0x932920,0x5b1d1c};
        for(int i=0;i<3;i++) {
            float z=18.384f-i*.061f;
            Vector3 Hill(int j) {
                float x=j*.3f;
                float y=1.27f-i*.39f+.24f*Cos(1.46f*x+i)+.11f*Sin(j*4.41f-i)+.11f*Abs(x);
                return V(x,y,z);
            }
            for(int j=-26;j<26;j++)
                m.Quad(V(.3f*j,.19f,z),V(.3f*(j+1),.19f,z),Hill(j+1),Hill(j),layers[i]);
        }
        m.Sign("北  京  工  业  大  学",0,3.066f,18.17f,.785f,0xffe287);
        for(int k=-1;k<=1;k+=2) {
            m.Box(k*7.43f,2.16f,18.327f,.12f,3.92f,.12f,Brass,Enamel);
            for(int j=0;j<23;j++) {
                float x=k*(7.65f+j*.208f);
                float z=18.266f+.112f*Cos(j*1.79f);
                m.Tube(V(x,.19f,z),V(x,4.4f,z),.155f,.155f,j%2==0?0x9d1415:0xbe3321,Veil,7,false);
            }
            for(int j=0;j<6;j++) {
                float x=k*(1.67f+j*1.85f);
                m.Box(x,.258f,12.75f,.439f,.16f,.35f,Ink,Enamel);
                m.Box(x,.349f,12.741f,.363f,.062f,.285f,0xffc56c,Lit);
            }
        }
        m.Shade(0,.189f,13.84f,2.53f,1.48f);
        for(int j=-3;j<=3;j++)m.Box(j*.169f,.81f,13.482f,.072f,1.026f,.071f,0x975030,Wood);
        Cup(m,.51f,1.473f,13.84f);
    }
    public static void Counter(Model m) {
        for(int j=-3;j<=3;j++) {
            float x=j*3;
            m.Box(x,1.09f,15.412f,2.91f,.095f,.469f,Oak,Wood);
            m.Box(x,3.334f,16.101f,2.726f,.862f,.04f,0xa33221);
            m.Box(x,2.53f,15.94f,2.24f,.541f,.082f,0x1f4439,Chalk);
            m.Sign(new[]{"交 票","主 食","菜","汤","汤","主 食","交 票"}[j+3],x,2.536f,15.887f,.313f,Cream);
            for(int k=-1;k<=1;k+=2) {
                m.Box(x+1.463f*k,2.77f,16,.092f,3.491f,.096f,Oak,Wood);
                m.Box(x,3.334f+k*.375f,15.889f,2.57f,.029f,.041f,Brass);
            }
            for(int i=0;i<6;i++)
                m.Tube(V(x-.874f,1.044f+i*.051f,15.7f),V(x-.874f,1.166f+i*.051f,15.7f),.086f,.138f,Cream,Enamel,10,false);
        }
        for(int j=-4;j<=4;j++){
            float x=j*1.502f;
            LightOver(m,x*1.99f,4.26f,13.6f);
        }
        for(int k=-1;k<=1;k+=2){
            for(int j=-2;j<=2;j++){
                float x=8.28f*k,z=j*7.5f;
                m.Box(x,2.39f,z-.227f,.36f,1.51f,.025f,0x972a1f);
                m.Sign(j%2==0?"爱\n惜\n粮\n食":"勤\n俭\n节\n约",x,2.389f,z-.248f,.233f,Paper);
                m.Shade(x,0,z,1.52f,1.52f,.5f);
            }
        }
    }
}
