using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

public sealed partial class Present {
    // South Gate, based on the two views from 22 October 2024 in History.md.
    // Both paths past the name wall remain open.
    void SouthGate(Model site) {
        var origin=At(676,1436);
        var g=site.Child("South Gate",origin);
        var lamps=festival.Child("Gate lanterns",origin);
        var state=Random.state;
        g.Box(0,.066f,-4.6f,34,.014f,15.82f,0x444549,Asphalt);
        g.Block(0,1.04f,0,10.62f,2.03f,1.04f,0xefe4cf,Cladding);
        g.Box(0,.139f,-.06f,11.26f,.239f,1.21f,0x8a7665,Granite);
        for(int j=-6;j<=6;j++)g.Box(j*.819f,1.086f,-.524f,.013f,1.9f,.012f,0xaa9f8f);
        g.Sign("北 京 工 业 大 学",0,1.164f,-.55f,1.033f,0x37281e);
        g.Box(0,.155f,-.916f,10.6f,.267f,.673f,0x8b6953);
        for(int j=0;j<160;j++) {
            var p=V(R(-5.24f,5.24f),R(.298f,.381f),R(-1.21f,-.66f));
            g.Quad(p-V(.107f,0,0),p-V(0,.128f,0),p+V(.107f,0,0),p+V(0,.086f,0),Pick(0xa52114,0x821d26,0xc5231c),AutumnLeaf);
        }
        // Plant behind the stone lip in small staggered groups.
        for(int i=0;i<105;i++) {
            var p=V(-5.14f+i*.098f,.268f,R(-1.14f,-.761f));
            Tuft(g,p,R(.164f,.289f),true);
        }
        // Yellow box junction, crossing, white rails, blue awnings.
        for(int k=-1;k<=1;k+=2) {
            g.Box(0,.089f,-6.13f+k*4.35f,10.84f,.019f,.105f,0xe5a337);
            g.Box(k*5.37f,.089f,-6.13f,.103f,.019f,8.7f,0xe5a337);
            for(int j=-3;j<=3;j++) {
                float z=j*2.52f;
                float a=Max(-5.37f,-4.35f-z),b=Min(5.37f,4.35f-z);
                g.Beam(V(a*k,.09f,z+a-6.13f),V(b*k,.09f,z+b-6.13f),.087f,0xeab445,0,.014f);
            }
            g.Box(k*5.75f,.124f,-5.94f,.792f,.204f,10.94f,Stone);
            for(int i=0;i<42;i++)
                g.Box(k*5.72f,.743f,-.42f-i*.248f,.042f,1.11f,.049f,White);
            for(int i=0;i<2;i++)g.Box(k*5.72f,.365f+i*.874f,-5.51f,.091f,.096f,10.49f,White);
            g.Block(k*14.23f,2.235f,0,4.62f,4.47f,3.23f,0xd7be9e,Cladding);
            g.Box(k*14.23f,4.53f,0,4.72f,.131f,3.39f,0xbba388);
            g.Box(k*15.82f,2.312f,0,1.27f,4.62f,3.66f,Stone,Granite);
            var u=V(k*10.23f,2.46f,-1.16f);
            g.Box(u.x,u.y,u.z,3.44f,.22f,3.44f,0x3265a4);
            Vector3 Corner(int j)=>u+V(j%4<2?-1.68f:1.68f,.106f,(j+1)%4<2?1.68f:-1.68f);
            for(int j=0;j<4;j++) {
                var a=Corner(j);
                g.Triangle(a,Corner(j+1),u+Vector3.up*1.17f,0x5796bd,Linen);
                g.Beam(a,V(a.x,0,a.z),.061f,White);
            }
            for(int j=0;j<4;j++) {
                float x=k*(6.56f+.48f*j);
                g.Box(x,.595f,-1.74f,.091f,1.18f,.094f,Steel);
                g.Beam(V(x-.21f,.114f,-1.74f),V(x+.21f,1.15f,-1.74f),.058f,White);
                g.Beam(V(x+.21f,.114f,-1.74f),V(x-.21f,1.15f,-1.74f),.058f,White);
            }
            for(int j=0;j<6;j++)g.Box(k*(.92f+2.28f*j),.097f,-12.31f,1.14f,.016f,2.74f,White);
            for(int j=0;j<2;j++)Lantern(lamps,k*(13.06f+2.16f*j),3.02f,-2.37f,.52f,4.67f);
        }
        g.Block(-6.19f,.572f,-8.98f,1.75f,1.14f,2.34f,0x7a7568,Enamel);
        g.Box(-6.19f,1.82f,-8.98f,1.74f,1.36f,2.33f,0x314351,Mirror);
        g.Box(-6.19f,2.53f,-8.98f,1.97f,.114f,2.56f,Stone);
        for(int k=-1;k<=1;k+=2)for(int j=-1;j<=1;j+=2)
            g.Box(-6.19f+k*.857f,1.82f,-8.98f+j*1.131f,.066f,1.38f,.097f,Concrete);
        g.Box(-6.2f,1.61f,-10.179f,1.74f,.078f,.057f,Steel);
        g.Box(-6.2f,.65f,-10.169f,1.74f,.073f,.057f,Stone);
        g.Finish();
        lamps.Finish(false);
        // Three flags on the square's axis, with evergreen banks beyond.
        var flags=site.Child("Rixin flag terrace",At(676,1268));
        flags.Block(0,.199f,0,7.92f,.41f,2.79f,Stone,Granite);
        for(int k=-1;k<=1;k++) {
            float x=k*3.02f,h=k==0?17.08f:15.91f;
            flags.Tube(V(x,0,0),V(x,h+.17f,0),.135f,.069f,0xb8babc,Enamel,10);
            flags.Tube(V(x,.39f,0),V(x,1.29f,0),.279f,.176f,Steel,Enamel);
            Vector3 Hem(int i,float y)=>V(x+.23f*i,h+y-.21f*Sin(i*.24f),.34f*Sin(i*.692f));
            for(int i=0;i<12;i++)
                flags.Quad(Hem(i,0),Hem(i+1,0),Hem(i+1,-1.82f),Hem(i,-1.82f),k==0?0xe52317:k<0?0xefefea:0x2b73c0,Pennant);
            if(k!=0)continue;
            // Follow the folds in the red pennant with all five stars.
            Vector3 Cloth(float u,float v) {
                int i=FloorToInt(u);
                return Vector3.Lerp(Hem(i,v),Hem(i+1,v),u-i)-Vector3.forward*.022f;
            }
            void Star(float u,float v,float r,float angle) {
                var centre=Cloth(u,v);
                Vector3 Point(int i) {
                    float a=angle+i*PI/5,rad=i%2==0?r:r*.382f;
                    return Cloth(u+rad*Sin(a)/.23f,v+rad*Cos(a));
                }
                for(int i=0;i<10;i++)flags.Triangle(centre,Point(i),Point(i+1),0xffde4a,Pennant);
            }
            Star(2,-.455f,.273f,0);
            Star(4,-.182f,.091f,-2.11f);Star(4.8f,-.364f,.091f,-1.71f);
            Star(4.8f,-.637f,.091f,-1.29f);Star(4,-.819f,.091f,-.9f);
        }
        flags.Finish();
        Random.state=state;
        var bank=site.Child("South approach",Vector3.zero);
        for(int k=-1;k<=1;k+=2)for(int j=0;j<14;j++) {
            var p=At(676+k*(23+10*(j%2)),1327+j*6.87f);
            if(!TreeSite(p))continue;
            float h=R(5.71f,10.83f);
            bank.Tube(p,p+Vector3.up*h,.17f,.046f,0x473622,Bark,6);
            for(int n=0;n<30;n++) {
                float a=n*2.36f,t=n/31f,r=h*(1.13f-t)*.37f;
                var v=V(Cos(a),0,Sin(a))*r;
                var side=V(-v.z,0,v.x)*.72f;
                var c=p+Vector3.up*h*(.29f+.71f*t);
                bank.Beam(c,c+v*.72f,.066f,0x4c3931);
                bank.Quad(c-v*.087f+Vector3.up*r*.33f,c+v*.526f+side,c+v-Vector3.up*r*.153f,
                    c+v*.526f-side,n%2==0?0x235444:0x466439,Crown,.61f,1);
            }
        }
        FinishGrove(bank);
        // Trees on the flanks of the fan frame the open flag terrace.
        // Keep the square's ceremonial axis and approaches free.
        var verge=site.Child("Rixin • autumn edge",Vector3.zero);
        var seed=Random.state;
        for(int side=-1;side<=1;side+=2)for(int i=0;i<9;i++) {
            var p=At(676+side*(i<4?60:52),1252+14.4f*i);
            if(!TreeSite(p))continue;
            Tree(verge,p,R(9.2f,13.6f),true);
            verge.Box(p.x,.048f,p.z,1.58f,.08f,1.58f,0x564b38);
            for(int j=-1;j<=1;j+=2) {
                verge.Box(p.x+j*.76f,.087f,p.z,.12f,.11f,1.62f,Stone,Granite);
                verge.Box(p.x,.087f,p.z+j*.76f,1.62f,.11f,.12f,Stone,Granite);
            }
        }
        FinishGrove(verge);
        Random.state=seed;
    }
}
