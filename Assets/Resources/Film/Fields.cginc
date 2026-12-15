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
