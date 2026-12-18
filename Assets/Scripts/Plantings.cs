using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

public sealed partial class Present
{
    static void Fan(Model m,Vector3 p,float r) {
        float angle=R(0,6.28f);
        var u=V(Cos(angle),.016f,Sin(angle))*r;
        var v=V(-u.z,R(0,.018f),u.x);
        int c=Pick(0xffdb4a,0xffaf21,0xffda68,0xeb7826);
        m.Quad(p,p+u*.56f-v*.59f,p+u,p+u*.58f+v*.68f,c);
        m.Triangle(p-u*.45f,p+u*.38f+v*.109f,p+u*.58f-v*.12f,c);
    }

    bool Free(Vector3 p,float margin) {
        foreach(var b in sections) {
            if(b.Edge(p)>-margin)return false;
            var r=p-b.Origin;
            if(Abs(r.x)<3.53f && Abs(r.z)<b.Depth/2+margin+4)return false;
            if(Abs(r.z)<3.53f && Abs(r.x)<b.Width/2+margin+4)return false;
        }
        foreach(var board in Boards)if((board-p).sqrMagnitude<3.8f)return false;
        return true;
    }

    Model silhouettes;
    void FinishGrove(Model m) {
        var far=silhouettes?.Finish(false).GetComponent<MeshRenderer>();
        var near=m.Finish().GetComponent<MeshRenderer>();
        Detail(near,151,far);
        silhouettes=null;
    }

    bool KerbClear(Vector3 p,float padding) {
        foreach(var road in roads)if(LaneEdge(road,p)<padding)return false;
        return true;
    }

    bool TreeSite(Vector3 p) {
        if(!Free(p,.88f)||DoorPath(p,.95f)||!KerbClear(p,1.53f))return false;
        // Keep both playing fields, their stands and the outdoor courts clear.
        float u=1000+p.x/Unit,v=765-p.z/Unit;
        return !(u>1020&&u<1180&&v>351&&v<650
            ||u>1020&&u<1269&&v>674&&v<1063
            ||u>1020&&u<1340&&v>=1063&&v<1212);
    }

