using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

public sealed partial class Present
{
    static void FestivalPole(Model m,Vector3 p,int side) {
        float x=p.x,z=p.z;
        int k=side==0?1:side;
        m.Box(x+.637f*k,4.45f,z,1.416f,.073f,.074f,Steel);
        Lantern(m,x+1.07f*k,3.847f,z,.486f,4.45f);
        m.Tube(p,p+Vector3.up*.68f,.171f,.122f,0x222e37,0,8);
        m.Tube(p+Vector3.up*.64f,p+Vector3.up*.73f,.137f,.137f,0xd6a560);
    }

    static void Standard(Model m,Vector3 p,int k,string legend) {
        m.Tube(p,p+Vector3.up*7.23f,.09f,.046f,Steel);
        m.Tube(p+Vector3.up*7.23f,p+Vector3.up*7.51f,.143f,.093f,Amber,Lit,8);
        m.Spill(p.x-k*1.114f,p.z,.78f);
        float x=p.x+1.02f*k;
        m.Box(x,7.03f,p.z,2.24f,.059f,.08f,Steel);
        m.Box(x,4.84f,p.z,1.782f,4.23f,.061f,0xcd3221,Linen,1);
        m.Box(x,6.72f,p.z-.047f,1.47f,.032f,.03f,0xffd17c,Lit);
        m.Box(x,3.536f,p.z-.047f,1.47f,.029f,.03f,0xffd17c,Lit);
        m.Sign(legend,x,5.21f,p.z-.049f,.813f,White);
        m.Sign("1 9 6 0",x,3.134f,p.z-.049f,.263f,0xffdf9e);
        m.Tube(p,p+Vector3.up*.62f,.186f,.137f,0x293f43);
        m.Box(p.x-.604f*k,5.81f,p.z,1.38f,.084f,.08f,Steel);
        Lantern(m,p.x-k*1.114f,5.09f,p.z,.481f,5.81f);
    }

    static void KiteFlight(Model m,Vector3 origin) {
        for(int j=0;j<11;j++) {
            float h=Sin(j*.91f);
            var p=origin+V(j*1.85f,4*h+j*.53f,Sin(j*1.54f)*5);
            float scale=.78f+.34f*Cos(j*1.562f);
            Vector3 Point(float x,float y,float z=0)=>p+V(x+.23f*h*y,y-.23f*h*x,z)*scale;
            int wing=j%2==0?0xfcdf98:0xff6636;
            for(int k=-1;k<=1;k+=2) {
                Vector3 a=Point(k*1.61f,1.01f),b=Point(.156f*k,-.481f,.12f);
                m.Triangle(Point(0,.37f),a,b,wing,Kite);
                m.Triangle(a,Point(k*.961f,-.149f,-.43f),b,0xca3431,Kite);
                m.Triangle(Point(0,.41f),Point(0,-.39f),Point(k*.71f,-1),0x38545d,Kite);
                var q=Point(.714f*k,-.95f);
                for(int i=1;i<9;i++){
                    var t=Point((.713f+i*.21f)*k,-.95f-i*.379f,.38f*Sin(i*1.2f));
                    m.Quad(q,q+Vector3.right*.079f,t+Vector3.right*.079f,t,wing,Ribbon,1-i*.09f,1-i*.1f);
                    q=t;
                }
            }
        }
    }

    static void LightString(Model m,Vector3 centre) {
        Vector3 Knot(int i)=>centre+V(0,6.08f+.073f*i*i,i*1.28f);
        for(int k=-1;k<=1;k+=2) {
            var a=Knot(5*k);
            m.Tube(V(a.x,0,a.z),a,.114f,.052f,Steel);
        }
        for(int j=-1;j<=1;j++)m.Spill(centre.x,centre.z+j*3.96f,1);
        for(int j=-5;j<5;j++) {
            var a=Knot(j);var b=Knot(j+1);
            m.Beam(a,b,.028f,Steel);
            m.Glow((a+b)/2,.75f);
            m.Beam((a+b)/2,(a+b)/2-Vector3.up*.102f,.083f,Amber,Lit);
            if(j%2==0)Lantern(m,a.x,a.y-.58f,a.z,j==0?.524f:.394f,a.y);
        }
    }

    public Model festival { get; private set; }
    void Evening(Model site) {
        var m=site.Child("Four ten",Vector3.zero);
        var dream=festival.Child("校庆",Vector3.zero);
        for(int k=-1;k<=1;k+=2) {
            for(int j=0;j<4;j++)Standard(j==0||j==3?m:dream,At(671+k*23,1228+43*j),-k,
                j%2==1?(k==1?"工\n大":"日\n新"):(k==1?"之\n秋":"金\n色"));
            Standard(dream,At(674+k*22,948),-k,k==1?"树\n人":"读\n书");
            Standard(m,At(1208+k*43,1390),-k,k==1?"工\n大":"北\n京");
            for(int j=0;j<3;j++){
                var p=At(1208+k*(49+j*18),1381);
                m.Tube(p,p+Vector3.up*10.6f,.102f,.039f,Stone);
                var u=p+Vector3.up*10.49f;var v=u+Vector3.right*2.48f;
                m.Quad(u-Vector3.up*1.57f,v-Vector3.up*1.57f,v,u,j==1?0xff6634:j==0?0x128995:0xffbc39,Veil,.1f,1);
            }
        }
        var plinth=At(650,1284);
        m.Block(plinth.x,.315f,plinth.z,1.04f,.63f,1.04f,Stone,Cladding);
        m.Tube(plinth,plinth+Vector3.up*5.37f,.15f,.114f,Steel);
        Clock(m,plinth.x,5.94f,plinth.z-.152f,1.074f);
        m.Box(plinth.x,4.159f,plinth.z-.15f,2.7f,.68f,.109f,Jade);
        m.Sign("日 新 广 场",plinth.x,4.169f,plinth.z-.253f,.373f,White);
        foreach(float x in new[]{521,577,631,708,777,841,889,965,1074,1146,1261,1336})
            LightString(dream,At(x,657));
        KiteFlight(dream,At(552,1226)+Vector3.up*18);
        KiteFlight(dream,At(1430,1009)+Vector3.up*12);
        KiteFlight(dream,At(1136,783)+Vector3.up*17);
        dream.Finish();
        m.Finish();
    }
}
