using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

public sealed partial class Present
{
    static int Wall(Lot lot)=>lot.kind switch{
        "tower"=>0xab4936,"lab"=>lot.x>1500?0xa6513d:0xd2d4cb,"class"=>lot.y<550?0xd4af89:0xbf533e,
        "theatre" or "library"=>0xe1e2dc,"humanities" or "studio"=>0xb24431,
        "dorm"=>lot.n==6?0xdfc6ac:0xc88462,"business"=>0xc5a49a,"dining"=>0xb5523d,
        "shop"=>0x97abb0, "court" or "swim"=>0x93b8c6,_=>0xc0ac9c
    };
    static void Shell(Model m,Model room,Lot lot) {
        float w=lot.Width,d=lot.Depth,x=w/2,z=d/2,h=lot.Clear,top=lot.Roof;
        int wall=Wall(lot);
        bool fins=lot.kind=="library", red=lot.kind=="humanities", studio=lot.kind=="studio";
        m.Block(0,.018f,0,w,.115f,d,lot.kind=="studio"?0xd8ad81:0xd7e2dc,Tile);
        if(lot.annex)m.Box(0,h-.06f,0,w,.18f,d,0xeff7ea);
        if(!lot.annex)Outside(m,lot);
        Windows(m,lot,0,false);
        if(fins) Skylight(m,lot);
        else {
        m.Box(0,top+.15f,0,w+.58f,.36f,d+.58f,Concrete);
        m.Box(0,top+.39f,0,w-.7f,.28f,d-.65f,0x6d787c);
        m.Box(-x*.45f,top+1.18f,z*.44f,w*.235f,1.5f,d*.24f,Stone);
        }
        for(int k=-1;k<=1;k+=2) {
            m.Box(0,h+.19f,k*(z+.06f),w+.33f,.43f,.207f,Steel);
            m.Box(k*(x+.06f),h+.19f,0,.207f,.43f,d,Steel);
        }
        // The entrance is a walkable gap between two glazed frames.
        float opening=Opening(lot);
        for(int k=-1;k<=1;k+=2) {
            float l=(x+opening)*.5f;
            m.Barrier(k*l,h*.5f,-z,x-opening,h,.19f);
            m.Box(k*l,.26f,-z,x-opening,.52f,.27f,0x908d86);
            m.Box(k*l,h*.5f+.25f,-z,x-opening,h-.5f,.056f,0x83b2c5,Glass);
            m.Box(k*l,3.04f,-z,x-opening,.09f,.18f,Steel);
            for(int i=0,n=CeilToInt((x-opening)/1.82f);i<=n;i++)
                m.Box(k*(opening+i*(x-opening)/n),h*.5f,-z,.106f,h,.18f,Steel);
            m.Box(k*opening,1.56f,-z+.65f,.09f,3.12f,1.37f,0x76b6cb,Glass);
            m.Box(k*opening,1.23f,-z+1.25f,.076f,.56f,.055f,White);
        }
        m.Box(0,3.48f,-z-1.12f,Min(12,w),.24f,2.86f,Steel);
        m.Box(0,3.36f,-z-2.47f,Min(12,w),.055f,.11f,Ice,Lit);
        m.Box(0,3.93f,-z-.34f,Min(w,10),.81f,.43f,lot.kind=="dorm"?Jade:0x243a44);
        if(!lot.annex)m.Sign(lot.name,0,2.58f,z-.27f,.55f,Jade);
        Entrance(m,lot,opening);
        if(lot.annex)return;
        if(fins||red||studio||lot.kind=="tower"||lot.kind=="theatre"||lot.kind=="hotel") {
            float half=x*(red?.72f:fins?.84f:studio?.49f:.47f);
            float high=top-h-(fins?2:.22f);
            for(float a=-half;a<=half+.05f;a+=fins?1.07f:1.69f) {
                m.Box(a,h+high/2,-z-.59f,fins?.19f:.108f,high,fins?1.13f:.52f,fins?White:Steel);
                if(red)m.Box(a,top-1,-z-1,.15f,2.12f,2.3f,wall);
            }
            if(fins||red)for(int k=-1;k<=1;k+=2) {
                m.Box(k*(x+half)/2,top/2,-z-.68f,x-half,top,1.45f,wall);
                m.Box(k*(half-1),h/2,-z-1.1f,.77f,h,.77f,White);
                // Only the corners return around the flank. The intervening
                // side bays light the reading rooms and classrooms.
                for(int j=-1;j<=1;j+=2)m.Box(k*x,top/2,j*(z-.43f),.62f,top,.86f,wall);
                m.Box(k*(x+half)/2,h/2,-z+.15f,x-half,h,.15f,0xe3e1d9);
            }
            m.Box(0,top-.22f,-z-1.04f,w+.65f,.93f,3.4f,wall);
            if(lot.kind=="tower") {
                CrownRoof(m,x,z,top);
                m.Box(0,top+1.8f,1,w*.62f,2.88f,d*.72f,Steel);
                for(int i=-10;i<=10;i++)m.Beam(V(i*1.49f,top,-z),V(i*1.49f,top+2.71f,-z+3),.14f,Steel);
                m.Sign("北京工业大学",0,top-2.42f,-z-1.47f,2.51f,0xff4e2c);
            }else if(fins) {
                m.Box(0,top-1.61f,-z-.72f,17,2.04f,1.61f,White);
                m.Sign("逸 夫 图 书 馆",0,top-1.7f,-z-1.56f,1.47f,Steel);
                for(float a=-z;a<z;a+=1.95f)for(int k=-1;k<=1;k+=2)m.Box(k*(x+.43f),top/2,a,1.06f,top,.2f,White);
            }else if(studio) {
                for(float y=5;y<top;y+=.52f)m.Box(-.19f*x,y,-z-1,x*1.12f,.167f,1.62f,Steel);
                m.Box(-4,top-.6f,-z-1.52f,9,2.9f,1.34f,White);
                m.Sign("艺术楼",-4,top-.45f,-z-2.23f,1.44f,Steel);
            }
        }else{
            for(int k=-1;k<=1;k+=2)m.Box(k*(x-.5f),top*.5f,-z-.08f,.92f,top,.34f,wall,Masonry);
            if(w>22) {
                for(int k=-1;k<=1;k+=2)m.Box(k*3.52f,h*.5f,-z-1.68f,.58f,h,.63f,Stone);
                m.Box(0,h+.43f,-z-.18f,5.6f,.14f,.57f,Steel);
            }
        }
        InsideRoom(room,lot);
    }

