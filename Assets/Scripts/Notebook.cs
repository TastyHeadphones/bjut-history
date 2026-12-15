using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

public partial class Walk
{
    void Reference(float x,float y,float w,char id,float h=34) {
        var src=book.sources[id-'A'];
        bool hot=Hover(x,y,w,h);
        Text(x,y,w,h,"["+id+"]    "+src.title[lang]+"   ↗",17,hot?Vermilion:Ink);
        if(hot)Line(x,y+h-2,w,Alpha(Vermilion,.65f));
        if(Hit(x,y,w,h))Application.OpenURL(src.url);
    }
    void Footnotes(float x,float y,string refs) {
        foreach(char id in refs) {
            bool hot=Hover(x,y,67,43);
            Text(x,y,67,43,"["+id+"] ↗",17,hot?Red:Ink,false,Mid);
            if(hot)Line(x+7,y+39,53,Red);
            if(Hit(x,y,67,43))Application.OpenURL(book.sources[id-'A'].url);
            x+=68;
        }
    }
    void Stamp(float x,float y,float size) {
        var matrix=GUI.matrix;
        GUIUtility.RotateAroundPivot(-14,new Vector2(x*scale,y*scale));
        Art("Stamp",x-size/2,y-size/2,size,size,Alpha(Vermilion,.88f));
        GUI.matrix=matrix;
    }
    void Page() {
        var e=Entries[focus];
        Dim(.59f);
        float x=cx-585,y=cy-344;
        const float w=1170,h=688;
        Shadow(x-19,y-14,w+38,h+35);
        Stock(x-19,y-14,w+38,h+35,Ink);
        Frame(x-13,y-10,w+26,h+26,Alpha(Gold,.68f));
        // Cloth spine, untrimmed page edges and red ribbon.
        for(int j=3;j>=1;j--) {
            Box(x-j*2,y+j*4,w+j*4,h,j%2==0?Cream:Buff);
            Line(x-j*2,y+j*4+h,w+j*4,Muted);
        }
        Box(cx+367,y-27,38,52,Vermilion);
        Stock(x,y,w,h,Cream);
        Box(cx,y,585,h,Alpha(Color.white,.11f));
        Box(cx-151,y,302,h,Alpha(Dye(0x492610),.34f),seam);
        Rule(cx,y,h,Alpha(Ink,.28f));
        for(int j=0;j<7;j++) {
            float ty=y+51+j*97;
            Dot(cx,ty,2,Muted);Dot(cx,ty+24,2,Muted);
            Rule(cx-1,ty,24,Buff,2);
        }
        float l=x+42;
        Art("Badge",l+1,y+33,74,74,Sea);
        Art("Record",l+92,y+34,234,66,Ink);
        Text(l+338,y+46,158,51,T("平 乐 园","平楽園の手帳","Field notes"),22,Vermilion,true,Right);
        Banner(l,y+118,491,Season(focus>=8),Sea);
        var matrix=GUI.matrix;
        GUIUtility.RotateAroundPivot(-2,new Vector2((l+248)*scale,(y+339)*scale));
        Shadow(l+5,y+184,482,323);
        Box(l+4,y+182,482,323,Dye(0xfff9e4));
        Frame(l+4,y+182,482,323,Alpha(Muted,.5f));
        Art("Plate"+(focus+(modern?10:0)),l+16,y+194,458,297);
        Dust(l+16,y+194,458,297,.067f);
        for(int i=0;i<2;i++){
            float tx=l+40+i*410,ty=y+201;
            GUI.matrix=matrix;
            GUIUtility.RotateAroundPivot(i==0?-38:35,new Vector2(tx*scale,ty*scale));
            Box(tx-53,ty-12-i*11,106,27,Alpha(Dye(0xe4c98c),.66f));
            Dust(tx-53,ty-12-i*11,106,27);
        }
        GUI.matrix=matrix;
        Stamp(l+445,y+499,133);
        Text(l,y+540,348,53,T("北京工业大学   ·   图记","北京工業大学   ・   挿絵","BJUT   /   Illustration")+"   "+Number(focus),17,Muted,true);
        Line(l,y+598,494,Alpha(Ink,.52f));
        Text(l,y+606,200,51,focus<Count?T("纸鹤","折り鶴","Cranes")+"   "+Total+" / 8":
            T("翌年篇","翌年の記録","1961 supplement"),19,Vermilion,true);
        for(int j=0;j<Count;j++)Art("Fold",l+202+j*37,y+622,29,20,Has(j)?Vermilion:Alpha(Sea,.31f));

        l=cx+48;
        const int rw=494;
        Text(l,y+25,407,42,e.place[lang],18,Sea,true);
        Box(l+431,y,63,75,Vermilion);
        Text(l+431,y+12,63,55,Number(focus),27,Cream,true,Mid);
        Text(l-1,y+69,501,66,e.name[lang],34,Ink,true);
        Line(l,y+144,rw,Sea,2);Line(l,y+149,rw,Sea);
        for(int k=1;k<=6;k++)Line(l,y+157+k*30,rw,Alpha(Sea,.132f));
        Text(l,y+160,rw,177,e.text[lang],21,Ink,false,TextAnchor.UpperLeft,true);
        Rule(l,y+354,87,Vermilion,3);
        Text(l+14,y+342,466,39,T("复原说明","再現について","Reconstruction note"),17,Vermilion,true);
        Text(l+14,y+381,480,73,e.note[lang],17,Muted,false,TextAnchor.UpperLeft,true);
        Line(l,y+464,rw,Alpha(Sea,.49f));
        Text(l,y+471,rw,34,T("参考资料   ·   点击查看原文","参考資料   ・   原文を開く","References   /   Open original"),16,Vermilion,true);
        int row=0;
        foreach(char id in e.refs)Reference(l,y+505+row++*32,rw,id,32);
        Art("School",l,y+619,193,36,Alpha(Sea,.8f));
        if(Button(l+231,y+610,263,52,justFinished?T("听铃声   E","鐘を聴く   E","Hear the bell   E"):
            T("合上手记   E","手帳を閉じる   E","Close note   E"),true))Close();
    }
}
