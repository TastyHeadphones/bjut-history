// Photographic materials for the existing mesh IDs. Coordinates are in
// metres, so the surface grain continues across adjacent pieces of a wall.
sampler2D _Aggregate, _AggregateN, _Slabs, _SlabsN, _Meadow;
sampler2D _Joinery, _RenderWall, _Rind, _Clay;

half3 neutral(half3 c,float amount) {
    return lerp(c,dot(c,half3(.25,.65,.10)).xxx,amount);
}
float3 groundNormal(float3 normal,float2 xy,float gain) {
    return normalize(normal+float3(xy.x,0,xy.y)*gain);
}

// A window ray hits a ceiling, a partition or the back wall. Furniture,
// blinds and luminaires move behind the static frame as the observer walks.
float3 campusBay(float2 st,float2 cell,float3 p,float3 n,float3 ray,float dist,
                 float curtain,float3 wall,float variation,float light,float3 grain,
                 float2 frame,float2 reveal,float2 aa,float2 span) {
    float late=evening();
    float3 q=reflect(ray,n);
    float angle=max(.076,-dot(ray,n));
    float fresnel=pow(saturate(1-angle),3);
    float2 direction=float2(dot(ray.xz,float2(n.z,-n.x)),ray.y)/angle;
    float2 eye=st-.5;
    float2 room=lerp(eye,frac((st+cell)*float2(.333333,.5))-.5,curtain);
    float2 limits=(.5-sign(direction)*room)/max(abs(direction),.001);
    float depth=min(min(limits.x,limits.y),.84)*.97;
    float2 hit=room+direction*depth;
    float ceiling=smoothstep(.434,.487,hit.y);
    float ends=smoothstep(.445,.49,abs(hit.x));
    float floorPlane=1-smoothstep(-.487,-.42,hit.y);
    float3 inside=lerp(float3(.059,.072,.085),float3(.232,.218,.181),ceiling);
    inside*=1-.37*ends-.38*floorPlane;
    float fixture=(1-smoothstep(.02,.038,abs(frac(depth*3.31)-.5)))*
                  (1-smoothstep(.23,.302,abs(hit.x)))*ceiling;
    float occupancy=smoothstep(.83-.38*late,.91-.38*late,light);
    float3 tube=lerp(float3(1,.71,.375),float3(.717,.84,.922),smoothstep(.62,.91,variation));
    float level=saturate(.426+.59*hit.y-.24*ends+.181*ceiling);
    inside+=tube*occupancy*(.145+late*.929)*(level+fixture*1.25);
    float2 shutter=eye+direction*.072;
    float shade=smoothstep(.145,.161,shutter.y-variation*.35)*smoothstep(.18,.52,variation);
    float slats=.93+.07*cos(shutter.y*168)*saturate(1-dist*.03);
    inside=lerp(inside,float3(.58,.537,.44)*slats*(.787+.25*occupancy),shade*.88);
    // Slight pane-to-pane bow displaces real skyline features, never the frame.
    q.y+=(variation-.5)*.023+(.5-grain.g)*.005+eye.y*.008;
    q.xz+=float2(n.z,-n.x)*(.015*eye.x+.012*(light-.5));
    float3 sky=skyLight(q,1.24+dist*.005);
    float3 env=campusReflection(q,p,sky,clamp(.21+dist*.007,.32,2.15));
    float3 tint=lerp(float3(.481,.659,.801),float3(.666,.802,.901),variation);
    float3 reflection=env*tint*(.93+.149*grain.g);
    float3 pane=lerp(inside,reflection,.714+.232*fresnel-.194*occupancy*late);
    pane+=.198*occupancy*inside+fixture*tube*.232*occupancy;
    // Subtle dark frit along the edge of the slab behind a glazed spandrel.
    float spandrel=smoothstep(.345,.48,abs(room.y));
    pane*=1-.248*spandrel*curtain;
    pane+=float3(1,.818,.623)*pow(saturate(dot(q,_Sol.xyz)),243)*.68;
    // The reveal has a shaded return and a bright sill. Vertical dividers
    // remain visible as a thin line when a bay spans very few pixels.
    float2 inset=eye+direction*lerp(.048,.008,curtain);
    float2 cover=1-smoothstep(span-aa,span+aa,abs(inset));
    float2 rail=abs(frac(st*float2(3,1))-.5);
    float bar=smoothstep(.466-aa.x*1.3,.49+aa.x*1.3,rail.x);
    float transom=1-smoothstep(.004,.017+aa.y,abs(st.y-.688));
    float metal=saturate(bar+.92*transom)*(1-curtain)*saturate(1.36-dist*.0076);
    float3 jamb=lerp(float3(.182,.199,.201),float3(.088,.112,.151),curtain);
    float returnLight=.46+.326*saturate(.5-inset.x)+.71*step(inset.y,-.235);
    float3 surface=lerp(jamb*returnLight,pane,cover.x*cover.y*(1-metal*.88));
    float lip=(1-curtain)*smoothstep(.25,.31,-eye.y)*reveal.x;
    wall*=1-.35*(1-smoothstep(.318,.389,abs(eye.y)))*reveal.x;
    wall=lerp(wall,jamb+.084+lip*float3(.18,.147,.117),reveal.x*reveal.y);
    return lerp(wall,surface,frame.x*frame.y);
}

