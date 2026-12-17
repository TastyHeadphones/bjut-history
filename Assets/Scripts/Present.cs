using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using static Model;

// The illustrated plan and the site use the same north-up grid. Its nominal
// scale comes from fitting the track, plazas and street junctions to imagery.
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
    public string doors="S";
    public bool Round=>kind=="arena"||index==6;
    public bool Tower=>!Wing&&kind=="tower";
    public float Cornice=>Tower?Level(n-1):Roof;
    public bool Third=>index==21;
    public float Typical=>Third?4.43f:kind=="library"?4.45f:kind=="tower"?4:
        kind=="class"||kind=="lab"||kind=="humanities"||kind=="studio"?3.83f:3.46f;
    public float Clear=>kind switch {
        "library"=>5.5f, "tower"=>5.8f, "arena"=>15, "class" when Third=>5.62f, "business"=>13.6f, "theatre" or "swim" or "court"=>8.4f, _=>4.35f
    };
    public float Edge(Vector3 p) {
        var r=p-Origin;
        float u=Abs(r.x)*2/Width,v=Abs(r.z)*2/Depth;
        return Round?(1-Sqrt(u*u+v*v))*Depth*.5f:Min((1-u)*Width,(1-v)*Depth)*.5f;
    }
}
[System.Serializable] public sealed class Lane {
    public float x,y,a,b,w;
    public Vector3 Start=>Present.At(x,y);
    public Vector3 End=>Present.At(a,b);
}
[System.Serializable] public sealed partial class Present {
    public const float Unit=.64f,MapScale=.34f/Unit;
    public const float ExtentX=970*Unit,ExtentZ=700*Unit;
    const int White=0xece9da,Stone=0xacaeaa,Steel=0x354451,Jade=0x248990,Scarlet=0xbc3936,
        Amber=0xffd889,Ice=0xc2f6ff,Screen=0x276891,Concrete=0xccc9c4,Patio=0xc5b8a6,Facade=29,Mirror=30;
    public Lot[] lots;
    public Lane[] roads;
    public Lot[] aux;
    public Lot[] places {get;private set;}
    readonly List<Lot> sections=new();
    public static Vector3 At(float x,float y)=>V((x-1000)*Unit,0,(765-y)*Unit);
    public static readonly Vector3 Lake=At(1461,1067);
    public static readonly Vector3[] Boards={At(695,1324),At(720,995),At(798,636),At(580,381),
        At(766,249),At(1380,953),At(1502,1086),At(1235,1416)};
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
        foreach(var lot in sections)if(p.y<lot.Roof+.3f&&(lot.Edge(p)>0||lot.OnDeck(p)))return lot;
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
        return (p-Lake).magnitude<28;
    }
    public void Build(Model parent) {
        var old=Random.state;Random.InitState(202410);
        var site=parent.Child("Pingleyuan • 2020s",Vector3.zero);
        root=site.root;
        var m=site.Child("Autumn campus",Vector3.zero);
        m.Box(0,-.22f,0,2*ExtentX+88,.44f,2*ExtentZ+88,0x809758,Dirt);
        // Keep every collision triangle under PhysX's 500 m edge limit,
        // including the surface diagonals and both long perimeter walls.
        float tileX=ExtentX/2,tileZ=ExtentZ/2;
        for(int i=-3;i<=3;i+=2)for(int j=-3;j<=3;j+=2)
            m.Barrier(i*tileX/2,-.22f,j*tileZ/2,tileX,.44f,tileZ);
        for(int k=-1;k<=1;k+=2) {
            for(int j=-3;j<=3;j+=2){
                m.Barrier(ExtentX*k,4,tileZ*j/2,1,8,tileZ);
                m.Barrier(tileX*j/2,4,ExtentZ*k,tileX,8,1);
            }
            for(int j=0;j<59;j++) {
                float height=R(19,69),a=-665+23*j;
                m.Box(a,height/2,k*R(466,528),R(13,23),height,19,0xc4bdb6,Facade);
                m.Box(k*R(633,686),height/2,a,22,height,R(13,21),0xc5c3c1,Facade);
            }
        }
        void Plaza(float x,float y,float w,float d,int dye) {
            var p=At(x,y);
            walks.Add(new Rect(p.x-w*Unit/2,p.z-d*Unit/2,w*Unit,d*Unit));
            m.Box(p.x,.01f,p.z,w*Unit,.014f,d*Unit,dye,Granite);
        }
        Plaza(674,1019,128,90,Concrete);
        Plaza(673,729,104,54,Concrete);
        Plaza(740,449,110,96,Patio);
        Plaza(1395,960,102,41,Patio);
        Plaza(749,252,110,21,Concrete);
        Plaza(1209,1389,182,62,Concrete);
        Plaza(1363,1350,118,131,Concrete);
        Plaza(982,97,84,37,Patio);
        Plaza(529,1024,124,77,Concrete);
        Plaza(676,1360,74,106,Patio);
        Plaza(676,1431,72,65,Concrete);
        Plaza(903,1409,142,29,Patio);
        Plaza(905,1299,128,18,Patio);
        Streets(site);
        Rixin(site);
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
            if(lot.Round)Arena(building,room,lot);
            else Shell(building,room,lot);
            if(!lot.annex)foreach(var area in lot.wings) {
                var wing=new Lot{x=area.x,y=area.y,w=area.w,d=area.d,main=lot,
                    index=i,part=lot.parts.Count,kind=lot.kind,n=lot.kind=="tower"?7:lot.n};
                lot.parts.Add(wing);sections.Add(wing);
                var outside=site.Child(lot.name+" "+wing.part,wing.Origin);
                float h=wing.Roof;
                outside.Box(0,0,0,wing.Width,.12f,wing.Depth,Stone);
                outside.Box(0,h,0,wing.Width+.17f,.25f,wing.Depth+.17f,Stone);
                Outside(outside,wing);
                outside.Finish();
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
