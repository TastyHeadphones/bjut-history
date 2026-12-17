using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

// BJUT's four published room plans and WAU's account of the reading floors
// guide the uses and materials. The court, stair and bay dimensions are game scale.
public sealed partial class Present {
    static Rect Lightwell=>Rect.MinMaxRect(-6.4f,-12.8f,6.4f,8.8f);
    const int Oak=0xd2a26d,Alabaster=0xebe8dd,Graphite=0x454945;
    static void Skylight(Model m,Lot b) {
        float roof=b.Roof;
        Split(new Rect(-b.X-.32f,-b.Z-.32f,2*b.X+.64f,2*b.Z+.64f),Lightwell,patch=>{
            m.Box(patch.center.x,roof+.25f,patch.center.y,patch.width,.55f,patch.height,Concrete);
        });
        for(int i=-5;i<=5;i++) {
            m.Box(i*1.263f,roof+.08f,-2,.229f,.923f,21.83f,Alabaster);
            m.Box(i*1.263f,roof+.619f,-2,.067f,.133f,21.83f,Steel);
        }
        for(int i=0;i<7;i++)m.Box(0,roof+.534f,-12.8f+3.6f*i,13,.139f,.121f,Steel);
        m.Quad(V(-6.4f,roof+.58f,-12.8f),V(-6.4f,roof+.58f,8.8f),V(6.4f,roof+.58f,8.8f),V(6.4f,roof+.58f,-12.8f),Ice,Glass);
        for(int k=-1;k<=1;k+=2) {
            m.Box(14*k,roof+.987f,22,5.4f,1.14f,11.8f,Stone);
            m.Box(14*k,roof+1.58f,22,5.59f,.16f,12.02f,Steel);
        }
    }
    static void Rail(Model m,Vector3 a,Vector3 b) {
        var h=Vector3.up*1.17f;
        m.Quad(a,b,b+h,a+h,0x859d9f,Glass);
        m.Collision(a,b,b+h,a+h);m.Collision(b,a,a+h,b+h);
        m.Beam(a+h,b+h,.064f,Graphite);
        m.Beam(a,b,.096f,Stone);
        int n=CeilToInt((a-b).magnitude/1.93f);
        for(int j=0;j<=n;j++) {
            var p=Vector3.Lerp(a,b,j/(float)n);
            m.Beam(p,p+h,.042f,Graphite);
        }
    }
    // Keep reading bays against the window grid, with a clear north/south
    // route from the two thresholds through the original atrium.
    static void ReadingBays(Model m,Lot b,int f) {
        float ceiling=f==0?b.Clear:b.Typical;
        for(int k=-1;k<=1;k+=2) {
            for(int i=0;i<=12;i++) {
                float z=(i-6)*9.24f;
                for(int j=0;j<4;j++) {
                    float x=k*(b.X-3.39f-4.43f*j);
                    if(b.Core(x,z,2))continue;
                    Strip(m,x,ceiling-.34f,z,3.42f,Paper);
                    if(j==1||j==3&&i%2==0)continue;
                    Desk(m,x,z,f==0?0:3);
                    if(j==0&&i%3==1)Fern(m,x,z+2.53f);
                }
                if(i%2==0)m.Block(21.34f*k,ceiling/2,z,.62f,ceiling,.62f,Alabaster);
            }
            for(int i=0;i<4;i++)for(int j=0;j<3;j++) {
                float x=k*(4.94f+j*6.05f),z=39.8f+i*6.41f;
                for(int side=-1;side<=1;side+=2) {
                    Strip(m,x,ceiling-.34f,z*side,4.32f,Paper);
                    if(i==1&&j==2&&f>0)Stacks(m,x,z*side);
                    else Desk(m,x,z*side,f==0?2:3);
                }
            }
        }
    }
    static void LibraryLobby(Model m,Lot b) {
        ReadingBays(m,b,0);
        // The south entrance opens under a low soffit into the tall daylight court.
        m.Box(0,.085f,0,b.Width-.54f,.014f,b.Depth-.54f,0x777570,Tile);
        Split(new Rect(-15.5f,-36.94f,31,11.48f),b.Well,r=>
            m.Box(r.center.x,4.342f,r.center.y,r.width,.27f,r.height,Alabaster));
        for(int i=-4;i<=4;i++)Strip(m,i*3.34f,4.146f,-30.58f,2.86f,Paper);
        m.Box(0,3.067f,-32.74f,5.3f,.608f,.12f,0x2c748d);
        m.Sign("← 楼梯    /    多媒体阅览区    /    电梯 →",0,3.07f,-32.823f,.214f,White);
        for(int k=-1;k<=1;k+=2)m.Box(1.98f*k,3.8f,-32.74f,.027f,.94f,.027f,Steel);
        for(int k=-1;k<=1;k+=2) {
            for(int i=-3;i<=3;i++) {
                float z=i*8.9f;
                m.Block(7.22f*k,b.Roof/2,z,.512f,b.Roof,.521f,Concrete);
                m.Box(7.22f*k,1.29f,z,.54f,.173f,.59f,Graphite);
            }
            for(float z=-29;z<35;z+=5.5f)for(int i=0;i<3;i++) {
                float a=k*(8.4f+4.3f*i);
                Strip(m,a,b.Clear-.33f,z,3.91f,Paper);
            }
            for(int j=0;j<4;j++) {
                float z=-27+j*4.02f;
                Desk(m,k*4.41f,z,2);
                Desk(m,k*8.98f,z,2);
                if(j%2==0)Stacks(m,k*13.54f,z);
            }
            for(int i=0;i<5;i++) {
                float z=15.18f+i*3.23f;
                for(int j=0;j<3;j++)Desk(m,k*(2.46f+3.63f*j),z,2);
            }
            for(int i=0;i<3;i++) {
                float a=k*14.7f,z=17+i*6.53f;
                Portal(m,a,z-2.91f,9.4f,Graphite,"","会议室   "+(111+i+(k+1)*2));
                for(int side=-1;side<=1;side+=2)
                    m.Block(a+side*4.65f,1.7f,z,.13f,3.25f,5.89f,Alabaster);
                Desk(m,a,z,3);
            }
        }
        m.Block(0,1.8f,33.61f,19,3.55f,.24f,Oak,Wood);
        Display(m,0,33.39f,7.72f,"多 媒 体 教 室",false);
        m.Box(0,3.83f,13.241f,6.13f,.53f,.19f,Teal);
        m.Sign("北区咨询台      /      多媒体阅览区",0,3.84f,13.13f,.247f,White);
        for(int k=-1;k<=1;k+=2)m.Box(k*2.69f,5.29f,13.241f,.03f,2.46f,.03f,Steel);
        m.Block(10.42f,.682f,-5,6.84f,1.22f,1.31f,Oak,Wood);
        m.Box(10.42f,1.304f,-5,6.97f,.088f,1.4f,Alabaster);
        m.Box(10.42f,2.26f,-2.73f,7.19f,4.42f,.26f,Oak,Wood);
        m.Sign("逸夫图书馆   /   服务台",10.42f,2.62f,-2.92f,.425f,Ink);
        m.Box(10.42f,4.54f,-4.06f,7.24f,.225f,3.13f,Oak,Wood);
        Strip(m,10.42f,4.36f,-4.63f,6.62f,Paper);
        Fern(m,7.61f,-6.04f);Fern(m,13.24f,-6.04f);
        for(int i=0;i<5;i++){
            for(int j=0;j<3;j++)Desk(m,-(9.14f+3.34f*j),-8.64f+3.33f*i,0);
        }
        Display(m,-12.4f,7.02f,8.12f,"报 告 厅",true);
        // Continuous ramp under the actual treads of the central stair.
        float high=b.Level(1),low=-4.6f,reach=Lightwell.yMax-low;
        int steps=40;
        for(int i=1;i<=steps;i++) {
            float top=.078f+i*high/steps,z=low+(i-.5f)*reach/steps;
            m.Box(0,top-.123f,z,6.8f,.244f,reach/steps+.007f,Stone);
            m.Box(0,top+.003f,z-.139f,6.79f,.008f,.035f,Graphite);
            if(i%2==0)for(int k=-1;k<=1;k+=2)m.Box(k*2.25f,top+.011f,z-.163f,2.22f,.073f,.665f,Oak,Wood);
        }
        m.Collision(V(-3.4f,.081f,low),V(-3.4f,high+.081f,8.8f),V(3.4f,high+.081f,8.8f),V(3.4f,.081f,low));
        for(int k=-1;k<=1;k+=2) {
            Rail(m,V(3.398f*k,.096f,low),V(3.398f*k,high+.096f,8.8f));
            m.Quad(V(3.392f*k,.08f,low),V(3.392f*k,.08f,8.8f),V(3.392f*k,high,8.8f),V(3.392f*k,.21f,low),Alabaster);
        }
        // A wall of illuminated shelves, continuous behind the upper galleries.
        m.Block(0,b.Roof/2,12,12.74f,b.Roof,.259f,0x955b36,Wood);
        for(int i=0;i<11;i++)m.Box(i*1.25f-6.25f,b.Roof/2,11.72f,.073f,b.Roof,.35f,Oak,Wood);
        for(int i=0;i<35;i++) {
            float y=.23f+i*.575f;
            m.Box(0,y,11.692f,12.71f,.053f,.459f,Oak,Wood);
            if(i%3==0)m.Box(0,y-.034f,11.513f,12.58f,.024f,.038f,Amber,Lit);
            for(int j=0;j<30;j++)m.Box(-6.041f+j*.416f,y+.233f,11.701f,.377f,R(.356f,.473f),.23f,Pick(0x604e39,0xc9a068,0x803726,0x847350));
        }
    }
    static void LibraryGallery(Model m,Lot b,int f,string label) {
        ReadingBays(m,b,f);
        for(int k=-1;k<=1;k+=2) {
            Rail(m,V(k*6.4f,.103f,-12.8f),V(k*6.4f,.103f,8.8f));
            Rail(m,V(k*6.4f,.103f,8.8f),V(k*(f==1?3.4f:0),.103f,8.8f));
            m.Box(k*18.3f,.086f,1.62f,4.93f,.02f,69.41f,Oak,Wood);
            for(int j=-4;j<=4;j++) {
                float z=j*7.42f;
                if(k>0&&j>=1&&j<=3)continue;
                if(k<0&&j==-4)continue;
                for(int n=0;n<2;n++) {
                    float x=k*(9.28f+3.43f*n);
                    Stacks(m,x,z);Desk(m,x,z-3.55f,f==3?2:3);
                    m.Box(x,2.64f,z-3.61f,2.86f,.116f,.216f,Graphite);
                    m.Box(x,2.561f,z-3.61f,2.72f,.059f,.19f,Paper,Lit);
                    for(int arm=-1;arm<=1;arm+=2)m.Box(x+arm,3.456f,z-3.61f,.024f,1.59f,.024f,Graphite);
                }
                for(int i=0;i<2;i++) {
                    float a=z+i*3.14f;
                    Desk(m,k*18.12f,a,3);
                    m.Box(k*18.12f,3.44f,a,.026f,1.804f,.026f,Steel);
                    m.Tube(V(k*18.12f,2.58f,a),V(k*18.12f,2.38f,a),.28f,.28f,Graphite,0,12);
                    m.Tube(V(k*18.12f,2.39f,a),V(k*18.12f,2.371f,a),.246f,.246f,Paper,Lit,12);
                }
                if(Abs(z)>14) {
                    Stacks(m,k*4.46f,z);
                    Desk(m,k*4.46f,z+3.21f,3);
                }
            }
        }
        Rail(m,V(-6.4f,.103f,-12.8f),V(6.4f,.103f,-12.8f));
        m.Box(0,2.613f,-14.2f,4.11f,.592f,.14f,0x357892);
        m.Sign((f+1)+" F    /    "+label,0,2.62f,-14.29f,.336f,White);
        for(int k=-1;k<=1;k+=2) {
            m.Box(k*1.82f,3.572f,-14.2f,.023f,1.414f,.023f,Steel);
            Strip(m,k*3.88f,3.024f,-18.26f,4.23f,Paper);
        }
    }
}
