sampler2D _Canal;
float4x4 _RippleVP;
float _Bank;

half3 waterSurface(float3 p,float3 ray,float3 sun,float t,float shadow) {
    float2 q=float2(p.x,p.z*5.11);
    float w=tex2D(_NoiseTex,q*.073+_Time.y*float2(.007,.016)).g-.49;
    float l=tex2D(_NoiseTex,q*.187+_Time.y*float2(-.011,.023)).b-.5;
    float2 chop=float2(l*.026,.059*(w+l));
    float4 mirror=mul(_RippleVP,float4(p,1));
    float2 uv=mirror.xy/max(.002,mirror.w)*.5+.5;
    float3 image=tex2D(_Canal,saturate(uv+chop)).rgb;
    float3 tint=lerp(float3(.183,.55,.562),float3(.459,.295,.402),t);
    float3 sky=lerp(tint,float3(1,.722,.469),saturate(.93+ray.y));
    image=lerp(sky,image,_Bank);
    float3 normal=normalize(float3(l*.234,1,(w+l)*.52));
    float spec=pow(saturate(dot(reflect(ray,normal),sun)),84);
    float flecks=smoothstep(.294,.507,w+.87*l);
    float3 c=lerp(float3(.076,.257,.233),image,.86+ray.y*.45);
    c+=float3(.08,.151,.155)*(.5+w);
    c+=float3(1,.802,.526)*(.32*flecks+.95*spec)*shadow;
    if(_Modern>.5) {
        float bank=saturate(.5+ray.y*.86);
        c=lerp(image*float3(.82,.979,1.12),c,.65-bank*.8);
        c+=float3(.99,.505,.208)*smoothstep(.14,.44,w+l)*pow(saturate(dot(ray.xz,sun.xz)),6);
    }
    return c;
}

void masonry(inout half3 base,inout float age,float2 uv,float3 grain,float3 broad,float dist) {
    float2 block=uv*float2(3.83,10.7);
    block.x+=floor(block.y)*.5;
    float2 edge=abs(frac(block)-.5);
    float mortar=smoothstep(.429,.489,max(edge.y,edge.x));
    float nearWall=saturate((38-dist)*.036);
    float3 fired=tex2D(_NoiseTex,floor(block)*.038).rgb;
    float stain=tex2D(_NoiseTex,uv*float2(.15,.02)).g;
    float soot=saturate(1-uv.y*.88)*(.18+grain.b*.3);
    base=lerp(base,half3(.86,.795,.668),mortar*.65*nearWall);
    age+=((fired.r-.5)*.204+(fired.b-.5)*.22)*nearWall;
    age-=soot+.26*max(0,stain+.47*broad.b-.76);
}

void gravel(inout half3 base,inout float age,float2 uv,float3 grain,float3 broad,float dist) {
    float g=tex2D(_NoiseTex,uv*.165).r;
    float3 fleck=tex2D(_NoiseTex,uv*.43).rgb;
    float detail=saturate(1.33-.064*dist);
    float wash=smoothstep(.41,.7,grain.b*.57+broad.b*.43);
    float veins=smoothstep(.65,.86,g);
    age+=(grain.g-.5)*.19+(broad.b-.5)*.27+(fleck.r-.5)*.26*detail;
    age+=detail*(veins*.256-.25*(1-smoothstep(.144,.227,g)));
    base=lerp(base,half3(.478,.346,.262),wash*.57);
}

// Map the five stars directly on the cloth before displacement. This keeps
// the small stars on both faces even when the free corner turns in the wind.
float goldStar(float2 v,float heading) {
    float theta=abs(frac((atan2(v.x,v.y)-heading)*.79577472+.5)-.5)*1.25663706;
    float border=length(v)*cos(1.25663706-theta);
    float aa=clamp(.46*fwidth(border),.011,.31);
    return 1-smoothstep(.309017-aa,.309017+aa,border);
}
half3 flagColor(float3 p) {
    float u=(p.x+39)/3.5;
    float2 grid=float2(u*30,(12.84-u*.39-p.y)*(30/3.5));
    float stars=goldStar((grid-float2(5,5))/3,3.14159265);
    stars+=goldStar(grid-float2(10,2),-1.030377);
    stars+=goldStar(grid-float2(12,4),-1.428899);
    stars+=goldStar(grid-float2(12,7),-1.849096);
    stars+=goldStar(grid-float2(10,9),-2.245537);
    return lerp(half3(.91,.106,.047),half3(1.02,.873,.204),saturate(stars));
}

// Rain caught between the long granite slabs and in dark patches of asphalt.
// The sky is sampled in the direction of reflection, without a second camera.
half3 rain(float2 uv,float3 ray,float3 sun,float shadow,float3 grain,float3 broad,half3 c) {
    float2 drift=tex2D(_NoiseTex,uv*float2(.065,.158)).bg;
    float film=smoothstep(.458,.576,.45*broad.b+.34*drift.x+.12*drift.y+.09*grain.b);
    float3 q=reflect(ray,normalize(float3((grain.g-.5)*.118,1,(grain.b-.5)*.128)));
    float clouds=tex2D(_NoiseTex,q.xz/(.24+abs(q.y))*.36+drift*.035).b;
    float horizon=saturate(1-abs(ray.y)*1.6);
    float3 sky=lerp(float3(.169,.443,.565),float3(.462,.242,.39),_Dusk);
    sky=lerp(sky,float3(.99,.65,.426),saturate(.43*horizon+.68*clouds-.13));
    float highlight=saturate(dot(q,sun));
    float glitter=pow(highlight,68);
    float3 reflection=sky*(.47+.397*shadow)+float3(1,.64,.319)*glitter;
    c=lerp(c,reflection,(.045+.316*horizon)*(.171+1.81*film));
    c+=float3(1,.712,.391)*(.51*glitter+.24*pow(highlight,14))*shadow*(.6+.85*film);
    return c;
}

