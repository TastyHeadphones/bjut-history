using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

public sealed partial class Present {
    // The library's diagrams identify uses by floor. The aisles, display cases
    // and imagined aircraft of paper take their dimensions from the game.
    static void Reading(Model m,Lot b,int f,float left,float front) {
        string label=f==1?"中文社科区":f==2?"中文科技区":"外文原版区";
        for(int j=-4;j<=4;j++) {
            float z=j*7.49f;
            for(int k=-1;k<=1;k+=2) {
                float x=2.42f*k;
                m.Block(x,1.64f,z,.226f,3.2f,.293f,White);
                m.Box(x,1.31f,z,.246f,.42f,.314f,Teal);
                m.Box(x,2.35f,z,.622f,.524f,.384f,Ink);
                m.Sign((f+1)+"-"+(j+5),x,2.35f,z-.208f,.244f,Paper);
                if(k>0&&j>=1&&j<4)continue;
                if(k<0&&j==-4)continue;
                for(int i=0;i<3;i++) {
                    float a=k*(4.4f+i*3.23f);
                    Stacks(m,a,z);
                    Desk(m,a,z-3.7f,f==3&&i==1?2:3);
                }
                if(j%2==0)Fern(m,k*12.74f,z);
                for(int a=-1;a<=1;a++)Desk(m,k*16.53f,z+a*2.436f,3);
            }
            if(j%2==0){
                m.Box(0,2.65f,z,4.8f,.648f,.18f,Ink);
                m.Sign(label,0,2.65f,z-.104f,.359f,Paper);
                m.Sign("逸 夫 图 书 馆",0,2.65f,z+.104f,.344f,Paper,180);
                Strip(m,0,3.066f,z-.34f,4.8f,Amber);
                m.Glow(V(0,2.987f,z-.34f),.79f);
            }
        }
        // Place a smaller destination off the central aisle on every floor.
        string room=f==1?"古籍书库":f==2?"期刊阅览区":"研讨区   /   影音室";
        Portal(m,10.66f,4.25f,15.87f,Jade,"",room);
        for(int k=-1;k<=1;k+=2) {
            float a=10.66f+7.92f*k;
            m.Barrier(a,1.31f,15,.18f,2.67f,21.56f);
            m.Box(a,.48f,15,.17f,.918f,21.52f,Jade);
            m.Box(a,1.986f,15,.07f,2.217f,21.52f,Ice,Glass);
            for(int j=0;j<=7;j++)m.Box(a,1.65f,4.26f+j*3.06f,.15f,3.21f,.09f,Steel);
            for(int j=0;j<5;j++) {
                float z=7+j*3.51f;
                if(f==1) {
                    Stacks(m,10.66f+4.86f*k,z);
                    m.Block(10.66f+2.06f*k,.51f,z,1.71f,.88f,.843f,0x87513b,Wood);
                    m.Box(10.66f+2.06f*k,1.138f,z,1.7f,.381f,.84f,Ice,Glass);
                    m.Box(10.66f+2.06f*k,.991f,z,.58f,.063f,.37f,Paper);
                } else {
                    Desk(m,10.66f+3.38f*k,z,f==3?2:3);
                    if(f==2)Stacks(m,10.66f+5.96f*k,z);
                }
            }
        }
        Display(m,10.66f,25.481f,5.83f,room,f==3);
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
    static void Atrium(Model m,Lot b,int f) {
        float x=b.X,z=b.Z;
        for(int k=-1;k<=1;k+=2) {
            m.Block(0,-.063f,k*(z-2),2*x,.274f,4,White,Tile);
            m.Block(k*(x-2),-.063f,0,4,.274f,2*z-8,White,Tile);
            m.Barrier(0,.665f,k*(z-4),2*x-8,1.248f,.14f);
            m.Barrier(k*(x-4),.665f,0,.14f,1.248f,2*z-8);
            m.Box(0,.631f,k*(z-4),2*x-8,1.079f,.07f,0x57717c,Glass);
            m.Box(k*(x-4),.631f,0,.07f,1.079f,2*z-8,0x57717c,Glass);
            m.Box(0,1.204f,k*(z-4),2*x-8,.088f,.13f,Scarlet);
            m.Box(k*(x-4),1.204f,0,.13f,.088f,2*z-8,Scarlet);
            for(int j=-2;j<=2;j++){
                float a=j*4.67f;
                Lantern(m,a,2.383f,k*(z-4.28f),.359f);
                if(k==1&&j%2==0)Desk(m,a,z-1.221f,3);
                m.Box(a,1.77f,k*(z-.41f),.356f,3.32f,.27f,Scarlet);
            }
            Fern(m,k*(x-1.16f),-z+1.06f);
            m.Box(k*(x-.358f),1.965f,0,.142f,2.04f,4.6f,Teal);
            m.Sign("日 新 又 新",k*(x-.449f),1.965f,0,.562f,Paper,k*90);
        }
    }
    static void Balcony(Model m,Lot b,int f) {
        float inner=.723f+.017f*f,outer=.934f;
        Vector3 Edge(int j,float r,float y=0)=>V(Sin(j*PI/40)*b.X*r,y,-Cos(j*PI/40)*b.Z*r);
        for(int j=0;j<80;j++) {
            var a=Edge(j,inner,.074f);var c=Edge(j+1,inner,.074f);
            var p=Edge(j,outer,.074f);var q=Edge(j+1,outer,.074f);
            m.Quad(a,p,q,c,0xc2d2cf,Tile);
            m.Collision(a,c,q,p);
            m.Beam(a,c,.144f,Steel);
            m.Beam(a+V(0,1.124f,0),c+V(0,1.124f,0),.084f,Amber);
            m.Beam(a,a+V(0,1.13f,0),.066f,Steel);
            m.Quad(a,c,c+V(0,1.08f,0),a+V(0,1.08f,0),0x6298a6,Glass);
            m.Collision(c,a,a+V(0,1.26f,0),c+V(0,1.26f,0));
            m.Collision(p,q,q+V(0,3.5f,0),p+V(0,3.5f,0));
            var l=Edge(j,.9f,.52f);
            m.Beam(p+V(0,.996f,0),q+V(0,.996f,0),.074f,Steel);
            if(j%5==0) {
                m.Beam(p+V(0,2.91f,0),q+V(0,2.91f,0),.117f,Ice,Lit);
                continue;
            }
            m.Box(l.x,.345f,l.z,.593f,.526f,.598f,(j+f)%4==0?Amber:Screen);
            var back=Edge(j,.912f);
            m.Box(back.x,.76f,back.z,.494f,.642f,.467f,Teal);
        }
    }
}