// The two historical years share the original skyline and drawn blinds.
float3 archiveBay(float2 st,float3 p,float3 n,float3 ray,float dist,float curtain,
                  float3 wall,float variation,float light,float3 grain,float2 frame,float2 reveal) {
    float on=smoothstep(.886-.295*evening(),.942-.295*evening(),light);
    float3 q=reflect(ray,n);
    q.y+=(variation-.5)*.016+(.5-grain.g)*.008;
    float fresnel=pow(1-saturate(-dot(ray,n)),3);
    float3 skyline=skyLight(q,1.69+dist*.008);
    float2 projected=float2(dot(q.xz,abs(n.zx)),q.y)/max(.3,abs(dot(q,n)));
    float profile=tex2D(_NoiseTex,float2(floor(projected.x*7)*.061,.76)).r;
    float3 lower=lerp(float3(.081,.14,.143),float3(.257,.318,.329),grain.b);
    float3 reflection=lerp(lower,skyline,smoothstep(.042,.133,q.y-.131*profile));
    float2 room=st+projected*.33;
    float blind=step(.43+.52*variation,st.y)*step(.27,variation);
    float lamp=(1-smoothstep(.011,.037,abs(room.y-.77)))*step(abs(room.x-.5),.269);
    float rear=step(.257,room.y)*step(abs(room.x-.5),.456);
    float3 tint=lerp(float3(.516,.699,.78),float3(.625,.741,.759),variation);
    float3 within=float3(.069,.104,.133)+rear*float3(.047,.055,.061);
    within+=lerp(float3(.836,.583,.327),float3(.604,.736,.838),step(.46,variation))*
        (.45+.77*evening())*on*(.527+.41*room.y+.65*lamp);
    within=lerp(within,float3(.388,.384,.35)*(.82+grain.r*.25),blind*.69);
    float3 pane=lerp(within,reflection*tint,.593+.298*fresnel);
    float blinds=smoothstep(.53,.87,variation)*blind;
    pane+=float3(.169,.152,.113)*blinds*(.58+.285*sin(st.y*115)*saturate(1-dist*.024));
    float dim=evening();
    float strip=1-smoothstep(.012,.024,abs(room.y-.835));
    float fluorescent=smoothstep(.27,.67,dim)*on;
    pane+=lerp(float3(.892,.633,.351),float3(.631,.795,.851),step(.48,variation))*
          (.19+.56*lamp+.19*strip)*fluorescent*(1-blind*.66);
    pane+=float3(1,.94,.76)*pow(saturate(dot(q,_Sol.xyz)),189)*.434;
    float bars=smoothstep(.45,.493,abs(frac(st.x*3)-.5))+1-smoothstep(.008,.022,abs(st.y-.72));
    float iron=1-saturate(bars)*(1-curtain)*saturate(1.37-dist*.012);
    float3 frameColor=lerp(float3(.231,.238,.222),float3(.121,.163,.176),curtain);
    wall=lerp(wall,frameColor,reveal.x*reveal.y);
    return lerp(wall,pane,frame.x*frame.y*iron);
}