void joints(inout half3 base,inout float age,float2 uv,float3 grain,float3 broad,float dist,float k) {
    float nearEdge=saturate(1.32-dist*.027);
    if(k<32.5){
        float grit=tex2D(_NoiseTex,uv*.51).r;
        float worn=smoothstep(.35,.67,.3*broad.g+.4*grain.b+.3*broad.b);
        age+=.37*(grit-.5)+.39*(grain.g-.5)+.25*(worn-.55);
        age-=.23*nearEdge*(1-smoothstep(.014,.028,abs(broad.b+.066*grain.b-.477)))*worn;
    } else {
        bool paving=k<33.5;
        float2 cell=uv*(paving?float2(.92,1.84):float2(.83,.48));
        cell.x+=frac(floor(cell.y)*.5);
        float2 edge=abs(frac(cell)-.5);
        float joint=max(edge.x,edge.y);
        float quarry=tex2D(_NoiseTex,(floor(cell)+.5)/256).r;
        age+=.19*(quarry-.5)+.21*(grain.b-.5)+.15*(broad.b-.5);
        age+=nearEdge*(.19*smoothstep(.46,.482,joint)-.6*smoothstep(.476,.50,joint));
        if(paving){
            float band=max(abs(frac(uv.x*.115)-.5),abs(frac(uv.y*.115)-.5));
            base*=1-.242*smoothstep(.47,.474,band);
        } else {
            age-=.48*exp(-max(0,uv.y)*.31)*broad.b;
        }
    }
}

// Recessed frames, varying blind heights, ceiling strips and reflection
// across adjacent panels. Floor bands do not restart at every mullion.
half3 glassFront(float2 uv,float3 n,float3 ray,float3 p,float3 sun,float3 grain,
                 float curtain,float dist,inout half3 base,out float glazing) {
    float2 bay=(uv-float2(0,.89))/lerp(float2(3.14,3.46),float2(1.51,1.73),curtain);
    float2 pos=frac(bay);
    float2 edge=abs(pos-.5);
    float2 span=lerp(float2(.344,.317),float2(.477,.474),curtain);
    float2 aa=clamp(.64*fwidth(bay),.008,.078);
    float2 frame=1-smoothstep(span-aa,span+aa,edge);
    glazing=frame.x*frame.y;
    float2 rim=span+.034;
    if(all(edge<rim))base*=.44;
    float close=saturate(1.2-dist*.014);
    float split=abs(frac(pos.x*3)-.5);
    float bar=smoothstep(.449,.49,split)+1-smoothstep(.01,.024,abs(pos.y-.685));
    glazing*=1-saturate(bar)*.91*(1-curtain)*close;
    float2 addr=floor(bay)+floor(dot(p.xz,abs(n.xz)))*float2(2,5);
    float2 choice=tex2D(_NoiseTex,(addr+.5)/256).rg;
    float light=smoothstep(.877-.26*_Dusk,.98-.28*_Dusk,choice.x);
    float3 q=reflect(ray,n);
    q.y+=(choice.x-.5)*.042;
    float cloudy=tex2D(_NoiseTex,q.xz/(.244+abs(q.y))*.361+float2(.27,-.105)).b;
    float horizon=smoothstep(.014,.43,q.y+.061*(grain.b-.5));
    float3 sky=lerp(float3(.033,.094,.161),float3(.171,.451,.579),horizon);
    float band=smoothstep(.497,.6,cloudy)*horizon;
    sky=lerp(sky,lerp(float3(.706,.804,.791),float3(.99,.495,.427),_Dusk),band*.63);
    sky+=float3(.39,.194,.103)*exp(-abs(q.y-.189)*6.3);
    sky+=float3(.86,.471,.234)*pow(saturate(dot(q,sun)),18);
    float2 room=pos+float2(dot(ray.xz,abs(n.zx)),ray.y)*.192;
    float blind=step(.392+choice.y*.7,pos.y);
    float slats=sin(105*pos.y)*.068*close;
    float tube=(1-smoothstep(.013,.04,abs(room.y-.724)))*step(abs(room.x-.5),.253);
    float3 tungsten=lerp(float3(1.15,.698,.293),float3(.727,.949,1.03),step(.603,choice.y));
    float3 lit=tungsten*(.52+.53*room.y+.87*tube);
    sky*=.86+.24*choice.x;
    float3 glass=lerp(sky,lit,light*(.726+.171*curtain));
    glass=lerp(glass,glass*(.64+slats),.88*blind);
    return glass*(1-.26*smoothstep(.73,.94,pos.y)*close);
}