    void Tree(Model m,Vector3 p,float h,bool gold,bool willow=false,bool fruit=false) {
        if(!TreeSite(p))return;
        float west=-40,east=40,south=-40,north=40;
        foreach(var b in sections) {
            var r=b.Origin-p;
            float dx=Abs(r.x)-b.Width*.5f,dz=Abs(r.z)-b.Depth*.5f;
            if(dx>h||dz>h)continue;
            if(dx>dz) {
                if(r.x>0)east=Min(east,dx-.47f);else west=Max(west,.47f-dx);
            } else {
                if(r.z>0)north=Min(north,dz-.47f);else south=Max(south,.47f-dz);
            }
        }
        Vector3 Trim(Vector3 v)=>V(p.x+Clamp(v.x-p.x,west,east),v.y,p.z+Clamp(v.z-p.z,south,north));
        bool pine=!gold&&!fruit&&!willow&&R(0,1)<.19f;
        // A shared tree seed controls stature, autumn colour and crown habit
        // without consuming additional samples from the site layout sequence.
        float form=PerlinNoise(p.x*.191f+180,p.z*.233f+102);
        if(gold)h*=.89f+.224f*form;
        var axis=Vector3.up*h;
        var lean=V(R(-.54f,.54f),0,R(-.52f,.52f));
        int light=gold?Pick(0xffcc27,0xffb82a,0xffdc49):pine?0x407860:willow?0x9ab33e:fruit?0xefa533:
            Pick(0xd55523,0xd79730,0x869d39,0x629340,0x75a660);
        if(gold)light=form<.33f?0xf6a129:form>.62f?0xf6da66:light;
        int dark=gold?0xb07621:pine?0x18433e:willow?0x427449:fruit?0x992f26:light>0xb00000?0x883223:0x395d41;
        Vector3 Core(float t)=>p+axis*t+lean*t*t;
        float rad=Clamp(.0186f*h,.112f,.279f);
        m.Tube(p,Core(.51f),rad,rad*.611f,0x614c43,Bark,7,false);
        m.Tube(Core(.51f),Core(.92f),rad*.63f,.028f,0x554238,Bark,6,false);
        m.Tube(p,Core(.37f/h),rad*1.47f,rad*1.045f,0xbbb49f,Cladding,8,false);
        m.Tube(p,Core(1.17f/h),rad*1.08f,rad,0xe6e2d3,Cladding,8,false);
        m.Barrier(p.x,.98f,p.z,rad*1.79f,2,rad*1.79f);
        m.Shade(p.x,.099f,p.z,4.6f,3.74f,.45f);
        if(gold)m.Shade(p.x,.109f,p.z,1.57f,1.62f,.83f);
        silhouettes??=m.Child("Canopy",Vector3.zero);
        var top=Core(.718f);
        float spread=(pine?.136f:gold?.332f:.254f)*h;
        silhouettes.Quad(p-Vector3.right*rad,p+Vector3.right*rad,top+Vector3.right*.09f,top-Vector3.right*.09f,0x584138);
        for(int n=0;n<3;n++){
            var u=V(Cos(n*2.09f),.116f,Sin(n*2.09f))*spread;
            var v=axis*.353f+V(.16f,0,.12f);
            silhouettes.Quad(top-u,top-v,top+u,top+v,n==1?dark:light,Crown,.54f,1);
        }
        int forks=gold?16:pine?13:10;
        for(int i=0;i<forks;i++){
            float a=i*2.4f+R(-.217f,.217f),t=.37f+.55f*i/forks+R(-.041f,.053f);
            if(gold)a+=(form-.5f)*3.72f;
            var dir=V(Sin(a),0,Cos(a));var side=V(-dir.z,0,dir.x);
            float reach=h*(pine?.18f:willow?.414f:gold?.427f:.307f);
            float len=reach*(pine?1.23f-t:1-Pow(t-.54f,2)*4.59f)*R(.68f,1.1f);
            if(gold && i<6) {
                dir=Vector3.Slerp(dir,Vector3.forward*Sign(At(0,657).z-p.z),.42f).normalized;
                len*=1.19f;
                side=V(-dir.z,0,dir.x);
            }
            var joint=Trim(Core(t)+dir*len*.57f);
            var root=Core(t-(pine?.021f:.14f));
            // Two tapering lengths with alternating elbows avoid ruler-straight spokes.
            var elbow=Trim(Vector3.Lerp(root,joint,.46f)+side*(Sin(a*3.71f)*len*.059f)+axis*(pine?0:.021f));
            float baseWidth=rad*(gold?.52f:.38f)*(1.23f-t*.78f);
            m.Tube(root,elbow,baseWidth,baseWidth*.73f,0x604638,Bark,4,false);
            m.Tube(elbow,joint,baseWidth*.76f,.031f,0x705142,Bark,4,false);
            for(int k=-1;k<=1;k+=2){
                var tip=Trim(joint+(dir*.397f+side*(.31f*k))*len+axis*(pine?-.058f:R(.05f,.147f)));
                m.Tube(joint,tip,.032f,.012f,0x74513a,Wood,3,false);
                float cap=h*(gold?.106f:pine?.078f:.118f);
                if(gold) {
                    var fork=Vector3.Lerp(joint,tip,.48f);
                    var shoot=Trim(elbow+dir*len*.18f+side*len*k*.115f+axis*.077f);
                    m.Tube(elbow,shoot,.032f,.009f,0x6b4a37,Bark,3,false);
                    var twig=dir*cap*.41f;
                    var tuft=(Vector3.up+side*k*.81f)*cap*.41f;
                    m.Quad(Trim(shoot-twig),Trim(shoot-tuft),Trim(shoot+twig),Trim(shoot+tuft),dark,Crown,.58f,.94f);
                    m.Tube(fork,Trim(fork+axis*.109f+side*(len*k*.182f)),.023f,.008f,0x72503c,Bark,3,false);
                }
                int leaves=gold?6:pine?3:4;
                for(int j=0;j<leaves;j++){
                    var b=tip+Random.insideUnitSphere*cap*.882f;
                    float size=R(.54f,1.061f)*cap;
                    if(gold)size*=.956f+.138f*Sin(i*3.27f+j*1.74f+p.x);
                    // Inner shoots bridge the open forks. Retain windows of sky at the tips.
                    if(j==1)b=Vector3.Lerp(b,joint,.55f);
                    if(j==2)b=Vector3.Lerp(b,elbow,.32f);
                    float turn=a+j*2.06f;
                    var u=V(Sin(turn),R(-.427f,.426f),Cos(turn))*size;
                    var v=V(Cos(turn),pine?.56f:R(.56f,1.421f),-Sin(turn))*size;
                    int dye=(j+i)%3==0&&t<.76f?dark:light;
                    if(gold && (j+i)%5==0)dye=t<.57f?0xcda438:0xffe164;
                    m.Quad(Trim(b-u),Trim(b-v),Trim(b+u),Trim(b+v),dye,Crown,.52f,1);
                    if(gold||fruit){
                        var sprig=b+u*.73f;
                        var width=side*(cap*.386f);
                        var stem=v*.44f+dir*.24f;
                        m.Quad(Trim(sprig-width),Trim(sprig-stem),Trim(sprig+width),Trim(sprig+stem),
                            gold?0xffdf58:0xe48236,Leaf,.68f,1);
                        if(fruit&&j==0)m.Tube(b,b+V(0,.083f,0),.077f,.07f,Scarlet,0,4);
                    }
                }
                if(!willow)continue;
                // Vertical curtains of fine leaves frame the lake without
                // blocking the walk along the stone bank.
                for(int j=0;j<9;j++){
                    var start=Trim(tip+Random.insideUnitSphere*.82f);
                    var end=Trim(start+dir*R(.34f,1.04f)-axis*R(.23f,.47f));
                    end.y=Max(end.y,1.06f);
                    var v=side*R(.034f,.095f);
                    m.Quad(start-v,start+v,end+v*.31f,end-v*.3f,j%3==0?light:dark,Reed,.38f,1);
                }
            }
        }
    }

