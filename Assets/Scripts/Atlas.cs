using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

public partial class Walk
{
    bool reset;
    void Atlas() {
        Dim();
        float x=cx-617,y=cy-369;
        Shadow(x,y,1234,738);
        Stock(x,y,1234,738,Cream);
        Frame(x+8,y+8,1218,722,Sea);
        x+=32;
        Art("Plan",x,y+20,191,72,Ink);
        Rule(x+208,y+34,47,Vermilion,2);
        Text(x+229,y+27,305,59,T("平 乐 园    ·    校 舍 分 布","平楽園    ・    構内案内図","Pingleyuan   /   Campus map"),20,Ink,true);
        for(int i=0;i<2;i++) {
            if(Button(x+535+i*97,y+33,88,47,(1960+i).ToString(),year==(i==1))){
                year=i==1;
                if(!year&&walker.position.x>52)MoveTo(book.entries[0].Arrival,184,0);
                campus.future.SetActive(year);selected=year?8:0;reset=false;
                FindNear();
            }
        }
        float l=x+776;
        Art("Fold",l,y+41,41,28,Vermilion);
        Text(l+53,y+29,235,52,T("手记","手帳","Field notes")+"    "+Total+" / 8",22,Ink,true);
        if(Word(l+291,y+34,102,T("关闭   ×","閉じる  ×","Close  ×"),Ink,18))Close();
        Line(x,y+100,1170,Sea,2);Line(x,y+105,1170,Sea);
        float top=y+123;
        Art(year?"East":"West",x,top,720,476);
        Frame(x,top,720,476,Ink);
        Frame(x-4,top-4,728,484,Sea);
        Box(x+244,top,4,476,Alpha(Pine,.066f));Rule(x+248,top,476,Alpha(Cream,.55f));
        Box(x+492,top,4,476,Alpha(Pine,.066f));Rule(x+496,top,476,Alpha(Cream,.55f));
        Art("Compass",x+632,top+353,70,92);
        void Label(float a,float b,string s,int w=80){
            Box(x+a-w/2,top+b-13,w,26,Alpha(Cream,.92f));
            Text(x+a-w/2,top+b-14,w,27,s,15,Ink,true,Mid);
        }
        Label(244,121,T("一舍","一号寮","Dorm 1"));
        Label(244,215,T("二舍","二号寮","Dorm 2"));
        Label(395,166,T("食堂","食堂","Hall"),67);
        Label(127,390,T("北教学楼","北教学棟","North Bldg"),96);
        if(year) {
            Label(631,121,T("三舍","三号寮","Dorm 3"));Label(631,215,T("四舍","四号寮","Dorm 4"));
        }
        const float unit=2.65f;
        float x0=x+324,z0=top+303;
        float ux=x0+Clamp(walker.position.x,-115,141)*unit,uy=z0-Clamp(walker.position.z,-57,106)*unit;
        for(int j=0;j<(year?10:8);j++){
            var entry=book.entries[j];
            float a=x0+entry.x*unit,b=z0-entry.z*unit;
            if(j==5){b-=19;a-=5;}
            if(j==6){a+=19;b-=4;}
            if(j==7)b+=19;
            bool active=selected==j;
            if(active||Hover(a-18,b-18,36,36))Dot(a,b,23,Vermilion);
            Dot(a,b,20,Cream);
            Dot(a,b,17,active?Vermilion:Has(j)?Sea:Pine);
            Text(a-19,b-19,38,37,Number(j),15,Cream,true,Mid);
            if(Hit(a-19,b-19,38,38))selected=j;
            // Keep the direction arrow legible when the player stands on a stop.
            if(Abs(ux-a)<28&&Abs(uy-b)<28)ux=a-28;
            float row=top-5+j*(year?44:55),h=year?44:55;
            if(active)Stock(l,row,394,h,Vermilion);
            else if(Hover(l,row,394,h))Box(l,row,394,h,Buff);
            Line(l,row,394,Alpha(Sea,.34f));
            Text(l+13,row,42,h,Number(j),17,active?Cream:Vermilion,true);
            Rule(l+52,row+9,h-18,Alpha(active?Cream:Sea,.39f));
            Text(l+69,row,276,h,entry.name[lang],19,active?Cream:Ink,true);
            if(Has(j))Art("Fold",l+349,row+h/2-10,29,20,active?Gold:Vermilion);
            if(Hit(l,row,394,h)){selected=j;reset=false;}
        }
        Dot(ux,uy,14,Cream);
        var matrix=GUI.matrix;
        GUIUtility.RotateAroundPivot(yaw,new Vector2(ux*scale,uy*scale));
        Art("Locate",ux-13,uy-13,26,26,Blue);
        GUI.matrix=matrix;
        Art("Locate",x,y+620,26,26,Blue);Text(x+33,y+612,115,40,T("你在这里","現在地","You"),16,Ink);
        Art("Fold",x+133,y+622,30,21,Vermilion);Text(x+174,y+612,118,40,T("已收集","収集済み","Collected"),16,Ink);
        Text(x+291,y+612,288,40,T("示意图   ·   方位参考","略図   ・   位置参考","Sketch plan   /   Orientation"),16,Muted,false,Right);
        Footnotes(x+586,y+611,"CJ");
        Line(x,y+659,720,Sea);
        Line(l,y+558,394,Sea);
        Text(l+4,y+565,387,53,book.entries[selected].place[lang],19,Vermilion,true);
        if(Has(selected)&&Button(l,y+645,141,57,T("重读","再読","Reread")))Read(selected,true);
        if(Button(l+156,y+645,238,57,T("前往此处   E","ここへ移動   E","Go here   E"),true))Travel(selected);
        if(Word(x,y+669,160,T("回到标题","タイトルへ","Title screen"),Ink))Title();
        if(Word(x+168,y+669,177,T("游园须知","遊び方","How to play"),Ink))HelpSheet();
        if(Word(x+431,y+669,287,reset?T("确认清空手记？","本当に消去しますか？","Confirm clearing notes?"):
            T("重新收集","収集をリセット","Reset collection"),Vermilion)) {
            if(reset){bits=0;year=false;Save();Begin();}else reset=true;
        }
        Box(x+678,y,142,738,Alpha(Dye(0x6b442a),.19f),seam);
        Rule(x+749,y,738,Alpha(Cream,.6f));
    }
}
