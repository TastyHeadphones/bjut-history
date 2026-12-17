using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

public partial class Walk
{
    Lot lift;
    int floor;
    ScreenMode returnTo;
    string Floors=>T("楼层   V","フロア   V","Floors   V");
    string Zone(Lot b)=>b.Wing?T("侧翼 ","別館 ","Wing ")+(char)('A'+b.part-1):
        b.annex?T("附属建筑","付属施設","Annex"):T("主楼","本館","Main building");
    string Use(Lot b,int i) {
        if(b.annex)return T(b.name,b.jp,b.en);
        if(b.Wing)return b.kind switch {
            "dorm"=>i%2==1?T("洗衣房","洗濯室","Laundry"):T("快递柜","宅配ロッカー","Parcel lockers"),
            "class" or "office"=>i%2==1?T("自习室","自習室","Study room"):T("书库","書庫","Stacks"),
            "hotel"=>T("茶室","茶室","Tea room"),"clinic"=>T("资料室","資料室","Records"),
            "tower"=>i%2==0?T("演播室","放送室","Sound studio"):T("自习室","自習室","Study room"),
            "dining"=>T("小吃","軽食","Snack bar"),
            _=>i%2==0?T("仪器室","機器室","Instruments"):T("机房","情報室","Computers")
        };
        if(b.Round&&i>0)return T("环形看台","観覧席","Viewing ring");
        if(i==0)return b.kind switch {
            "dining"=>T("食堂","食堂","Canteen"),
            "library"=>T("报告厅与多媒体","講堂・メディア","Hall / multimedia"),
            "arena" or "court"=>T("羽毛球场","コート","Badminton"),
            "business"=>T("中庭","吹き抜け","Atrium"),
            "class"=>T("教室","教室","Classroom"),
            "swim"=>T("泳池","プール","Pool"),
            "lab" or "studio"=>T("机房","情報室","Computers"),
            _=>T("入口大厅","玄関ホール","Entrance hall")
        };
        return b.kind switch {
            "library"=>i==4?T("开架阅览区","開架閲覧室","Open stacks"):i==1?T("社科与古籍","社会科学・古典籍","Social sciences"):i==2?
                T("科技与期刊","科学・雑誌","Science / journals"):T("外文与影音","洋書・視聴覚室","Books / media"),
            "tower" when i==b.n-1=>T("最后一课","最後の授業","The last lesson"),
            "dorm"=>i%2==1&&b.X>7.5f?T("宿舍与洗衣房","居室・洗濯室","Rooms / laundry"):T("学生宿舍","学生寮","Student rooms"),
            "hotel"=>T("客房","客室","Guest rooms"),
            "lab" or "shop"=>i%2==1?T("仪器室","機器室","Instruments"):T("机房","情報室","Computers"),
            "dining"=>T("餐厅","食堂","Dining room"),
            "business" when i<4=>T("中庭回廊","回廊","Atrium gallery"),
            "studio"=>T("画室","アトリエ","Painting studio"),
            "class" or "humanities" or "tower"=>T("教室与自习室","教室・自習室","Classrooms"),
            "court" or "theatre" or "swim"=>T("放映室","上映室","Screening room"),
            "clinic"=>T("候诊室","待合室","Waiting room"),
            _=>T("办公室","事務室","Offices")
        };
    }
    void OpenFloors(Lot b,int f=0) {
        if(b==null)return;
        lift=b;floor=f;returnTo=page;page=ScreenMode.Lift;
        typing=false;clearFocus=true;drag=false;
    }
    void ChangeWing(int delta){
        var parts=lift.main.parts;
        lift=parts[(lift.part+delta+parts.Count)%parts.Count];
        floor=Min(floor,lift.n-1);
    }
    void Ride(Lot b,int i) {
        var p=b.Landing(i,out float angle);
        MoveTo(p,angle,0);
        SetDirectory(false);
        page=ScreenMode.Walk;hidden=false;tutorial=0;flash=.78f;
        eye.fieldOfView=64;FindNear();
    }
    void LiftKeys(bool back,bool confirm) {
        if(back||Input.GetKeyDown(KeyCode.V))page=returnTo;
        else if(confirm)Ride(lift,floor);
        else if(Input.GetKeyDown(KeyCode.UpArrow))floor=(floor+1)%lift.n;
        else if(Input.GetKeyDown(KeyCode.DownArrow))floor=(floor+lift.n-1)%lift.n;
        else if(Input.GetKeyDown(KeyCode.LeftArrow))ChangeWing(-1);
        else if(Input.GetKeyDown(KeyCode.RightArrow))ChangeWing(1);
        else if(Input.GetKeyDown(KeyCode.Home))floor=0;
        else if(Input.GetKeyDown(KeyCode.End))floor=lift.n-1;
    }
    void InsideHUD() {
        Lot b=campus.now.RoomAt(eye.transform.position);
        if(b==null)return;
        int f=b.Floor(eye.transform.position.y);
        float x=width-390,y=94;
        Stock(x,y,364,59,Pine);Frame(x+4,y+4,356,51,Sea);
        Text(x+9,y,54,58,(f+1)+"F",21,Gold,true,Mid);
        Text(x+68,y,153,58,b.Wing?Zone(b):Use(b,f),16,Cream,false,Left,true);
        if(Button(x+226,y+3,134,52,Floors,true,18))OpenFloors(b,f);
        if(b.HasCar&&!AtElevator(b)&&Button(x+136,y+65,228,50,ElevatorLabel+"   K",false,17))CallCar(b);
    }
    void LiftSheet() {
        Dim(.61f);
        float x=cx-503,y=cy-321;
        var b=lift.main;
        Shadow(x,y,1006,642);
        Stock(x,y,1006,642,Cream);
        Frame(x+7,y+7,992,628,Sea);
        Stock(x+15,y+15,344,612,Pine);
        Frame(x+24,y+24,326,594,Gold);
        Art("Clock",x+46,y+45,68,68);
        Text(x+132,y+50,208,57,T("平 乐 园","平 楽 園","Pingleyuan")+"   2024",19,Gold,true);
        Line(x+46,y+134,282,Gold);
        Text(x+44,y+135,286,139,(floor+1).ToString("00")+" F",83,Cream,true,Mid);
        Text(x+39,y+267,296,58,Use(lift,floor),22,Gold,true,Mid,true);
        Text(x+46,y+339,278,159,b.annex?
            T("校园图标出了轮廓。名称、用途与室内陈设均为想象。","構内図の輪郭を参考にした、架空の名称と用途、内装です。","The plan shows the outline. Its name, purpose and furnishings are imagined."):
            b.kind=="library"?T("一至四层参考馆方布局。中庭与五层参考设计说明。电梯与路线为推想。","1〜4階は図書館の案内、吹き抜けと5階は設計資料を参考にしました。動線は創作です。","Levels 1–4 follow the library plans. The atrium and 5F draw on the design account. Lift routes are imagined."):
            T("校园图仅作方位参考。层数、房间与路线为游戏设计。","構内図は位置の参考です。階数、部屋、動線は創作です。","The campus plan guides the footprints. Floor counts, rooms and routes are imagined."),18,Cream,false,Left,true);
        Line(x+46,y+517,282,Gold);
        Text(x+46,y+544,125,43,T("出处","資料","Sources"),16,Gold,true);
        Stock(x+186,y+543,142,45,Paper);
        Footnotes(x+191,y+544,b.kind=="library"?"WY":b.kind=="arena"?"RZ":b.kind=="dorm"?"QX":"QR");
        float l=x+389;
        Text(l,y+26,452,63,T(b.name,b.jp,b.en),26,Ink,true,Left,true);
        if(Word(l+473,y+35,117,T("返回   ×","戻る   ×","Back   ×"),Ink))page=returnTo;
        Line(l,y+99,582,Sea,2);
        Text(l+65,y+107,450,52,Zone(lift)+"    /    "+lift.n+" F",20,Sea,true,Mid);
        if(b.parts.Count>1) {
            if(Button(l,y+110,64,44,"←",false,22))ChangeWing(-1);
            if(Button(l+518,y+110,64,44,"→",false,22))ChangeWing(1);
        }
        int rows=Min(7,lift.n);
        for(int j=0;j<lift.n;j++) {
            int row=j%7;
            float a=l+j/7*297,r=y+170+(rows-1-row)*50,w=lift.n>7?285:582;
            bool selectedFloor=floor==j;
            if(selectedFloor||Hover(a,r,w,47))Stock(a,r,w,47,selectedFloor?Vermilion:Buff);
            Line(a,r+48,w,Alpha(Sea,.45f));
            Text(a+13,r,58,47,(j+1).ToString("00")+" F",17,selectedFloor?Cream:Vermilion,true);
            Text(a+83,r,w-89,47,Use(lift,j),17,selectedFloor?Cream:Ink,true,Left,true);
            if(Hit(a,r,w,47))floor=j;
        }
        if(rows<6) {
            Art("Flight",l+239,y+339+rows*20,98,63,Alpha(Sea,.46f));
            Line(l+148,y+411+rows*20,281,Alpha(Sea,.36f));
        }
        Text(l,y+545,302,60,b.parts.Count>1?T("↑ ↓  楼层    ← →  楼翼","↑ ↓  階    ← →  棟","↑ ↓   Floors     ← →   Wings"):
            T("↑ ↓   选择楼层","↑ ↓   階を選択","↑ ↓   Select a floor"),16,Muted);
        if(Button(l+305,y+545,278,60,T("前往   E","移動   E","Go to floor   E"),true))Ride(lift,floor);
    }
}