    static void Tuft(Model m,Vector3 p,float h,bool bloom) {
        int leaf=Pick(0x766f29,0x849b32,0x427141,0x45653b);
        for(int j=0;j<6;j++){
            float angle=j*2.4f;
            var u=V(Sin(angle),0,Cos(angle))*h;
            var v=V(-u.z,0,u.x);
            var a=p+u*R(0,.39f);
            var b=a+V(0,h*R(.53f,1.18f),0)+u*.364f;
            m.Triangle(a-v*.107f,a+v*.086f,b,leaf,Reed,.21f);
            if(!bloom||j%2==0)continue;
            int c=Pick(0xffdd63,0xff8032,0xd83a21,0xb21d20);
            var head=u*.24f; var petal=v*.19f+Vector3.up*h*.129f;
            m.Quad(b-head,b-petal,b+head,b+petal,c,AutumnLeaf,.77f,1);
        }
    }

    static void FlowerBox(Model m,Vector3 p,float width,float depth) {
        m.Box(p.x,.176f,p.z,width,.328f,depth,0x8b817a,Cladding);
        m.Box(p.x,.329f,p.z,width+.116f,.117f,depth+.099f,Concrete);
        m.Box(p.x,.39f,p.z,width-.18f,.032f,depth-.18f,0x3d502c);
        for(int j=0;j<width*depth*6;j++)
            Tuft(m,p+V(R(-.46f,.46f)*width,.39f,R(-.37f,.37f)*depth),R(.26f,.513f),true);
        m.Shade(p.x,.039f,p.z,width+1,depth+.96f,.314f);
    }

    static void Boundary(Model site) {
        // A low wall and rough ranks of trees stop the distant, imagined
        // city blocks from growing directly out of the edge of the lawn.
        for(int j=0;j<4;j++) {
            int count=j%2==0?124:89;
            var m=site.Child("Edge of the grounds",j switch{
                0=>V(0,0,ExtentZ),1=>V(ExtentX,0,0),2=>V(0,0,-ExtentZ),_=>V(-ExtentX,0,0)
            },90*j);
            m.Box(0,.394f,0,count*10,.78f,.42f,0x834132,Masonry);
            m.Box(0,.816f,0,count*10,.11f,.51f,Concrete);
            m.Box(0,1.689f,0,count*10,.064f,.065f,Steel);
            for(int n=0;n<count;n++){
                float x=10*n-count*5;
                m.Box(x,1.028f,0,.58f,2.056f,.58f,0x884037,Masonry);
                m.Box(x,2.071f,0,.72f,.143f,.729f,White);
                for(int k=1;k<22;k++){
                    float u=x+k*.45f;
                    m.Quad(V(u,.86f,0),V(u+.046f,.86f,0),V(u+.046f,1.83f,0),V(u,1.83f,0),Steel);
                }
                var p=V(x+R(1,6),0,R(1.22f,6.78f));
                float h=R(6.43f,15);
                m.Tube(p,p+Vector3.up*h*.77f,.204f,.078f,0x554c41,Bark,4,false);
                for(int k=0;k<7;k++){
                    var u=V(Cos(k*1.74f),.23f,Sin(k*1.74f))*h*.24f;
                    var v=V(0,.382f*h,0);
                    var q=p+v*1.73f+Random.insideUnitSphere*1.66f;
                    m.Quad(q-u,q-v,q+u,q+v,Pick(0x4d8263,0x204f48,0xac7033),Crown,.47f,1);
                }
            }
            m.Finish(false);
        }
    }

