using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

public partial class Walk
{
    string SoundLabel=>muted?T("声音  关","音  オフ","Sound off"):T("声音  开","音  オン","Sound on");
    string Season(bool late)=>modern?T("二〇二四年 · 秋","二〇二四年・秋","Autumn 2024"):late?T("一九六一年 · 秋","一九六一年・秋","Autumn 1961"):
        T("一九六〇年 · 秋","一九六〇年・秋","Autumn 1960");
    static string Number(int i)=>(i+1).ToString("00");
    void Perforate(float x,float y,int count,Color c) {
        for(int j=0;j<count;j++)Rule(x,y+8*j,4,c);
    }
    void EraTabs(float x,float y,bool title) {
        var w=title?290:267;
        if(title) {Shadow(x,y,w,52);Stock(x,y,w,52,Pine);Frame(x+3,y+3,w-6,46,Gold);}
        for(int i=0;i<3;i++) {
            float a=x+5+i*(w-10)/3f,b=(w-10)/3f;
            bool active=Era==i;
            Box(a,y+6,b,40,active?(i==2?Sea:Vermilion):Hover(a,y+6,b,40)?Sea:Pine);
            Text(a,y+4,b,43,i==2?Decade:(1960+i).ToString(),i==2&&lang<2?15:18,active?Cream:Gold,true,Mid);
            if(active)Line(a+5,y+43,b-10,Gold,2);
            if(Hit(a,y+3,b,46)&&!active)SelectEra(i,title);
        }
    }
    void StyleTabs(float x,float y) {
        const float w=284;
        Box(x,y,w,48,Alpha(Pine,.91f));
        Frame(x,y,w,48,Gold);
        for(int i=0;i<2;i++) {
            bool selected=Realistic==(i==0);
            float a=x+4+i*138;
            if(selected||Hover(a,y+4,138,40))Box(a,y+4,138,40,selected?Cream:Sea);
            string label=i==0?T("写实","リアル","Realistic"):T("梦核","夢の風景","Dreamcore");
            Text(a,y+2,138,42,label,17,selected?Ink:Cream,true,Mid);
            if(Hit(a,y+2,138,44))Style(i==0);
        }
    }
    void Cover() {
        Box(0,0,width*.8f,height,Alpha(Pine,.95f),wash);
        Box(0,height-284,width,284,Alpha(Pine,.87f),shade);
        Box(0,0,width,173,Alpha(Pine,.47f),falloff);
        Dust(0,0,width,height,.082f);
        CornerFrame(25,25,width-50,height-50,Gold);
        float x=width*.063f,y=cy-254;
        Art("Badge",x,57,70,70,Cream);
        Art("School",x+88,54,232,44,Cream);
        Text(x+92,99,445,25,T("B E I J I N G    ·    "+DateLabel,"北京工業大学    ・    北京","BEIJING UNIVERSITY OF TECHNOLOGY"),14,Gold);
        float tabs=width-360;
        Shadow(tabs,62,290,55);
        Stock(tabs,62,290,55,Cream);
        for(int j=0;j<3;j++) {
            float a=tabs+6+93*j;
            if(j==lang||Hover(a,67,93,45))Box(a,67,93,45,j==lang?Vermilion:Buff);
            Text(a,66,93,45,j==0?"中文":j==1?"日本語":"English",17,j==lang?Cream:Ink,true,Mid,false,j==0);
            if(Hit(a,65,93,49))ChangeLanguage(j);
        }
        EraTabs(tabs,129,true);
        float t=Time.time;
        for(int j=0;j<3;j++) {
            float w=j==0?105:j==1?57:33;
            float a=width*.731f+j*87+Sin(t*.27f+j)*13,b=cy-117-j*43+Sin(t*.63f+j)*9;
            Art("Flight",a,b,w,w*.65f);
        }
        Art("Masthead",x-9,y-3,603,275);
        string title=modern?T("北  京     ·     二 〇 二 四 年 秋","平 楽 園     ・     二 〇 二 四 年 秋","P I N G L E Y U A N      /      2 0 2 4"):
            year?T("北  京     ·     一 九 六 一 年 秋","平 楽 園     ・     一 九 六 一 年 秋","P I N G L E Y U A N      /      1 9 6 1"):
            T("北  京     ·     一 九 六 〇 年 秋","平 楽 園     ・     一 九 六 〇 年 秋","P I N G L E Y U A N      /      1 9 6 0");
        Text(x+7,y+285,490,45,title,lang==2?24:26,Gold,true);
        Text(x+6,y+343,640,54,modern?T("钟还停在四点十分。找回散落的八只纸鹤。","時計は四時十分のまま。八羽の折り鶴を探そう。","Still four ten. Find the eight cranes that came back."):year?T("走进三、四号宿舍，找两张散页。","三・四号寮に残る二枚のページを探そう。","Two loose pages wait in Dorms 3 and 4."):T("收起八只纸鹤，让放学铃再响一次。","八羽の折り鶴を集め、もう一度、放課後の鐘を。","Gather eight paper cranes to hear the last bell."),22,Cream,true);
        float l=x+6,bottom=y+432;
        Shadow(l,bottom,282,69);
        Stock(l,bottom,282,69,Hover(l,bottom,282,69)?Red:modern?Sea:Vermilion);
        Frame(l+5,bottom+5,272,59,Cream);
        Perforate(l+219,bottom+8,7,Gold);
        Text(l+4,bottom-1,215,69,Total>0?T("继续寻访","散策を続ける","Continue"):
            T("走进校园","散策を始める","Enter campus"),23,Cream,true,Mid);
        Art("Arrow",l+232,bottom+21,33,26,Cream);
        if(Hit(l,bottom,282,69))Begin();
        l+=309;
        Box(l,bottom,192,69,Alpha(Ink,Hover(l,bottom,192,69)?.96f:.57f));
        Frame(l,bottom,192,69,Alpha(Cream,.77f));
        Text(l,bottom,192,69,T("游园须知","遊び方","How to play"),21,Cream,true,Mid);
        if(Hit(l,bottom,192,69))HelpSheet();
        Art("Star",x+6,height-85,17,17,Gold);
        Text(x+34,height-100,793,47,T("校园记忆    /    史料与想象相结合的重建","記憶のキャンパス    /    史料と想像による再現",
            "A campus remembered    /    Historical reconstruction with imagined details"),16,Cream);
        StyleTabs(width-543,height-99);
        Art("Speaker",width-226,height-90,32,28,muted?Buff:Gold);
        if(Word(width-190,height-98,119,SoundLabel,Cream)||Hit(width-236,height-98,46,44))Sound();
    }
    void Hud() {
        float x=26,y=24;
        Shadow(x,y,294,85);Stock(x,y,294,85,Cream);
        Frame(x+4,y+4,286,77,Sea);
        Art("Clock",x+11,y+9,67,67);
        Text(x+88,y+5,147,39,T("平乐园","平楽園","Pingleyuan")+"  "+DateLabel,17,Ink,true);
        Text(x+215,y+5,64,39,Total+" / 8",17,Vermilion,true,Right);
        Line(x+89,y+44,190,Alpha(Sea,.61f));
        for(int i=0;i<8;i++)Art("Fold",x+88+i*24,y+52,22,17,Has(i)?Vermilion:Alpha(Sea,.35f));
        float r=width-390;
        Shadow(r,y,364,60);Stock(r,y,364,60,Ink);
        Frame(r+4,y+4,356,52,Alpha(Gold,.75f));
        for(int j=0;j<4;j++) {
            float a=r+5+(j<3?124*j:306),w=j<2?124:j==2?58:48;
            if(j>0)Rule(a,y+17,26,Alpha(Cream,.5f));
            if(Hover(a,y,w,60))Box(a+2,y+6,w-4,48,Sea);
            if(j<2)Art(j==0?"Chart":"News",a+10,y+17,27,26,Gold);
            string label=j==0?T("地图  M","地図  M","Map  M"):j==1?T("板报  I","掲示  I","News  I"):
                j==2?T("中","日","EN"):"?";
            Text(a+(j<2?37:0),y,w-(j<2?41:0),60,label,18,Cream,true,Mid);
            if(Hit(a,y,w,60)) {
                if(j==0)OpenMap();else if(j==1)OpenBoard();else if(j==2)ChangeLanguage((lang+1)%3);else HelpSheet();
            }
        }
        if(modern)InsideHUD();
        Dot(cx,cy,3.7f,Alpha(Ink,.68f));Dot(cx,cy,2,Cream);
        int next=Next,notice=audioGuide.Caption;
        if(next>=0&&near!=next) {
            Vector3 dir=Entries[next].Position-eye.transform.position;
            Vector3 pt=eye.WorldToScreenPoint(Entries[next].Position);
            float a=Clamp(pt.x/scale,50,width-50);
            float b=Clamp(height-pt.y/scale,149,height-177);
            if(pt.z<0){a=Vector3.Dot(dir,walker.right)<0?48:width-48;b=cy;}
            if(notice>=0&&Abs(a-cx)<440)b=Min(b,height-309);
            Dot(a,b,23,Cream);Dot(a,b,20,Ink);
            Text(a-22,b-23,44,44,pt.z<0?(a<cx?"←":"→"):Number(next),18,Gold,true,Mid);
            Box(a-31,b+27,62,27,Alpha(Pine,.89f));
            Text(a-31,b+27,62,27,CeilToInt(dir.magnitude)+" m",15,Cream,false,Mid);
        }
        ClosestBoard(out float distance);
        var room=modern?campus.now.RoomAt(eye.transform.position):null;
        if(distance<6.3f&&room==null) {
            if(Button(cx-135,103,270,45,T("阅读校园板报   I","掲示板を読む   I","Read the board   I"),false,17))OpenBoard();
        }
        if(near>=0) {
            var e=Entries[near];
            x=cx-294;y=height-126;
            Shadow(x,y,588,90);Stock(x,y,588,90,Cream);Stock(x,y,81,90,Vermilion);
            Frame(x+4,y+4,73,82,Cream);
            Art("Fold",x+24,y+12,33,23,Cream);
            Text(x+3,y+30,75,51,Number(near),29,Cream,true,Mid);
            Perforate(x+90,y+7,10,Muted);
            Text(x+109,y+7,316,30,e.place[lang],16,Vermilion);
            Text(x+108,y+32,328,49,e.name[lang],24,Ink,true);
            if(Button(x+436,y+18,134,53,Has(near)?T("重读   E","再読   E","Read   E"):T("拾取   E","拾う   E","Take   E")))Read(near);
        }else if(AtElevator(room)) {
            bool inside=room.AtDoors(walker.position).z>.18f;
            string call=inside?T("走出电梯   W     /     选择楼层   E","降りる   W     /     階を選ぶ   E","Walk out   W     /     Select floor   E"):
                T("进入电梯   E","エレベーターに乗る   E","Board elevator   E");
            if(Button(cx-212,height-104,424,58,call,true,20))CallCar(room);
        }else if(Receiver()) {
            var dial=audioGuide.oldSignal?T("调回 2024 年广播   E","2024年の放送に戻す   E","Tune back to 2024   E"):
                T("收听 1960 年广播   E","1960年の放送を聴く   E","Tune in to 1960   E");
            if(Button(cx-185,height-104,370,58,dial,true,20))Tune();
        }else if(next>=0) {
            Box(cx-225,height-93,450,52,Alpha(Pine,.88f));
            Text(cx-225,height-93,450,52,T("下一站   ","次の場所   ","Next    ")+Number(next)+"    /    "+Entries[next].place[lang],18,Cream,true,Mid);
        }
        if(notice>=0) {
            x=cx-405;y=height-(near>=0?235:202);
            Box(x,y,810,94,Alpha(Pine,.94f));
            Frame(x+4,y+4,802,86,Alpha(Gold,.65f));
            Art("Speaker",x+21,y+18,43,36,Gold);
            for(int i=0;i<10;i++) {
                float h=4+12*Abs(Sin(i*.71f+10*Time.time)*Cos(i*.49f-7*Time.time));
                Rule(x+18+i*5,y+69-h/2,h,Gold,3);
            }
            Rule(x+81,y+15,64,Alpha(Gold,.49f));
            Text(x+102,y+5,449,31,T("校园广播","学内放送","Campus radio")+(audioGuide.oldSignal?"   1960":"")+"   /   "+Number(notice),16,Gold,true);
            Text(x+554,y+5,205,31,T("下一条  R","次の放送  R","Next broadcast  R"),15,Gold,false,Right);
            Art("Skip",x+767,y+14,17,15,Gold);
            if(Hit(x+554,y,244,41))audioGuide.Request();
            Text(x+102,y+32,682,54,Programmes[notice].caption[lang],19,Cream,false,Left,true);
        }else if(Time.time<tutorial) {
            Box(cx-267,29,528,49,Alpha(Pine,.86f));
            Text(cx-267,29,528,49,(touchHints||Application.isMobilePlatform)?T("左侧滑动行走   ·   右侧拖动转向","左で移動   ·   右で視点を操作","Drag left to walk   /   Drag right to look"):
                T("WASD 行走    ·    拖动环顾    ·    E 拾取纸鹤","WASD 移動    ・    ドラッグで視点    ・    E 拾う","WASD to walk    /    Drag to look    /    E to take a crane"),17,Cream,false,Mid);
        }
        if(moveFinger>=0){Dot(origin.x/scale,height-origin.y/scale,64,Alpha(Ink,.5f));Dot(origin.x/scale+stick.x*53,height-origin.y/scale-stick.y*53,25,Cream);}
    }
}
