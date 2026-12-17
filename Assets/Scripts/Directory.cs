using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

public partial class Walk
{
    bool directory,typing,clearFocus;
    int cursor;
    string query="";
    readonly List<int> matches=new();
    readonly GUIStyle field=new();
    const int Rows=8;

    void SetDirectory(bool open) {
        directory=open;clearFocus=open;typing=false;query="";cursor=0;reset=false;
        if(open)FilterLots();
    }
    void FilterLots() {
        cursor=0;matches.Clear();
        var list=campus.now.places;
        var term=query.Trim();
        bool Contains(string name)=>name.IndexOf(term,System.StringComparison.OrdinalIgnoreCase)>=0;
        for(int i=0;i<list.Length;i++) {
            var b=list[i];
            if(Contains(b.name)||Contains(b.jp)||Contains(b.en)||Number(i)==term)matches.Add(i);
        }
    }
    void VisitBuilding() {
        if(matches.Count==0)return;
        var lot=campus.now.places[matches[cursor]];
        MoveTo(lot.Arrival,Lot.Heading(lot.Primary),lot.Raised(lot.Primary)?-17:-12);
        SetDirectory(false);
        page=ScreenMode.Walk;hidden=false;flash=.64f;
        FindNear();
    }
#if UNITY_WEBGL && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")]
    static extern int CampusSearch(int active);
    bool webFinding;
#endif
    int SearchKey() {
#if UNITY_WEBGL && !UNITY_EDITOR
        bool active=page==ScreenMode.Map&&directory&&typing;
        if(webFinding||active){
            webFinding=active;
            return CampusSearch(active?1:0);
        }
#endif
        return 0;
    }
    void BrowseLots(int action=0) {
        if((action==3||Input.GetKeyDown(KeyCode.Tab)||(!typing&&Input.GetKeyDown(KeyCode.V)))&&matches.Count>0)
            OpenFloors(campus.now.places[matches[cursor]]);
        else if(action==2||Input.GetKeyDown(KeyCode.Escape))SetDirectory(false);
        else if(action==1||Input.GetKeyDown(KeyCode.Return)||(!typing&&Input.GetKeyDown(KeyCode.E)))VisitBuilding();
        else if(!typing&&Input.GetKeyDown(KeyCode.M))Close();
        else if(!typing&&Input.GetKeyDown(KeyCode.T))SelectEra((Era+1)%3,false);
        else if(Input.GetKeyDown(KeyCode.DownArrow))cursor=Min(cursor+1,Max(0,matches.Count-1));
        else if(Input.GetKeyDown(KeyCode.UpArrow))cursor=Max(cursor-1,0);
        else if(!typing&&Input.GetKeyDown(KeyCode.LeftArrow))cursor=Max(cursor-Rows,0);
        else if(!typing&&Input.GetKeyDown(KeyCode.RightArrow))cursor=Min(cursor+Rows,Max(0,matches.Count-1));
    }
    void DirectorySheet(float l,float y,float x0,float z0,float unit) {
        var lots=campus.now.places;
        Box(l,y+119,394,50,Cream);
        Frame(l,y+119,394,50,typing?Vermilion:Sea);
        field.font=fonts[lang==1?2:0];field.fontSize=RoundToInt(19*scale);
        field.normal.textColor=field.focused.textColor=Ink;field.alignment=Left;
        GUI.SetNextControlName("FindLot");
        string input=GUI.TextField(Rct(l+13,y+120,328,48),query,36,field);
        if(clearFocus){GUI.FocusControl(null);clearFocus=false;}
        typing=GUI.GetNameOfFocusedControl()=="FindLot";
        if(query!=input){query=input;FilterLots();}
        if(!typing&&query.Length==0)Text(l+13,y+120,335,48,T("按名称搜索","建物名で検索","Search by building name"),18,Muted);
        if(Word(l+341,y+121,51,"×",Vermilion,23)){
            GUI.FocusControl(null);query="";FilterLots();
        }
        int first=cursor/Rows*Rows;
        for(int row=0;row<Rows&&first+row<matches.Count;row++){
            int i=matches[first+row];
            var b=lots[i];
            float yy=y+179+row*46;
            bool active=first+row==cursor;
            if(active)Stock(l,yy,394,46,Vermilion);
            else if(Hover(l,yy,394,46))Box(l,yy,394,46,Buff);
            Line(l,yy,394,Alpha(Sea,.35f));
            Text(l+14,yy,43,46,Number(i),16,active?Cream:Vermilion,true);
            Text(l+61,yy,323,46,T(b.name,b.jp,b.en),18,active?Cream:Ink,true);
            if(Hit(l,yy,394,46)){cursor=first+row;GUI.FocusControl(null);}
        }
        if(matches.Count==0){
            Text(l,y+276,394,65,T("没有找到楼宇","該当する建物がありません","No buildings found"),21,Ink,true,Mid);
            return;
        }
        for(int j=0;j<matches.Count;j++) {
            var b=lots[matches[j]];
            float x=x0+b.Origin.x*unit,z=z0-b.Origin.z*unit;
            float w=Max(10,b.Width*unit),h=Max(10,b.Depth*unit);
            if(Hover(x-w/2,z-h/2,w,h))Frame(x-w/2,z-h/2,w,h,Vermilion,2);
            if(Hit(x-w/2,z-h/2,w,h)){cursor=j;GUI.FocusControl(null);}
        }
        int id=matches[cursor];
        var lot=lots[id];
        float u=x0+lot.Origin.x*unit,v=z0-lot.Origin.z*unit;
        Dot(u,v,22,Cream);Dot(u,v,19,Vermilion);
        Text(u-21,v-22,42,42,Number(id),16,Cream,true,Mid);
        if(Word(l,y+556,86,"←",Ink,25))cursor=Max(first-Rows,0);
        Text(l+89,y+556,216,44,(first/Rows+1)+"   /   "+((matches.Count+Rows-1)/Rows),18,Sea,true,Mid);
        if(Word(l+308,y+556,86,"→",Ink,25)&&first+Rows<matches.Count)cursor=first+Rows;
        Text(l,y+605,394,51,lang==0?lot.en:lot.name,17,Muted,true,Left,false,true);
        if(Button(l,y+658,161,54,Floors,false,18))OpenFloors(lot);
        if(Button(l+173,y+658,221,54,T("前往入口","入口へ移動","Go to entrance"),true))VisitBuilding();
    }
}
