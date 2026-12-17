using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

public sealed partial class Present {
    // Rooms repeat along a daylit gallery. Keep each doorway and its central
    // aisle clear, including in the narrower end bays of the residence halls.
    static void Upper(Model m,Lot b,int f) {
        float x=b.X,z=b.Z,front=3.11f-z,left=b.LeftRoom,right=b.RightRoom;
        int ink=Hue(b,f);
        bool beds=b.kind=="dorm"||b.kind=="hotel";
        if(b.kind=="library"){Reading(m,b,f,left,front);return;}
        if(b.kind=="tower"&&f==b.n-1){
            var lesson=m.Child("Last lesson",Vector3.zero,90);
            LastLesson(lesson,b,left,front);lesson.Finish();return;
        }
        int count=b.Bays;
        float span=b.BayWidth,back=z-.43f;
        for(int j=0;j<count;j++) {
            float c=b.RoomCentre(j);
            bool laundry=b.kind=="dorm"&&j==count-1&&f%2==1;
            if(j>0||b.Stairs&&z>5.6f) {
                m.Block(c-span/2,1.69f,(front+back)/2,.158f,3.21f,back-front,0xf6e4c9);
                m.Box(c-span/2,.64f,(front+back)/2,.205f,1.12f,back-front,0xa1c4af);
                m.Box(c-span/2,1.27f,(front+back)/2,.213f,.06f,back-front,ink);
            }
            if(b.Typical>3.5f)m.Box(c,(3.28f+b.Typical)/2,front,span,b.Typical-3.26f,.17f,White);
            Portal(m,c,front,span,ink,((f+1)*100+j+1).ToString(),laundry?"洗衣房":null);
            if(j%2==0)Poster(m,c+span*.31f,front-.131f,j+f);
            if(span>6.8f&&j%2==0)Fern(m,c-span*.415f,front-.73f);
            float edge=span*.5f-.27f;
            if(laundry) {
                var machines=m.Child("Laundry",V(c-edge+.67f,0,back-1.66f),90);
                Washers(machines,0,0,true);machines.Finish();
                Drying(m,c+1.16f,front+2.4f);
                continue;
            }
            if(beds) {
                for(int k=-1;k<=1;k+=2) {
                    float u=c+k*(edge-.62f);
                    int cloth=Pick(0x336f91,0xdd916f,0x458b74,0x885976);
                    Bed(m,u,back-1.69f,k,cloth,b.kind=="dorm");
                    if(back-front>7)Bed(m,u,front+3.78f,k,Pick(Teal,Screen,Vermilion),b.kind=="dorm");
                    m.Block(u,.99f,front+.69f,.974f,1.88f,.786f,0xbb9169,Wood);
                    m.Box(u,.978f,front+.276f,.015f,1.779f,.03f,Ink);
                    for(int l=-1;l<=1;l+=2)m.Box(u+l*.081f,1.1f,front+.25f,.022f,.183f,.066f,Steel);
                    m.Box(u,2.131f,front+.68f,.729f,.37f,.48f,cloth);
                }
                m.Box(c,.09f,back-1.34f,1.53f,.016f,1.26f,ClothMat(f),Check);
                if(j%2==0&&!b.Reverse)Drying(m,c,back-.42f);
                if(j%3==1)Fern(m,c+.91f,back-.49f);
                continue;
            }
            if(b.kind=="studio") {
                for(float u=front+2.41f;u<back-1.01f;u+=3.54f)for(int k=-1;k<=1;k+=2)
                    Easel(m,c+k*edge*.6f,u,j+f+(k+1)/2);
                Sculpture(m,c,back-.89f,ink);
                continue;
            }
            if(b.kind=="theatre"||b.kind=="court"||b.kind=="swim") {
                for(int k=-1;k<=1;k+=2) {
                    for(float r=front+2;r<back-1;r+=2.16f) {
                        float u=c+k*edge*.71f;
                        m.Block(u,.352f,r,1.32f,.526f,.53f,Teal);
                        m.Box(u,.781f,r+.24f,1.31f,.62f,.114f,Screen);
                        m.Box(u,.647f,r,1.3f,.136f,.53f,Screen);
                    }
                }
                Display(m,c,back-.5f,4.55f,b.kind=="theatre"?"礼 堂":"16 : 10",false);
                continue;
            }
            bool lunch=b.kind=="dining", lab=b.kind=="lab"||b.kind=="shop";
            if(lunch)Stall(m,c,back-1.14f,j+f,ink);
            else if(b.kind=="class"||b.kind=="tower"||b.kind=="humanities"||lab)
                Display(m,c,back-.56f,Min(span*.77f,6.26f),lab?"实 验 室":j%2==0?"北 京 工 业 大 学":"自 习 室",j%2==0);
            else {
                Clock(m,c,2.33f,back-.31f,.414f);
                if(b.kind=="clinic")Washers(m,c,back-.85f,false);
                else Stacks(m,c,back-.57f);
            }
            for(float r=front+2.18f;r<back-(lunch?2.1f:1.34f);r+=lunch?3.33f:2.48f) {
                for(int k=-1;k<=1;k+=2) {
                    float a=c+k*Min(edge-1.12f,2.29f);
                    if(lab&&f%2==1)Instrument(m,a,r);
                    else Desk(m,a,r,lunch?1:lab?2:b.kind=="class"?0:3);
                }
            }
            if(b.kind=="class"||b.kind=="dining")Lantern(m,c,2.59f,back-1.52f,.271f);
        }
        if(b.kind=="dining"||b.kind=="studio"||b.kind=="humanities")
            for(float u=left+1.82f;u<right-1;u+=3.5f)Lantern(m,u,2.51f,front-1.13f,.25f);
    }
    static int ClothMat(int f)=>f%2==1?0xb06854:0x317f78;
    static void Portal(Model m,float c,float z,float span,int ink,string id,string label) {
        float gap=Min(1.06f,span*.162f);
        for(int k=-1;k<=1;k+=2) {
            float w=span*.5f-gap,x=c+k*(span*.5f+gap)*.5f;
            m.Block(x,1.22f,z,w,2.34f,.16f,0xf5e2bf);
            m.Box(x,.703f,z,w,1.253f,.176f,0x8fbea8,Tile);
            m.Box(x,1.323f,z,w,.066f,.213f,ink);
            m.Box(x,.18f,z,w,.193f,.221f,Ink);
            m.Box(x,2.758f,z,w,.771f,.055f,0xb7dfcc,Glass);
            m.Box(x,2.792f,z,.062f,.834f,.138f,ink);
            m.Box(c+k*gap,1.67f,z,.131f,3.25f,.28f,ink);
        }
        m.Box(c,2.39f,z,span,.147f,.239f,ink);
        m.Box(c,2.888f,z,2*gap,.91f,.184f,0xeee2c5);
        m.Box(c,3.177f,z,span,.249f,.208f,ink);
        m.Box(c,2.775f,z-.13f,1.38f,.452f,.084f,ink);
        m.Sign(label??id,c,2.782f,z-.183f,.283f,Paper);
        m.Box(c,.091f,z,2*gap,.028f,.217f,0xe2bb73,Enamel);
        m.Box(c-gap+.073f,1.25f,z+.706f,.115f,2.33f,1.43f,0x975339,Wood);
        m.Box(c-gap+.147f,1.68f,z+.735f,.044f,.886f,1.12f,0x8fcabc,Glass);
        m.Box(c-gap+.203f,1.097f,z+1.126f,.138f,.065f,.218f,Amber,Enamel);
    }
    static void Bed(Model m,float x,float z,int k,int cloth,bool loft) {
        float y=loft?1.83f:.51f;
        m.Block(x,y,z,.998f,.166f,2.07f,Steel);
        m.Box(x,y+.124f,z,.901f,.119f,2,White);
        m.Box(x,y+.241f,z-.188f,.904f,.137f,1.518f,cloth,Check);
        m.Box(x,y+.267f,z+.725f,.726f,.188f,.39f,Paper,Linen);
        for(int side=-1;side<=1;side+=2)for(int end=-1;end<=1;end+=2)
            m.Box(x+side*.466f,(y+.45f)/2,z+end*.984f,.057f,y+.45f,.056f,Steel);
        if(loft) {
            m.Box(x-k*.48f,y+.445f,z+.169f,.061f,.057f,1.68f,Steel);
            for(int i=-1;i<=3;i++)m.Box(x-k*.482f,y+.278f,z+.35f*i,.039f,.356f,.043f,White);
            for(int j=-1;j<=1;j+=2)m.Box(x+j*.19f,.98f,z-1.042f,.044f,1.88f,.038f,Steel);
            for(int j=1;j<=6;j++)m.Box(x,j*.288f,z-1.049f,.41f,.041f,.068f,Steel);
            m.Block(x,.82f,z+.31f,.92f,.083f,1.25f,0xc89565,Wood);
            m.Box(x+.33f*k,1.377f,z+.29f,.21f,1.023f,1.341f,0x976349,Wood);
            m.Box(x-k*.39f,.453f,z+.233f,.387f,.089f,.41f,Teal);
            m.Box(x-k*.39f,.266f,z+.233f,.081f,.369f,.086f,Steel);
            m.Box(x,1.212f,z+.87f,.862f,.062f,.369f,Paper);
            for(int j=0;j<6;j++)m.Box(x-k*.35f+k*j*.082f,1.405f,z+.85f,.074f,R(.271f,.339f),.215f,Pick(White,Teal,Scarlet,Screen,Amber));
            m.Box(x-k*.14f,.882f,z+.23f,.339f,.046f,.58f,Paper);
            m.Box(x+.172f*k,1.1f,z+.3f,.041f,.413f,.578f,Steel);
            m.Box(x+.145f*k,1.1f,z+.3f,.019f,.374f,.526f,Ice,Lit);
            Bottle(m,x-k*.192f,.86f,z-.157f,cloth);
        }
        m.Shade(x,.086f,z,1.86f,3.22f);
    }
    static void Bottle(Model m,float x,float y,float z,int colour) {
        m.Tube(V(x,y,z),V(x,y+.247f,z),.061f,.059f,colour,Enamel,10);
        m.Tube(V(x,y+.244f,z),V(x,y+.29f,z),.062f,.057f,White,Enamel,10);
    }
    static void Drying(Model m,float x,float z) {
        m.Box(x,2.711f,z,2.53f,.039f,.048f,Steel);
        for(int j=-1;j<=1;j++) {
            float a=x+j*.624f;
            int c=Pick(White,0xd0cfb0,0xec996c,0x588da8);
            m.Beam(V(a,2.716f,z),V(a-.233f,2.503f,z),.025f,Ink);
            m.Beam(V(a,2.716f,z),V(a+.233f,2.503f,z),.025f,Ink);
            m.Box(a,2.163f,z,.467f,.71f,.052f,c,Linen);
            m.Box(a,2.4f,z,.65f,.224f,.052f,c,Linen);
            m.Box(a,1.87f,z-.031f,.46f,.061f,.012f,White);
        }
    }
}
