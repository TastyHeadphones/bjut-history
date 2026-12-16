// The two rows of windows project into the same room space. Z measures
// distance back from the window, X runs along the wall. A corridor separates
// the two halves in the dormitories and the long teaching block.
float _Inside;
float4 _Plan, _Section;
float4 _Bays, _Court;
// Match the window bands of the occupied floor, including solid returns,
// the residence doors and the glazed bays on the south wall.
float modernPane(float2 q,float side,float edge) {
    float halfWidth=_Plan.z;
    float x=q.x, h=_Section.y;
    float span=2*halfWidth, u=x+halfWidth;
    float curtain=_Court.z;
    if(abs(x)>halfWidth)return 0;
    if(side<0 && _Bays.x>.5) {
        if(_Bays.x<1.5)curtain=1;
        else if(_Bays.x<2.5) {
            if(x<_Bays.z||x>_Court.w)return 0;
            float a=abs(frac((x-_Bays.z)/_Bays.w)-.5)*_Bays.w;
            return smoothstep(-edge,edge,min(min(1.68-a,abs(a-.57)-.033),min(q.y-.08,2.55-q.y)));
        } else if(abs(x)<_Bays.y) {
            curtain=1;span=2*_Bays.y;u=x+_Bays.y;
        } else if(_Bays.x<3.5)return 0;
        else {span=halfWidth-_Bays.y;u=abs(x)-_Bays.y;}
    }
    float pitch=span/max(1,round(span/lerp(3.14,1.56,curtain)));
    float bay=abs(frac(u/pitch)-.5)*pitch;
    float pane=lerp(.34*pitch,.5*pitch-.035,curtain);
    float vertical=min(q.y,h-q.y)-lerp(h*.187,.092,curtain);
    float bar=lerp(abs(bay-pitch*.1133)-.024,abs(q.y-h*.5)-.03,curtain);
    return smoothstep(-edge,edge,min(bar,min(pane-bay,vertical)));
}
float3 roomSpace(float3 p) {
    float2 horizontal=p.xz-_Plan.xy;
    horizontal=lerp(horizontal,horizontal.yx,_Section.w);
    horizontal.x*=1-2*_Section.w*_Modern;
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
    dir.x*=1-2*_Section.w*_Modern;
    normal.x*=1-2*_Section.w*_Modern;
    float side=p.z<0?-1:1;
    float depth=_Plan.w-abs(p.z);
    float room=_Inside*step(.01,world.y)*saturate((min(depth,_Plan.z-abs(p.x))+.24)*4)*
                 saturate((min(p.y,_Section.y-p.y)+.24)*4);
    float hall=step(4,_Section.y);
    float gap=_Section.z;
    float top=_Section.y-.57;
    float landing=1-smoothstep(5.05,5.5,abs(p.x));
    if(_Plan.w==9 && abs(p.x)<8.7)gap=2.69;
    float x=p.x+hall*1.75*(1-_Modern);
    float slant=lerp(-.54,.38,_Section.w);
    float slope=.43-_Dusk*.125;
    float corridor=(1-smoothstep(1.51,1.79,abs(p.z)))*(1-_Section.w)*(1-landing);
    if(_Modern>.5) {
        slant=-.71;
        slope=.32-_Dusk*.128;
        corridor=0;
    }
    if(_Real>.5) {
        float2 azimuth=lerp(_Sol.xz,_Sol.zx,_Section.w);
        azimuth.x*=1-2*_Section.w*_Modern;
        slant=azimuth.x/max(.15,abs(azimuth.y));
        slope=_Sol.y/max(.15,abs(azimuth.y));
    }
    float2 cast=float2(x+depth*slant,p.y+depth*slope);
    float edge=.017+max(0,depth)*.009;
    float through=_Modern>.5?modernPane(cast,side,edge):paneMask(cast,gap,top,edge);
    float lateral=1;
    if(_Section.w<.5 && _Modern<.5) {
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
    if(_Modern>.5) {
        strip*=.576;
        pool*=.69;
        spill*=.87;
    }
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
    if(_Modern<.5 && hall>0 && _Section.x>4 && p.x>9)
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
    if(_Modern>.5) {
        // Pool and reflected twin tubes share the fixture pitch in Passages.
        float d=p.z+_Plan.w-1.55;
        float2 lamp=float2(repeatBay(p.x),abs(frac(d/4.16+.5)-.5)*4.16);
        float tube=exp2(-1.71*lamp.x*lamp.x-2.31*lamp.y*lamp.y);
        float fluoresce=.95+.045*sin(_Time.y*2.13+floor(p.x/3.5));
        half3 cool=half3(.47,.97,1.02);
        tint*=half3(.91,1.02,1.07);
        tint+=base*cool*(.083+tube*.42*fluoresce)*ao;
        tint+=base*amber*(.084*strip+.053*spill)*ao;
        if(k>3.5 && k<4.5 && n.y>.95) {
            // Reflections meet the virtual ceiling below the waxed tiles.
            float t=(_Section.y-.36)/max(.078,-ray.y);
            float2 q=float2(p.x,d)+dir*t+(grain.gb-.5)*.158;
            float dx=repeatBay(q.x);
            float dz=abs(frac(q.y/4.16+.5)-.5)*4.16;
            float rim=1-smoothstep(.88,1.32,dx);
            float reflected=rim*exp2(-47*dz*dz);
            tint+=cool*(reflected*.31+rim*exp2(-6*dz*dz)*.09)*saturate(1.1-t*.019)*fluoresce;
            tint+=amber*.091*pow(saturate(1-abs(ray.y)),3);
        }
    }
    if(_Real>.5) {
        float sideSun=lerp(_Sol.z,_Sol.x,_Section.w)*side;
        float sunward=saturate(sideSun*4);
        float3 glass=lerp(float3(1,.947,.797),float3(1,.68,.413),evening());
        float3 skylight=lerp(float3(.772,.839,.929),float3(.704,.64,.583),evening());
        float3 bulbLight=lerp(float3(.949,.817,.647),float3(.93,.99,1),_Modern);
        float3 daylight=skylight*(.476+.297*lambert+.26*spill);
        daylight+=glass*(.243+nl)*strip*sunward*.635;
        daylight+=bulbLight*(pool*.36+leaked*.068+evening()*.058);
        float3 natural=base*daylight*ao*cavity;
        if(k>3.5&&k<4.5&&n.y>.95)natural+=skylight*(.097*strip+.064*spill)*saturate(1-abs(ray.y));
        tint=lerp(natural,tint,.167);
    }
    if(_Modern>.5 && _Court.x>.5) {
        // Yifu's long roof lantern washes the inner galleries in daylight.
        // Project its north-south ribs through the opening onto the steps.
        float2 delta=abs(float2(p.x,p.z+2))-float2(6.4,10.8);
        float drop=max(0,_Court.y-world.y);
        float wash=exp2(-.17*length(max(delta,0))-.028*drop);
        float ribs=smoothstep(.06,.17,abs(frac(p.x/1.263+.5)-.5));
        float shaft=(1-smoothstep(-.26,.32,max(delta.x,delta.y)))*ribs;
        tint+=base*float3(.95,.878,.741)*(.41*wash+.28*shaft*lambert)*(1-.73*_Dusk)*ao;
    }
    if(abs(k-5)<.45)tint=base*(1.26-_Modern*.191);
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
        float u=repeatBay(samplePos.x+hall*1.75*(1-_Modern)+slant*d);
        float v=samplePos.y+d*slope;
        float margin=min(min(gap*.5-.136-u,top-v),min(v-.94,d));
        float obstacle=lerp(max(abs(samplePos.z)-1.56,5.3-abs(samplePos.x)),1,max(_Section.w,_Modern));
        scatter+=saturate(4*min(min(margin,obstacle),_Plan.z-abs(samplePos.x))+.28)*saturate(1-d*.105);
        samplePos+=dt;
    }
    float fog=_Inside*(.0118*scatter+.0056)*path;
    if(_Modern>.5) {
        float farMist=.49*(1-exp2(-.022*max(distanceToEye-5,0)));
        c=lerp(c,half3(.51,.81,.805),room*farMist);
        // Limit glare down a long corridor even when every sample sees sky.
        fog=_Inside*(.037+.338*(1-exp2(-.018*scatter*path)))*saturate(path*.365);
        c=lerp(c,c/(1+.247*max(0,c-.51)),room);
    }
    if(_Real>.5)c=lerp(original,tint,room);
    fog*=1-.927*_Real;
    c=lerp(c,lerp(half3(1.08,.81,.55),half3(1.04,.48,.24),_Dusk),saturate(fog));
    return c;
}
