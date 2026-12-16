using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

public partial class Walk {
    enum Phase { Entering, Choosing, Closing, Moving, Opening }
    Phase phase;
    int originFloor,destination;
    float rideClock,trip;
    Vector3 fromDoor;
    float fromYaw,fromPitch;
    string ElevatorLabel=>T("电梯","エレベーター","Elevator");
    bool AtElevator(Lot b) {
        if(b==null||!b.HasCar)return false;
        Vector3 p=b.AtDoors(walker.position);
        return Abs(p.x)<1.27f&&p.z>=-2.48f&&p.z<=2.21f;
    }
    void CallCar(Lot b) {
        if(b==null||!b.HasCar)return;
        int f=b.Floor(eye.transform.position.y);
        var lobby=b.CarPoint(b.Level(f)+.145f,-1.83f);
        if(!AtElevator(b)) {
            MoveTo(lobby,b.CarYaw,-4);
            hidden=false;tutorial=0;flash=.32f;FindNear();
            return;
        }
        campus.Cull(eye.transform.position);
        if(campus.now.car?.lot!=b)return;
        lift=b;originFloor=f;destination=f==0?1:0;
        fromDoor=walker.position;fromPitch=pitch;fromYaw=yaw;
        drag=false;stick=Vector2.zero;lookFinger=moveFinger=-1;
        page=ScreenMode.Car;hidden=false;tutorial=0;
        phase=Phase.Entering;rideClock=0;
        body.enabled=false;
    }
    void LeaveCar() {
        var b=lift;
        var pos=b.CarPoint(b.Level(originFloor)+.124f,1.54f);
        MoveTo(pos,b.CarYaw+180,1);
        page=ScreenMode.Walk;hidden=false;
        FindNear();
    }
    void SendCar() {
        if(phase!=Phase.Choosing)return;
        if(destination==originFloor){LeaveCar();return;}
        phase=Phase.Closing;rideClock=0;
        trip=1.39f+Abs(lift.Level(destination)-lift.Level(originFloor))*.076f;
        audioGuide.DoorSlide();
    }
    // Body motion is scripted only from boarding to the end of a ride.
    // The car and eye share a continuous elevation, including tall lobbies.
    void RideUpdate(float dt,bool back,bool confirm) {
        var car=campus.now.car;
        float y=lift.Level(originFloor),end=lift.Level(destination);
        rideClock+=dt;
        float t=rideClock;
        if(phase==Phase.Entering) {
            float gap=MoveTowards(car.open,1,dt*2.8f);
            car.Place(y,originFloor,gap);
            float step=SmoothStep(0,1,InverseLerp(.28f,1.06f,t));
            var start=lift.AtDoors(fromDoor);
            float forward=Lerp(start.z,1.54f,step);
            walker.position=lift.CarPoint(y+.124f,forward)+Quaternion.Euler(0,lift.CarYaw,0)*Vector3.right*
                start.x*(1-SmoothStep(0,1,t/.33f));
            yaw=LerpAngle(fromYaw,lift.CarYaw,Clamp01(t/.33f))+180*SmoothStep(0,1,InverseLerp(.73f,1.38f,t));
            pitch=Lerp(fromPitch,1,Clamp01(t*2.5f));
            eye.fieldOfView=Lerp(64,76,step);
            if(t>=1.38f){phase=Phase.Choosing;rideClock=0;}
        }else if(phase==Phase.Choosing) {
            if(back||Input.GetKeyDown(KeyCode.K))LeaveCar();
            else if(confirm)SendCar();
            else if(Input.GetKeyDown(KeyCode.UpArrow)||Input.GetKeyDown(KeyCode.RightArrow))destination=(destination+1)%lift.n;
            else if(Input.GetKeyDown(KeyCode.DownArrow)||Input.GetKeyDown(KeyCode.LeftArrow))destination=(destination+lift.n-1)%lift.n;
            else if(Input.GetKeyDown(KeyCode.Home))destination=0;
            else if(Input.GetKeyDown(KeyCode.End))destination=lift.n-1;
        }else if(phase==Phase.Closing) {
            car.Place(y,originFloor,Clamp01(1-t/.61f));
            if(t>=.61f){phase=Phase.Moving;rideClock=0;}
        }else if(phase==Phase.Moving) {
            float altitude=SmoothStep(y,end,t/trip);
            walker.position=lift.CarPoint(altitude+.124f,1.54f);
            car.Place(altitude,lift.Floor(altitude+.53f),0);
            if(t>=trip) {
                phase=Phase.Opening;rideClock=0;originFloor=destination;
                campus.Cull(walker.position+Vector3.up*1.61f);
                audioGuide.Arrive();
            }
        }else {
            car.Place(y,originFloor,Clamp01((t-.235f)/.66f));
            if(t>.97f)LeaveCar();
        }
        bob=0;Look();
    }
    void CarPanel() {
        if(phase!=Phase.Choosing) {
            float a=lift.Floor(walker.position.y+.4f);
            string status=phase==Phase.Entering?T("进入电梯","乗車中","Boarding"):
                phase==Phase.Opening?T("到达","到着","Arrived"):
                (destination>originFloor?"↑   ":"↓   ")+(destination+1)+" F";
            Box(cx-137,33,274,65,Alpha(Ink,.94f));
            Frame(cx-132,38,264,55,Gold);
            Text(cx-124,34,104,61,(a+1).ToString("00")+" F",26,Gold,true,Mid);
            Text(cx-29,34,148,61,status,20,Cream,true,Mid);
            return;
        }
        float cut=67*(5-(lift.n+2)/3);
        float x=width-431,y=cy-330+cut/2;
        Shadow(x,y,387,660-cut);Stock(x,y,387,660-cut,Pine);
        Frame(x+8,y+8,371,644-cut,Gold);
        Text(x+23,y+17,341,50,ElevatorLabel+"    /    "+(originFloor+1)+" F",22,Gold,true,Mid);
        Text(x+24,y+66,339,52,T(lift.main.name,lift.main.jp,lift.main.en)+(lift.Wing?" · "+Zone(lift):""),18,Cream,true,Mid,true);
        Line(x+27,y+125,333,Gold);
        y-=cut;
        for(int i=0;i<lift.n;i++) {
            float l=x+31+(i%3)*111,r=y+416-67*(i/3);
            bool pick=destination==i;
            Box(l,r,102,56,pick?Vermilion:Hover(l,r,102,56)?Sea:Ink);
            Frame(l,r,102,56,i==originFloor?Gold:Sea);
            Text(l,r,102,55,(i+1)+" F",22,i==originFloor?Gold:Cream,true,Mid);
            if(Hit(l,r,102,56))destination=i;
        }
        Text(x+21,y+480,345,59,Use(lift,destination),20,Cream,true,Mid,true);
        if(Button(x+26,y+543,335,53,T("前往","移動","Go to")+"   "+(destination+1)+" F     E",true,19))SendCar();
        if(Word(x+29,y+599,329,T("离开电梯","降りる","Leave elevator"),Cream,18))LeaveCar();
    }
}
