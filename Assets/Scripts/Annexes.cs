using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

public sealed partial class Present {
    static void Annex(Model m,Lot b,int f=0) {
        float x=b.X,z=b.Z;
        if(!b.Wing) {
            for(int k=-1;k<=1;k+=2) {
                m.Box(k*(x-.272f),1.15f,0,.102f,2.138f,2*z-.38f,0x94b99f,Tile);
                m.Box(k*(x-.273f),2.235f,0,.139f,.071f,2*z-.38f,Teal);
            }
            for(float a=-Floor((x-1)/3.5f)*3.5f;a<x-1;a+=3.5f) {
                Strip(m,a,3.141f,0,2.49f,Ice);
                m.Box(a,3.717f,0,.046f,1.129f,.079f,Steel);
            }
            m.Dust(V(0,1.68f,0),V(1.8f*x,3,1.74f*z),85);
            Clock(m,0,3.47f,z-.326f,.471f);
        }
        // The connecting wings are smaller than the public halls. A clear
        // path runs their whole length on the window side.
        // Distribute the bays over the usable frontage, leaving the last
        // 4.8 m clear for the car, the landing and a straight approach.
        float run=2*x-.82f-(b.Wing?4.8f:0);
        int count=Max(1,FloorToInt(run/3.49f));
        float step=run/count;
        string use=b.Wing?b.kind switch {
            "class" or "office"=>f%2==1?"study":"books",
            "dorm"=>f%2==1?"wash":"parcel","hotel"=>"tea","clinic"=>"clinic",
            "dining"=>"dining","tower"=>f%2==1?"study":"radio",
            _=>f%2==0?"equipment":"computing"
        }:b.kind;
        for(int j=0;j<count;j++) {
            float a=-x+.41f+(j+.5f)*step, rear=z-.98f;
            bool centre=Abs(a)<1.1f;
            if(use=="wash") {
                Washers(m,a,rear,true);
                if(j%2==0)Drying(m,a,rear-.47f);
            } else if(use=="cycles") {
                Yard.Bicycle(m,a,rear-.24f,0,j%2==1);
                for(int i=-1;i<=1;i++){
                    float v=a+i*.677f;
                    m.Tube(V(v,1.83f,rear+.412f),V(v,1.83f,rear+.34f),.313f,.313f,Ink,0,20);
                    m.Tube(V(v,1.83f,rear+.339f),V(v,1.83f,rear+.329f),.256f,.256f,0x7ca9a1,0,20);
                }
            } else if(use=="radio") {
                if(centre||count==2&&j==1)Radio(m,a,rear-.633f);
                else if(j%2==0){Instrument(m,a,rear-.536f);Poster(m,a,rear+.527f,j,2.224f);}
                else Desk(m,a,rear-.547f,2);
            }
            else if(use=="art")Easel(m,a,rear-.63f,j);
            else if(use=="books")Stacks(m,a,rear);
            else if(use=="tea"||use=="dining") {
                if(centre||j%3==1)Stall(m,a,rear-.424f,j,Teal);
                else Desk(m,a,rear-.898f,1);
                Lantern(m,a,2.634f,rear-1.26f,.313f);
            } else if(use=="print"||use=="equipment"||use=="clinic") {
                if(use=="equipment")Instrument(m,a,rear-.451f);
                else Washers(m,a,rear,false);
                if(use=="print")for(int i=-1;i<=1;i++){
                    float u=a+i*.722f;
                    m.Box(u,1.211f,rear,.625f,.312f,.672f,Paper);
                    m.Box(u,1.383f,rear,.621f,.055f,.625f,i==0?Vermilion:Teal);
                }
            } else if(use=="study"||use=="computing"||use=="lounge") {
                if(use=="lounge"&&j%3==1)Sculpture(m,a,rear,Scarlet);
                else Desk(m,a,rear-.638f,use=="computing"?2:3);
                if(j%2==0)Fern(m,a+1.127f,rear);
            } else Rack(m,a,rear,j,use);
            if(!b.Wing&&z>3.16f&&Abs(a)>2.07f) {
                if(use=="art")Easel(m,a,-.44f,j+1);
                else if(use=="market"||use=="lost"||use=="parcel")Rack(m,a,-.67f,j,use);
                else if(use=="radio")Desk(m,a,-.697f,2);
                else if(use=="wash")Washers(m,a,-.57f,true);
                else if(use=="print")Instrument(m,a,-.582f);
                else if(use=="books")Stacks(m,a,-.76f);
                else Desk(m,a,-.37f,use=="dining"||use=="tea"?1:3);
            }
        }
        if(!b.Wing&&x>5.2f){
            Poster(m,x-1.61f,z-.397f,b.index);
            Fern(m,1.35f-x,1.41f-z);
        }
    }
    static void Rack(Model m,float x,float z,int number,string use) {
        m.Block(x,1.083f,z,2.93f,2,.12f,Ink);
        for(int j=0;j<4;j++) {
            float y=.312f+j*.473f;
            m.Box(x,y,z-.21f,2.937f,.064f,.633f,0xcba883,Wood);
            for(int i=0;i<7;i++) {
                float a=x-1.215f+i*.407f;
                int c=Pick(Teal,White,Amber,Scarlet,Screen);
                if(use=="market"||use=="sport"||use=="lost"&&i%2==1) {
                    Bottle(m,a-.084f,y+.032f,z-.236f,c);
                    Bottle(m,a+.083f,y+.032f,z-.234f,c);
                }else{
                    float h=R(.183f,.376f);
                    m.Box(a,y+.032f+h/2,z-.261f,.373f,h,.434f,use=="parcel"?0xcd9964:c);
                    m.Box(a,y+.034f+h/2,z-.491f,.082f,h+.005f,.018f,0xcbbb84);
                    m.Box(a-.063f,y+.147f,z-.506f,.133f,.082f,.014f,White);
                }
            }
        }
        m.Box(x,2.218f,z-.11f,2.98f,.357f,.243f,Teal);
        m.Sign(use=="lost"?"失 物 招 领":use=="sport"?"运 动 器 材":use=="market"?"平 乐 园":"取 件 处    "+(number+1),x,2.21f,z-.241f,.198f,Paper);
        m.Barrier(x,.91f,z-.214f,2.964f,1.69f,.627f);
    }
    static void Radio(Model m,float x,float z) {
        m.Block(x,.523f,z,2.754f,.886f,1.182f,0x955e49,Wood);
        m.Box(x,1.014f,z,2.864f,.102f,1.233f,Steel);
        m.Box(x,1.56f,z+.316f,1.58f,.941f,.214f,Ink);
        m.Box(x,1.56f,z+.194f,1.422f,.782f,.058f,0x082d3a,Lit);
        for(int j=0;j<35;j++)
            m.Box(x-.634f+j*.037f,1.561f,z+.156f,.022f,.088f+.421f*Abs(Sin(j*.271f)*Cos(j*1.37f)),.021f,0x4bd2a9,Lit);
        for(int j=-7;j<=7;j++) {
            m.Box(x+j*.088f,1.071f,z-.247f,.018f,.016f,.363f,White);
            m.Box(x+j*.088f,1.098f,z+R(-.403f,-.136f),.077f,.056f,.052f,j%3==0?Scarlet:Amber);
        }
        for(int k=-1;k<=1;k+=2) {
            float a=x+1.079f*k;
            m.Box(a,1.448f,z+.246f,.461f,.776f,.465f,Ink);
            for(int i=0;i<2;i++)
                m.Tube(V(a,1.284f+i*.327f,z+.026f),V(a,1.284f+i*.327f,z-.031f),.139f,.116f,Stone,Enamel,16);
            m.Beam(V(a,1.079f,z-.362f),V(x+.781f*k,1.616f,z-.224f),.039f,Ink);
            m.Tube(V(x+.781f*k,1.616f,z-.224f),V(x+.731f*k,1.617f,z-.41f),.07f,.092f,Steel,0,12);
        }
        m.Box(x,2.47f,z+.24f,1.97f,.488f,.263f,0xd62b19,Lit);
        m.Sign("正 在 播 音",x,2.469f,z+.092f,.258f,White);
        m.Glow(V(x,2.518f,z+.081f),.724f);
    }
}
