using UnityEngine;
using static Model;
using static UnityEngine.Mathf;

public static class Yard
{
    const int Iron=0x393a34, Cedar=0x7b5030, Red=0xd03924, Milk=0xf9dfa7;
    static void Bicycle(Model m,float x,float z,float angle) {
        var b=m.Child("Bicycle",V(x,0,z),angle);
        for(int k=-1;k<=1;k+=2) {
            var center=V(.57f*k,.382f,0);
            Vector3 Rim(int j)=>center+V(.36f*Sin(j*PI/12),.36f*Cos(j*PI/12),0);
            for(int j=0;j<24;j++){
                b.Beam(Rim(j),Rim(j+1),.04f,0x241f1d);
                if(j%2==0)b.Beam(center,Rim(j),.009f,0xa79f8d);
            }
        }
        var chain=V(0,.31f,0);var saddle=V(-.15f,.884f,0);var head=V(.38f,.905f,0);
        b.Beam(V(-.57f,.38f,0),saddle,.031f,Iron);
        b.Beam(V(-.57f,.38f,0),chain,.04f,Iron);
        b.Beam(saddle,head,.043f,Iron);b.Beam(chain,head,.041f,Iron);
        b.Beam(chain,saddle,.046f,Iron);b.Beam(head,V(.57f,.38f,0),.042f,Iron);
        b.Beam(head,V(.34f,1.145f,0),.045f,0xcfc8b7);
        b.Box(.34f,1.15f,0,.036f,.041f,.57f,0xbbb9ab);
        b.Box(-.163f,.93f,0,.275f,.078f,.174f,0x4a291f);
        b.Box(-.63f,.77f,0,.48f,.04f,.17f,Iron);
        b.Tube(V(0,.32f,-.025f),V(0,.32f,.03f),.124f,.124f,Iron);
        b.Barrier(0,.5f,0,1.7f,1,.34f);
        b.Finish();
    }
    static void Wire(Model m,Vector3 a,Vector3 b,float dip) {
        Vector3 Point(float t)=>Vector3.Lerp(a,b,t)+Vector3.down*(4*t*(1-t)*dip);
        for(int i=0;i<12;i++)m.Beam(Point(i/12f),Point((i+1)/12f),.027f,Iron);
    }
    static void Pole(Model m,float x,float z,bool ew) {
        m.Tube(V(x,0,z),V(x,10.3f,z),.17f,.089f,Cedar,Wood);
        m.Barrier(x,1,z,.21f,2,.21f);
        m.Box(x,9.83f,z,ew?.17f:2.98f,.176f,ew?2.98f:.17f,Iron);
        for(int i=-1;i<=1;i++) {
            float px=x+(ew?0:i*1.26f),pz=z+(ew?i*1.26f:0);
            m.Tube(V(px,9.9f,pz),V(px,10.2f,pz),.082f,.113f,Milk);
        }
        m.Beam(V(x,5.9f,z),V(x+1,6.36f,z),.085f,Iron);
        m.Tube(V(x+1,6.17f,z),V(x+1,6.36f,z),.39f,.11f,0x346255,0,12);
        m.Tube(V(x+1,6.1f,z),V(x+1,6.19f,z),.173f,.184f,0xffdfa0,Lit,10);
    }
    static void Hut(Model m) {
        // The temporary shed west of Nos. 1 and 2.
        var s=m.Child("Temporary conveniences",V(-107,0,47));
        s.Block(0,1.37f,4,6,2.74f,.18f,0xba8b5e,Wood);
        for(int k=-1;k<=1;k+=2){
            s.Block(3*k,1.37f,0,.165f,2.74f,8,0xae825c,Wood);
            s.Block(k*1.83f,1.37f,-4,2.34f,2.74f,.18f,0xb68a67,Wood);
            s.Cuboid(V(k*1.71f,2.91f,0),V(3.47f,-k*.51f,0),V(0,.147f,0),V(0,0,8.74f),0x645a50);
            s.Triangle(V(0,3.17f,k*4),V(-3,2.69f,k*4),V(3,2.69f,k*4),0xa97952,Wood);
        }
        for(int j=-1;j<=2;j++){
            s.Block(-1.78f,.88f,j*1.68f,2.32f,1.76f,.08f,Cedar,Wood);
            s.Box(-1.97f,.062f,j*1.68f-.82f,1.49f,.122f,.66f,0x90715d);
            s.Box(-1.97f,.13f,j*1.68f-.82f,.97f,.018f,.25f,0x382b20);
        }
        s.Box(0,2.43f,-4,1.54f,.52f,.24f,0xe8d3a6,Wood);
        s.Sign("临 时",0,2.4f,-4.13f,.31f,0x4f3328);
        s.Finish();
    }
    static void Well(Model m) {
        var w=m.Child("First well",V(46.8f,0,63));
        w.Tube(V(0,.03f,0),V(0,.19f,0),1.51f,1.45f,0x9c8069,Brick,20);
        w.Tube(V(0,.19f,0),V(0,.87f,0),.98f,.93f,0xa8795c,Brick,20);
        w.Tube(V(0,.81f,0),V(0,.92f,0),1.05f,1.05f,0xddc4a0,0,20);
        w.Tube(V(0,.92f,0),V(0,.93f,0),.796f,.796f,0x1b3830,0,20);
        w.Barrier(0,.43f,0,2,.86f,2);
        for(int k=-1;k<=1;k+=2)w.Box(k*1.21f,1.26f,0,.165f,2.52f,.17f,Cedar,Wood);
        w.Tube(V(-1.56f,1.94f,0),V(1.56f,1.94f,0),.115f,.115f,Cedar,Wood,12);
        w.Box(1.56f,1.66f,0,.085f,.58f,.082f,Iron);
        w.Box(1.69f,1.37f,0,.28f,.076f,.091f,Cedar);
        w.Box(.04f,1.52f,.119f,.027f,1.12f,.027f,0x896439);
        w.Tube(V(-.67f,.2f,-.96f),V(-.67f,.59f,-.96f),.195f,.23f,Iron);
        w.Finish();
    }
    public static void Build(Model site) {
        var m=site.Child("Wires and yards",Vector3.zero);
        for(int j=0;j<7;j++) {
            float x=-116+j*33.8f;
            Pole(m,x,10.5f,true);
            Pole(m,8.01f,-86+j*31,false);
            if(j==6)continue;
            for(int i=-1;i<=1;i++) {
                Wire(m,V(x,10.17f,10.5f+1.26f*i),V(x+33.8f,10.17f,10.5f+i*1.26f),1.35f);
                Wire(m,V(8.01f+i*1.26f,10.17f,-86+j*31),V(8.01f+i*1.26f,10.17f,-55+j*31),1.31f);
            }
        }
        // Bicycle shelter.
        for(int i=0;i<=4;i++)for(int k=-1;k<=1;k+=2)m.Block(-27+i*5,1.31f,76+1.61f*k,.139f,2.62f,.14f,Cedar,Wood);
        m.Cuboid(V(-17,2.71f,76),V(21,0,0),V(0,.13f,0),V(0,.43f,4.8f),0x495a58);
        for(int i=0;i<10;i++)Bicycle(m,-25+1.35f*i,76,62+R(-10,10));
        Bicycle(m,-54,-27,-11);Bicycle(m,-55.7f,-28,4);Bicycle(m,-42.5f,-28,23);
        Bicycle(m,-44,16.5f,12);Bicycle(m,13,16,171);
        // Flags and line of loudspeaker horns at the crossing.
        m.Tube(V(-39,0,-19),V(-39,13,-19),.086f,.045f,0xd1cdb6);
        m.Tube(V(-39,0,-19),V(-39,.79f,-19),.63f,.36f,0xcfb495);
        m.Barrier(-39,.57f,-19,.82f,1.14f,.82f);
        Vector3 Cloth(float t)=>V(-39+t*3.5f,12.84f-t*.39f,-19+Sin(t*9.5f)*.26f);
        for(int j=0;j<24;j++){
            var a=Cloth(j/24f);var b=Cloth((j+1)/24f);var l=V(0,-2.25f,0);
            m.Quad(a+l,b+l,b,a,0xe82b1b,0,.88f,1);
        }
        for(int k=-1;k<=1;k+=2)for(int i=0;i<5;i++){
            float u=i==0?.582f:1.006f+.47f*Cos((i-2.5f)*.76f);
            var center=Cloth(u/3.5f)+V(0,i==0?-.60f:-.61f+.49f*Sin((i-2.5f)*.76f),.028f*k);
            float r=i==0?.321f:.093f;
            Vector3 Tip(int j)=>center+V(Sin(j*2.513f),Cos(j*2.513f),Cos(u*2.714f)*.68f*Sin(j*2.513f))*r;
            for(int j=0;j<5;j++)m.Triangle(center,Tip(j),Tip(j+1),0xffdd64,Lit);
        }
        for(int k=-1;k<=1;k+=2){
            var p=V(-14.6f,7.61f,10.5f);
            var dir=V(k,-.25f,-.12f);
            m.Tube(p,p+dir*.48f,.09f,.146f,Iron);
            m.Tube(p+dir*.47f,p+dir*1.11f,.15f,.525f,0x83816c,0,16,false);
            m.Tube(p+dir*1.1f,p+dir*1.14f,.489f,.489f,0x453c32,0,16);
        }
        Hut(m);Well(m);
        m.Finish();
    }
}
