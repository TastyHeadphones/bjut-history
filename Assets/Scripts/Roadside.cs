using UnityEngine;
using static Model;
using static UnityEngine.Mathf;

// Ground at foot level, from the gravel crossing to the vegetable plots.
public static class Roadside
{
    const int Straw=0xe8b965, Silt=0x9e714b, ReedGreen=0x7e843c;
    static void Rush(Model m,Vector3 p,float height,bool bank) {
        var d=V(R(-.15f,.15f),0,R(-.15f,.15f));
        for(int i=0;i<8;i++) {
            float a=i*2.4f;
            var point=V(Cos(a),0,Sin(a));var width=V(-point.z,0,point.x)*.037f;
            var root=p+point*.085f;
            var tip=root+height*(point*.41f+V(.11f,R(.38f,.86f),0));
            var mid=Vector3.Lerp(root,tip,.54f)+Vector3.up*height*.125f;
            int shade=Pick(0xc2a154,0x738641,0x9b9146,0x89994d);
            m.Quad(root-width*.42f,root+width*.42f,mid+width,mid-width,shade,Reed,.16f,.58f);
            m.Triangle(mid-width,mid+width,tip,shade,Reed,.58f);
        }
        var joint=p+d+V(.171f,height,0);
        var head=joint+d+V(.221f,.246f,0)*height;
        var w=V(.013f,0,.012f);
        m.Quad(p-w,p+w,joint+w*.48f,joint-w*.48f,ReedGreen,Reed,.15f,.94f);
        for(int j=0;j<7;j++) {
            var center=Vector3.Lerp(joint,head,j*.157f);
            var axis=V(Sin(j*2.4f),0,Cos(j*2.4f))*(bank?.107f:.073f)*height*(1.15f-j*.095f);
            var up=V(.045f,.142f,0)*height;
            var curl=V(-axis.z,.002f,axis.x)*.39f;
            m.Quad(center,center+axis*.5f-curl+up*.3f,center+axis+up,center+axis*.5f+curl+up*.3f,
                j%3==1?0xffecb0:Straw,Reed,.83f,1);
        }
    }
    static void Tufts(Model m,float x,float z,float w,float d,int n,float scale,bool bank=false) {
        for(int j=0;j<n;j++) {
            float u=x+w*R(-.5f,.5f),v=z+d*R(-.5f,.5f);
            if(bank && Abs(u-3.31f)<4.35f)continue;
            float h=scale*R(.55f,1.21f)*(.51f+.82f*PerlinNoise(u*.36f,v*.148f));
            Rush(m,V(u,bank?-.702f:-.019f,v),h,bank);
        }
    }
    // A shallow, torn-edged depression with a narrow rim of damp earth.
    static void Puddle(Model m,float x,float z,float w,float d,float angle) {
        var u=V(Cos(angle),0,Sin(angle))*w;var v=V(-Sin(angle),0,Cos(angle))*d;
        var center=V(x,.027f,z);
        float phase=R(.25f,11);
        Vector3 At(float a)=>u*Cos(a)*(.93f+.123f*Cos(9*a+phase))+v*Sin(a)*(.88f+.136f*Cos(12*a)+.12f*Sin(7*a+phase));
        for(int j=0;j<53;j++) {
            var a=At(PI*2*j/53f);var b=At(PI*2*(j+1)/53f);
            m.Quad(center+a*1.053f,center+b*1.053f,center+b,center+a,0x765c49,Gravel);
            m.Triangle(center,center+b,center+a,0x877867,Pool);
        }
    }
    static void Track(Model m,float x,float z,float length,float width,bool east) {
        var along=east?Vector3.right:Vector3.forward;
        var across=east?Vector3.forward:Vector3.right;
        var o=V(x,.023f,z);
        Vector3 Rut(float t)=>o+along*t+across*(.224f*Sin(.25f*t+.12f*x)+.062f*Sin(.671f*t));
        for(int k=-1;k<=1;k+=2) {
            for(float t=-length*.5f;t<length*.5f;t+=.638f) {
                Vector3 a=Rut(t)+across*(k*.832f),b=Rut(t+.657f)+across*(k*.832f);
                if(Random.value>.16f) {
                    var r=across*R(.021f,.089f);
                    m.Quad(a-r,a+r,b+r*.69f,b-r*.69f,Pick(0xb89970,0xab8a66,0xb7946c),Gravel);
                }
                // A broken fringe of stones and windfall.
                for(int j=0;j<9;j++) {
                    var p=o+along*(t+R(0,.69f))+across*(k*width*R(j<6?.68f:.11f,1.08f));
                    var l=V(R(-.064f,.091f),0,R(.031f,.123f));
                    var h=V(-l.z,0,l.x)*R(.42f,.77f);
                    var mid=p+Vector3.up*.014f;
                    int ink=j%3==0?Pick(0xdda032,0xad6328,0xd87b1c,0xf3c046,0xba4c23):Pick(0x827063,0xc4a683,0xbfa482,0x97816a);
                    m.Triangle(p-l,p+h,mid+l,ink,0,.82f);
                    m.Triangle(p-l,p-h,mid+l,ink,0,.63f);
                }
            }
        }
    }
    public static void Cabbage(Model m,Vector3 p,float r) {
        var head=p+Vector3.up*r*.158f;
        for(int i=0;i<10;i++){
            float a=i*2.4f;
            var dir=V(Sin(a),0,Cos(a));
            float s=(1.03f-i*.092f)*r;
            var u=V(-dir.z,0,dir.x)*s*.508f;
            var fold=head+dir*s*.646f+Vector3.up*r*(.24f+i*.065f);
            var top=fold+Vector3.up*r*.394f+dir*(i<4?s*.48f:-s*.57f);
            int dye=i<4?0x618548:i<7?0x9fa84b:0xd5d27a;
            m.Quad(head-u*.27f,head+u*.27f,fold+u,fold-u,dye,0,.26f,.82f);
            m.Quad(fold-u,fold+u,top+u*.51f,top-u*.51f,dye,0,.82f,1);
        }
    }
    public static void Grow(Model site) {
        var seed=Random.state;
        Random.InitState(196061);
        var m=site.Child("Reed beds",Vector3.zero);
        for(int k=-1;k<=1;k+=2){
            float z=Garden.CanalZ+5.073f*k;
            Tufts(m,0,z,130,.74f,446,1.42f,true);
            for(int j=-54;j<=54;j++) {
                if(Abs(j-3)<5)continue;
                var a=V(j,-.48f,z);
                m.Tube(a,a+V(R(-.12f,.12f),R(.24f,.47f),R(-.16f,.16f)),.433f,.286f,
                    Pick(0x84755a,0x68583e,Silt),0,6);
            }
        }
        Tufts(m,-24,85,45,2.83f,135,.685f);
        Tufts(m,24,84,31,2.9f,119,.73f);
        for(int i=-16;i<=16;i++)for(int j=0;j<5;j++) {
            var p=V(i*.657f-12,.063f,100.44f+j*.71f);
            Cabbage(m,p,R(.238f,.381f));
        }
        m.Finish();
        m=site.Child("Gravel, seed heads and rain",Vector3.zero);
        for(int k=-1;k<=1;k+=2){
            Tufts(m,-46+4.718f*k,-9,2.53f,18,63,.728f);
            Tufts(m,-48+16.34f*k,-16,16.5f,16,135,.77f);
            Tufts(m,-48+19.05f*k,12,28,3,105,.68f);
            Tufts(m,-48+18.3f*k,37.36f,24,2.617f,95,.642f);
            Tufts(m,-48+18.3f*k,51.11f,24,2.726f,104,.603f);
            Tufts(m,27+12.935f*k,16.31f,6,3.4f,56,.817f);
        }
        Tufts(m,8.312f,32,1.3f,43,86,.728f);
        Tufts(m,-2.5f,61,2.46f,35,147,.88f);
        Tufts(m,-4.38f,79.37f,5.43f,2,40,.537f);
        Tufts(m,41.422f,67,2.436f,1.37f,23,.62f);
        Tufts(m,16.8f,66,10.23f,7,117,.765f);
        Track(m,3.3f,13,142,3.64f,false);
        Track(m,-34,5,121,3.72f,true);
        Track(m,-49,44.4f,81,2.89f,true);
        Track(m,-46,-9,21,2.62f,false);
        Track(m,-48,-25,21,3.62f,true);
        Track(m,-21,77,43,1.75f,true);
        Puddle(m,-46.31f,-5.38f,3.83f,.946f,1.71f);
        Puddle(m,-42.76f,-21.187f,2.54f,1.16f,-.14f);
        Puddle(m,-43.66f,-23.3f,1.59f,.316f,.17f);
        Puddle(m,2.05f,78.33f,2.04f,.624f,.21f);
        Puddle(m,5.35f,71.3f,3.17f,.511f,1.43f);
        Puddle(m,-5.77f,4.36f,4.64f,.968f,-.22f);
        Puddle(m,2.45f,17.433f,4.361f,.741f,1.52f);
        Puddle(m,-55.64f,42.83f,3.149f,.618f,.16f);
        Puddle(m,42.572f,63.838f,1.51f,.82f,.289f);
        Puddle(m,50.85f,60.12f,2.74f,.646f,1.72f);
        m.Finish();
        Random.state=seed;
    }
}
