using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

// The same inks, registration rules and paper stock across the interface.
// Positions are on a 1344 x 810 sheet, with extra space on the long axis.
public partial class Walk
{
    readonly Font[] fonts=new Font[4];
    readonly Dictionary<string,Texture2D> prints=new();
    Texture2D wash,shade,spot,pulp,seam,falloff;
    GUIStyle textStyle;
    float scale,width,height,cx,cy;
    static readonly Color Cream=Dye(0xfff1cb), Ink=Dye(0x153f3d), Pine=Dye(0x0d3030),
        Sea=Dye(0x2b6761), Muted=Dye(0x586354), Vermilion=Dye(0xb53523), Red=Dye(0xd44c2d),
        Paper=Dye(0xf9e8c1), Buff=Dye(0xebd4a2), Gold=Dye(0xffce7e), Blue=Dye(0x1164a0);
    const TextAnchor Left=TextAnchor.MiddleLeft,Mid=TextAnchor.MiddleCenter,Right=TextAnchor.MiddleRight;
    static Color Alpha(Color c,float a)=>new Color(c.r,c.g,c.b,a);
    static Texture2D Mask(int w,int h,System.Func<float,float,float> fn) {
        var t=new Texture2D(w,h,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
        for(int j=0;j<h;j++)for(int i=0;i<w;i++)
            t.SetPixel(i,j,Alpha(Color.white,fn(i/(float)(w-1),j/(float)(h-1))));
        t.Apply(false,true);
        return t;
    }
    void InitPrint() {
        fonts[0]=Resources.Load<Font>("NotoSansSC"); fonts[1]=Resources.Load<Font>("NotoSerifSC");
        fonts[2]=Resources.Load<Font>("NotoSansJP"); fonts[3]=Resources.Load<Font>("NotoSerifJP");
        foreach(var t in Resources.LoadAll<Texture2D>("Ink"))prints.Add(t.name,t);
        wash=Mask(256,2,(x,y)=>1-SmoothStep(0,1,(x-.23f)*1.32f));
        shade=Mask(2,192,(x,y)=>Pow(1-y,1.5f));
        spot=Mask(96,96,(x,y)=>Clamp01((.5f-Vector2.Distance(new Vector2(x,y),Vector2.one*.5f))*47));
        seam=Mask(128,2,(x,y)=>Exp(-9*Abs(x-.5f)));
        falloff=Mask(2,128,(x,y)=>Pow(y,2));
        var r=new System.Random(1960);
        pulp=Mask(384,384,(x,y)=>.72f*(float)r.NextDouble()+.26f*PerlinNoise(x*25,y*54));
        pulp.wrapMode=TextureWrapMode.Repeat;
    }
    Rect Rct(float x,float y,float w,float h)=>new Rect(Round(x*scale),Round(y*scale),Round(w*scale),Round(h*scale));
    void Box(float x,float y,float w,float h,Color color,Texture2D t=null) {
        if(Event.current.type!=EventType.Repaint)return;
        GUI.color=color;GUI.DrawTexture(Rct(x,y,w,h),t?t:Texture2D.whiteTexture);GUI.color=Color.white;
    }
    void Art(string id,float x,float y,float w,float h,Color tint)=>Box(x,y,w,h,tint,prints[id]);
    void Art(string id,float x,float y,float w,float h)=>Art(id,x,y,w,h,Color.white);
    void Dust(float x,float y,float w,float h,float alpha=.128f) {
        if(Event.current.type!=EventType.Repaint)return;
        GUI.color=Alpha(Dye(0x623e1b),alpha);
        GUI.DrawTextureWithTexCoords(Rct(x,y,w,h),pulp,new Rect(.05f,.01f,w/310,h/310));
        GUI.color=Color.white;
    }
    void Stock(float x,float y,float w,float h,Color c) {
        Box(x,y,w,h,c);
        Box(x,y,w,h,Alpha(Dye(0x8a531f),.067f),shade);
        Dust(x,y,w,h);
    }
    void Line(float x,float y,float w,Color color,float h=1)=>Box(x,y,w,Max(h,1/scale),color);
    void Rule(float x,float y,float h,Color color,float w=1)=>Box(x,y,Max(w,1/scale),h,color);
    void Dot(float x,float y,float r,Color c)=>Box(x-r,y-r,r*2,r*2,c,spot);
    void Frame(float x,float y,float w,float h,Color c,float thick=1) {
        Line(x,y,w,c,thick);Line(x,y+h-thick,w,c,thick);
        Rule(x,y,h,c,thick);Rule(x+w-thick,y,h,c,thick);
    }
    void CornerFrame(float x,float y,float w,float h,Color c) {
        Frame(x,y,w,h,Alpha(c,.67f));
        for(int i=0;i<4;i++){
            float l=x+(i%2==0?-4:w-12),t=y+(i<2?-4:h-12);
            Frame(l,t,16,16,c,2);
            Line(l+(i%2==0?0:-43),t+(i<2?9:6),58,c,2);
            Rule(l+(i%2==0?9:6),t+(i<2?0:-43),58,c,2);
        }
    }
    void Text(float x,float y,float w,float h,string words,float size,Color c,bool serif=false,
        TextAnchor align=Left,bool wrap=false,bool chinese=false) {
        if(Event.current.type!=EventType.Repaint)return;
        textStyle??=new GUIStyle();
        textStyle.font=fonts[(!chinese&&lang==1?2:0)+(serif?1:0)];
        textStyle.fontSize=Max(8,RoundToInt(size*scale));
        textStyle.alignment=align;textStyle.wordWrap=wrap;textStyle.normal.textColor=c;
        var area=Rct(x,y,w,h);
        var content=new GUIContent(words);
        // At fractional scales some CJK lines round up to an extra row.
        if(wrap)while(textStyle.fontSize>9 && textStyle.CalcHeight(content,area.width)>area.height)
            textStyle.fontSize--;
        GUI.Label(area,content,textStyle);
    }
    bool Hit(float x,float y,float w,float h)=>GUI.Button(Rct(x,y,w,h),GUIContent.none,GUIStyle.none);
    bool Hover(float x,float y,float w,float h)=>Rct(x,y,w,h).Contains(Event.current.mousePosition);
    bool Button(float x,float y,float w,float h,string label,bool red=false,float size=19) {
        bool hot=Hover(x,y,w,h);
        Color c=red?(hot?Red:Vermilion):(hot?Sea:Ink);
        Box(x+1,y+3,w,h,Alpha(Pine,.38f));
        Box(x,y,w,h,c);
        Frame(x+4,y+4,w-8,h-8,Alpha(Cream,hot?.97f:.61f));
        Text(x+6,y-1,w-12,h,label,size,Cream,true,Mid);
        return Hit(x,y,w,h);
    }
    bool Word(float x,float y,float w,string s,Color c,int size=17) {
        bool hover=Hover(x,y,w,44);
        Text(x,y,w,44,s,size,c,false,Mid);
        if(hover)Line(x+6,y+40,w-12,c,2);
        return Hit(x,y,w,44);
    }
    void Shadow(float x,float y,float w,float h) {
        Box(x+7,y+11,w,h,Alpha(Color.black,.25f));
        Box(x+2,y+5,w,h,Alpha(Color.black,.26f));
    }
    void Dim(float a=.7f) {
        Box(0,0,width,height,Alpha(Dye(0x092327),a));
        Box(0,height*.41f,width,height*.59f,Alpha(Pine,.47f),shade);
    }
    void Banner(float x,float y,float w,string word,Color c) {
        Line(x,y+14,w*.5f-108,Alpha(c,.68f));
        Line(x+w*.5f+108,y+14,w*.5f-108,Alpha(c,.68f));
        for(int j=-1;j<=1;j+=2)Art("Star",x+w*.5f+j*97-7,y+7,14,14,c);
        Text(x+w*.5f-91,y,182,29,word,16,c,true,Mid);
    }
    void OnGUI() {
        if(!eye||book==null||Event.current.type==EventType.Layout)return;
        scale=Min(Screen.width/1344f,Screen.height/810f);
        width=Screen.width/scale;height=Screen.height/scale;
        cx=width/2;cy=height/2;GUI.depth=0;
        switch(page) {
            case ScreenMode.Title: Cover();break;
            case ScreenMode.Walk: if(!hidden)Hud();break;
            case ScreenMode.Leaf: Page();break;
            case ScreenMode.Map: Atlas();break;
            case ScreenMode.Guide: Guide();break;
            case ScreenMode.Board: Bulletin();break;
            case ScreenMode.Lift: LiftSheet();break;
            case ScreenMode.Car: CarPanel();break;
            case ScreenMode.End: Finale();break;
        }
    }
}
