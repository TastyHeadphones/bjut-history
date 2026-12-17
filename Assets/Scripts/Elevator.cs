using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

// The same transform drives the opening through the slabs, the jambs, the
// moving car and the player's route. Local +Z goes into the car.
public sealed partial class Lot {
    public bool HasCar=>n>1;
    public float CarX=>Wing?X-2.76f:Round?4.6f:kind=="library"?X-5.86f:Turn?5.88f-X:X-1.97f;
    public float CarZ=>Wing?0:Round?-Z*(kind=="arena"?.833f:.788f):3.11f-Z;
    public float CarYaw=>Bearing+(Wing?90:0);
    public Rect Well=>Wing?new Rect(CarX,CarZ-1.36f,2.29f,2.72f):
        new Rect(CarX-1.36f,CarZ,2.72f,2.29f);
    public Vector3 CarPoint(float y,float into)=>World(CarX+(Wing?into:0),y,CarZ+(Wing?0:into));
    public Vector3 AtDoors(Vector3 p)=>Quaternion.Euler(0,-CarYaw,0)*(p-CarPoint(0,0));
    public bool ServiceSpace(float x,float z,float pad) {
        if(!HasCar)return false;
        var p=AtDoors(Origin+V(x,0,z));
        return Abs(p.x)<1.52f+pad && p.z> -2.25f-pad && p.z<2.46f+pad;
    }
}
public sealed partial class Present {
    public sealed class Elevator {
        public readonly Lot lot;
        readonly GameObject shaft;
        readonly Transform cab;
        readonly Transform[] leaves;
        readonly Transform[] inner=new Transform[2];
        readonly TextMesh display;
        int shown=-1;
        public float open { get; private set; }
        const int nickel=0xc2c4bc, bronze=0x8d7251, lintel=0x455456;

