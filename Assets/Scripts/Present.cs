using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using static Model;

// Each diagram point is shared with the illustrated inset in Tools/present.cjs.
// This is a walking scale, not a claim about a surveyed distance.
[System.Serializable] public class Footprint {
    public float x,y,w,d;
    public Vector3 Origin=>Present.At(x,y);
    public float Width=>w*Present.Unit;
    public float Depth=>d*Present.Unit;
}
[System.Serializable] public sealed partial class Lot : Footprint {
    public string kind,name,jp,en;
    public int n;
    public Footprint[] wings;
    public float Clear=>kind switch {
        "library"=>6.75f, "arena"=>15, "business"=>13.6f, "theatre" or "swim" or "court"=>8.4f, _=>4.35f
    };
    public float Edge(Vector3 p) {
        var r=p-Origin;
        float u=Abs(r.x)*2/Width,v=Abs(r.z)*2/Depth;
        return kind=="arena"?(1-Sqrt(u*u+v*v))*Depth*.5f:Min((1-u)*Width,(1-v)*Depth)*.5f;
    }
}
[System.Serializable] public sealed class Lane {
    public float x,y,a,b,w;
    public Vector3 Start=>Present.At(x,y);
    public Vector3 End=>Present.At(a,b);
}
[System.Serializable] public sealed partial class Present {
    public const float Unit=.4f;
    const int White=0xece9da,Stone=0xacaeaa,Steel=0x354451,Jade=0x248990,Scarlet=0xbc3936,
        Amber=0xffd889,Ice=0xc2f6ff,Screen=0x276891,Concrete=0xccc9c4,Patio=0xc5b8a6,Facade=29,Mirror=30;
    public Lot[] lots;
    public Lane[] roads;
    public Lot[] aux;
    public Lot[] places {get;private set;}
    readonly List<Lot> sections=new();
    public static Vector3 At(float x,float y)=>V((x-1000)*Unit,0,(765-y)*Unit);
    public static readonly Vector3 Lake=At(1468,1054);
    public static readonly Vector3[] Boards={At(686,1261),At(717,934),At(808,640),At(565,382),
        At(766,237),At(1375,926),At(1502,1086),At(1217,1389)};
    readonly List<GameObject> rooms=new();
    // Detail is switched on the same cadence as indoor streaming. Keep
    // colliders live and use a few canopy silhouettes beyond walking range.
    readonly List<(Bounds bounds,Renderer detail,Renderer distant,float radius)> scenery=new();
    void Detail(Renderer near,float range,Renderer far=null) {
        if(!near)return;
        scenery.Add((near.bounds,near,far,range*range));
    }
    public GameObject root {get;private set;}
    public Lot RoomAt(Vector3 p,float margin=0) {
        foreach(var lot in sections)if(p.y<lot.Roof+.3f&&lot.Edge(p)>0)return lot;
        if(margin>0)foreach(var lot in places)if(lot.Edge(p)>-margin)return lot;
        return null;
    }
    public void Cull(Vector3 p) {
        Stream(p);
        foreach(var patch in scenery) {
            bool near=patch.bounds.SqrDistance(p)<patch.radius;
            if(patch.detail.enabled!=near)patch.detail.enabled=near;
            if(patch.distant && patch.distant.enabled==near)patch.distant.enabled=!near;
        }
        for(int i=0;i<places.Length;i++) {
            bool open=places[i].Edge(p)>-24;
            if(open!=rooms[i].activeSelf)rooms[i].SetActive(open);
        }
    }
    public bool Paved(Vector3 p) {
        p.y=0;
        foreach(var road in roads)if(LaneEdge(road,p)<1.38f)return true;
        foreach(var path in walks)if(path.Contains(new Vector2(p.x,p.z)))return true;
        return (p-Lake).magnitude<18;
    }
    public void Build(Model parent) {
        var old=Random.state;Random.InitState(202410);
        var site=parent.Child("Pingleyuan • 2020s",Vector3.zero);
        root=site.root;
        var m=site.Child("Autumn campus",Vector3.zero);
        m.Box(0,-.22f,0,855,.44f,610,0x809758,Dirt);
        for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j++)
            m.Barrier(i*284,-.22f,j*203,284,.44f,203);
        for(int k=-1;k<=1;k+=2) {
            for(int j=-1;j<=1;j+=2){
                m.Barrier(388*k,4,140*j,1,8,280);
                m.Barrier(197*j,4,280*k,394,8,1);
            }
            for(int j=0;j<43;j++) {
                float height=R(19,69),a=-415+20*j;
                m.Box(a,height/2,k*R(292,333),R(13,23),height,19,0xc4bdb6,Facade);
                m.Box(k*R(399,430),height/2,a,22,height,R(13,21),0xc5c3c1,Facade);
            }
        }
        void Plaza(float x,float y,float w,float d,int dye) {
            var p=At(x,y);
            walks.Add(new Rect(p.x-w*Unit/2,p.z-d*Unit/2,w*Unit,d*Unit));
            m.Box(p.x,.01f,p.z,w*Unit,.014f,d*Unit,dye,Granite);
        }
        Plaza(673,1333,183,266,Patio);
        Plaza(674,999,190,104,Concrete);
        Plaza(676,712,139,61,Concrete);
        Plaza(754,451,128,100,Patio);
        Plaza(1375,941,123,56,Patio);
        Plaza(751,240,117,28,Concrete);
        Plaza(1208,1390,288,151,Concrete);
        Plaza(521,455,268,98,Concrete);
        Plaza(979,87,133,54,Patio);
        Plaza(734,635,25,7,Concrete);
        Streets(site);
        interior=site;
        places=new Lot[lots.Length+aux.Length];
        lots.CopyTo(places,0);aux.CopyTo(places,lots.Length);
        foreach(var lot in places)sections.Add(lot);
        for(int i=0;i<places.Length;i++) {
            var lot=places[i];
            lot.main=lot;lot.index=i;lot.annex=i>=lots.Length;
            lot.parts.Add(lot);
            var building=site.Child(lot.name,lot.Origin);
            var room=building.Child(lot.name+" · interior",Vector3.zero);
            if(lot.kind=="arena")Arena(building,room,lot);
            else Shell(building,room,lot);
            if(!lot.annex)foreach(var area in lot.wings) {
                var wing=new Lot{x=area.x,y=area.y,w=area.w,d=area.d,main=lot,
                    index=i,part=lot.parts.Count,kind=lot.kind,n=lot.kind=="tower"?7:lot.n};
                lot.parts.Add(wing);sections.Add(wing);
                var outside=site.Child(lot.name+" "+wing.part,wing.Origin);
                float h=wing.Roof;
                outside.Box(0,h/2,0,wing.Width-.08f,h,wing.Depth-.08f,Wall(lot),Facade);
                outside.Box(0,h,0,wing.Width+.17f,.25f,wing.Depth+.17f,Stone);
                Elevation(outside,wing);
                wing.skin=outside.Finish();
                // Perimeter walls keep the court closed while the wing is unloaded.
                for(int k=-1;k<=1;k+=2) {
                    building.Barrier((wing.Origin-lot.Origin).x+k*(wing.Width/2-.08f),h/2,(wing.Origin-lot.Origin).z,.14f,h,wing.Depth);
                    building.Barrier((wing.Origin-lot.Origin).x,h/2,(wing.Origin-lot.Origin).z+k*(wing.Depth/2-.08f),wing.Width,h,.14f);
                }
            }
            rooms.Add(room.Finish());building.Finish();
        }
        m.root.layer=Garden.WaterLayer; // Omit the underside of the terrain in the reflection.
        m.Finish(false);
        Doorsteps(site);
        GlazeEntrances(site);
        festival=site.Child("Dreamcore",Vector3.zero);
        Landscape(site);Sports(site);FurnishGrounds(site);Boundary(site);
        foreach(var label in root.GetComponentsInChildren<TextMesh>())
            Detail(label.GetComponent<Renderer>(),label.characterSize>.18f?170:69);
        Random.state=old;
    }
}
