using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

public sealed partial class Present
{
    readonly System.Collections.Generic.List<Rect> walks=new();
    readonly System.Collections.Generic.List<Rect> approaches=new();

    bool DoorPath(Vector3 p,float pad) {
        foreach(var strip in approaches)if(p.x>strip.xMin-pad&&p.x<strip.xMax+pad&&
            p.z>strip.yMin-pad&&p.z<strip.yMax+pad)return true;
        return false;
    }

    // Fill the walk from each threshold to the street or shared court.
    // These patches also drive footstep sounds and the planting exclusion.
    void Doorsteps(Model site) {
        var m=site.Child("Entrance walks",Vector3.zero);
        foreach(var b in places)foreach(char entry in b.Entrances) {
            int face=Lot.Face(entry);
            var door=b.Door(face);
            door.y=0;
            float width=Min((face<2?b.Width:b.Depth)*.65f,b.annex?4.4f:b.Raised(face)?24:6.88f);
            float span=b.Approach(face)+1.02f;
            var dir=Lot.Into(face);
            for(;span<33;span+=.37f) {
                var q=door-dir*span;
                if(RoomAt(q)!=null||(q-Lake).magnitude<27)break;
                if(Paved(q)){span+=.71f;break;}
            }
            var mid=door-dir*span*.5f;
            var size=face<2?new Vector2(width,span):new Vector2(span,width);
            var path=new Rect(new Vector2(mid.x,mid.z)-size/2,size);
            approaches.Add(path);
            walks.Add(path);
            m.Box(mid.x,.007f,mid.z,size.x,.01f,size.y,0xbcb2a4,Granite);
            if(span>5.4f)for(int k=-1;k<=1;k+=2) {
                var side=Vector3.Cross(Vector3.up,dir)*k;
                m.Beam(door+side*(width/2-.12f)+V(0,.012f,0),
                    door+side*(width/2-.12f)-dir*span+V(0,.012f,0),.094f,0x626665,0,.008f);
                for(float z=b.Raised(face)?20:4;z<span-1;z+=6){
                    var p=door+side*(width/2+.29f)-dir*z;
                    if(!Free(p,.47f))continue;
                    m.Box(p.x,.285f,p.z,.194f,.56f,.194f,Steel);
                    m.Box(p.x,.61f,p.z,.164f,.184f,.164f,Amber,Lit);
                    m.Box(p.x,.73f,p.z,.221f,.059f,.221f,Steel);
                    m.Glow(p+Vector3.up*.61f,.756f);
                }
            }
        }
        m.Finish(false);
    }

    static float LaneEdge(Lane lane,Vector3 p) {
        Vector3 u=lane.End-lane.Start,r=p-lane.Start;
        r.y=0;
        return (r-u*Clamp01(Vector3.Dot(u,r)/u.sqrMagnitude)).magnitude-lane.w*Unit*.5f;
    }

    // Split each road at its intersections. Emit markings only on unbroken
    // stretches, keeping the crosswalk and kerb ramps on the same datum.
    void Streets(Model site) {
        int number=0;
        foreach(var road in roads) {
            var axis=road.End-road.Start;
            var dir=axis.normalized;
            float length=axis.magnitude,w=road.w*Unit,r=w*.5f;
            bool main=road.w>=11,bikes=road.w>=22&&road.w<32;
            bool boulevard=road.w>=32;
            var m=site.Child("Lane "+(++number),road.Start,Atan2(dir.x,dir.z)*Rad2Deg);
            // Asphalt continues across junctions even when a smaller footpath
            // was listed after it. Both layers remain below the white markings.
            float y=(main?.028f:.014f)+.000049f*number;
            m.Box(0,y,length/2,w,.012f,length+w*.25f,main?0x56595b:0xb7aa94,main?Asphalt:Granite);
            if(boulevard) {
                for(int k=-1;k<=1;k+=2) {
                    for(int lane=1;lane<4;lane++)for(float z=0;z<length-4;z+=10)
                        m.Box(k*lane*w/8,.054f,z+2,.12f,.01f,4,White);
                    m.Box(k*.16f,.054f,length*.5f,.1f,.01f,length,0xe9b960);
                }
            }
            float left=0;
            for(float z=0;z<length+.4f;z+=.4f) {
                bool cut=z>=length;
                if(!cut)foreach(var other in roads) {
                    if(road==other)continue;
                    if(LaneEdge(other,road.Start+dir*z)<1.25f){cut=true;break;}
                }
                if(!cut)continue;
                float right=Min(length,z-.2f);
                if(right-left>1.3f)Stretch(m,left,right,r,main,bikes,boulevard);
                left=z+.2f;
            }
            m.Finish(false);
        }
    }