    void Plantings(Model site) {
        // The three crabapple walks follow the planting guide [T].
        var apples=site.Child("海棠",Vector3.zero);
        for(int i=0;i<6;i++){
            for(int k=-1;k<=1;k+=2)Tree(apples,At(749+k*69,129+i*19),R(4.9f,6.7f),false,false,true);
            Tree(apples,At(502+i*23,579),R(4.78f,6.6f),false,false,true);
        }
        for(int i=0;i<11;i++)Tree(apples,At(793+i*18,698),R(4.42f,6.2f),false,false,true);
        foreach(var q in new[]{At(684,229),At(819,228),At(843,698),At(556,580)}) {
            apples.Box(q.x,.62f,q.z,.094f,1.26f,.093f,Steel);
            apples.Box(q.x,1.21f,q.z,1.76f,.694f,.093f,0x1d5547);
            apples.Sign("校花    海棠",q.x,1.32f,q.z-.065f,.224f,White);
            apples.Sign("CRABAPPLE     [ T ]",q.x,1.087f,q.z-.065f,.091f,Amber);
        }
        FinishGrove(apples);
        var saved=Random.state;
        foreach(var b in places) {
            if(b.kind!="dorm"&&!b.annex)continue;
            var m=site.Child("Window boxes",Vector3.zero);
            var door=b.Origin-Vector3.forward*b.Depth/2;
            for(int k=-1;k<=1;k+=2) {
                var q=door+V(k*Min(6.32f,b.Width*.36f),0,-1.17f);
                if(b.Width<11||!Free(q,.74f))continue;
                FlowerBox(m,q,Min(3.93f,b.Width*.174f),.95f);
                if(b.annex)continue;
                if(b.Width>29) {
                    var hedge=door+V(k*10.46f,0,-2.06f);
                    for(int i=0;i<6;i++){
                        var p=hedge+V((i-2.5f)*.699f,0,0);
                        for(int j=0;j<6;j++){
                            var u=V(Cos(j*1.1f),0,Sin(j*1.1f))*.7f;
                            var v=Vector3.up*.741f;
                            var t=p+v*.918f+Random.insideUnitSphere*.231f;
                            m.Quad(t-u,t-v,t+u,t+v,Pick(0x447c43,0x356243,0x719733),Crown,.46f,1);
                        }
                    }
                }
            }
            Detail(m.Finish().GetComponent<MeshRenderer>(),88);
        }
        Random.state=saved;
        // Garden beds on either side of the squares leave their central
        // routes clear. Split the low grass by district for frustum culling.
        for(int k=-1;k<=1;k+=2){
            var m=site.Child("Chrysanthemums",Vector3.zero);
            var east=site.Child("Stadium beds",Vector3.zero);
            var court=site.Child("Library beds",Vector3.zero);
            var studio=site.Child("Studio beds",Vector3.zero);
            for(int j=0;j<5;j++){
                var p=At(674+k*37,1243+j*31);
                FlowerBox(m,p,2.94f,7.34f);
                FlowerBox(m,At(674+k*68,1243+j*31),2.27f,6.91f);
                var bed=At(1209+k*(35+j*18),1385);
                if(Free(bed,3))FlowerBox(east,bed,5.22f,2.61f);
            }
            for(int j=0;j<3;j++) {
                FlowerBox(court,At(677+k*38,985+j*24),2.19f,5.22f);
                var bed=At(1395+k*(22+j*17),951);
                if(Free(bed,3)&&KerbClear(bed,2.84f))FlowerBox(studio,bed,5.68f,1.86f);
            }
            foreach(var patch in new[]{m,east,court,studio})
                Detail(patch.Finish().GetComponent<MeshRenderer>(),101);
        }
        for(int i=0;i<6;i++)for(int j=0;j<5;j++){
            var m=site.Child("Autumn verges",Vector3.zero);
            for(int n=0;n<121;n++){
                float x=96+i*270+R(0,270),y=106+j*259+R(0,259);
                var p=At(x,y);
                if(!Free(p,2.65f)||Paved(p))continue;
                if(x>998&&x<1232&&y>351&&y<1162||x>=1226&&x<1340&&y>1090&&y<1162||
                   x>581&&x<776&&y>672||x>409&&x<890&&y>399&&y<506||
                   x>1062&&x<1356&&y>1300||x>1285&&x<1446&&y>899&&y<989)continue;
                bool clear=true;
                foreach(var road in roads)if(LaneEdge(road,p)<2.97f){clear=false;break;}
                if(!clear)continue;
                if(n%13==0)Tree(m,p,R(5.7f,10.91f),false);
                for(int r=0;r<6;r++)
                    Tuft(m,p+V(R(-1.16f,1.16f),0,R(-.94f,.94f)),R(.19f,.58f),n%5==0);
            }
            FinishGrove(m);
        }
    }

