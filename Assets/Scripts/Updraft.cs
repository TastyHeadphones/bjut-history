using UnityEngine;
using static Model;
using static UnityEngine.Mathf;

// Imagined outdoor counterpart to the pages in the stairwell. The red
// swallows are distant scenery, distinct from the collectible white cranes.
public static class Updraft
{
    const int Black=0x282330, Rice=0xffe6ac, Red=0xd12516, Gold=0xf5a528, Jade=0x24776e;
    static void Swallow(Model parent,Vector3 p,float angle,float roll,float size) {
        var m=parent.Child("Paper swallow",p,angle);
        m.root.transform.localScale=Vector3.one*size;
        m.root.transform.localRotation*=Quaternion.Euler(19,0,roll);
        // Red body, round eyes, scalloped black tips and a split tail.
        m.Quad(V(0,.681f,0),V(-.401f,0,0),V(0,-.771f,0),V(.401f,0,0),Red,Kite);
        void Disk(Vector3 center,float r,int color) {
            Vector3 Pt(int i)=>center+V(Cos(i*PI/9),Sin(i*PI/9),0)*r;
            for(int i=0;i<18;i++)m.Triangle(center,Pt(i),Pt(i+1),color,Kite);
        }
        for(int s=-1;s<=1;s+=2) {
            Vector3 P(float x,float y,float z=0)=>V(x*s,y,z);
            m.Quad(P(.041f,.124f),P(.515f,.484f),P(1.73f,.669f),P(1.031f,-.176f),Black,Kite);
            m.Triangle(P(.041f,.124f),P(1.031f,-.176f),P(.192f,-.479f),Black,Kite);
            m.Quad(P(.261f,.081f,-.011f),P(.59f,.38f,-.011f),P(1.442f,.539f,-.011f),P(.901f,-.105f,-.011f),Red,Kite);
            m.Triangle(P(.24f,.016f,-.014f),P(.91f,-.08f,-.014f),P(.265f,-.358f,-.014f),Jade,Kite);
            for(int j=0;j<4;j++){
                float x=.54f+j*.19f;
                m.Triangle(P(x,.122f+.064f*j,-.028f),P(x+.34f,.32f+.051f*j,-.028f),P(x+.085f,.081f+.055f*j,-.028f),Rice,Kite);
            }
            m.Triangle(P(.034f,-.316f),P(.708f,-1.133f),P(.073f,-.662f),Black,Kite);
            m.Triangle(P(.092f,-.452f,-.015f),P(.55f,-.976f,-.015f),P(.132f,-.644f,-.015f),Gold,Kite);
            Disk(P(.14f,.321f,-.024f),.159f,Black);
            Disk(P(.14f,.323f,-.035f),.113f,Rice);
            Disk(P(.133f,.363f,-.045f),.069f,Black);
            Vector3 At(float t)=>P(.641f+.231f*Sin(t*9.1f)+t*.67f,-1.045f-t*2.643f,t*(.6f+.42f*Sin(t*7)));
            for(int j=0;j<27;j++) {
                float a=j/27f,b=(j+1)/27f;
                var w=V(.04f,0,0);
                m.Quad(At(a)-w,At(a)+w,At(b)+w,At(b)-w,j%9==6?Gold:Red,Ribbon,1-a,1-b);
            }
        }
        m.Triangle(V(-.151f,.17f,-.021f),V(.151f,.17f,-.021f),V(0,.026f,-.024f),Gold,Kite);
        Disk(V(0,-.22f,-.028f),.176f,Gold);
        Disk(V(0,-.22f,-.036f),.106f,Red);
        m.Finish(false);
    }
    static void Pages(Model site,Vector3 p,float heading,float reach) {
        var m=site.Child("Loose exercises",p,heading);
        for(int j=0;j<22;j++){
            float t=j/21f,a=.36f+j*1.456f;
            var c=V(reach*t+1.81f*Sin(t*9),2.48f+t*8.09f+.711f*Cos(a),1.82f*Sin(a));
            var u=V(Cos(a),Sin(a)*.78f,.462f*Cos(a))*(.212f+.129f*t);
            var v=V(-Sin(a),Cos(a),Sin(a*2.54f))*(.134f+.071f*t);
            var fold=c+Vector3.up*.043f;
            int dye=j%6==1?0xdf3e21:Rice;
            m.Quad(c-u-v,c-u+v,fold+v,fold-v,dye,PaperLeaf,.89f);
            m.Quad(fold-v,fold+v,c+u+v,c+u-v,dye,PaperLeaf,.78f);
            for(int n=-2;n<3;n++){
                var q=fold+v*n*.273f+Vector3.up*.004f;
                var end=q+u*.79f-Vector3.up*.031f;
                m.Quad(q,end,end+v*.047f,q+v*.047f,0x905942,PaperLeaf);
            }
        }
        m.Finish(false);
    }
    public static void Build(Model site) {
        Swallow(site,V(2.41f,10.38f,62.47f),173,-12,1.048f);
        Swallow(site,V(-52,11.71f,-18.62f),156,16,.867f);
        Swallow(site,V(-36.46f,17.298f,45.73f),46,-20,.89f);
        Pages(site,V(-36,0,-22),-22,-14.2f);
        Pages(site,V(-39.717f,0,50.976f),15,16.83f);
        Pages(site,V(36.12f,0,16.059f),52,15.03f);
    }
}