    static void Stretch(Model m,float a,float b,float r,bool main,bool bikes,bool boulevard) {
        float mid=(a+b)/2,span=b-a;
        void Stripe(float x,float z,float w,float d,int dye=0xf4e7c7,float y=.046f,int mat=0) {
            m.Quad(V(x-w/2,y,z-d/2),V(x-w/2,y,z+d/2),V(x+w/2,y,z+d/2),V(x+w/2,y,z-d/2),dye,mat);
        }
        if(!main){
            for(int k=-1;k<=1;k+=2)Stripe(k*(r-.26f),mid,.16f,span,0x70665c);
            return;
        }
        bool crossing=span>19;
        float start=a+(crossing?3.75f:0),end=b-(span>52?3.75f:0);
        void Zebra(float z,int sign) {
            int stripes=FloorToInt((2*r-.38f)/.68f);
            for(int j=0;j<stripes;j++)
                Stripe((j-(stripes-1)*.5f)*.68f,z,.394f,2.06f,0xf8edda);
            Stripe(-sign*r*.48f,z+sign*1.82f,r*.91f,.258f);
        }
        if(crossing)Zebra(a+1.41f,1);
        if(span>52)Zebra(b-1.41f,-1);
        if(!boulevard&&!bikes&&r>4.5f)for(float z=start;z<end-.55f;z+=5.4f)Stripe(0,z+1.06f,.116f,Min(2.18f,end-z),0xffbc47);
        for(int k=-1;k<=1;k+=2) {
            m.Box(k*(r+.065f),.051f,mid,.255f,.11f,span,0xafafa6,Cladding);
            m.Box(k*(r+.802f),.036f,mid,1.33f,.067f,span,0xaba198,Granite);
            Stripe(k*(r+.94f),mid,.309f,span-.32f,0xdcae54,.074f,Tactile);
            Stripe(k*(r-.24f),(start+end)*.5f,.098f,end-start);
            if(bikes){
                float x=k*(r-1.03f);
                Stripe(x,(start+end)*.5f,1.36f,end-start,0x775858,.043f,Asphalt);
                Stripe(k*(r-1.78f),(start+end)*.5f,.094f,end-start);
                for(float z=start+6;z<end-2;z+=26)BikePaint(m,x,z,k);
            }
            for(float z=start+3;z<end-1;z+=16.7f) {
                float x=k*(r-.36f);
                Stripe(x,z,.529f,.92f,0x353733,.05f);
                for(int j=-4;j<=4;j++)Stripe(x,z+j*.094f,.424f,.042f,0x80796a,.056f);
            }
        }
        for(float z=start+10;z<end-2;z+=32) {
            var q=V(-1.96f,.05f,z);
            m.Tube(q,q+Vector3.up*.006f,.391f,.391f,0x343432,0,16);
            m.Tube(q,q+Vector3.up*.011f,.346f,.346f,0x685948,0,16);
            for(int j=-3;j<=3;j++)Stripe(q.x,z+.073f*j,.52f-.016f*j*j,.021f,0x463a33,.065f);
        }
    }

    static void BikePaint(Model m,float x,float z,int k) {
        Vector3 Q(float u,float v)=>V(x+u*k,.053f,z+v*k);
        void Paint(Vector3 a,Vector3 b) {
            var n=Vector3.Cross(b-a,Vector3.up).normalized*.031f;
            m.Quad(a-n,a+n,b+n,b-n,White);
        }
        for(int side=-1;side<=1;side+=2) {
            Vector3 Wheel(float t)=>Q(-.113f+.202f*Cos(t),side*.46f+.202f*Sin(t));
            for(int j=0;j<12;j++)Paint(Wheel(j*PI/6),Wheel((j+1)*PI/6));
            Paint(Q(-.113f,.46f*side),Q(.203f,.238f*side));
            Paint(Q(.203f,.238f*side),Q(-.113f,0));
            Paint(Q(0,1.49f),Q(side*.225f,1.14f));
        }
        Paint(Q(-.113f,-.46f),Q(-.113f,0));
        Paint(Q(.203f,-.238f),Q(.203f,.238f));
        Paint(Q(.292f,-.356f),Q(.292f,-.121f));
        Paint(Q(0,.92f),Q(0,1.49f));
    }
}
