using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

public sealed partial class Present
{
    static float AvenueY(float x)=>657+9*Clamp01((x-1197)/423);

    void Landscape(Model site) {
        // A reflected view of Moon Lake, with a narrow stone lip.
        var water=site.Child("Moon Lake",Lake);
        water.root.layer=Garden.WaterLayer;
        var garden=site.Child("Willows and poplars",Vector3.zero);
        Vector3 Edge(int i,float r)=>V(Sin(i*PI/36)*r,.082f,Cos(i*PI/36)*r);
        for(int i=0;i<72;i++) {
            water.Triangle(V(0,.082f,0),Edge(i,23.85f),Edge(i+1,23.85f),0x44918c,Water);
            var a=Edge(i,23.98f)+Lake;var b=Edge(i+1,23.98f)+Lake;
            garden.Beam(a,b,.36f,0xc5b9a7);
            garden.Beam(a+Vector3.up*.18f,b+Vector3.up*.18f,.143f,White);
            garden.Quad(Edge(i,24)+Lake,Edge(i+1,24)+Lake,Edge(i+1,27.3f)+Lake,Edge(i,27.3f)+Lake,0xb7a88b,Granite);
            if(i%5==0&&Abs(i-36)>6) {
                var q=Edge(i,29.3f)+Lake;
                Tree(garden,q,R(8.8f,12.5f),false,true);
                for(int j=-6;j<7;j++){
                    var p=Edge(i+j,23.25f)+Lake;
                    var r=V(.061f,0,.11f);
                    garden.Quad(p-r,p+r,p+r*.45f+Vector3.up*R(.29f,.73f),p+Vector3.up*.59f,0x487d56,Reed);
                }
            }
        }
        LakeGarden(garden);
        water.Finish(false);
        FinishGrove(garden);
        // The avenue is the brightest band of yellow in the modern view.
        for(int group=0;group<14;group++) {
            var m=site.Child("Ginkgo Avenue "+group,Vector3.zero);
            for(int j=0;j<6;j++) {
                float x=408+(group*6+j)*13.71f;
                if(Abs(x-670)<15||Abs(x-1020)<15||Abs(x-1181)<15)continue;
                foreach(int k in new[]{-1,1}) {
                    var p=At(x,AvenueY(x)+k*16.91f);
                    if(!TreeSite(p))continue;
                    Tree(m,p,R(10.98f,15.37f),true);
                    m.Box(p.x,.076f,p.z,1.37f,.036f,1.39f,0x47483c);
                    for(int t=-3;t<=3;t++)m.Box(p.x+.17f*t,.101f,p.z,.085f,.023f,1.24f,0x847459);
                    var bed=p+V(3.46f,0,-k*1.71f);
                    bool rack=k<0 && x>712 && x<747;
                    if(j%2==0 && !rack && KerbClear(bed,1.38f) && Free(bed,2.26f) && !DoorPath(bed,2.36f))FlowerBox(m,bed,4.3f,1.12f);
                    // Loose fans collect just inside the kerb and in the bike lane.
                    // Keep the established random sequence for the rest of the site.
                    var state=Random.state;
                    float drift=R(-1.8f,2.4f);
                    for(int n=0;n<48;n++){
                        float inset=R(.32f,1)*R(.24f,1)*4.27f;
                        float offset=n%4==0?R(-4,4):drift+R(-1.8f,1.8f);
                        var leaf=At(x,AvenueY(x)+k*11.5f)+V(offset,.057f,-k*inset);
                        Fan(m,leaf,R(.061f,.134f));
                    }
                    Random.state=state;
                    for(int n=0;n<97;n++){
                        float z=R(-1,1)*R(0,1)*5.91f;
                        var u=p+V(R(-4,4),Abs(z)<1.63f?.104f:.068f,z);
                        Fan(m,u,R(.057f,.143f));
                    }
                }
            }
            FinishGrove(m);
        }
        void Row(float x,float y,float x2,float y2,int count) {
            var m=site.Child("Tree walk",Vector3.zero);
            for(int i=0;i<count;i++)Tree(m,Vector3.Lerp(At(x,y),At(x2,y2),i/(count-1f)),R(7.02f,13.5f),false);
            FinishGrove(m);
        }
        Plantings(site);
        Row(476,277,922,277,32);Row(468,249,948,249,32);
        Row(471,391,905,391,32);Row(688,111,688,624,39);
        Row(1029,682,1029,1281,43);Row(1184,378,1184,637,17);
        Row(445,108,445,825,48);Row(475,128,475,820,44);
        Row(327,103,327,1408,92);Row(387,107,387,1413,92);
        Row(1214,383,1214,629,17);Row(1027,1417,1156,1417,9);Row(1279,1417,1456,1417,13);
        Row(931,109,452,109,33);Row(429,1073,1034,1073,44);
        Row(1360,1013,1413,1177,13);Row(1632,739,1632,980,19);
        Row(1661,981,1714,1053,8);Row(1569,1351,1650,1298,8);
        Row(1548,1460,1744,1152,27);
        for(int k=-1;k<=1;k+=2) {
            Row(674+k*86,1112,674+k*86,1410,23);
            Row(677+k*71,747,677+k*71,974,17);
            Row(677+k*88,710,677+k*88,1050,25);
            Row(674+k*43,1337,674+k*43,1413,7);
            Row(572,448+k*61,659,448+k*61,8);
            Row(687,657+k*31,1085,657+k*31,29);
        }
        // Canopy is concentrated in the small courts and the wooded eastern
        // strip. Jitter within cells avoids planting two trunks together.
        void Grove(float u,float v,int cols,int rows,float stride) {
            var m=site.Child("Garden canopy",Vector3.zero);
            for(int i=0;i<cols;i++)for(int j=0;j<rows;j++) {
                var p=At(u+(i+R(-.32f,.32f))*stride,v+(j+R(-.32f,.32f))*stride);
                if((p-Lake).magnitude<30||Paved(p))continue;
                Tree(m,p,R(6.25f,13.6f),false);
            }
            FinishGrove(m);
        }
        Grove(512,390,11,9,14);
        Grove(479,685,9,8,13);
        Grove(1719,721,9,12,14); Grove(1714,885,7,13,14);
        Grove(1379,1010,13,10,14);
        Grove(602,1343,4,6,13); Grove(703,1343,5,6,13);
        Grove(807,377,6,8,14);
    }
    void FurnishGrounds(Model site) {
        Evening(site);
        var m=site.Child("Four ten",Vector3.zero);
        void Gate(float x,float y,float yaw) {
            var g=site.Child("Gate",At(x,y),yaw);
            for(int k=-1;k<=1;k+=2) {
                g.Block(k*12.45f,1.18f,0,11,2.36f,1.54f,Stone,Masonry);
                g.Block(k*6.67f,1.99f,0,.98f,4,.98f,Steel);
                g.Box(k*12.45f,2.47f,0,11,.21f,1.78f,White);
                g.Sign("北京工业大学",k*12.45f,1.528f,-.79f,1.083f,0xce2e1a);
                g.Sign("BEIJING UNIVERSITY OF TECHNOLOGY",k*12.45f,.68f,-.796f,.224f,Steel);
                g.Box(k*12.45f,.187f,-.843f,11,.37f,.28f,0x554f4b);
                g.Box(k*6.67f,4.11f,0,1.21f,.259f,1.2f,White);
                g.Box(k*6.67f,3.77f,0,1.046f,.14f,1.04f,Amber,Lit);
                g.Box(k*5.96f,3.861f,0,1.78f,.098f,.063f,Steel);
                g.Box(k*5.72f,3.59f,0,.45f,.34f,.35f,Steel);
                g.Spill(k*5.29f,0,.68f);
                for(int j=-2;j<=2;j++){
                    float u=k*(12.45f+j*1.86f);
                    g.Box(u,.28f,-1.29f,.38f,.27f,.32f,Steel);
                    g.Box(u,.424f,-1.29f,.351f,.033f,.3f,Amber,Lit);
                    g.Glow(V(u,.53f,-1.29f),.862f);
                }
            }
            g.Finish();
        }
        Gate(983,99,180);Gate(399,451,90);
        Gate(1231,344,-90);Gate(1491,1433,-20);
        SouthGate(site);
        for(int i=0;i<Boards.Length;i++) {
            var p=Boards[i];
            m.Block(p.x,1.13f,p.z,2.28f,2.26f,.24f,Steel);
            m.Box(p.x,1.36f,p.z-.13f,2.09f,1.57f,.03f,0x135478,Lit);
            m.Spill(p.x,p.z-.56f,.37f);
            m.Sign("校园资讯    "+(i+1).ToString("00"),p.x,1.92f,p.z-.161f,.207f,White);
            m.Sign("16 : 10",p.x,1.41f,p.z-.161f,.44f,White);
            m.Sign("平乐园    2024",p.x,.853f,p.z-.161f,.165f,Ice);
        }
        for(int i=0;i<68;i++){
            var p=i<24?At(480+i*37,636):i<40?At(1032,692+42*(i-24)):i<56?At(454+(i-40)*40,1050):At(619+(i%2)*101,1214+(i-56)/2*30);
            if(!KerbClear(p,.45f)||!Free(p,1.1f)||DoorPath(p,.26f))continue;
            m.Tube(p,p+Vector3.up*5.69f,.114f,.06f,Steel);
            m.Box(p.x,5.73f,p.z-.76f,.32f,.146f,1.71f,Steel);
            m.Box(p.x,5.645f,p.z-1,.285f,.065f,1.08f,Ice,Lit);
            m.Glow(p+V(0,5.5f,-1),1.89f);
            m.Spill(p.x,p.z-1,.68f);
            if(i>=24&&i<56&&i%2==0)FestivalPole(m,p,0);
        }
        for(int i=0;i<15;i++) {
            var p=At(489+i*43,680);
            if(!KerbClear(p,1.5f)||!Free(p,1.72f)||DoorPath(p,1.43f))continue;
            m.Block(p.x,.311f,p.z,2.88f,.46f,.71f,0xab7042,Wood);
            m.Box(p.x,.805f,p.z-.33f,2.86f,.44f,.083f,0x895134,Wood);
        }
        for(int j=0;j<3;j++)for(int i=0;i<8;i++){
            var p=j==0?At(725+i*2.56f,635):j==1?At(621+i*2.72f,980):At(581+i*2.66f,370);
            if(!KerbClear(p,1.2f)||!Free(p,.89f)||DoorPath(p,1.21f))continue;
            Detail(Yard.Bicycle(m,p.x,p.z,60+R(-6,6),true),78);
        }
        var sign=At(790,642);
        m.Box(sign.x,1.73f,sign.z,.11f,3.46f,.11f,Steel);
        m.Box(sign.x,3.12f,sign.z,3.72f,.911f,.147f,Screen);
        m.Sign("银 杏 大 道",sign.x,3.21f,sign.z-.083f,.391f,White);
        m.Sign("G I N K G O    A V E",sign.x,2.89f,sign.z-.083f,.172f,White);
        m.Finish();
    }
}