    static void Arena(Model m,Model room,Lot lot) {
        float x=lot.Width/2,z=lot.Depth/2;
        Vector3 Rim(float angle,float scale,float y)=>V(Sin(angle)*x*scale,y,-Cos(angle)*z*scale);
        var veil=m.Child("Arena reflections",Vector3.zero);
        // The municipal project record describes five cable rings with
        // 56 radial ties. Adapt that pattern to the game's elliptical roof.
        for(int j=0;j<56;j++) {
            float a=j*PI/28,b=(j+1)*PI/28;
            Vector3 Joint(float angle,int i)=>Rim(angle,.19f+i*.16f,17.49f-.696f*i);
            for(int i=0;i<5;i++) {
                room.Beam(Joint(a,i),Joint(b,i),.078f,Steel);
                room.Beam(Joint(a,i),Joint(a,i+1),.052f,Steel);
                room.Beam(Joint(a,i),Joint(a,i)+Vector3.up*.58f,.054f,White);
            }
        }
        for(int i=-40;i<40;i++) {
            float a=i*PI/40,b=(i+1)*PI/40;
            bool gate=i==-1||i==0||i==-40||i==39;
            float low=gate?4.18f:0;
            var u=Rim(a,1,low);var v=Rim(b,1,low);
            veil.Quad(u,v,Rim(b,1.05f,14),Rim(a,1.05f,14),0x3e7182,Mirror);
            m.Quad(Rim(a,.998f,low),Rim(b,.998f,low),Rim(b,1.048f,14),Rim(a,1.048f,14),0x8fb2bf,Glass);
            if(!gate)m.Collision(u,v,v+Vector3.up*14,u+Vector3.up*14);
            if(!gate)m.Collision(v,u,u+Vector3.up*14,v+Vector3.up*14);
            m.Beam(Rim(a,1,0),Rim(a,1.05f,14),.16f,0xdad7cb);
            m.Beam(Rim(a,1.055f,14),Rim(b,1.055f,14),.86f,White);
            m.Beam(Rim(a,1.02f,4),Rim(b,1.02f,4),.23f,Steel);
            if(!gate)m.Beam(Rim(a,1.008f,.5f),Rim(b,1.008f,.5f),.83f,Stone);
            var roof=Rim(a,1.096f,14.75f);
            var tip=Rim(a,1.126f,14.59f);
            var next=Rim(b,1.126f,14.59f);
            m.Quad(tip,next,Rim(b,1.096f,14.75f),roof,0x839399);
            m.Beam(tip,next,.23f,Steel);
            m.Beam(tip-Vector3.up*.14f,next-Vector3.up*.14f,.077f,Amber,Lit);
            m.Beam(Rim(a,1.064f,12.93f),tip,.16f,White);
            m.Beam(Rim(a,1.064f,12.93f),next,.103f,White);
            m.Beam(Rim(a,1.064f,12.93f),Rim(b,1.064f,12.93f),.19f,Steel);
            if(!gate) {
                m.Beam(Rim(a,1.021f,4.3f),Rim(a,1.067f,13.7f),.18f,Steel);
                if(i%2==0){
                    m.Beam(Rim(a,1.041f,4.36f),Rim(a,1.077f,12.91f),.099f,0x79d6ff,Lit);
                    m.Glow(Rim(a,1.085f,12.58f),1.5f);
                }
                for(int j=0;j<4;j++) {
                    float high=6.15f+j*1.95f,scale=1.014f+high*.0037f;
                    m.Beam(Rim(a,scale,high),Rim(b,scale,high),.117f,Steel);
                }
            }
            m.Beam(roof,Rim(b,1.096f,14.75f),.22f,Ice,Lit);
            m.Quad(roof,Rim(b,1.096f,14.75f),Rim(b,.48f,18),Rim(a,.48f,18),0xb8c2cc);
            m.Triangle(Rim(a,.48f,18),Rim(b,.48f,18),V(0,18.7f,0),0xbee5e0,Lit);
            if(i%2==0) {
                m.Beam(roof,V(0,18.22f,0),.18f,Steel);
                m.Beam(Rim(a,1,14),Rim(a,.43f,16.2f),.16f,0xffeeac,Lit);
            }
        }
        lot.skin=veil.Finish();
        for(int k=-1;k<=1;k+=2) {
            m.Box(k*8.69f,1.86f,-z-1.27f,.45f,3.73f,.65f,Steel);
            m.Box(k*8.69f,1.86f,-z-1.62f,.103f,3.73f,.069f,Ice,Lit);
            m.Box(k*11.31f,2.52f,-z+.28f,2.8f,5.06f,.321f,Screen);
            m.Sign(k>0?"东":"西",k*11.31f,3.57f,-z+.092f,.81f,White);
            m.Sign("2008",k*11.31f,2.4f,-z+.092f,.47f,Amber);
        }
        m.Box(0,5.39f,-z-1.08f,19.5f,.34f,4.61f,White);
        for(int i=-6;i<=6;i++)
            m.Box(i*1.46f,5.17f,-z-2.75f,.093f,.102f,1.04f,Amber,Lit);
        m.Box(0,4.38f,-z-.83f,18,1.67f,2.4f,Steel);
        m.Sign("北 京 工 业 大 学 奥 林 匹 克 体 育 馆",0,4.42f,-z-2.1f,.86f,White);
        m.Box(0,.05f,0,56,.084f,38,0xb99874,Wood);
        for(int i=-2;i<=2;i++)Badminton(room,i*8.5f,0);
        for(int k=-1;k<=1;k+=2)for(int i=0;i<7;i++) {
            float seat=19+i*1.04f;
            room.Block(k*seat,i*.29f+.29f,0,1.08f,i*.58f+.58f,31,Stone);
            for(int j=-16;j<=16;j++)if(j%9!=0)room.Box(k*seat,i*.58f+.79f,j,.61f,.54f,.78f,i%3==1?Jade:Screen);
        }
        room.Box(0,9,0,7.03f,2.86f,3.5f,Steel);
        room.Sign("16 : 10",0,9,-1.78f,1.57f,Amber);
    }
    static void Badminton(Model m,float x,float z) {
        m.Box(x,.104f,z,6.9f,.021f,14.3f,0x167964);
        for(int k=-1;k<=1;k+=2) {
            m.Box(x+3.07f*k,.118f,z,.048f,.01f,13.42f,White);
            m.Box(x,.118f,z+k*6.7f,6.14f,.01f,.05f,White);
            m.Box(x,.118f,z+k*1.98f,6.14f,.01f,.05f,White);
            m.Box(x,.118f,z+k*4.34f,.05f,.01f,4.72f,White);
            m.Box(x+k*3.18f,.85f,z,.074f,1.7f,.074f,Jade);
        }
        m.Box(x,1.65f,z,6.42f,.05f,.05f,White);
        for(int j=0;j<9;j++)m.Box(x,.86f+j*.086f,z,6.38f,.016f,.017f,Steel);
    }
}
