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
        float w=lot.Width,d=lot.Depth,x=w/2,z=d/2,h=lot.Clear,top=lot.Cornice;
        bool fins=lot.kind=="library";
        m.Block(0,.018f,0,w,.115f,d,lot.kind=="studio"?0xd8ad81:0xd7e2dc,Tile);
        if(lot.annex)m.Box(0,h-.06f,0,w,.18f,d,0xeff7ea);
        if(!lot.annex)Outside(m,lot);
        Windows(m,lot,0,false);
        if(fins) Skylight(m,lot);
        else if(lot.Tower) {
            // The two ends stop below the glazed penthouse. The walkable
            // surface (including openings for the two cores) streams inside.
            m.Box(0,lot.Roof+.08f,0,w*.684f,.285f,d+.29f,Concrete);
        }else {
            m.Box(0,top+.15f,0,w+.58f,.36f,d+.58f,Concrete);
            m.Box(0,top+.39f,0,w-.7f,.28f,d-.65f,0x6d787c);
            if(!lot.Third)m.Box(-x*.45f,top+1.18f,z*.44f,w*.235f,1.5f,d*.24f,Stone);
        }
        for(int k=-1;k<=1;k+=2) {
            m.Box(0,h+.19f,k*(z+.06f),w+.33f,.43f,.207f,Steel);
            m.Box(k*(x+.06f),h+.19f,0,.207f,.43f,d,Steel);
        }
        Portals(m,lot);
        if(lot.annex)return;
        Landmark(m,lot);
        InsideRoom(room,lot);
    }

    // Beijing's project record [Z] gives the two crowns as 27.1 m and
    // 15.5 m. Separate meshes keep the second hall circular from ground level.
    static void Arena(Model m,Model room,Lot lot) {
        float x=lot.Width/2,z=lot.Depth/2;
        bool big=lot.kind=="arena";
        float rim=big?16.13f:11.44f,peak=big?27.1f:15.5f;
        Vector3 Edge(float a,float r,float y)=>V(Sin(a)*x*r,y,-Cos(a)*z*r);
        Vector3 ShellPoint(float a,float r)=>Edge(a,r,peak-(peak-rim)*Pow(r/1.068f,2.24f));
        var veil=m.Child("Arena reflections",Vector3.zero);
        if(big)for(int j=0;j<56;j++) {
            float a=j*PI/28,b=(j+1)*PI/28;
            Vector3 Joint(float angle,int i)=>ShellPoint(angle,.18f+i*.166f)-Vector3.up*.984f;
            for(int i=0;i<5;i++) {
                room.Beam(Joint(a,i),Joint(b,i),.091f,Steel);
                room.Beam(Joint(a,i),Joint(a,i+1),.073f,Steel);
                room.Beam(Joint(a,i),Joint(a,i)+Vector3.up*.92f,.058f,White);
            }
        }
        for(int i=-40;i<40;i++) {
            float a=i*PI/40,b=(i+1)*PI/40;
            bool gate=i==-1||i==0||big&&(i==-40||i==39);
            float low=gate?4.18f:0;
            var u=Edge(a,1,low);var v=Edge(b,1,low);
            var l=Edge(a,1.026f,rim);var r=Edge(b,1.026f,rim);
            // Split the raked glass at the transoms. The exterior reflection
            // stays just outside the clear inside wall until the player enters.
            int bands=big?4:3;
            for(int j=0;j<bands;j++) {
                float bottom=Max(low,rim*j/bands),top=rim*(j+1)/bands;
                if(bottom>=top)continue;
                var p=Edge(a,1.004f+.026f*bottom/rim,bottom);
                var q=Edge(b,1.004f+.026f*bottom/rim,bottom);
                veil.Panel(q,p,top-bottom,big?4:2,j,Mirror,0x2e474d);
            }
            if(!gate)for(int part=1;part<(big?4:2);part++) {
                float t=part/(big?4f:2f);
                m.Beam(Vector3.Lerp(u,v,t),Vector3.Lerp(l,r,t),.079f,0x58646b);
            }
            m.Quad(Edge(a,.998f,low),Edge(b,.998f,low),Edge(b,1.024f,rim),Edge(a,1.024f,rim),0x79a4b4,Glass);
            if(!gate) {
                m.Collision(u,v,v+Vector3.up*rim,u+Vector3.up*rim);
                m.Collision(v,u,u+Vector3.up*rim,v+Vector3.up*rim);
                m.Beam(Edge(a,1.009f,1.19f),Edge(b,1.009f,1.19f),2.35f,White);
                m.Beam(Edge(a,1.009f,2.39f),Edge(b,1.009f,2.39f),.32f,0xbdbfb8);
            }
            m.Beam(Edge(a,1,0),l,.185f,0x929e9e);
            m.Beam(Edge(a,1.008f,4.17f),Edge(b,1.008f,4.17f),.24f,Steel);
            for(int j=0;j<5;j++) {
                float y=Lerp(4.5f,rim,(j+1)/6f),rr=1.002f+y*.026f/rim;
                m.Beam(Edge(a,rr,y),Edge(b,rr,y),.122f,Steel);
            }
            var lip=ShellPoint(a,1.068f);var next=ShellPoint(b,1.068f);
            m.Quad(l,r,next,lip,White);
            m.Beam(lip,next,.34f,White);
            m.Beam(lip-Vector3.up*.19f,next-Vector3.up*.19f,.093f,Amber,Lit);
            m.Beam(Edge(a,1.023f,rim-1.6f),lip,.19f,Steel);
            m.Beam(Edge(a,1.023f,rim-1.6f),next,.121f,Stone);
            for(int ring=0;ring<10;ring++){
                float radius=1.068f-ring*.1f;
                var p=ShellPoint(a,radius);
                int tint=ring==0?0x617b84:ring==8?0x91b2bd:0xdbe0df;
                m.Quad(p,ShellPoint(b,radius),ShellPoint(b,radius-.1f),ShellPoint(a,radius-.1f),tint,ring==8?Glass:Enamel);
                m.Beam(p,ShellPoint(a,radius-.1f),.067f,0x85969f);
                if(ring%2==1&&i%2==0) {
                    m.Box(p.x,p.y+.053f,p.z,.17f,.109f,.17f,Ice,Lit);
                    m.Glow(p+Vector3.up*.15f,.594f);
                }
            }
            m.Triangle(ShellPoint(a,.068f),ShellPoint(b,.068f),V(0,peak,0),Ice,Lit);
            if(i%2==0)room.Beam(Edge(a,1,rim-.67f),Edge(a,.315f,peak-2.745f),.12f,0xffeeac,Lit);
        }
        lot.skin=veil.Finish();
        for(int k=-1;k<=1;k+=2) {
            if(!big&&k==1)continue;
            var entry=m.Child("Court entrance",V(0,0,k*z),k==1?180:0);
            float span=big?26:13;
            entry.Box(0,4.43f,-1.1f,span,.328f,4.25f,White);
            entry.Box(0,4.24f,-3.24f,span,.102f,.136f,Ice,Lit);
            entry.Box(0,5.3f,-1.041f,span,1.59f,.56f,Steel);
            entry.Sign(big?"北 京 工 业 大 学 奥 林 匹 克 体 育 馆":lot.name,0,5.29f,-1.36f,.993f,White);
            for(int side=-1;side<=1;side+=2) {
                entry.Box(side*(span/2-.41f),2.13f,-1.93f,.39f,4.26f,.53f,Steel);
                if(!big)continue;
                for(int j=0;j<13;j++) {
                    float y=(j+1)*.179f;
                    entry.Box(side*12.1f,y/2,-5.53f+j*.364f,9.5f,y,.37f,Stone,Granite);
                }
                for(int j=-2;j<=2;j++){
                    float at=side*12.1f+j*2.36f;
                    var start=V(at,1,-5.6f);var top=V(at,3.32f,-.88f);
                    entry.Beam(start,top,.074f,0xcdcaca,Enamel);
                    entry.Beam(start-Vector3.up*.46f,top-Vector3.up*.46f,.035f,Steel,Enamel);
                    for(int post=0;post<5;post++){
                        var q=Vector3.Lerp(start,top,.035f+.231f*post);
                        entry.Tube(q-Vector3.up*1.01f,q,.036f,.036f,0x909598,Enamel,5,false);
                    }
                }
            }
            entry.Finish();
        }
        float wide=big?74:31,deep=big?51:21;
        m.Box(0,.05f,0,wide,.084f,deep,0xb99874,Wood);
        int count=big?3:1;
        for(int i=-count;i<=count;i++)Badminton(room,i*8.5f,0);
        if(big)for(int k=-1;k<=1;k+=2)for(int i=0;i<10;i++) {
            float seat=31+i*1.04f;
            room.Block(k*seat,i*.22f+.22f,0,1.08f,i*.44f+.44f,40,Stone);
            for(int j=-20;j<=20;j++)if(j%9!=0)room.Box(k*seat,i*.44f+.79f,j,.61f,.54f,.78f,i%3==1?Jade:Screen);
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
