// Run with Pingleyuan in Play mode via unity command script eval --file.
// Outside Assets so the traversal and reflection never ship with the game.
using System.Reflection;
using static Model;

var walk=Object.FindAnyObjectByType<Walk>();
if(!Application.isPlaying||walk==null)throw new Exception("Start Play mode in Pingleyuan.");
var flags=BindingFlags.Instance|BindingFlags.NonPublic;
object Invoke(string method,params object[] args)=>typeof(Walk).GetMethod(method,flags).Invoke(walk,args);
var destination=typeof(Walk).GetField("destination",flags);
var body=(CharacterController)typeof(Walk).GetField("body",flags).GetValue(walk);
var campus=walk.GetComponent<Campus>();
int initial=PlayerPrefs.GetInt("period",0);
int floors=0,cars=0,rides=0,aisles=0,stairs=0,decks=0,broad=0,doors=0,stops=0,segment=0;
var issues=new List<string>();
string area="";
void Check(bool ok,string test) {
    if(!ok)issues.Add(area+" "+test);
}
void Spawn(Vector3 p) {
    body.enabled=false;
    body.transform.position=p;
    body.enabled=true;
    campus.Cull(p+Vector3.up*1.61f);
    Physics.SyncTransforms();
    body.Move(Vector3.down*.15f);
}
Vector3 Step(Vector3 delta) {
    int n=Mathf.CeilToInt(delta.magnitude/.097f);
    for(int i=0;i<n;i++)body.Move(delta/n-Vector3.up*.0835f);
    return body.transform.position;
}
void Tick(float dt)=>Invoke("RideUpdate",dt,false,false);
try {
    Invoke("SelectEra",2,true);
    var plan=campus.now;
    // Check a clear strip along each route, including the junctions. The
    // capsule stays above paving so it picks up obstructions, not the ground.
    Physics.SyncTransforms();
    foreach(var road in plan.roads) {
        area="Street "+(++segment);
        float length=(road.End-road.Start).magnitude;
        for(float d=0;d<length;d+=.73f) {
            var p=Vector3.Lerp(road.Start,road.End,d/length);
            var hit=Physics.OverlapCapsule(p+V(0,.866f,0),p+V(0,1.53f,0),.73f)
                .FirstOrDefault(o=>o!=body);
            if(hit==null)continue;
            Check(false,"blocked at "+p+" by "+hit.transform.parent.name);
            break;
        }
    }
    foreach(int side in new[]{-1,1}) {
        area="South Gate "+side;
        var p=Present.At(676+side*14,1460)+V(0,.131f,0);
        Spawn(p);
        Check(Step(V(0,0,44)).z-p.z>43.8f,"walk through");
    }
    // Walk in from the directory arrival. The south stair goes all the way
    // from grade to the second floor, so switch the floor stream as we move.
    var paths=(List<Rect>)typeof(Present).GetField("approaches",flags).GetValue(plan);
    foreach(var b in plan.places)foreach(char entry in b.Entrances) {
        int face=Lot.Face(entry);
        var dir=Lot.Into(face);
        var entrance=b.Door(face);
        var p=entrance-dir*b.Approach(face);
        p.y=.128f;
        area=$"{b.index+1:D2} {entry}";
        // Check the full paved walk beyond the spawn point, up to the
        // last metre where a path can meet another wall or courtyard.
        float span=face<2?paths[doors].height:paths[doors].width;
        for(float d=b.Approach(face);d<span-.91f;d+=.36f) {
            var q2=entrance-dir*d;
            q2.y=0;
            if(!Physics.OverlapCapsule(q2+V(0,.59f,0),q2+V(0,1.54f,0),.449f).Any(v=>v!=body))continue;
            Check(false,"paved route "+d);
            break;
        }
        Invoke("MoveTo",p,Lot.Heading(face),0f);
        Physics.SyncTransforms();
        Check(plan.RoomAt(p+V(0,1.61f,0))==null,"approach inside");
        Check(!Physics.OverlapCapsule(p+V(0,.25f,0),p+V(0,1.518f,0),.224f).Any(v=>v!=body),"spawn");
        body.Move(Vector3.down*.21f);
        var run=dir*(b.Approach(face)+3.2f);
        int parts=Mathf.CeilToInt(run.magnitude);
        for(int i=0;i<parts;i++) {
            plan.Cull(Step(run/parts)+V(0,1.61f,0));
            Physics.SyncTransforms();
        }
        var q=body.transform.position;
        Check(plan.RoomAt(q+V(0,1.61f,0))==b&&Mathf.Abs(q.y-entrance.y)<.31f
            &&Vector3.Dot(q-entrance,dir)>2.15f,"walk in");
        Check((Step(-run)-p).magnitude<.46f,"walk out");
        doors++;
        Invoke("Title");
        await Task.Yield();
    }
    foreach(int i in Enumerable.Range(0,8)) {
        area="Notebook "+(i+1);
        Invoke("Travel",i);
        Physics.SyncTransforms();
        var p=body.transform.position;
        var room=plan.RoomAt(p+V(0,1.61f,0));
        Check((int)typeof(Walk).GetField("near",flags).GetValue(walk)==i,"crane");
        Check(i==1||i>=3&&i<=5?room?.index==i-(i>2?1:0):room==null,"wrong location");
        Check(!Physics.OverlapCapsule(p+V(0,.25f,0),p+V(0,1.518f,0),.224f).Any(v=>v!=body),"spawn");
        stops++;
    }
    Invoke("Title");
    foreach(var b in plan.places.SelectMany(l=>l.parts)) {
        var ahead=b.World(0,0,1)-b.Origin;
        var right=b.World(1,0,0)-b.Origin;
        if(b.HasCar)cars++;
        for(int f=0;f<b.n;f++) {
            area=$"{b.index+1:D2}.{b.part} / {f+1}F";
            float y=b.Level(f);
            var landing=b.Landing(f,out _);
            Spawn(landing);
            void Clear(Vector3 p,string what) {
                Check(plan.RoomAt(p+Vector3.up*1.61f)==b,what+" wrong volume");
                Check(!Physics.OverlapCapsule(p+V(0,.225f,0),p+V(0,1.523f,0),.222f)
                    .Any(hit=>hit!=body),what+" blocked");
                Check(Physics.Raycast(p+V(0,.24f,0),Vector3.down,.4f),what+" missing floor");
            }
            Clear(landing,"map arrival");
            floors++;
            if(!b.HasCar)continue;
            if(plan.car?.lot!=b){Check(false,"missing car");continue;}
            var lobby=b.CarPoint(y+.145f,-1.83f);
            // Walk the straight corridors. The tall halls have their own routes.
            if(b.Wing||f>0&&!b.Round&&b.kind!="library"&&
               !(b.kind=="business"&&f<4)&&!(b.kind=="tower"&&f==b.n-1)) {
                var delta=b.Local(lobby-landing);
                Step(right*delta.x);
                Check(Vector3.Distance(Step(ahead*delta.z),lobby)<.39f,"corridor");
                aisles++;
            }
            plan.car.Place(y,f,1);
            Physics.SyncTransforms();
            for(int i=0;i<=12;i++)Clear(b.CarPoint(y+.132f,-1.83f+i*.28f),"door "+i);

            // One trip departing every stop. The top stop returns to the ground.
            int dest=(f+1)%b.n;
            Invoke("MoveTo",lobby,b.CarYaw,0f);
            Invoke("CallCar",b);
            Tick(1.5f);
            destination.SetValue(walk,dest);
            Invoke("SendCar");
            Tick(.7f);
            Tick(.82f);
            Check(!body.enabled&&plan.car.open<.02f&&Mathf.Abs(body.transform.position.y-lobby.y)>.01f,"in transit");
            Tick(6f);
            Tick(1.2f);
            Physics.SyncTransforms();
            Check(body.enabled&&b.Floor(body.transform.position.y+1.61f)==dest&&plan.car.open>.985f,"arrival");
            var end=b.AtDoors(Step(body.transform.forward*3.37f));
            Check(end.z< -1.67f&&Mathf.Abs(end.y-b.Level(dest))<.19f,"exit");
            rides++;

            if(b.Stairs&&f>0) {
                foreach(int sign in new[]{1,-1}) {
                    int from=sign==1?f-1:f;
                    Spawn(b.World(b.CoreX-sign*.863f,b.Level(from)+.15f,b.Start-.81f));
                    Step(ahead*(b.Run+1.59f));
                    Step(right*(1.726f*sign));
                    var p=Step(-ahead*(b.Run+1.62f));
                    Check(Mathf.Abs(p.y-b.Level(from+sign))<.21f,sign==1?"stairs up":"stairs down");
                }
                stairs++;
            }
            if(b.Reverse&&f>0)for(int j=0;j<b.Bays;j++) {
                if(!b.HasDeck(j))continue;
                var room=b.World(b.RoomCentre(j),y+.17f,1.68f-b.Z);
                Spawn(room);
                var delta=ahead*(2*b.Z-1.1f);
                var eye=Step(delta)+Vector3.up*1.61f;
                Check(b.OnDeck(eye)&&plan.RoomAt(eye)==b,"balcony "+j);
                Check(Vector3.Distance(Step(-delta),room)<.36f,"balcony return "+j);
                decks++;
            }
            if(b.kind=="library"&&f==0) {
                Spawn(b.World(0,.16f,-6));
                Check(Mathf.Abs(Step(ahead*16.2f).y-b.Level(1))<.21f,"atrium ascent");
                Check(Mathf.Abs(Step(-ahead*16.2f).y)<.21f,"atrium descent");
                broad++;
            }
        }
        // Let Unity reclaim streamed meshes before loading the next building.
        Invoke("Title");
        await Task.Yield();
    }
} finally {
    Invoke("SelectEra",initial,true);
}
if(issues.Count>0)throw new Exception(issues.Count+" failures\n"+string.Join("\n",issues.Take(30)));
return new {segment,doors,stops,floors,cars,rides,aisles,stairs,decks,broad};
