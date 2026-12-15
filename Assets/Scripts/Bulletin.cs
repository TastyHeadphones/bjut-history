using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

public partial class Walk
{
    // The four physical boards carry local themes. The 1961 supplement
    // can also be opened by the two eastern dormitories.
    static readonly int[] Article={0,5, 1,2, 3,4, 6,7, 8,9};
    int spread;
    int ClosestBoard(out float distance) {
        int closest=0;
        var pos=walker.position;pos.y=0;
        distance=float.MaxValue;
        if(modern) {
            for(int j=0;j<Present.Boards.Length;j++){
                float dist=Vector3.Distance(pos,Present.Boards[j]);
                if(dist<distance){closest=j/2;distance=dist;}
            }
            return closest;
        }
        for(int i=0;i<Courts.Boards.Length+(year?1:0);i++) {
            float d=Vector3.Distance(pos,i<Courts.Boards.Length?Courts.Boards[i]:V(94,0,44));
            if(d<distance){closest=i;distance=d;}
        }
        return closest;
    }
    void OpenBoard() {
        spread=ClosestBoard(out _);
        page=ScreenMode.Board;drag=false;
    }
    void TurnBoard(int direction) {
        int count=year?5:4;
        spread=(spread+count+direction)%count;
    }
    string Topic()=>modern?spread switch {
        0=>T("广场与书架","広場と書架","Plaza and library"),
        1=>T("银杏树下","銀杏の下で","Under the ginkgos"),
        2=>T("午后的校园","午後の学内","After lunch"),
        _=>T("湖边的回声","湖畔の残響","Echoes by the lake")
    }:spread switch {
        0=>T("新生报到","新入生の到着","New arrivals"),
        1=>T("宿舍生活","寮生活","Dormitory life"),
        2=>T("井与食堂","井戸と食堂","Well and dining hall"),
        3=>T("教学楼里","教室の中","In the classroom"),
        _=>T("翌年增刊","翌年の増刊","1961 supplement")
    };
    void Bulletin() {
        Dim(.66f);
        float x=cx-586,y=cy-361;
        Shadow(x-14,y-14,1200,750);
        Stock(x-14,y-14,1200,750,Dye(0x844426));
        Frame(x-8,y-8,1188,738,Dye(0xca8753),3);
        Stock(x,y,1172,722,Ink);
        CornerFrame(x+17,y+17,1138,688,Cream);
        Art("Gazette",x+45,y+27,250,71,Cream);
        Text(x+337,y+35,510,55,Topic(),30,Gold,true,Mid);
        Art("Star",x+341,y+50,25,25,Gold);Art("Star",x+810,y+50,25,25,Gold);
        Text(x+874,y+42,123,42,T("校 园","学内掲示","Bulletin"),18,Cream,true,Right);
        Rule(x+1014,y+49,30,Alpha(Cream,.58f));
        if(Word(x+1023,y+43,112,T("关闭   ×","閉じる  ×","Close  ×"),Cream,18))Close();
        for(int side=0;side<2;side++){
            int id=modern?2*spread+side:Article[2*spread+side];
            var e=Entries[id];
            float a=x+49+side*552,b=y+117;
            Shadow(a,b,522,492);
            Stock(a,b,522,492,side==0?Cream:Paper);
            Line(a+23,b+23,476,Vermilion,2);Line(a+23,b+28,476,Vermilion);
            for(int j=0;j<2;j++){
                float pin=a+46+430*j;
                Dot(pin+2,b+19,9,Alpha(Pine,.46f));Dot(pin,b+17,8,Vermilion);Dot(pin-2,b+15,2,Gold);
            }
            Text(a+20,b+36,482,54,e.name[lang],27,Ink,true,Mid);
            Art("Plate"+(id+(modern?10:0)),a+136,b+94,250,162);
            Frame(a+132,b+90,258,170,Sea);
            for(int j=0;j<2;j++){
                float col=a+25+j*384;
                Art(j==0?"Fold":"Star",col+31,b+161,25,22,Vermilion);
                for(int k=0;k<4;k++)Line(col+5+k*7,b+141-k*7,79-14*k,Alpha(Sea,.62f));
                for(int k=0;k<4;k++)Line(col+5+k*7,b+203+k*7,79-14*k,Alpha(Sea,.62f));
            }
            Text(a+30,b+274,462,147,e.text[lang],18,Ink,false,TextAnchor.UpperLeft,true);
            Line(a+28,b+426,466,Alpha(Sea,.57f));
            Text(a+30,b+436,245,39,T("史料出处","参考資料","Sources"),17,Vermilion,true);
            Footnotes(a+496-e.refs.Length*68,b+434,e.refs);
        }
        if(Word(x+57,y+635,225,T("←  上一期","←  前の号","←  Previous issue"),Cream,19))TurnBoard(-1);
        Banner(cx-238,y+641,476,T("第  ","第  ","Issue   ")+Number(spread)+(year?"    /    05":"    /    04"),Gold);
        if(Word(x+890,y+635,225,T("下一期  →","次の号  →","Next issue  →"),Cream,19))TurnBoard(1);
    }
    void NextBroadcast() {
        page=ScreenMode.Walk;hidden=false;audioGuide.Request();
    }
    void Guide() {
        Dim();
        float x=cx-559,y=cy-356;
        Shadow(x,y,1118,712);Stock(x,y,1118,712,Cream);
        Stock(x,y,417,712,Ink);
        CornerFrame(x+19,y+19,379,674,Gold);
        Art("Guide",x+62,y+42,294,83,Cream);
        Banner(x+42,y+143,331,T("平 乐 园","遊び方","How to play"),Gold);
        Art("Plate5",x+40,y+201,337,218);
        Text(x+46,y+445,327,188,modern?T("沿着银杏大道寻找八只纸鹤。按 E 或点「拾取」收进手记。地图中可跳转、重读，或切换到六十年代。两段旅程的进度分别保存。",
            "キャンパスに戻った八羽の鶴を E または「拾う」で集めます。地図で移動、再読、年代の切り替えができます。進行状況は別々に保存されます。",
            "Follow the numbers to eight returning cranes. Press E or tap Take to read. Travel, reread or change eras on the map. The two collections save separately."):T(
            "跟随编号，走近纸鹤，按 E 或点「拾取」读一页手记。收集八页即可听到放学铃。地图可跳转，也能重读。切换到1961年可参观三、四号宿舍。",
            "番号をたどり、折り鶴のそばで E または「拾う」を押すと手帳が開きます。八羽集めると鐘が鳴ります。地図で移動や再読ができます。1961年に切り替えると三・四号寮も訪ねられます。",
            "Follow a number to a crane. Press E or tap Take to file its page. Gather eight to hear the bell. Use the map to travel or reread a page. Switch to 1961 there to visit Dorms 3 and 4."),19,Cream,false,TextAnchor.UpperLeft,true);
        Line(x+54,y+655,65,Gold);
        if(modern||year)Text(x+134,y+633,103,43,DateLabel,22,Gold,true,Mid);
        else Art("Year",x+134,y+640,103,30,Gold);
        Dot(x+247,y+655,2,Gold);
        Art("Autumn",x+257,y+640,27,30,Gold);
        Line(x+297,y+655,65,Gold);
        x+=454;
        Text(x,y+29,526,53,T("漫步校园","平楽園を歩く","Walking Pingleyuan"),31,Ink,true);
        Art("Fold",x+559,y+32,58,40,Vermilion);
        void Pair(int i,string keys,string label) {
            Line(x,y+95+i*46,622,Alpha(Sea,.39f));
            Text(x+5,y+96+i*46,182,44,keys,17,Vermilion,true);
            Text(x+191,y+96+i*46,431,44,label,17,Ink);
        }
        Pair(0,"W A S D   /   Shift",T("行走、快走 · 触屏拖动左侧","歩く・走る  タッチは左側","Walk or run   /   Left thumb to move"));
        Pair(1,"←  ↑  ↓  →",T("环顾 · 拖动鼠标或右侧触屏","視点  マウスまたは右側をドラッグ","Look   /   Drag the mouse or right thumb"));
        Pair(2,"M   /   E   /   T",T("地图  /  互动  /  切换年代（地图或标题）","地図  /  調べる  /  年代（地図か表紙）","Map  /  Interact  /  Era on map or title"));
        Pair(3,"I   /   ←  →",T("查看最近的板报  /  翻阅","近くの掲示板  /  前後の号へ","Nearest bulletin   /   Change issue"));
        Pair(4,"L   /   B   /   H",T("语言  /  声音  /  隐藏界面","言語  /  音  /  表示切替","Language   /   Sound   /   Hide interface"));
        Pair(5,"R   /   G",T("下一条广播  /  游园须知","次の放送  /  遊び方","Next broadcast   /   How to play"));
        if(modern)Pair(6,"V   /   Esc   /   F",T("楼层与侧翼  /  返回  /  全屏","階と別館  /  戻る  /  全画面","Floors and wings  /  Back  /  Fullscreen"));
        else Pair(6,"Esc   /   F",T("返回  /  网页全屏","戻る  /  ブラウザ全画面","Back   /   Fullscreen in browser"));
        Line(x,y+417,622,Sea,2);
        Text(x,y+431,618,74,T("广播词为虚构，普通话合成语音配三语字幕。手记、插图与印章均为创作。时代参考见下。",
            "放送は創作で、中国語の合成音声に三言語の字幕が付きます。手帳、挿絵、印章は創作です。時代背景の参考資料はこちら。",
            "The fictional broadcasts use a synthetic Mandarin voice with trilingual captions. The notebook, illustrations and seals are original designs. Period references below."),17,Muted,false,Left,true);
        Reference(x,y+512,622,modern?'Q':book.broadcastSource[0],38);
        Reference(x,y+550,622,book.printSource[0],38);
        if(previous!=ScreenMode.Title){
            if(Button(x+205,y+614,226,56,T("下一条广播   R","次の放送   R","Next broadcast   R"),false,17))NextBroadcast();
        }else Text(x+202,y+614,230,56,T("校园广播   R","学内放送   R","Campus radio   R"),17,Muted,false,Mid);
        if(Button(x,y+614,192,56,muted?T("打开声音","音をオン","Enable sound"):T("关闭声音","音をオフ","Mute sound")))Sound();
        if(Button(x+445,y+614,177,56,T("返回","戻る","Back"),true))Close();
    }
    void Finale() {
        Dim(.81f);
        CornerFrame(32,32,width-64,height-64,Gold);
        float y=cy-163;
        for(int j=0;j<8;j++){
            float a=(j-3.5f)/3.5f,t=Time.time*.72f+j;
            float w=33+57*Abs(a);
            Art("Flight",cx+520*a-w/2+8*Cos(t),y-123+250*a*a+13*Sin(t),w,w*.65f);
        }
        Art("Last",cx-223,y-16,446,167,Cream);
        Banner(cx-302,y+181,604,T(Season(year),"放課後の鐘","The last bell"),Gold);
        Text(cx-562,y+241,1124,61,modern?T("翻开那本遗失的手记，扉页上写着你的名字。","落とし物の手帳を開くと、最初のページに君の名前があった。","You open the lost notebook. Your name is on the first page."):T("风吹过空教室，八只纸鹤飞向了明年。","教室を風が抜け、八羽の鶴は来年へ飛び立った。","A breeze through an empty room. Eight cranes fly into next year."),23,Cream,true,Mid);
        if(Button(cx-262,y+354,247,61,T("继续漫步","散策を続ける","Keep exploring")))Close();
        if(modern) {
            if(Button(cx+15,y+354,247,61,T("回到1960年","1960年へ","Return to 1960"),true)){
                SelectEra(0,false);Travel(0);
            }
        }else if(Button(cx+15,y+354,247,61,T("去1961年   →","1961年へ   →","Visit 1961   →"),true))Travel(8);
    }
}