        public Elevator(Model parent,Lot b,int at) {
            lot=b;
            var bank=parent.Child(b.main.name+" · 电梯",b.CarPoint(0,0),b.CarYaw);
            shaft=bank.root;
            leaves=new Transform[b.n*2];
            float roof=b.Roof;
            for(int k=-1;k<=1;k+=2) {
                bank.Block(k*1.356f,roof/2,1.15f,.158f,roof,2.42f,Stone);
                bank.Block(k*1.049f,roof/2,0,.616f,roof,.203f,Concrete);
                bank.Box(k*.765f,roof/2,-.114f,.083f,roof,.136f,bronze,Enamel);
            }
            bank.Block(0,roof/2,2.293f,2.71f,roof,.154f,Stone);
            for(int f=0;f<b.n;f++) {
                float y=b.Level(f),h=b.Level(f+1)-y;
                bank.Block(0,y+(h+2.3f)*.5f,0,1.51f,h-2.3f,.201f,Concrete);
                bank.Box(0,y+2.345f,-.124f,1.526f,.08f,.113f,bronze,Enamel);
                bank.Box(0,y+2.618f,-.141f,1.54f,.394f,.104f,Ink);
                bank.Sign("电 梯    /    "+(f+1)+" F",0,y+2.62f,-.204f,.224f,Paper);
                bank.Box(1.071f,y+1.202f,-.143f,.224f,.527f,.075f,Steel,Enamel);
                bank.Box(1.071f,y+1.354f,-.184f,.144f,.056f,.023f,Amber,Lit);
                bank.Tube(V(1.071f,y+1.126f,-.182f),V(1.071f,y+1.126f,-.211f),.064f,.064f,Ice,Lit,12);
                bank.Box(-1.073f,y+1.584f,-.133f,.397f,.597f,.088f,Teal);
                bank.Sign((f+1).ToString("00"),-1.073f,y+1.584f,-.188f,.271f,Paper);
                bank.Box(0,y+.079f,-.055f,1.69f,.025f,.26f,lintel);
                for(int k=0;k<2;k++) {
                    float s=k*2-1;
                    var door=bank.Child("Landing "+(f+1),V(s*.377f,y,0));
                    door.Block(0,1.186f,0,.752f,2.239f,.058f,nickel,Enamel);
                    door.Box(-s*.369f,1.186f,0,.014f,2.24f,.064f,lintel);
                    door.Box(s*.244f,1.18f,0,.018f,2.207f,.065f,bronze);
                    door.Box(0,.214f,0,.73f,.151f,.069f,lintel);
                    leaves[f*2+k]=door.Finish().transform;
                }
            }
            bank.Finish();
            var m=bank.Child("Car",Vector3.up*b.Level(at));
            m.Block(0,.004f,1.123f,2.53f,.142f,2.275f,0x6e7874,Tile);
            m.Box(0,.083f,1.09f,2.042f,.012f,1.79f,0xb5aa93,Tile);
            m.Box(0,2.674f,1.12f,2.53f,.16f,2.211f,lintel);
            m.Box(0,2.582f,1.089f,1.8f,.065f,1.644f,0xfff5d6,Lit);
            m.Box(0,1.333f,2.137f,2.56f,2.57f,.139f,0x956f49,Wood);
            m.Box(0,1.563f,2.054f,1.748f,1.287f,.063f,Ink);
            m.Sign("北 京 工 业 大 学",0,1.771f,2.01f,.196f,Paper);
            m.Sign("平 乐 园",0,1.413f,2.01f,.166f,Amber);
            for(int k=-1;k<=1;k+=2) {
                // The inside doors travel with the cab. The closed landing
                // doors and floor edges pass behind them during the ride.
                var leaf=m.Child("Cabin door",Vector3.zero);
                leaf.Box(0,1.188f,0,.755f,2.24f,.042f,nickel,Enamel);
                leaf.Box(-k*.369f,1.188f,.022f,.017f,2.24f,.012f,lintel);
                leaf.Box(k*.266f,1.188f,.022f,.025f,2.24f,.012f,bronze,Enamel);
                leaf.Box(0,.174f,.023f,.749f,.155f,.012f,lintel);
                inner[(k+1)/2]=leaf.Finish().transform;
                m.Box(k*1.226f,1.33f,1.143f,.093f,2.6f,2.11f,nickel,Enamel);
                for(int i=0;i<4;i++)m.Box(k*1.172f,1.323f,.278f+i*.539f,.022f,2.58f,.028f,bronze);
                m.Beam(V(k*1.087f,.924f,.47f),V(k*1.087f,.924f,1.956f),.058f,Paper,Enamel);
                m.Box(k*.993f,1.34f,.137f,.476f,2.55f,.127f,lintel,Enamel);
                m.Box(k*1.082f,1.36f,.223f,.021f,2.37f,.044f,Amber,Lit);
                m.Box(k*.836f,1.37f,.235f,.019f,2.37f,.046f,nickel);
            }
            m.Box(0,2.446f,.145f,1.61f,.315f,.135f,Ink);
            m.Sign("01 F",0,2.438f,.229f,.215f,Amber,180);
            display=m.root.transform.GetChild(m.root.transform.childCount-1).GetComponent<TextMesh>();
            for(int k=0;k<b.n;k++) {
                var p=V(-.91f+(k%2-.5f)*.119f,1.032f+k/2*.124f,.219f);
                m.Tube(p,p+V(0,0,.045f),.049f,.049f,nickel,Enamel,12);
                m.Sign((k+1).ToString(),p.x,p.y,p.z+.052f,.058f,Ink,180);
            }
            cab=m.Finish().transform;
            Place(b.Level(at),at,0);
        }
        public void Dispose()=>Release(shaft);
        public void Place(float y,int f,float opening) {
            void Doors(int stop,float gap) {
                float off=.377f+.713f*SmoothStep(0,1,gap);
                leaves[stop*2].localPosition=V(-off,lot.Level(stop),0);
                leaves[stop*2+1].localPosition=V(off,lot.Level(stop),0);
                // Run inside the 100.5 mm return of the landing lintel.
                inner[0].localPosition=V(-off,0,.128f);
                inner[1].localPosition=V(off,0,.128f);
            }
            bool changed=shown!=f;
            if(changed) {
                if(shown>=0)Doors(shown,0);
                display.text=(f+1).ToString("00")+" F";
                shown=f;
            }
            if(changed||open!=opening)Doors(f,opening);
            open=opening;
            cab.localPosition=Vector3.up*y;
        }
        public void Approach(Vector3 eye,float dt) {
            Vector3 q=lot.AtDoors(eye);
            int f=lot.Floor(q.y);
            bool near=Abs(q.x)<1.42f&&q.z>=-2.55f&&q.z<=2.29f;
            float target=near?1:0;
            if(f==shown&&open==target)return;
            Place(lot.Level(f),f,MoveTowards(open,target,dt*2.24f));
        }
    }
    public Elevator car {get;private set;}
}
