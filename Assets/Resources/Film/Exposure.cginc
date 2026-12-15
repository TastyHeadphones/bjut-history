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
    return lerp(sky,mist,.51*horizon);
}
