// The panoramas are RGB9E5 radiance. Align the solar azimuths and
// reproject each vertical arc about the horizon so the solar discs
// coincide with the shadow light even halfway through the transition.
float _Real;
float4 _Sol;
sampler2D _Afternoon, _Sunset;

float evening() { return saturate((_Dusk-.18)/.82); }
float latitude(float y,float elevation) {
    float height=asin(clamp(y,-1,1))*.31830989;
    float axis=asin(_Sol.y)*.31830989;
    // Keep the original horizon level as the light descends.
    float scale=height<axis?height/max(.01,axis):(.5-height)/(.5-axis);
    return .5+height+(elevation-axis)*saturate(scale);
}
float3 skyLight(float3 direction,float blur) {
    float2 west=normalize(_Sol.xz);
    float longitude=.59961+atan2(dot(direction.xz,float2(-west.y,west.x)),
                     dot(direction.xz,west)+.000001)*.15915494;
    float a=latitude(direction.y,.21094);
    float b=latitude(direction.y,.01172);
    float3 day=tex2Dlod(_Afternoon,float4(longitude,a,0,blur)).rgb;
    float3 late=tex2Dlod(_Sunset,float4(longitude+.0049,b,0,max(0,blur-1))).rgb;
    // Match the exposures in linear light before display in the gamma player.
    day*=float3(2.33,2.84,3.27);
    late*=float3(.57,.461,.408);
    float fade=smoothstep(.29,.93,evening());
    float3 light=lerp(day/(1+day),late/(1+late),fade);
    float3 sky=pow(max(0,light),.49);
    sky=lerp(dot(sky,float3(.23,.69,.08)).xxx,sky,1.28);
    sky=sky*(1.16-.23*fade)-.051;
    float horizon=1-smoothstep(-.036,.043,direction.y);
    float3 mist=lerp(float3(.834,.852,.855),float3(.839,.68,.524),fade);
    if(_Modern>.5) {
        // Retain cloud detail in the two panoramas. More Rayleigh blue
        // towards the zenith, with a narrow warm horizon after sunset.
        float up=smoothstep(.01,.69,direction.y);
        float clear=1-smoothstep(.34,.72,light.r);
        float3 noon=sky*lerp(float3(.87,.96,1.055),float3(.64,.847,1.066),up);
        noon=lerp(sky,noon,.48+.52*clear);
        float twilight=smoothstep(.78,1,evening());
        float belt=exp(-abs(direction.y-.066)*7.82);
        float westGlow=pow(saturate(dot(direction,_Sol.xyz)),5);
        float3 purple=sky*float3(.642,.775,1.26)+float3(.015,.077,.19);
        purple+=belt*(.63+.37*westGlow)*float3(.56,.174,.067);
        sky=lerp(lerp(noon,sky,fade),purple,twilight);
        mist=lerp(mist,float3(.766,.62,.625),twilight);
    }
    return lerp(sky,mist,.51*horizon);
}

// Reproject the eight 45-degree sectors baked in Tools/WindowHorizon.cs.
// Only the skyline uses the bake. The reflected HDR sky follows the sun.
sampler2D _CampusHorizon;
float3 campusReflection(float3 q,float3 p,float3 sky,float blur) {
    float precinct=1;
    if(abs(p.x+207)<65 && p.z<-229)precinct=0;
    if(p.x>32 && p.z<-251)precinct=2;
    if(abs(p.x+207)<66 && p.z>-187 && p.z<-6)precinct=3;
    float face=floor(atan2(q.x,q.z+.00001)*1.27323954+.5);
    float2 axis=float2(sin(face*.78539816),cos(face*.78539816));
    float2 local=float2(dot(q.xz,float2(axis.y,-axis.x)),q.y+(p.y-3.4)*.009);
    local*=1.20710678/max(.025,dot(q.xz,axis));
    float2 st=(float2(frac(face*.125)*8,precinct)+clamp(.5+local,.008,.992))*float2(.125,.25);
    float4 district=tex2Dlod(_CampusHorizon,float4(st,0,blur));
    float blend=saturate(district.a)*(1-smoothstep(.36,.494,abs(local.y)));
    float3 tint=lerp(float3(.895,.947,1),float3(.416,.446,.632),evening());
    float3 ground=float3(.368,.362,.327)*tint;
    return lerp(lerp(ground,sky,smoothstep(-.382,-.266,local.y)),district.rgb*tint,blend);
}
