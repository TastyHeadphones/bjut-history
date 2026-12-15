Shader "Pingleyuan/Afterimage" {
 Properties { _MainTex("Scene", 2D)="white"{} }
 SubShader {
 Cull Off ZWrite Off ZTest Always
 CGINCLUDE
 #include "UnityCG.cginc"
 sampler2D _MainTex, _Bloom, _Mist;
 float4 _MainTex_TexelSize;
 float _Pulse, _Inside, _Modern, _Rewind;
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
 }
}