// Straight mullions, reflected sky, and a view-dependent glimpse of the
// room behind the glass. Group the fluorescent fixtures by room.
float3 windowView(float2 uv,float3 p,float3 n,float3 ray,float dist,
                  float curtain,float3 wall,float3 grain) {
    float2 bay=(uv-float2(0,.89))/lerp(float2(3.14,3.46),float2(1.51,1.73),curtain);
    float2 st=frac(bay);
    float2 edge=abs(st-.5);
    float2 span=lerp(float2(.34,.313),float2(.478,.473),curtain);
    float2 aa=clamp(.6*fwidth(bay),.004,.116);
    float2 frame=1-smoothstep(span-aa,span+aa,edge);
    float2 reveal=1-smoothstep(span+.033-aa,span+.033+aa,edge);
    float2 cell=floor(bay)+floor(dot(p.xz,abs(n.xz)))*float2(2,5);
    float variation=tex2Dlod(_NoiseTex,float4((cell+.5)/256,0,0)).r;
    float2 unit=floor(cell/lerp(float2(1,1),float2(3,2),curtain));
    float light=tex2Dlod(_NoiseTex,float4((unit+.5)/256,0,0)).r;
    float3 result=wall;
    UNITY_BRANCH if(_Modern>.5) {
        result=campusBay(st,cell,p,n,ray,dist,curtain,wall,variation,light,grain,frame,reveal,aa,span);
    } else {
        result=archiveBay(st,p,n,ray,dist,curtain,wall,variation,light,grain,frame,reveal);
    }
    return result;
}