    void LakeGarden(Model m) {
        // Keep the western view free for the sun. Pools of reed and the
        // floating lights sit just inside the existing reflection plane.
        for(int i=0;i<132;i++){
            float t=i*PI/66;
            if(i>55&&i<77||i%24<8)continue;
            var radial=V(Sin(t),0,Cos(t));
            var p=Lake+radial*R(22.32f,23.57f);
            Tuft(m,p,R(.89f,1.37f),false);
            var stalk=p+V(.12f,R(.82f,1.36f),.16f);
            m.Beam(p,stalk,.018f,0x928342);
            m.Tube(stalk,stalk+Vector3.up*.273f,.044f,.027f,0x914625,0,4,false);
        }
        var floaters=festival.Child("Lake lanterns",Vector3.zero);
        for(int j=0;j<25;j++) {
            float t=j*2.4f;
            var p=Lake+V(Sin(t),0,Cos(t))*R(6.25f,22.11f);
            int color=j%4==0?0xff763c:0xffd374;
            floaters.Tube(p+Vector3.up*.09f,p+Vector3.up*.194f,.214f,.344f,0xa13122,0,6);
            floaters.Tube(p+Vector3.up*.197f,p+Vector3.up*.536f,.161f,.186f,color,Lit,6);
            floaters.Glow(p+Vector3.up*.34f,1.12f);
            for(int k=-1;k<=1;k+=2) {
                var a=p+V(.28f*k,.37f,0);
                floaters.Triangle(a,p+V(0,.163f,.291f),p+V(0,.161f,-.284f),0xe75131,Lit);
            }
        }
        floaters.Finish();
        // Imagined pavilion belongs to the festival treatment.
        m=festival.Child("Moon Lake pavilion",Vector3.zero);
        var q=Lake+V(0,0,26.1f);
        m.Box(q.x,.231f,q.z,8,.357f,4.32f,0x7e4230,Wood);
        for(int k=-1;k<=1;k+=2) {
            m.Box(q.x,3.13f,q.z+k*1.83f,8.73f,.211f,.262f,Vermilion);
            for(int j=-2;j<=2;j++)m.Box(q.x+j*1.89f,1.86f,q.z+k*1.83f,.162f,3.04f,.162f,Vermilion);
            for(int j=-1;j<=1;j+=2)Lantern(m,q.x+j*2.85f,2.61f,q.z+k*1.83f,.337f);
            for(int n=0;n<25;n++) {
                var a=q+V(-4.42f+n*.372f,3.26f,2.39f*k);
                m.Beam(a,a+V(0,1.04f,-2.39f*k),.377f,0x245353);
            }
        }
        m.Box(q.x,4.36f,q.z,9.62f,.241f,.281f,0x253e44);
        Clock(m,q.x,3.56f,q.z-2.429f,.611f);
        m.Finish(false);
    }
}
