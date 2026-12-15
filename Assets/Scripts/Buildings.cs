using UnityEngine;
using static Model;
using static UnityEngine.Mathf;

// The north teaching block and both pairs of dormitories share a structural bay.
// The two eastern dorms belong to the explicitly dated 1961 layer.
public static class Buildings
{
    public const float Storey=3.65f;
    const int Plaster=0xf1e4c8, Green=0x65a29a, Oak=0x885038, Trim=0xf6e7c8, Frame=0x543c34;
    static void Window(Model m,float x,float z,float width,float height,int stucco,bool door=false,float clear=1.9f,int outside=1) {
        const float sill=.91f;
        float top=height-.57f;
        float gap=door?Min(width-.28f,2.95f):clear;
        float side=(width-gap)*.5f;
        foreach(int k in new[]{-1,1})
            m.Box(x+k*(gap+side)*.5f,height/2,z,side,height,.32f,stucco,Brick);
        m.Box(x,(height+top)/2,z,gap,height-top,.32f,stucco,Brick);
        if(door) {
            foreach(int k in new[]{-1,1}){
                m.Box(x+k*gap*.5f,top/2,z,.16f,top,.42f,Frame,Wood);
                m.Box(x+k*(gap/2-.1f),1.24f,z+.42f,.095f,2.48f,1,Oak,Wood);
                m.Barrier(x+k*(gap/2-.1f),1.24f,z+.42f,.095f,2.48f,1);
            }
            m.Box(x,(top+2.45f)*.5f,z,gap,top-2.45f,.21f,Frame,Wood);
            return;
        }
        Frontage.Reveal(m,x,z,outside,gap,top);
        m.Box(x,sill*.5f,z,gap,sill,.32f,stucco,Brick);
        m.Box(x,sill,z,gap+.24f,.13f,.57f,Trim,Brick);
        int color=Pick(Frame,0x624238,0x5e4940);
        foreach(int k in new[]{-1,1}){
            m.Box(x+k*(gap/2-.058f),(sill+top)/2,z,.117f,top-sill,.205f,color,Wood);
            m.Box(x+k*gap*.155f,(sill+top)/2,z,.068f,top-sill,.12f,color,Wood);
        }
        m.Box(x,top-.5f,z,gap,.082f,.165f,color,Wood);
        m.Box(x,top-.034f,z,gap,.068f,.14f,color,Wood);
        m.Quad(V(x-gap/2,sill,z),V(x+gap/2,sill,z),V(x+gap/2,top,z),V(x-gap/2,top,z),
            Pick(0x517475,0x445965,0x577079,0x956e57),Glass);
    }
    static void PaintedWall(Model m,float x,float z,float w,float d,float h) {
        m.Block(x,h/2,z,w,h,d,Plaster,Brick);
        m.Box(x,.65f,z,w+.008f,1.3f,d+.008f,Green,Brick);
        m.Box(x,.085f,z,w+.027f,.17f,d+.027f,0x435b56,Wood);
        m.Box(x,1.32f,z,w+.018f,.055f,d+.018f,0x46665b,Wood);
    }
    // Door near the end of each room leaves a continuous corridor.
    static void RoomWall(Model m,float a,float b,float z,float h,float offset,int side) {
        float door=a+offset;
        PaintedWall(m,(a+door-.61f)/2,z,offset-.61f,.14f,h);
        PaintedWall(m,(door+.61f+b)/2,z,b-door-.61f,.14f,h);
        m.Block(door,(2.32f+h)/2,z,1.24f,h-2.32f,.14f,Plaster);
        m.Box(door,2.34f,z,1.36f,.13f,.23f,Frame,Wood);
        m.Box(door,2.65f,z,1.33f,.42f,.16f,Sin(door+z)<0?0xd29754:0x80aea2,Transom);
        for(int j=-1;j<=1;j++)m.Box(door+j*.527f,2.65f,z,.049f,.455f,.206f,Frame,Wood);
        for(int j=-1;j<=1;j+=2)m.Box(door,2.65f+j*.229f,z,1.369f,.063f,.211f,Oak,Wood);
        m.Box(door+.895f,1.657f,z,.33f,.469f,.18f,0xe6d5ac);
        m.Box(door+.895f,1.808f,z,.28f,.055f,.188f,0xa33527);
        for(int j=0;j<5;j++)m.Box(door+.895f,1.704f-j*.05f,z,.21f,.009f,.187f,0x715d4a);
        foreach(int k in new[]{-1,1})
            m.Box(door+.622f*k,1.17f,z,.083f,2.34f,.21f,Oak,Wood);
        m.Box(door-.56f,1.14f,z+side*.57f,.075f,2.28f,1.1f,0x865741,Wood);
        m.Box(door-.56f,1.66f,z+side*.57f,.086f,.82f,.82f,0x66847d);
        m.Box(door-.56f,1,z+side*.96f,.17f,.075f,.075f,0xd7a952);
    }
    public static void Stair(Model m,float x,float y,float z,float h,bool hole,bool rise) {
        const float run=10f;
        foreach(int k in new[]{-1,1}) {
            float edge=x+k*1.22f;
            if(hole&&!rise){
                m.Barrier(edge,y+.47f,z,.09f,.94f,run);
                m.Box(edge,y+.93f,z,.098f,.096f,run,Oak,Wood);
                for(int i=0;i<=20;i++)m.Box(edge,y+.46f,z-5+i*.5f,.043f,.92f,.043f,0x254645);
            }
        }
        if(hole&&!rise) {
            m.Barrier(x,y+.45f,z-5,2.44f,.9f,.11f);
            m.Box(x,y+.93f,z-5,2.44f,.09f,.11f,Oak,Wood);
            for(int i=-4;i<=4;i++)m.Box(x+i*.29f,y+.46f,z-5,.045f,.92f,.045f,0x254645);
        }
        if(!rise)return;
        m.Collision(V(x-1.21f,y,z-5),V(x-1.21f,y+h,z+5),V(x+1.21f,y+h,z+5),V(x+1.21f,y,z-5));
        for(int j=0;j<22;j++){
            float t=j/22f;
            m.Box(x,y+h*t-.01f,z-5+(j+.5f)*run/22,2.42f,h/22+.025f,run/22+.006f,0xc1b49e,Tile);
            m.Box(x,y+h*(t+.0228f),z-4.98f+j*run/22,2.42f,.016f,.065f,0xf2dfb7);
        }
        var ramp=V(0,h,10);
        m.Cuboid(V(x,y+h*.5f-.28f,z),V(2.45f,0,0),V(0,.27f,0),ramp,Plaster);
        foreach(int k in new[]{-1,1}){
            float edge=x+k*1.22f;
            m.Beam(V(edge,y+.94f,z-5),V(edge,y+h+.94f,z+5),.099f,Oak,Wood);
            for(int i=0;i<=20;i++)m.Box(edge,y+.45f+h*i/20,z-5+i*.5f,.044f,.9f,.044f,0x254645);
            m.Barrier(edge,y+h*.5f,z,.09f,h+.22f,run);
        }
    }
    static void Slab(Model m,float left,float right,float z,float depth,float stair,bool hole) {
        void Section(float a,float b,float zz,float d) {
            m.Block((a+b)*.5f,-.092f,zz,b-a,.184f,d,0xc9b799,Tile);
        }
        if(!hole){Section(left,right,z,depth);return;}
        Section(left,stair-1.22f,z,depth);
        Section(stair+1.22f,right,z,depth);
        foreach(int k in new[]{-1,1})Section(stair-1.22f,stair+1.22f,z+k*(depth/4+2.5f),depth/2-5);
    }
    static void Roof(Model m,float w,float d,float y) {
        Frontage.Cornice(m,w,d,y);
        m.Box(0,y,0,w+.91f,.25f,d+.91f,0xb2a797);
        m.Box(0,y+.225f,0,w+1.44f,.19f,d+1.44f,Trim);
        m.Box(0,y+.38f,0,w+.24f,.2f,d+.24f,0x807e73);
        foreach(int k in new[]{-1,1}){
            m.Box(0,y+.66f,k*d/2,w,.54f,.25f,Plaster,Brick);
            m.Box(k*w/2,y+.66f,0,.25f,.54f,d,Plaster,Brick);
        }
    }
    static void Entrance(Model m,float x,float z,int side,string text,bool large) {
        int n=large?1:0;
        float w=4.7f+n*4.4f;
        m.Box(x,3.14f,z+side*.94f,w+1,.22f,2.64f,Trim);
        m.Box(x,3.29f,z+side*.94f,w+1.18f,.105f,2.8f,0x8e8371);
        m.Box(x,4.033f,z+side*1.9f,w,1.17f,.2f,0x843830,Wood);
        foreach(int k in new[]{-1,1}){
            m.Box(x,4.033f+k*.531f,z+side*2.006f,w-.13f,.032f,.026f,0xf6c780);
            m.Block(x+k*(w/2-.22f),1.55f,z+side*1.62f,.38f,3.1f,.38f,Plaster,Brick);
            m.Box(x+k*(w/2-.22f),.36f,z+side*1.62f,.49f,.72f,.49f,0x8f8274);
        }
        Frontage.Gate(m,x,z,side,w,large&&text.Contains("北"));
        m.Sign(text,x,4.045f,z+side*2.02f,large?.79f:.64f,0xffedb6,side>0?180:0);
    }
    public static void Block(Model site,int index,float x,float z) {
        bool school=index==0;
        string title=school?"北京工业大学":new[]{"","一号宿舍","二号宿舍","三号宿舍","四号宿舍"}[index];
        var shell=site.Child(title,V(x,.04f,z));
        float half=school?47.25f:40.25f, depth=school?18:16;
        int bays=school?13:11;
        int stone=school?0xe8d4b2:0xeee2ca;
        for(int f=0;f<5;f++){
            var m=shell.Child("Level "+(f+1),V(0,f*Storey,0));
            Slab(m,-half,half,0,depth,2.88f,f>0);
            Stair(m,2.88f,0,0,Storey,f>0,f<4);
            foreach(int k in new[]{-1,1}){
                float wall=k*depth*.5f;
                for(int j=-bays;j<=bays;j++){
                    float bx=j*3.5f;
                    Window(m,bx,wall,3.5f,Storey,f==0?0xd5bea1:stone,(j==0&&f==0)||(school&&k>0&&f<4&&Abs(j)==11),
                        school?(Abs(j)<3?2.69f:2.13f):1.86f,k);
                    if(school && f>0)m.Box(bx+1.62f,1.8f,wall+k*.19f,.31f,3.65f,.19f,Trim,Brick);
                }
                float open=f==0?1.46f:0f;
                if(school&&k==1){
                    foreach(int s in new[]{-1,1}){
                        float end=f<4?37.08f:half;
                        m.Barrier((end+open)*.5f*s,Storey/2,wall,end-open,Storey,.31f);
                        if(f<4)m.Barrier(43.02f*s,Storey/2,wall,8.46f,Storey,.31f);
                    }
                } else foreach(int s in new[]{-1,1})
                    m.Barrier((half+open)*.5f*s,Storey/2,wall,half-open,Storey,.31f);
                if(f==0)m.Box(0,Storey-.015f,wall,half*2+.38f,.21f,.64f,Trim);
                // End gables, with a door onto each rounded west gallery.
                bool gallery=!school&&k<0&&f<4;
                for(int j=-2;j<=2;j++){
                    float zz=j*depth/5;
                    if(j==0 && (gallery || f==0)){
                        m.Box(half*k,3,zz,.32f,1.27f,depth/5,stone,Brick);
                    }else {
                        m.Block(k*half,1.82f,zz,.32f,Storey,depth/5,stone,Brick);
                    }
                }
                Frontage.Gable(m,half,depth,k,f,title,school);
                if(gallery)Gallery(m,half);
                int count=school?3:10;
                float room=school?10.5f:3.5f;
                for(int sign=-1;sign<=1;sign+=2){
                    for(int j=0;j<count;j++){
                        float center=sign*(5.25f+(j+.5f)*room);

                        if(index==2 && f==0 && k==-1 && sign==-1 && j<4)continue;
                        RoomWall(m,center-room/2,center+room/2,1.66f*k,Storey,school?(sign<0?8.65f:1.54f):1.83f,k);
                        PaintedWall(m,center+sign*room/2,k*(depth/4+.83f),.123f,depth/2-1.66f,Storey);
                    }

                    if(index==2&&f==0&&k==-1&&sign==-1){
                        RoomWall(m,-19.25f,-5.25f,-1.66f,Storey,11.9f,-1);
                        PaintedWall(m,-19.25f,-4.83f,.13f,6.34f,Storey);
                    }
                    if(!(school&&f==4&&sign==-1&&k<0))PaintedWall(m,5.25f*sign,k*(depth/4+.83f),.125f,depth/2-1.66f,Storey);
                }
            }
            for(int j=-5;j<=5;j++) {
                if(j%2==0)Fixtures.Light(m,j*7,3.21f,0);
                else Keepsakes.LightOver(m,j*7,3.2f,0);
            }
            Keepsakes.Landing(m,f,school);
            m.Sign((f+1)+" 层",5.17f,1.88f,2.87f,.55f,0x903728,90);
            if(school&&f==4) {
                Fixtures.Board(m,-5.02f,-4.31f,-90,5.2f,"高 等 数 学");
                for(int row=0;row<3;row++)for(int j=0;j<3;j++)
                    Fixtures.Desk(m,-3.5f+row*1.61f,-2.9f-j*1.43f,-90,true);
            }
            if(f<4){
                m.Box(2.88f,2.95f,-5.67f,2.11f,.42f,.14f,0x236059);
                m.Sign("↑   "+(f+2)+"  层",2.88f,2.948f,-5.753f,.287f,0xfff1bc);
            }
            if(f==0) {
                m.Box(-5.124f,1.83f,4.7f,.17f,1.56f,3.79f,0x7e472e,Wood);
                m.Box(-5.02f,1.83f,4.7f,.068f,1.42f,3.63f,0x28544a);
                m.Sign("公 告 栏",-4.97f,2.304f,4.7f,.234f,0xffedba,-90);
                for(int n=0;n<4;n++){
                    float stop=3.45f+n*.83f;
                    m.Box(-4.96f,1.654f,stop,.021f,.83f,.594f,n==0?0xd68a52:0xf6dfae);
                    for(int a=0;a<6;a++)
                        m.Box(-4.94f,1.89f-a*.089f,stop,.015f,.012f,a%2==0?.38f:.446f,0x493733);
                }
            }
            m.Finish();
        }
        Roof(shell,half*2,depth,Storey*5);
        foreach(int k in new[]{-1,1}){
            // The returning wings meet the north wall on floors 1–4.
            // Stop the plinth before the two doors into the lecture rooms.
            float length=school&&k>0?2*(half-14):2*half;
            Frontage.Courses(shell,length,depth*.5f*k,k,Storey,5,school?0xae6747:0x995641);
            for(int j=-bays;j<=bays+1;j++) {
                if((j%3==0||j==1||j==-bays||j==bays+1||j==-1||j==2) && !(school&&k==1&&Abs(j-.5f)>9.6f))
                    Frontage.Bay(shell,(j-.5f)*3.5f,depth*.5f*k,k,Storey*5,school);
            }
            Entrance(shell,0,depth/2*k,k,school?"北 京 工 业 大 学":title,school);
            for(int j=-2;j<=2;j++) {
                float xx=j*17.5f+5.17f;
                float edge=k*(depth/2+.417f);
                shell.Tube(V(xx,.299f,edge),V(xx,18.7f,edge),.08f,.08f,0x67534a,Enamel,8);
                shell.Tube(V(xx,.299f,edge),V(xx,.197f,edge+.344f*k),.086f,.094f,0x68513d);
                for(int floor=0;floor<5;floor++) {
                    var band=V(xx,floor*Storey+.78f,edge);
                    shell.Tube(band,band+Vector3.up*.082f,.112f,.112f,0x493c31,Enamel);
                }
            }
        }
        shell.Box(1,19.24f,2,8,1.9f,6,stone,Brick);
        shell.Box(1,20.23f,2,8.46f,.17f,6.49f,Trim);
        if(school){
            for(int k=-1;k<=1;k+=2)Wing(shell,k);
        }
        shell.Finish();
        Fixtures.Furnish(shell,index);
    }
    static void Gallery(Model m,float half) {
        Vector3 center=V(-half,0,0);
        Vector3 Ring(float t)=>center+V(-Sin(t)*5,0,Cos(t)*5);
        for(int j=0;j<14;j++){
            var a=Ring(j*PI/14);var b=Ring((j+1)*PI/14);
            var up=Vector3.up;
            m.Triangle(center,a,b,0xb4a591,Tile);
            m.Collision(center,a,b,center);
            m.Collision(center,b,a,center);
            m.Quad(a,b,b+up,a+up,Plaster,Brick);
            m.Quad(a+up,b+up,b+up*2.87f,a+up*2.87f,0x527072,Glass);
            m.Quad(a+up*2.87f,b+up*2.87f,b+up*Storey,a+up*Storey,Trim,Brick);
            m.Triangle(center+up*Storey,a+up*Storey,b+up*Storey,0xb9b09a);
            m.Beam(a+up,b+up,.179f,Trim);
            var outA=(a-center)*.046f;var outB=(b-center)*.046f;
            for(int n=0;n<2;n++) {
                float y=.298f+.454f*n;
                m.Beam(a+outA+y*up,b+outB+y*up,.046f,0x35534e);
            }
            m.Beam(a+outA+up*.044f,a+outA+up*.756f,.055f,0x473931);
            m.Beam(a+outA+up*.029f,b+outB+up*.029f,.241f,0x956448,Masonry);
            m.Beam(a+up*2.41f,b+up*2.41f,.077f,Frame);
            m.Beam(a,a+up*3.25f,.102f,Frame);
            m.Collision(b,a,a+up*3,b+up*3);
            m.Collision(a,b,b+up*3,a+up*3);
        }
    }
    static void Wing(Model shell,int k) {
        var wing=shell.Child(k==1?"East lecture wing":"West lecture wing",V(k*40.25f,0,21.25f));
        for(int f=0;f<4;f++){
            var m=wing.Child("Studio "+(f+1),V(0,f*Storey,0));
            m.Dust(V(0,1.76f,0),V(13.25f,2.94f,23.7f),387);
            Slab(m,-7,7,0,24.5f,0,false);
            for(int j=-2;j<=1;j++)Window(m,j*3.5f+1.75f,12.25f,3.5f,Storey,Plaster);
            m.Barrier(0,1.8f,12.25f,14,3.6f,.32f);
            for(int s=-1;s<=1;s+=2){
                var row=m.Child("Casements",V(7*s,0,0),90);
                for(int j=-3;j<=3;j++)Window(row,j*3.5f,0,3.5f,Storey,Plaster,false,2.22f,s);
                row.Barrier(0,1.8f,0,24.5f,3.6f,.32f);
                row.Finish();
            }
            for(int j=-3;j<=3;j++) {
                for(int s=-1;s<=1;s+=2) {
                    var drapes=m.Child("Lecture curtains",V(6.664f*s,0,j*3.5f),90*s);
                    Keepsakes.Curtains(drapes,0,0,2.22f,0x5d867c);
                    drapes.Finish();
                }
            }
            Fixtures.Board(m,0,11.97f,0,7.5f,"机 械 制 图");
            for(int r=-4;r<=4;r++)for(int j=-3;j<=3;j++)
                Fixtures.Desk(m,j*1.68f,r*1.88f,0,false,true);
            for(int a=-1;a<=1;a++)for(int j=-1;j<=1;j++)Fixtures.Light(m,a*4,3.1f,j*6);
            m.Finish();
        }
        for(int s=-1;s<=1;s+=2) {
            var side=wing.Child("Wing buttresses",V(7*s,0,0),90);
            for(int j=-3;j<=3;j+=2) Frontage.Bay(side,3.5f*j+1.75f,0,s,Storey*4,true);
            side.Finish();
        }
        Roof(wing,14,24.5f,Storey*4);
        wing.Finish();
    }
    public static void Dining(Model site) {
        var hall=site.Child("Dining and assembly",V(27,.04f,40));
        const float h=4.64f;
        for(int f=0;f<=1;f++) {
            var m=hall.Child(f==0?"Dining room":"Assembly",V(0,h*f,0));
            m.Dust(V(0,1.98f,0),V(33.5f,3.71f,41),1268);
            Slab(m,-17.5f,17.5f,0,42,14.65f,f==1);
            Stair(m,14.65f,0,0,h,f==1,f==0);
            for(int k=-1;k<=1;k+=2) {
                for(int a=0;a<2;a++){
                    int bays=a==0?10:12;
                    float width=3.5f*bays, d=a==0?21:17.5f;
                    var row=m.Child("Windows",a==0?V(0,0,k*d):V(k*d,0,0),a==0?0:90);
                    for(int j=0;j<bays;j++)Window(row,(j+.5f)*3.5f-width/2,0,3.5f,h,0xe7c99d,
                        f==0&&(j==bays/2||j==bays/2-1),2.53f,k);
                    if(f==0) {
                        Frontage.Courses(row,width,0,k,h,2,0x8e573d);
                        for(int j=0;j<=bays;j+=2){
                            float x=j*3.5f-width/2;
                            if(Abs(x)>2)Frontage.Bay(row,x,0,k,2*h,false);
                        }
                    }
                    float gap=f==0?3.17f:0;
                    foreach(int s in new[]{-1,1})row.Barrier(s*(width/2+gap)/2,h/2,0,width/2-gap,h,.31f);
                    row.Finish();
                }
                for(int j=-2;j<=2;j++){
                    m.Block(k*8.28f,h/2,j*7.5f,.41f,h,.41f,0xefe0bc,Brick);
                    m.Box(k*8.28f,.69f,j*7.5f,.45f,1.38f,.45f,0x60a399);
                    Fixtures.Light(m,k*5,h-.74f,j*7.5f);
                }
            }
            if(f==0) Fixtures.Supper(m);else Fixtures.Stage(m);
            for(int k=-1;k<=1;k+=2) {
                var drapes=m.Child("Hall curtains",V(17.155f*k,0,0),90*k);
                for(int a=-6;a<=5;a++)if(f>0||a< -1||a>0)
                    Keepsakes.Curtains(drapes,(a+.5f)*3.5f,0,2.53f,0x8b5449,4.07f);
                drapes.Finish();
            }
            m.Finish();
        }
        Entrance(hall,0,-21,-1,"学 生 食 堂",true);
        Entrance(hall,0,21,1,"食　堂",false);
        Roof(hall,35,42,h*2);
        for(int j=-1;j<=1;j++){
            hall.Tube(V(j*3,9.28f,14),V(j*3,13,14),.48f,.35f,0x965e49,Brick,12);
            hall.Tube(V(j*3,12.8f,14),V(j*3,13.23f,14),.52f,.51f,0x594e41);
        }
        hall.Finish();
    }
}
