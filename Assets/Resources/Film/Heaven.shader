Shader "Pingleyuan/Heaven" {
 Properties { _NoiseTex("Cloud", 2D)="gray"{} }
 SubShader { Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
 Pass { Cull Off ZWrite Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _NoiseTex;
 float4 _Sol;
 float _Dusk;
 struct v2f { float4 pos:SV_POSITION; float3 dir:TEXCOORD0; };
 v2f vert(float4 pos:POSITION) { v2f o; o.pos=UnityObjectToClipPos(pos);o.dir=pos.xyz;return o; }
 float4 frag(v2f i):SV_Target {
   float3 d=normalize(i.dir);
   float y=max(0,d.y);
   float s=length(d-_Sol.xyz);
   float t=_Dusk;
   float3 zenith=lerp(float3(.09,.425,.616),float3(.17,.143,.399),t);
   float3 middle=lerp(float3(.64,.827,.846),float3(.74,.495,.67),t);
   float3 low=lerp(float3(1,.775,.645),float3(1,.48,.305),t);
   float3 c=lerp(low,middle,smoothstep(0,.27,y));
   c=lerp(c,zenith,smoothstep(.146,.77,y));
   float2 uv=d.xz/(.085+y)*.112+float2(.0008,.0004)*_Time.y;
   float a=tex2D(_NoiseTex,uv).b;
   float b=tex2D(_NoiseTex,uv*2.9+.384).g;
   float q=tex2D(_NoiseTex,uv*6.1).b;
   float field=a+.30*b+.13*q;
   float cloud=smoothstep(.682,.823,field)*smoothstep(.008,.16,y);
   float3 lining=lerp(float3(1.03,.926,.828),float3(1,.686,.604),t);
   float3 shade=lerp(float3(.777,.752,.793),float3(.63,.39,.54),t);
   c=lerp(c,lerp(lining,shade,smoothstep(.87,1.04,field)),cloud*.94);
   c+=float3(1,.63,.33)*.34*exp(-s*3.6);
   c+=float3(.41,.238,.093)*exp(-s*10);
   c+=float3(.14,.096,.065)*exp(-abs(s-.167)*91);
   c+=float3(.068,.055,.04)*exp(-abs(s-.179)*160);
   c=lerp(c,float3(1,.988,.838),1-smoothstep(.089,.092,s));
   return float4(c,1);
 }
 ENDCG
 } }
}
