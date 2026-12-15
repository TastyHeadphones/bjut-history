using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

public partial class Walk
{
    readonly Font[] fonts=new Font[4];
    Texture2D wash,spot,shade;
    GUIStyle textStyle;
    float scale, width,height,cx,cy;
    static readonly Color Cream=Dye(0xfff2d9), Ink=Dye(0x1b3637), Muted=Dye(0x536863),
        Vermilion=Dye(0xb83e29), Paper=Dye(0xfff1d5), Gold=Dye(0xffda93);
    const TextAnchor Left=TextAnchor.MiddleLeft,Mid=TextAnchor.MiddleCenter,Right=TextAnchor.MiddleRight;
    static Color Alpha(Color c,float a)=>new Color(c.r,c.g,c.b,a);
    static Texture2D Gradient(int w,int h,System.Func<float,float,float> value) {
        var t=new Texture2D(w,h,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
        for(int j=0;j<h;j++)for(int i=0;i<w;i++)t.SetPixel(i,j,Alpha(Color.white,value(i/(float)(w-1),j/(float)(h-1))));
        t.Apply();return t;
    }
    void InitPrint() {
        fonts[0]=Resources.Load<Font>("NotoSansSC");
        fonts[1]=Resources.Load<Font>("NotoSerifSC");
        fonts[2]=Resources.Load<Font>("NotoSansJP");
        fonts[3]=Resources.Load<Font>("NotoSerifJP");
        wash=Gradient(192,2,(x,y)=>1-SmoothStep(0,1,x));
        shade=Gradient(2,128,(x,y)=>1-SmoothStep(0,1,y));
        spot=Gradient(60,60,(x,y)=>Clamp01((.5f-Vector2.Distance(new Vector2(x,y),Vector2.one*.5f))*28));
    }
    Rect Rct(float x,float y,float w,float h)=>new Rect(Round(x*scale),Round(y*scale),Round(w*scale),Round(h*scale));
    void Box(float x,float y,float w,float h,Color color,Texture2D t=null) {
        GUI.color=color;GUI.DrawTexture(Rct(x,y,w,h),t?t:Texture2D.whiteTexture);GUI.color=Color.white;
    }
    void Line(float x,float y,float w,Color color,float h=1)=>Box(x,y,w,Max(h,1/scale),color);
    void Dot(float x,float y,float r,Color c)=>Box(x-r,y-r,r*2,r*2,c,spot);
    void Text(float x,float y,float w,float h,string words,float size,Color c,bool serif=false,
        TextAnchor align=Left,bool wrap=false,bool chinese=false) {
        textStyle??=new GUIStyle();
        textStyle.font=fonts[(!chinese&&lang==1?2:0)+(serif?1:0)];
        textStyle.fontSize=Max(8,RoundToInt(size*scale));
        textStyle.alignment=align;
        textStyle.wordWrap=wrap;
        textStyle.normal.textColor=c;
        GUI.Label(Rct(x,y,w,h),words,textStyle);
    }
    bool Hit(float x,float y,float w,float h)=>GUI.Button(Rct(x,y,w,h),GUIContent.none,GUIStyle.none);
    bool Hover(float x,float y,float w,float h)=>Rct(x,y,w,h).Contains(Event.current.mousePosition);
    bool Button(float x,float y,float w,float h,string s,bool red=false,float size=19) {
        var hot=Hover(x,y,w,h);
        Box(x,y,w,h,red?(hot?Dye(0xda5633):Vermilion):(hot?Dye(0x365956):Ink));
        Text(x,y,w,h,s,size,Cream,false,Mid);
        return Hit(x,y,w,h);
    }
    bool Word(float x,float y,float w,string s,Color c,int size=17) {
        bool hover=Hover(x,y,w,44);
        Text(x,y,w,44,s,size,c,false,Mid);
        if(hover)Line(x+6,y+40,w-12,c,2);
        return Hit(x,y,w,44);
    }
    void Mark(float x,float y,float w,bool bright) {
        Color c=bright?Cream:Vermilion;
        Box(x,y,w,w,bright?Vermilion:Cream);
        Text(x,y-1,w,w,"秋",w*.74f,c,true,Mid,false,true);
    }
    void Languages(float x,float y) {
        for(int i=0;i<3;i++){
            float w=i==0?74:i==1?92:98;
            var s=i==0?"中文":i==1?"日本語":"English";
            if(Word(x,y,w,s,i==lang?Gold:Cream,18))ChangeLanguage(i);
            if(i==lang)Line(x+14,y+42,w-28,Gold,2);
            x+=w;
        }
    }
    void OnGUI() {
        if(!eye||book==null)return;
        scale=Min(Screen.width/1344f,Screen.height/810f);
        width=Screen.width/scale;height=Screen.height/scale;
        cx=width/2;cy=height/2;
        GUI.depth=0;
        if(page==ScreenMode.Title)Cover();
        if(page==ScreenMode.Walk&&!hidden)Hud();
        if(page==ScreenMode.Leaf)Page();
        if(page==ScreenMode.Map)Atlas();
        if(page==ScreenMode.Guide)Guide();
        if(page==ScreenMode.End)Finale();
    }
    void Cover() {
        Box(0,0,width*.79f,height,Alpha(Dye(0x10282b),.92f),wash);
        Box(0,height-257,width,257,Alpha(Dye(0x112120),.67f),shade);
        Box(0,0,width,9,Ink);Box(0,height-9,width,9,Ink);
        float left=width*.072f;
        Mark(left,59,43,true);
        Text(left+61,57,553,44,T("北 京 工 业 大 学","北 京 工 業 大 学","BEIJING UNIVERSITY OF TECHNOLOGY"),16,Cream);
        Box(width-347,49,285,64,Alpha(Ink,.8f));
        Languages(width-336,57);
        float y=cy-202;
        Line(left+3,y+19,53,Gold,2);
        Text(left+71,y,514,37,T("一 九 六 〇 年    ·    北 京","一 九 六 〇 年    ・    北 京","B E I J I N G     /     A U T U M N    1 9 6 0"),16,Gold);
        Text(left-5,y+27,705,157,"平 乐 园",122,Cream,true,Left,false,true);
        Text(left+6,y+183,685,47,lang==1?"平楽園の記憶   /   1960":"P I N G L E Y U A N    /    1 9 6 0",25,Cream,true);
        Text(left+5,y+249,652,64,T("收起八只纸鹤，让放学铃再响一次。","八羽の折り鶴を集め、もう一度、放課後の鐘を。","Gather eight paper cranes to hear the last bell."),21,Cream,true);
        if(Button(left+5,y+352,256,67,Total>0?T("继续寻访   →","散策を続ける   →","Continue   →"):
            T("走进校园   →","散策を始める   →","Enter campus   →"),true,22))Begin();
        if(Word(left+277,y+361,179,T("游玩说明","遊び方","How to play"),Cream,19)){
            previous=ScreenMode.Title;page=ScreenMode.Guide;
        }
        Text(left+5,height-100,761,51,T("校园记忆   /   史料与想象相结合的重建","記憶のキャンパス   /   史料と想像による再現","A campus remembered    /    Historical reconstruction with imagined details"),16,Alpha(Cream,.87f));
        if(Word(width-236,height-97,181,muted?T("声音  关","音  オフ","Sound off"):T("声音  开","音  オン","Sound on"),Cream))Sound();
    }
    void Hud() {
        Box(0,0,466,139,Alpha(Ink,.76f),wash);
        Mark(32,30,44,true);
        Text(92,21,319,36,(year?"1961":"1960")+"   /   "+T("平乐园","平楽園","Pingleyuan"),21,Cream,true);
        Text(92,56,298,29,T("纸鹤","折り鶴","Paper cranes")+"   "+Total+"  /  8",16,Gold);
        for(int j=0;j<8;j++){
            if(Has(j))Box(92+j*23,95,17,4,Gold);
            else Box(92+j*23,95,17,4,Alpha(Cream,.34f));
        }
        if(Button(width-307,28,147,48,T("地图   M","地図   M","Map   M")))OpenMap();
        if(Button(width-151,28,66,48,new[]{"中","日","EN"}[lang]))ChangeLanguage((lang+1)%3);
        if(Button(width-76,28,48,48,"?")){previous=ScreenMode.Walk;page=ScreenMode.Guide;}
        Dot(cx,cy,3,Alpha(Ink,.6f));Dot(cx,cy,1.8f,Cream);
        int next=Next;
        if(next>=0&&near!=next){
            Vector3 dir=book.entries[next].Position-eye.transform.position;
            Vector3 pt=eye.WorldToScreenPoint(book.entries[next].Position);
            float a=Clamp(pt.x/scale,50,width-50);
            float b=Clamp(height-pt.y/scale,142,height-159);
            float side=Vector3.Dot(dir,walker.right);
            if(pt.z<0){a=side<0?48:width-48;b=cy;}
            Dot(a,b,23,Alpha(Ink,.8f));
            Text(a-22,b-23,44,44,pt.z<0?(side<0?"←":"→"):(next+1).ToString("00"),17,Gold,false,Mid);
            Box(a-31,b+27,62,27,Alpha(Ink,.79f));
            Text(a-31,b+27,62,27,CeilToInt(dir.magnitude)+" m",15,Cream,false,Mid);
        }
        if(near>=0) {
            var e=book.entries[near];
            Box(cx-236,height-139,472,90,Alpha(Ink,.93f));
            Box(cx-236,height-139,5,90,Vermilion);
            Text(cx-207,height-134,300,33,(near+1).ToString("00")+"   /   "+e.place[lang],16,Gold);
            Text(cx-207,height-106,342,46,e.name[lang],24,Cream,true);
            if(Button(cx+95,height-118,119,49,Has(near)?T("重读  E","再読  E","Read  E"):T("拾取  E","拾う  E","Take  E"),true,17))Read(near);
        }else if(next>=0){
            Box(cx-258,height-97,516,54,Alpha(Ink,.89f));
            Text(cx-258,height-97,516,54,T("下一站   ","次の場所   ","Next    ")+book.entries[next].place[lang],18,Cream,false,Mid);
        }
        int notice=audioGuide.Caption;
        if(notice>=0) {
            float l=cx-383,top=height-(near>=0?245:211);
            Box(l,top,766,90,Alpha(Ink,.88f));
            Box(l,top,5,90,Gold);
            Text(l+22,top+5,588,26,T("校园广播","学内放送","Campus radio")+"   /   "+(notice+1).ToString("00"),16,Gold);
            Text(l+529,top+5,216,26,T("下一条  R","次の放送  R","Next broadcast  R"),15,Gold,false,Right);
            if(Hit(l+529,top,237,38))audioGuide.Request();
            Text(l+22,top+29,724,55,book.broadcasts[notice].caption[lang],19,Cream,false,Left,true);
        }
        if(Time.time<tutorial) {
            Box(cx-319,29,638,50,Alpha(Ink,.84f));
            Text(cx-319,29,638,50,Application.isMobilePlatform?T("左侧滑动行走   ·   右侧拖动转向","左で移動   ·   右で視点を操作","Drag left to walk   /   Drag right to look"):
                T("WASD 行走    ·    拖动环顾    ·    E 拾取纸鹤","WASD 移動    ・    ドラッグで視点    ・    E 拾う","WASD to walk    /    Drag to look    /    E to take a crane"),17,Cream,false,Mid);
        }
        if(moveFinger>=0){Dot(origin.x/scale,height-origin.y/scale,64,Alpha(Ink,.5f));Dot(origin.x/scale+stick.x*53,height-origin.y/scale-stick.y*53,25,Cream);}
    }
    void PaperPanel(float l,float t,float w,float h) {
        Box(0,0,width,height,Alpha(Dye(0x101f20),.62f));
        Box(l+8,t+12,w,h,Alpha(Color.black,.24f));
        Box(l,t,w,h,Paper);
        Box(l,t,8,h,Vermilion);
    }
    void Page() {
        var e=book.entries[focus];
        float x=width-742,y=cy-357;
        Box(0,0,width,height,Alpha(Ink,.29f));
        Box(x,y,674,714,Paper);
        Box(x,y,674,7,Vermilion);
        x+=46;
        Text(x,y+33,524,38,(focus>=8?"1961":"1960")+"   /   "+e.place[lang],19,Muted);
        Dot(x+551,y+53,29,Vermilion);
        Text(x+521,y+23,60,60,(focus+1).ToString("00"),21,Paper,true,Mid);
        Text(x,y+85,600,68,e.name[lang],37,Ink,true);
        Line(x,y+169,580,Alpha(Ink,.48f));
        Text(x,y+194,580,169,e.text[lang],20,Ink,false,TextAnchor.UpperLeft,true);
        Text(x,y+353,580,34,T("复原说明","再現について","Reconstruction note"),17,Vermilion);
        Text(x,y+392,580,86,e.note[lang],17,Muted,false,TextAnchor.UpperLeft,true);
        Line(x,y+480,580,Alpha(Muted,.43f));
        Text(x,y+490,560,32,T("参考资料   ·   点击查看原文","参考資料   ・   原文を開く","References   /   Open original"),16,Muted);
        int j=0;
        foreach(char id in e.refs) {
            var src=book.sources[id-'A'];
            float yy=y+524+j*31;
            Text(x,yy,580,31,"["+id+"]    "+src.title[lang]+"   ↗",17,Hover(x,yy,580,31)?Vermilion:Ink);
            if(Hit(x,yy,580,31))Application.OpenURL(src.url);
            j++;
        }
        Text(x,y+634,289,53,focus>=8?T("翌年篇","翌年の記録","1961 supplement"):
            T("纸鹤   ","折り鶴   ","Cranes   ")+Total+"  /  8",19,Vermilion,true);
        if(Button(x+306,y+634,275,53,justFinished?T("听铃声   E","鐘を聴く   E","Hear the bell   E"):
            T("合上手记   E","手帳を閉じる   E","Close note   E")))Close();
    }
    void Guide() {
        float x=cx-420,y=cy-366;
        PaperPanel(x,y,840,732);x+=58;
        Text(x,y+38,760,66,T("寻访平乐园","平楽園を歩く","Walking Pingleyuan"),39,Ink,true);
        Text(x,y+131,708,158,T(
            "跟随编号，走近纸鹤，按 E 或点「拾取」读一页手记。收集八页即可听到放学铃。地图可跳转，也能重读。切换到1961年可参观三、四号宿舍。",
            "番号をたどり、折り鶴のそばで E または「拾う」を押すと手帳が開きます。八羽集めると鐘が鳴ります。地図で移動や再読ができます。1961年に切り替えると三・四号寮も訪ねられます。",
            "Follow a number to a crane. Press E or tap Take to file its page. Gather eight to hear the bell. Use the map to jump to any stop or reread a page. Switch to 1961 there to visit Dorms 3 and 4."),21,Ink,false,TextAnchor.UpperLeft,true);
        string[] keys={"W A S D    /    Shift","←  ↑  ↓  →","M    /    E","L    /    B    /    H","Esc    /    F"};
        string[] vals={T("行走、快走 · 触屏拖动左侧","歩く・走る  タッチは左側","Walk or run   /   Left thumb to move"),
            T("环顾 · 拖动鼠标或右侧触屏","視点  マウスまたは右側をドラッグ","Look   /   Drag the mouse or right thumb"),
            T("地图和手记  /  互动","地図と手帳  /  調べる","Map and notes   /   Interact"),
            T("语言  /  声音  /  隐藏界面","言語  /  音  /  表示切替","Language   /   Sound   /   Hide interface"),
            T("返回  /  网页全屏","戻る  /  ブラウザ全画面","Back   /   Fullscreen in browser")};
        for(int j=0;j<5;j++){
            Line(x,y+282+j*49,715,Alpha(Ink,.26f));
            Text(x,y+283+j*49,268,45,keys[j],18,Vermilion);
            Text(x+255,y+283+j*49,470,45,vals[j],18,Ink);
        }
        Text(x,y+542,730,33,T("广播词为虚构，普通话合成语音，附三语字幕。","放送は創作です。中国語の合成音声に三言語の字幕が付きます。","Original notices in a synthetic Mandarin voice, with captions in three languages."),17,Ink);
        var source=book.sources[book.broadcastSource[0]-'A'];
        Text(x,y+575,720,36,T("时代参考","時代背景","Period comparison")+"    /    [O]   "+source.title[lang]+"   ↗",17,Vermilion);
        if(Hit(x,y+575,720,36))Application.OpenURL(source.url);
        if(previous!=ScreenMode.Title) {
            if(Button(x+228,y+632,232,57,T("下一条广播   R","次の放送   R","Next broadcast   R"),false,17)) {
                page=ScreenMode.Walk;hidden=false;audioGuide.Request();
            }
        }else Text(x+228,y+632,232,57,T("校园广播   R","学内放送   R","Campus radio   R"),17,Muted,false,Mid);
        if(Button(x,y+632,214,57,muted?T("打开声音","音をオン","Enable sound"):T("关闭声音","音をオフ","Mute sound")))Sound();
        if(Button(x+474,y+632,242,57,T("返回","戻る","Back"),true))Close();
    }
    void Finale() {
        Box(0,0,width,height,Alpha(Ink,.74f));
        Mark(cx-29,cy-233,58,true);
        Text(cx-576,cy-139,1152,105,T("放 学 铃 响 了","放課後の鐘","The last bell"),57,Cream,true,Mid);
        Text(cx-578,cy-5,1156,60,T("风吹过空教室，八只纸鹤飞向了明年。","教室を風が抜け、八羽の鶴は来年へ飛び立った。","A breeze through an empty room. Eight cranes fly into next year."),23,Gold,true,Mid);
        if(Button(cx-262,cy+114,247,61,T("继续漫步","散策を続ける","Keep exploring")))Close();
        if(Button(cx+15,cy+114,247,61,T("去1961年   →","1961年へ   →","Visit 1961   →"),true))Travel(8);
    }
}
