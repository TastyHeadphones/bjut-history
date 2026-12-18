Shader "Pingleyuan/Afterimage" {
 Properties { _MainTex("Scene", 2D)="white"{} }
 SubShader {
 Cull Off ZWrite Off ZTest Always
 CGINCLUDE
 #include "UnityCG.cginc"
 sampler2D _MainTex, _Bloom, _Mist, _Rays;
 float3 _SunView;
 float _Dusk;
 half4 scatter(v2f_img i):SV_Target {
   float2 towards=_SunView.xy-i.uv;
   float2 uv=i.uv;
   float d=length(towards);
   float air=0;
   float jitter=frac(dot(floor(_ScreenParams.xy*uv),float2(.75487,.56984)));
   // Integrate the bright gaps between trees on the small bloom buffer.
   [unroll] for(int j=0;j<20;j++){
     float t=(j+jitter)*.031;
     float2 q=uv+towards*t;
     float value=tex2D(_MainTex,q).g;
     air+=smoothstep(.31,.93,value)*(1-t)*saturate(min(q.x,1-q.x)*24)*saturate(min(q.y,1-q.y)*24);
   }
   air*=exp(-d*2.63)*.032;
   return half4(air,air,air,1);
 }
 float4 _MainTex_TexelSize;
 float _Pulse, _Inside, _Modern, _Rewind, _Real;
 sampler2D _Occlusion;
 UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
 float depthAt(float2 uv) {
    return LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,uv));
 }
 half4 occlude(v2f_img i):SV_Target {
    float z=depthAt(i.uv);
    if(z>82)return half4(1,1,1,1);
    float outside=_Modern*(1-_Inside);
    float2 radius=_MainTex_TexelSize.xy*clamp(_ScreenParams.y*(.224+.095*outside)/z,2,27);
    // In the square, recesses and tree wells stay visible at street distance.
    float reach=lerp(.89,.647,outside);
    float angle=frac(dot(floor(i.uv*_ScreenParams.xy*.5),float2(.57386,.27419)))*6.283;
    float2 u=float2(cos(angle),sin(angle));
    float contact=0;
    // Paired samples cancel the slope of an uninterrupted wall or path.
    [unroll] for(int j=0;j<6;j++) {
        float2 span=u*radius*(.156+.19*j);
        float a=z-depthAt(i.uv+span),b=z-depthAt(i.uv-span);
        float edge=saturate((a+b-lerp(.005,.0028,outside)*z)/(.096+z*.009));
        contact+=edge*max(0,1-(abs(a)+abs(b))*reach);
        u=float2(.362*u.x-.932*u.y,.932*u.x+.362*u.y);
    }
    float visibility=1-(.106+.038*outside)*contact*saturate(1.36-z*.017);
    return half4(visibility,visibility,visibility,1);
 }
 half3 sampleCross(float2 uv, float span) {
   float2 h=_MainTex_TexelSize.xy*span;
   return (tex2D(_MainTex,uv+h).rgb+tex2D(_MainTex,uv-h).rgb+
           tex2D(_MainTex,uv+float2(h.x,-h.y)).rgb+tex2D(_MainTex,uv+float2(-h.x,h.y)).rgb)*.25;
 }
 half4 extract(v2f_img i):SV_Target {
   half3 c=sampleCross(i.uv,.82);
   float l=dot(c,half3(.36,.54,.1));
   return half4(c*smoothstep(.50,.945,l),1);
 }
 half4 diffuse(v2f_img i):SV_Target {
   half3 c=sampleCross(i.uv,1.42)*.55+sampleCross(i.uv,.51)*.45;
   return half4(c,1);
 }
 half4 develop(v2f_img i):SV_Target {
   float2 p=i.uv-.5;
   float r=dot(p,p);
   float2 h=p*(.0033+_Pulse*.012)*r;
   float3 c=tex2D(_MainTex,i.uv).rgb;
   if(_Real>.5) {
      half3 blur=tex2D(_Mist,i.uv).rgb;
      float ambient=tex2D(_Occlusion,i.uv).r;
      c*=ambient;
      c=c*(1.067-.08*c)-.009;
      c+=blur*.093*(1-saturate(c));
      c*=1.023-.165*r;
      if(_Modern>.5) {
        // A small S-curve preserves both pale stone and detail under trees.
        float3 mid=saturate(c);
        c+=.174*(mid-mid*mid)*(2*mid-1)*(1-.72*_Inside);
        float3 local=sampleCross(i.uv,.873);
        c+=clamp((mid-local)*.113,-.019,.019)*(1-_Inside);
      }
      c=lerp(c,dot(c,half3(.255,.632,.113)).xxx*half3(1.089,.94,.79),_Rewind*.79);
      return half4(c+_Pulse*half3(.31,.282,.242),1);
   }
   c.r=tex2D(_MainTex,i.uv+h).r;
   c.b=tex2D(_MainTex,i.uv-h).b;
   half3 halo=tex2D(_Bloom,i.uv).rgb*.24+tex2D(_Mist,i.uv).rgb*.53;
   float l=dot(c,half3(.26,.6,.14));
   c=lerp(c,c*c*(3.-2.*c),.26);
   c=c*half3(1.043,1.006,.935)+half3(.022,.033,.054);
   c+=_Inside*lerp(half3(-.018,.013,.016),half3(.05,.009,-.028),l);
   c+=halo*half3(1.15,.87,.62)*(.4+_Inside*(.91-.4*_Modern))*(1-saturate(l*.88));
   c*=1.04-r*(.65+.19*_Inside);
   float f=frac(52.982*frac(dot(i.uv*_ScreenParams.xy+floor(_Time.y*18),float2(.06711056,.00583715))));
   c+=(f-.5)*(.038+_Inside*.018);
   float autumn=_Modern*(1-_Inside);
   float beams=tex2D(_Rays,i.uv).r;
   c+=autumn*(beams*half3(1.06,.647,.273)*(1-l)+halo*half3(.326,.131,.083)*(1-l));
   c+=autumn*(half3(-.023,.008,.017)*(1-l)+half3(.033,-.014,-.03)*l);
   c=lerp(c,c*half3(.927,.827,.963)+half3(.034,.006,.046),autumn*_Dusk*_Dusk*(1-l));
   float memory=_Inside*_Modern;
   c+=memory*halo*half3(.213,.16,.109)*(1-saturate(l));
   c*=1-memory*.078*r;
   // At the old frequency, the room takes on the colour of a faded slide.
   half3 print=lerp(c,l.xxx,.3)*half3(1.06,.846,.624)+half3(.084,.043,.042);
   c=lerp(c,print+halo*.218-(f-.5)*.04,_Rewind*.91);
   c+=_Pulse*float3(.48,.39,.25);
   return half4(c,1);
 }
 ENDCG
 Pass {
   CGPROGRAM
   #pragma vertex vert_img
   #pragma fragment extract
   ENDCG
 }
 Pass {
   CGPROGRAM
   #pragma vertex vert_img
   #pragma fragment diffuse
   ENDCG
 }
 Pass {
   CGPROGRAM
   #pragma vertex vert_img
   #pragma fragment develop
   ENDCG
 }
 Pass {
   CGPROGRAM
   #pragma vertex vert_img
   #pragma fragment scatter
   ENDCG
 }
 Pass {
   CGPROGRAM
   #pragma target 3.0
   #pragma vertex vert_img
   #pragma fragment occlude
   ENDCG
 }
 }
}