half4 daylight(float3 p,float3 n,float3 ray,float dist,float2 uv,float3 grain,
               float3 broad,half3 paint,float2 mat,float2 crown,float shadow,float2 pixel) {
    float k=mat.x;
    float ao=mat.y;
    float late=evening();
    bool canopy=abs(k-31)<.5||abs(k-7)<.5;
    bool plant=canopy||abs(k-6)<.5||(k>21.5&&k<23.5);
    bool window=abs(k-29.5)<1 && abs(n.y)<.65;
    bool road=k>31.5&&k<32.5;
    bool slab=abs(k-33)<.5;
    bool ceramic=abs(k-4)<.5;
    float3 albedo=neutral(paint,.115-.089*_Modern);
    float gloss=.03;
    float rough=.66;
    float contact=saturate(1-p.y*.82);
    float scratch=(grain.r-.5)*.071+(grain.g-.5)*.085+(broad.b-.5)*.098;
    UNITY_BRANCH if(plant) {
        if(canopy) {
            float3 tip=leafMask(crown);
            float3 leaf=paint*lerp(float3(.801,.737,.508),float3(1.02,1.011,.869),tip.r);
            leaf*=.637+.47*tip.r+.11*tip.b;
            if(_Modern>.5){
                // Cooler, denser shaded interiors, with a pale gold edge to the spray.
                float tipLight=smoothstep(.18,.89,tip.r);
                leaf=paint*lerp(float3(.475,.47,.389),float3(1.096,1.029,.967),tipLight);
                leaf*=.809+.237*broad.b;
                leaf+=float3(.029,.025,.013)*tipLight;
            }
            albedo=lerp(leaf,float3(.272,.21,.14),tip.g);
            n=normalize(n+float3(tip.b-.5,.29,tip.r-.5)*.88);
        } else {
            albedo*=.763+.268*grain.g;
        }
    } else if(abs(k-1)<.5) {
        float3 field=tex2D(_Meadow,uv*.407).rgb;
        float3 secondary=tex2D(_Meadow,uv.yx*.134).rgb;
        float3 olive=lerp(float3(.674,.66,.377),float3(.29,.445,.209),saturate(broad.b*1.56-.21));
        float blend=smoothstep(0,.16,paint.g-paint.r);
        albedo=lerp(paint,olive,blend*.75)*(.228+1.09*field+.46*secondary);
        rough=1;
    } else if(abs(k-2)<.5) {
        float3 oak=tex2D(_Joinery,uv.yx*.767).rgb;
        albedo*=.48+float3(1.66,2.65,4.17)*oak;
        gloss=.065;
        rough=.405;
    } else if(abs(k-3)<.5||abs(k-19)<.5) {
        float3 brick=tex2D(_Clay,uv*float2(.39,.526)).rgb;
        albedo*=.301+float3(1.63,2.15,2.66)*brick;
        albedo*=1-contact*.24;
    } else if(ceramic) {
        float2 cut=abs(frac(uv*1.95)-.5);
        float joint=max(cut.x,cut.y);
        float tile=tex2D(_NoiseTex,floor(uv*1.95)*.067).g;
        float stone=tex2D(_RenderWall,uv*.54).g;
        albedo*=.771+stone*.311+.141*(tile-.5);
        albedo*=1-.39*smoothstep(.476,.50,joint)*saturate(1-dist*.046);
        gloss=.126;
        rough=.245;
    } else if(road||slab) {
        float2 coord=road?uv*.236:float2(uv.x*.29,uv.y*.462);
        float3 scan=road?tex2D(_Aggregate,coord).rgb:tex2D(_Slabs,coord).rgb;
        float2 tilt=road?tex2D(_AggregateN,coord).rg:tex2D(_SlabsN,coord).rg;
        n=groundNormal(n,tilt*2-1,road?.464:.536);
        albedo*=.16+scan*1.58;
        albedo*=.84+broad.b*.246;
        float damp=smoothstep(.431,.725,broad.b*.69+grain.b*.277);
        if(_Modern>.5 && n.y>.75) {
            // Aggregate scatter, joints and damp edges. Filter over distant paving.
            float2 block=uv*float2(1.21,1.67);
            float2 seamMask=abs(frac(block)-.5);
            float joint=max(seamMask.x,seamMask.y);
            float coverage=saturate(1-dist*.031);
            if(slab) {
                albedo*=1-.28*smoothstep(.476,.5,joint)*coverage;
                float slabTone=tex2Dlod(_NoiseTex,float4((floor(block)+.5)/256,0,0)).r;
                albedo*=.947+.084*broad.b+.147*(slabTone-.5)*coverage;
            } else {
                float grains=tex2D(_Aggregate,uv.yx*1.41).g;
                albedo*=1.096+(.41*grains-.11)*coverage;
            }
        }
        gloss=lerp(.036,.118,damp);
        rough=lerp(.681,.285,damp);
        albedo*=1-damp*.148;
    } else if(abs(k-34)<.5) {
        float2 ribs=abs(frac(uv*14)-.5);
        albedo*=.72+saturate(1-dist*.084)*(.29-.38*smoothstep(.22,.31,length(ribs)));
    } else if(abs(k-35)<.5) {
        albedo*=.26+2.15*tex2D(_Rind,uv*float2(.829,.393)).rgb;
        if(_Modern>.5){
            float bark=tex2D(_Rind,uv*float2(1.98,.47)).g;
            albedo*=.69+1.31*bark+.14*broad.r;
            albedo*=1-.41*contact;
        }
    } else if(window||abs(k-36)<.5||abs(k)<.5) {
        float3 plaster=tex2D(_RenderWall,uv*.36).rgb;
        albedo*=.611+.781*plaster;
        if(_Modern>.5 && abs(n.y)<.58 && paint.r>paint.g*1.265) {
            // Burnt-clay tile courses on the red academic blocks. Shade
            // each running-bond joint only at scales that resolve it.
            float2 wallUV=float2(abs(n.x)>.71?p.z:p.x,p.y);
            float2 bond=wallUV*float2(3.74,10.68);
            float2 width=fwidth(bond);
            bond.x+=.5*floor(bond.y);
            float2 edge=abs(frac(bond)-.5);
            float mortar=max(smoothstep(.45,.5,edge.y),smoothstep(.47,.5,edge.x));
            float tile=tex2Dlod(_NoiseTex,float4((floor(bond)+.5)/256,0,0)).r;
            float relief=saturate(1.18-1.88*width.y);
            float3 fired=tex2D(_Clay,wallUV*float2(.324,.418)).rgb;
            albedo*=.685+float3(.72,1.05,1.28)*fired;
            albedo*=.95+.162*broad.b+(.239*(tile-.5)-.21*mortar)*relief;
        }
        albedo*=1-.265*contact*broad.g;
        if(abs(k-36)<.5||window) {
            float2 edges=abs(frac(uv*float2(1.48,2.77))-.5);
            albedo*=1-.211*smoothstep(.477,.50,max(edges.x,edges.y))*saturate(1-dist*.024);
        }
    } else if(abs(k-18)<.5) {
        albedo*=.336+1.44*tex2D(_Aggregate,uv*.31).rgb;
    } else if(abs(k-20)<.5)albedo=flagColor(p);
    else if(abs(k-12)<.5){gloss=.163;rough=.274;}
    albedo=max(.003,albedo*(1+scratch));

    float3 sun=normalize(_Sol.xyz);
    float ndl=dot(n,sun);
    float sky=saturate(n.y*.5+.5);
    float falloff=1-smoothstep(0,1,late);
    float3 direct=lerp(float3(1.33,.636,.228),float3(1.30,1.138,.928),falloff);
    float3 ambient=lerp(float3(.184,.16,.148),float3(.341,.448,.674),sky);
    ambient*=lerp(float3(.56,.562,.624),float3(1,1,1),falloff);
    float exterior=_Modern*(1-_Inside);
    float blueHour=smoothstep(.777,1,late);
    if(exterior>.001) {
        float3 fill=lerp(float3(.265,.209,.161),float3(.41,.523,.697),sky);
        fill=lerp(fill,float3(.132,.159,.275)*(.39+.78*sky),blueHour);
        float3 key=lerp(float3(1.26,1.069,.871),float3(1.396,.731,.321),smoothstep(.13,.8,late));
        ambient=lerp(ambient,fill,exterior);
        direct=lerp(direct,key*(1-.943*blueHour),exterior);
    }
    // Broken shade under a canopy is cooler than the light between branches.
    if(exterior>.01 && (slab||road||abs(k-1)<.5)){
        float fleck=tex2D(_NoiseTex,p.xz*.041+float2(.0024,.0016)*sin(_Time.y*1.23+p.x*.18)).g;
        float penumbra=saturate(1-shadow);
        ambient*=1-penumbra*(.201+.159*fleck);
        direct*=.929+.142*fleck;
    }
    float diffuse=saturate(ndl)*shadow;
    if(plant) {
        diffuse=(.235+.556*abs(ndl))*shadow;
        ao=lerp(.48,1,ao);
        if(canopy && _Modern>.5) {
            float envelope=saturate(.36+.28*n.y+.46*grain.b);
            float transmitted=pow(saturate(dot(ray,sun)),3);
            diffuse=(.13+.38*abs(ndl)+.211*envelope+.32*transmitted)*shadow;
            ao=lerp(.52,1,saturate(ao*1.84-.81));
        }
        float transmission=pow(saturate(dot(ray,sun)),4)*.714;
        transmission*=1-.61*_Modern;
        direct+=transmission*float3(1,.875,.381);
    }
    // Mix direct and indirect irradiance in linear space.
    float3 light=ambient+diffuse*direct;
    light+=float3(.079,.071,.054)*max(0,-n.y);
    if(plant)light+=float3(.129,.107,.045)*falloff;
    float3 c=albedo*sqrt(max(.001,light))*ao;
    if(abs(k-38)<.5)c=paint*sqrt(ambient+(.41+.514*abs(ndl))*direct);
    float3 reflectDir=reflect(ray,n);
    if(road)c=neutral(c,.43);
    float alignment=saturate(dot(reflectDir,sun));
    float fresnel=pow(1-saturate(-dot(n,ray)),4);
    c+=direct*shadow*gloss*pow(alignment,6+104*(1-rough));
    if(road||slab||ceramic) {
        float3 skyReflection=skyLight(reflectDir,4.9);
        c=lerp(c,skyReflection,gloss*(.24+fresnel*1.41)*(.27+.73*shadow));
    }
    if(window)c=windowView(uv,p,n,ray,dist,step(29.5,k),c,grain);
    if(abs(k-8)<.5) {
        float3 water=waterSurface(p,ray,sun,late,shadow);
        float3 reflection=skyLight(reflectDir,2.86)*float3(.587,.687,.685);
        c=lerp(reflection,water,.88*_Bank);
        c=neutral(c,.235)*float3(.869,.936,.983);
    }
    if(abs(k-5)<.5)c=lerp(c,paint*(.92+.156*late),.643+.307*late);
    if(abs(k-17)<.5)c=paint*.85;
    if(_Inside>.001)c=exposeRoom(p,n,ray,dist,albedo,c,ao,k,grain,pixel,shadow);
    float airborne=1-exp(-max(0,dist-6)*(.00319+.00114*late));
    airborne*=1-.76*_Inside;
    if(exterior>.001) {
        float density=lerp(.00123,.00205,late);
        float distanceFog=1-exp(-max(0,dist-16)*density);
        airborne=lerp(airborne,distanceFog,exterior);
    }
    float3 haze=lerp(float3(.718,.775,.811),float3(.741,.648,.597),late);
    haze=lerp(haze,float3(.463,.548,.716),blueHour*exterior);
    haze+=float3(.291,.186,.097)*pow(saturate(dot(ray,sun)),6);
    return half4(lerp(c,haze,airborne),1);
}
