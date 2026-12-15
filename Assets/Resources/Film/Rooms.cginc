// The two rows of windows project into the same room space. Z measures
// distance back from the window, X runs along the wall. A corridor separates
// the two halves in the dormitories and the long teaching block.
float _Inside;
float4 _Plan, _Section;
float3 roomSpace(float3 p) {
    float2 horizontal=p.xz-_Plan.xy;
    horizontal=lerp(horizontal,horizontal.yx,_Section.w);
    return float3(horizontal.x,p.y-_Section.x,horizontal.y);
}
float repeatBay(float x) {
    return abs(frac(x/3.5+.5)*3.5-1.75);
}
float paneMask(float2 q, float gap, float top, float edge) {
    float u=repeatBay(q.x);
    float frame=min(gap*.5-.105-u,min(q.y-.966,top-.048-q.y));
    float bar=min(abs(u-gap*.155)-.037,abs(top-.5-q.y)-.043);
    return smoothstep(-edge,edge,min(frame,bar));
}
half3 exposeRoom(float3 world, float3 n, float3 ray, float distanceToEye, half3 base, half3 original,
                  float ao, float k, float3 grain, float2 pixel, float shadow) {
    float3 p=roomSpace(world);
    float3 eye=roomSpace(_WorldSpaceCameraPos);
    // Continue the same lighting on the visible flights above and below.
    float floorOffset=floor((p.y+.025)/_Section.y)*_Section.y;
    p.y-=floorOffset;
    eye.y-=floorOffset;
    float2 dir=lerp(ray.xz,ray.zx,_Section.w);
    float2 normal=lerp(n.xz,n.zx,_Section.w);
    float side=p.z<0?-1:1;
    float depth=_Plan.w-abs(p.z);
    float room=_Inside*step(.01,world.y)*saturate((min(depth,_Plan.z-abs(p.x))+.24)*4)*
                 saturate((min(p.y,_Section.y-p.y)+.24)*4);
    float hall=step(4,_Section.y);
    float gap=_Section.z;
    float top=_Section.y-.57;
    float landing=1-smoothstep(5.05,5.5,abs(p.x));
    if(_Plan.w==9 && abs(p.x)<8.7)gap=2.69;
    float x=p.x+hall*1.75;
    float slant=lerp(-.54,.38,_Section.w);
    float slope=.43-_Dusk*.125;
    float corridor=(1-smoothstep(1.51,1.79,abs(p.z)))*(1-_Section.w)*(1-landing);
    float2 cast=float2(x+depth*slant,p.y+depth*slope);
    float edge=.017+max(0,depth)*.009;
    float through=paneMask(cast,gap,top,edge);
    float lateral=1;
    if(_Section.w<.5) {
        // Cut the projection at partitions. Keep a little reflected light
        // at the far side where the pale plaster bounces it back.
        float size=_Plan.w>8.5?10.5:3.5;
        float u=frac((x+size*.5)/size)*size;
        float cut=lerp(u,x+5.25,landing);
        lateral=.17+.83*smoothstep(-.16,.15,cut+depth*slant);
    }
    float3 beam=normalize(float3(slant,slope,side));
    float nl=saturate(dot(float3(normal.x,n.y,normal.y),beam));
    float strip=through*lateral*(1-corridor);
    // Light leaking under the transoms along each row of doors.
    float edgeLight=abs(p.z);
    float track=exp2(-.106*abs(p.x))*exp2(-.28*abs(p.z));
    float leaked=1-smoothstep(.22,.83,repeatBay(p.x-.08+.57*(1.66-edgeLight)));
    // Radial pools under the porcelain lamps, spill through corridor doors.
    float2 cell=float2(p.x,p.z);
    float2 spacing=lerp(float2(5.25,9),float2(6,4),_Section.w);
    spacing=lerp(spacing,float2(7.5,10),hall);
    float2 offset=lerp(float2(2.625,side*5),float2(0,0),_Section.w);
    offset=lerp(offset,float2(0,5),hall);
    spacing=lerp(spacing,float2(7,10),max(landing,corridor)*(1-_Section.w));
    offset*=1-max(landing,corridor)*(1-_Section.w);
    float2 bulb=(frac((cell-offset)/spacing+.5)-.5)*spacing;
    float h=_Section.y-p.y-.55;
    float pool=exp2(-.67*dot(bulb,bulb)-abs(h)*1.11);
    float spill=exp2(-.18*max(depth,0))*(1-.77*corridor);
    float seam=saturate(min(p.y,_Section.y-p.y-.18)*1.8);
    float cavity=lerp(.68,1,seam+abs(n.y)*(1-seam));
    float door=1-smoothstep(.33,.81,repeatBay(x));
    float lambert=saturate(n.y*.5+.5);
    half3 light=lerp(half3(.215,.303,.338),half3(.39,.58,.56),lambert);
    light+=half3(.202,.135,.081)*seam;
    light*=.69+.49*spill-.19*_Dusk;
    light+=half3(.96,.73,.35)*(pool+.093*door*corridor);
    half3 amber=lerp(half3(1,.698,.42),half3(1,.385,.185),_Dusk);
    half3 tint=base*light*cavity*ao;
    tint+=amber*base*((.07+.224*spill)*spill+strip*(.33+1.55*nl)*(.74+shadow*.26))*ao;
    tint+=half3(1,.67,.31)*pool*.23;
    tint+=amber*corridor*leaked*max(.0,n.y)*(.26+.14*track);
    // The stage is lit by a pair of amber footlights.
    if(hall>0 && _Section.x>4 && p.x>9)
        tint+=base*half3(1.08,.68,.37)*smoothstep(9,15,p.x)*(.26+.98*exp2(-.076*(abs(p.z)-3.1)*(abs(p.z)-3.1)));
    // On the waxed floor a displaced second casement lies below the surface.
    if(k>3.5 && k<4.5 && n.y>.95) {
        float path=depth/max(.05,side*dir.y);
        float2 uv=float2(x+path*dir.x,p.y-ray.y*path);
        uv+=.19*(grain.gb-.5);
        float reflection=paneMask(uv,gap,top,.14+.015*path);
        float visibility=saturate(1.2-path*.07)*(1-corridor)*saturate(1-abs(ray.y));
        tint+=half3(.89,.74,.54)*visibility*(reflection*.46+.08)*(.76+.39*grain.g);
        tint+=half3(.8,.72,.50)*corridor*door*(.046+.11*saturate(1-abs(ray.y)*2));
    }
    if(abs(k-12)<.45||abs(k-2)<.45) {
        float gloss=k>11?.77:.21;
        float3 bounce=reflect(float3(dir.x,ray.y,dir.y),float3(normal.x,n.y,normal.y));
        tint+=half3(1,.86,.6)*pow(saturate(dot(bounce,beam)),16)*gloss*(.3+strip+spill);
    }
    if(abs(k-5)<.45)tint=base*1.26;
    half3 c=lerp(original,tint,room);
    // Integrate illuminated dust between the eye and the first opaque
    // surface. A screen-space dither keeps the shaft edges soft at low cost.
    float jitter=frac(52.982*frac(dot(pixel,float2(.06711056,.00583715))));
    float path=min(distanceToEye,12);
    float3 dt=(p-eye)*(path/(10*max(distanceToEye,.001)));
    float3 samplePos=eye+dt*jitter;
    float scatter=0;
    [unroll] for(int j=0;j<10;j++){
        float d=_Plan.w-abs(samplePos.z);
        float u=repeatBay(samplePos.x+hall*1.75+slant*d);
        float v=samplePos.y+d*slope;
        float margin=min(min(gap*.5-.136-u,top-v),min(v-.94,d));
        float obstacle=lerp(max(abs(samplePos.z)-1.56,5.3-abs(samplePos.x)),1,_Section.w);
        scatter+=saturate(4*min(min(margin,obstacle),_Plan.z-abs(samplePos.x))+.28)*saturate(1-d*.105);
        samplePos+=dt;
    }
    float fog=_Inside*(.0118*scatter+.0056)*path;
    c=lerp(c,lerp(half3(1.08,.81,.55),half3(1.04,.48,.24),_Dusk),saturate(fog));
    return c;
}
