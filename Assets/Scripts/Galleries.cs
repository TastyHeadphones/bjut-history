using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

public sealed partial class Present {
    // The library's diagrams identify uses by floor. The aisles, display cases
    // and imagined aircraft of paper take their dimensions from the game.
    static void Reading(Model m,Lot b,int f,float left,float front) {
        string label=f==4?"开架阅览区":f==1?"中文社科区":f==2?"中文科技区":"外文原版区";
        LibraryGallery(m,b,f,label);
        // Place a smaller destination off the central aisle on every floor.
        string room=f==4?"自习室":f==1?"古籍书库":f==2?"期刊阅览区":"研讨区   /   影音室";
        Portal(m,12.86f,10.31f,12.84f,Jade,"",room);
        for(int k=-1;k<=1;k+=2) {
            float a=12.86f+6.42f*k;
            m.Barrier(a,1.31f,18.05f,.18f,2.67f,15.48f);
            m.Box(a,.48f,18.05f,.17f,.918f,15.48f,Jade);
            m.Box(a,1.986f,18.05f,.07f,2.217f,15.48f,Ice,Glass);
            for(int j=0;j<=5;j++)m.Box(a,1.65f,10.32f+j*3.09f,.15f,3.21f,.09f,Steel);
            for(int j=0;j<4;j++) {
                float z=12.45f+j*3.51f;
                if(f==1) {
                    Stacks(m,12.86f+4.86f*k,z);
                    m.Block(12.86f+2.06f*k,.51f,z,1.71f,.88f,.843f,0x87513b,Wood);
                    m.Box(12.86f+2.06f*k,1.138f,z,1.7f,.381f,.84f,Ice,Glass);
                    m.Box(12.86f+2.06f*k,.991f,z,.58f,.063f,.37f,Paper);
                } else {
                    Desk(m,12.86f+3.38f*k,z,f==3?2:3);
                    if(f==2)Stacks(m,12.86f+4.88f*k,z);
                }
            }
        }
        Display(m,12.86f,25.481f,5.83f,room,f==3);
        Clock(m,0,1.957f,34.3f,.866f);
    }
    static void LastLesson(Model m,Lot b,float left,float front) {
        // A bell hanging between the two walks. The front half of the room
        // is a contemporary computer class. Beyond the red lanterns is 1960.
        for(int k=-1;k<=1;k+=2) {
            for(int i=0;i<3;i++)for(int j=0;j<5;j++) {
                float a=k*(2.92f+3.22f*i);
                Desk(m,a,-14.88f+j*2.54f,2);
                Fixtures.Desk(m,a,1.56f+j*2.49f,0,true,true);
            }
            for(int j=0;j<12;j++)Lantern(m,k*1.86f,2.59f,-16.53f+2.9f*j,.289f);
            for(int j=0;j<6;j++) {
                float z=1.16f+j*2.88f;
                m.Block(k*11.39f,1.7f,z,.34f,3.35f,.34f,Vermilion);
                m.Box(k*11.39f,2.98f,z,1.26f,.321f,.64f,Vermilion);
            }
        }
        for(int j=0;j<56;j++) {
            float t=j*.324f;
            var p=V(1.03f*Sin(t),1.79f+.615f*Cos(t*1.6f),j*.355f-1.85f);
            PaperBird(m,p,.293f+.12f*Sin(t*.83f),j%3==0?0xff5335:Paper);
            if(j%4==0)m.Glow(p,.52f);
        }
        m.Block(0,1.656f,17.63f,19.5f,3.19f,.32f,Ink,Chalk);
        Clock(m,0,1.706f,17.41f,1.329f);
        for(int k=-1;k<=1;k+=2) {
            m.Sign(k<0?"一 九 六 〇":"二 〇 二 四",k*5.21f,1.87f,17.43f,.734f,Paper);
            m.Sign(k<0?"请 把 手 记":"带 回 明 天",k*5.21f,.973f,17.43f,.318f,Amber);
            Strip(m,k*4.73f,3.02f,16.94f,5.15f,Amber);
        }
    }
    // Recessed, glazed timber entrances on the inner face of the galleries [R].
    static void Offices(Model m,Lot b) {
        for(int k=-1;k<=1;k+=2) {
            float x=k*(b.X-2.06f);
            int count=FloorToInt((b.Z-7.4f)/4.926f);
            for(int j=-count;j<=count;j++) {
                float z=j*4.926f+(k==1?1.35f:0);
                m.Block(x,1.65f,z+1.998f,.158f,3.24f,.915f,White);
                m.Box(x,2.979f,z-.454f,.163f,.593f,4.029f,White);
                m.Box(x,1.191f,z-.454f,.056f,2.315f,3.981f,0x93adac,Glass);
                m.Barrier(x,1.46f,z-.454f,.068f,2.796f,4.041f);
                for(int i=-2;i<=2;i++) {
                    float a=z-.454f+i*.981f;
                    m.Box(x,1.377f,a,.133f,2.656f,.099f,0x773f29,Wood);
                    if(i==0||i==1)m.Box(x-k*.092f,1.184f,a-.091f,.054f,.447f,.042f,Steel);
                }
                m.Box(x,2.294f,z-.45f,.127f,.106f,3.94f,0x773f29,Wood);
                m.Box(x,.447f,z-.45f,.107f,.75f,3.94f,0x8c5033,Wood);
                m.Box(x-k*.114f,1.84f,z+1.994f,.081f,.266f,.624f,0x37628a);
                m.Box(x-k*.8f,3.088f,z,.267f,.093f,2.62f,Paper,Lit);
                m.Block(k*(b.X-1.053f),.516f,z,1.23f,.854f,2.58f,Oak,Wood);
            }
            m.Block(k*(b.X-1.04f),1.641f,(count+.5f)*4.926f+(k==1?1.35f:0),2,3.21f,.12f,White);
            m.Block(k*(b.X-1.04f),1.641f,-(count+.5f)*4.926f+(k==1?1.35f:0),2,3.21f,.12f,White);
        }
    }
    static void Atrium(Model m,Lot b,int f) {
        float x=b.X,z=b.Z;
        void Floor(Rect patch)=>Split(patch,b.Well,r=>
            m.Block(r.center.x,-.063f,r.center.y,r.width,.274f,r.height,White,Tile));
        Offices(m,b);
        for(int k=-1;k<=1;k+=2) {
            float a=k*(x-4),c=k*(z-4);
            Floor(new Rect(-x,k*(z-2)-2,2*x,4));
            Floor(new Rect(k*(x-2)-2,4-z,4,2*z-8));
            m.Barrier(0,.665f,c,2*x-8,1.248f,.14f);
            m.Barrier(a,.665f,0,.14f,1.248f,2*z-8);
            for(int j=0;j<=48;j++) {
                m.Box((j/24f-1)*(x-4),.621f,c,.042f,1.092f,.042f,Steel);
                m.Box(a,.621f,(j/24f-1)*(z-4),.042f,1.092f,.042f,Steel);
            }
            foreach(float y in new[]{.186f,1.127f,1.204f}) {
                int tint=y>1.2f?0x8c2e1e:Steel;
                m.Box(0,y,c,2*x-8,.079f,.107f,tint);
                m.Box(a,y,0,.107f,.079f,2*z-8,tint);
            }
            m.Box(0,-.11f,c-k*.052f,2*x-8,.419f,.136f,White);
            m.Box(a-k*.052f,-.11f,0,.136f,.419f,2*z-8,White);
            int spans=FloorToInt((x-7.2f)/4.67f);
            for(int j=-spans;j<=spans;j++){
                float u=j*4.67f;
                if(k==1&&j%2==0)Desk(m,u,z-1.221f,3);
                m.Box(u,1.702f,k*(z-.41f),.321f,3.32f,.27f,White);
                Strip(m,u,3.045f,k*(z-2.62f),2.53f,Paper);
            }
            Fern(m,k*(x-1.16f),z-1.06f);
            m.Box(k*6.72f,-.108f,c-k*.136f,1.01f,.362f,.076f,0x2f557a);
            if(k>0)m.Sign((f+1)+" F",6.72f,-.102f,c-.179f,.231f,Paper);
        }
    }
    static void Balcony(Model m,Lot b,int f) {
        float inner=.723f+.017f*f,outer=b.kind=="arena"?.934f:.962f;
        Vector3 Edge(int j,float r,float y=0)=>V(Sin(j*PI/40)*b.X*r,y,-Cos(j*PI/40)*b.Z*r);
        for(int j=0;j<80;j++) {
            // Align two radial joints to the sides of the lift. Split the
            // intervening wedge into an outer landing and an inner sill.
            Vector3 Joint(int i,float radius) {
                if(i>=3&&i<=5&&b.kind!="arena") {
                    // The short radius of the practice hall needs an
                    // extra clear stretch behind the full-size lift.
                    float rx=b.Well.xMax+(i-2)*(radius==inner?.38f:1.1f);
                    float rr=radius==inner?.66f:outer;
                    return V(rx,.074f,-b.Z*Sqrt(rr*rr-rx*rx/(b.X*b.X)));
                }
                if(i!=1&&i!=2)return Edge(i,radius,.074f);
                float x=i==1?b.Well.xMin:b.Well.xMax;
                float r=radius==inner?Min(radius,b.kind=="arena"?.738f:.651f):outer;
                return V(x,.074f,-b.Z*Sqrt(r*r-x*x/(b.X*b.X)));
            }
            void Deck(Vector3 l,Vector3 r,Vector3 near,Vector3 far) {
                m.Quad(l,near,far,r,0xc2d2cf,Tile);
                m.Collision(l,r,far,near);
            }
            var a=Joint(j,inner);var c=Joint(j+1,inner);
            var p=Joint(j,outer);var q=Joint(j+1,outer);
            if(j==1) {
                Deck(a,c,V(a.x,.074f,b.Well.yMax),V(c.x,.074f,b.Well.yMax));
                Deck(V(a.x,.074f,b.Well.yMin),V(c.x,.074f,b.Well.yMin),p,q);
            } else Deck(a,c,p,q);
            m.Beam(a,c,.144f,Steel);
            m.Beam(a+V(0,1.124f,0),c+V(0,1.124f,0),.084f,Amber);
            m.Beam(a,a+V(0,1.13f,0),.066f,Steel);
            m.Quad(a,c,c+V(0,1.08f,0),a+V(0,1.08f,0),0x6298a6,Glass);
            m.Collision(c,a,a+V(0,1.26f,0),c+V(0,1.26f,0));
            m.Collision(p,q,q+V(0,3.5f,0),p+V(0,3.5f,0));
            var l=Edge(j,outer-.03f,.52f);
            m.Beam(p+V(0,.996f,0),q+V(0,.996f,0),.074f,Steel);
            if(j%5==0) {
                m.Beam(p+V(0,2.91f,0),q+V(0,2.91f,0),.117f,Ice,Lit);
                continue;
            }
            if(j==1||j==2||j==3)continue;
            m.Box(l.x,.345f,l.z,.593f,.526f,.598f,(j+f)%4==0?Amber:Screen);
            var back=Edge(j,outer-.018f);
            m.Box(back.x,.76f,back.z,.494f,.642f,.467f,Teal);
        }
    }
}
