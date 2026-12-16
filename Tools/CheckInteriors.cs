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
int floors=0,cars=0,rides=0,aisles=0,stairs=0,decks=0,broad=0;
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
            if(b.Wing||f>0&&b.kind!="arena"&&b.kind!="library"&&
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
return new {floors,cars,rides,aisles,stairs,decks,broad};
