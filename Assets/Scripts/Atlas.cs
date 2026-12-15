using UnityEngine;
using static Model;

public partial class Walk
{
    bool reset;
    void Atlas() {
        float x=cx-610,y=cy-359;
        PaperPanel(x,y,1220,718);
        x+=39;
        Text(x,y+20,535,70,T("平乐园   /   校园图","平楽園   /   地図","Pingleyuan   /   Map"),33,Ink,true);
        for(int i=0;i<2;i++) {
            bool active=year==(i==1);
            if(Button(x+504+i*93,y+34,88,44,(1960+i).ToString(),active)){
                year=i==1;
                if(!year&&walker.position.x>52)MoveTo(book.entries[0].Arrival,184,0);
                campus.future.SetActive(year);selected=year?8:0;
            }
        }
        Text(x+746,y+27,292,57,T("手记","手帳","Field notes")+"   "+Total+" / 8",25,Ink,true);
        if(Word(x+1059,y+33,77,T("关闭","閉じる","Close"),Ink))Close();
        Line(x,y+98,1135,Alpha(Ink,.46f));
        float x0=x+322,z0=y+390;
        const float unit=2.57f;
        Color grass=Dye(0xd7d9b9),road=Dye(0xf8eccd),canal=Dye(0x83b2ac);
        Box(x,y+119,699,461,grass);
        void Draw(float a,float b,float w,float d,Color c)=>Box(x0+(a-w/2)*unit,z0-(b+d/2)*unit,w*unit,d*unit,c);
        Draw(10,92,271,10,canal);Draw(3,20,7,169,road);Draw(10,5,271,7,road);
        Draw(-48,30,5,143,road);Draw(-49,44,106,5,road);Draw(27,39,6,63,road);
        Draw(51,35,5,66,road);Draw(-98,41,4,75,road);
        Draw(-107,47,6,8,Muted);Draw(-17,76,21,4,Muted);
        Draw(-48,-40,94.5f,18,Ink);Draw(-88,-19,14,25,Ink);Draw(-8,-19,14,25,Ink);
        Draw(-48,62,80,16,Ink);Draw(-48,27,80,16,Ink);Draw(27,40,35,42,Ink);
        if(year){Draw(94,62,80,16,Ink);Draw(94,27,80,16,Ink);}
        void Label(float a,float b,string s)=>Text(x0+a*unit-57,z0-b*unit-17,114,34,s,14,Cream,false,Mid);
        Label(-28,62,T("一舍","一号寮","Dorm 1"));Label(-28,27,T("二舍","二号寮","Dorm 2"));
        Label(27,52,T("食堂","食堂","Hall"));Label(-71,-40,T("北教学楼","北教学棟","North Bldg"));
        Text(x+610,y+507,72,47,"↑  N",18,Ink,false,Mid);
        for(int j=0;j<(year?10:8);j++){
            var entry=book.entries[j];
            float a=x0+entry.x*unit,b=z0-entry.z*unit;
            if(j==5){b-=28;a-=9;}
            if(j==6){a+=19;b-=12;}
            if(j==7){a+=7;b+=16;}
            if(selected==j)Dot(a,b,23,Paper);
            Dot(a,b,17,selected==j?Vermilion:Has(j)?Dye(0x357f73):Dye(0xb37c34));
            Text(a-18,b-18,36,36,(j+1).ToString("00"),14,Paper,false,Mid);
            if(Hit(a-18,b-18,36,36))selected=j;
            float top=y+116+j*(year?44:55);
            float h=year?42:53;
            if(selected==j||Hover(x+735,top,403,h))Box(x+735,top,403,h,Alpha(Ink,selected==j?.116f:.059f));
            Text(x+749,top,52,h,(j+1).ToString("00"),16,Vermilion);
            Text(x+794,top,313,h,entry.name[lang],18,Ink);
            if(Has(j))Dot(x+1114,top+h*.5f,6,Dye(0x357f73));
            if(Hit(x+735,top,403,h))selected=j;
        }
        float ux=x0+Mathf.Clamp(walker.position.x,-118,141)*unit,uy=z0-Mathf.Clamp(walker.position.z,-67,100)*unit;
        Dot(ux,uy,8,Paper);Dot(ux,uy,5,Dye(0x157eca));
        Dot(x+10,y+608,5,Dye(0x157eca));Text(x+26,y+588,125,40,T("你在这里","現在地","You"),16,Ink);
        Dot(x+158,y+608,6,Dye(0x357f73));Text(x+175,y+588,147,40,T("已收集","収集済み","Collected"),16,Ink);
        Text(x+277,y+588,423,40,T("示意图   ·   方位参考 [C] [J]","略図   ・   位置参考 [C] [J]","Sketch plan   /   Orientation [C] [J]"),16,Muted,false,Right);
        Text(x+738,y+556,419,51,book.entries[selected].place[lang],18,Vermilion);
        if(Has(selected)&&Button(x+738,y+615,152,59,T("重读","再読","Reread")))Read(selected,true);
        if(Button(x+903,y+615,235,59,T("前往此处   E","ここへ移動   E","Go here   E"),true))Travel(selected);
        if(Word(x,y+640,169,T("回到标题","タイトルへ","Title screen"),Muted))Title();
        if(Word(x+182,y+640,184,T("操作说明","遊び方","How to play"),Ink)){
            previous=ScreenMode.Map;page=ScreenMode.Guide;
        }
        if(Word(x+400,y+640,293,reset?T("确认清空手记？","本当に消去しますか？","Confirm clearing notes?"):
            T("重新收集","収集をリセット","Reset collection"),Vermilion)) {
            if(reset){bits=0;year=false;Save();Begin();}reset=!reset;
        }
    }
}
