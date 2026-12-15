Shader "Pingleyuan/Heaven" {
 Properties { _NoiseTex("Cloud", 2D)="gray"{} }
 SubShader { Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
 Pass { Cull Off ZWrite Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.0
 #include "UnityCG.cginc"
 sampler2D _NoiseTex;
 float4 _Sol;
 float _Dusk,_Modern;
 struct v2f { float4 pos:SV_POSITION; float3 dir:TEXCOORD0; };
 v2f vert(float4 pos:POSITION) { v2f o; o.pos=UnityObjectToClipPos(pos);o.dir=pos.xyz;return o; }
 float billows(float2 st) {
    float2 drift=_Time.y*float2(.00062,-.00019);
    float2 puff=tex2D(_NoiseTex,st+drift).bg;
    float small=tex2D(_NoiseTex,st*3.17-drift*.61).b;
    float detail=tex2D(_NoiseTex,st*7.21+drift).b;
    return .67*puff.x+.073*puff.y+.18*small+.077*detail;
 }
 float4 frag(v2f i):SV_Target {
    float3 d=normalize(i.dir);
    float y=max(0,d.y);
    float s=length(d-_Sol.xyz);
    float t=smoothstep(.1,1,_Dusk);
    float3 upper=lerp(float3(.024,.332,.529),float3(.154,.091,.364),t);
    float3 mid=lerp(float3(.246,.672,.777),float3(.553,.34,.625),t);
    float3 lower=lerp(float3(1,.843,.66),float3(1.07,.55,.344),t);
    mid=lerp(mid,float3(.366,.593,.876)+t*float3(.162,-.18,.023),_Modern*.72);
    upper=lerp(upper,float3(.036,.147,.396),_Modern*.67);
    float3 c=lerp(lower,mid,smoothstep(.006,.412,y));
    c=lerp(c,upper,smoothstep(.3,.87,y));
    // Warm band under the high, blue-green air.
    float2 high=d.xz/(.14+y)*float2(.068,.295)+_Time.y*float2(.0003,.0001);
    float silk=tex2D(_NoiseTex,high).b+.32*tex2D(_NoiseTex,high*2.9).b;
    c=lerp(c,float3(1,.781,.662),smoothstep(.66,.96,silk)*.286);
    c+=float3(1,.474,.262)*(.25+.33*t)*exp(-abs(y-.151)*10.4);
    float halo=exp(-s*3.9);
    c+=float3(1,.596,.34)*(.51*halo+.68*exp(-s*8));
    c+=float3(.239,.154,.083)*exp(-abs(s-.228)*86);
    c+=float3(.072,.074,.087)*exp(-abs(s-.253)*140);
    c=lerp(c,float3(1.14,1.06,.862),1-smoothstep(.122,.126,s));
    // The same afternoon contains a second pale disk in the southeast.
    float3 moon=normalize(float3(.226,.61,-.97));
    float r=length(d-moon);
    float2 dust=tex2D(_NoiseTex,d.xy*1.12).bg;
    float stone=(dust.x-.5)*.154+(dust.y-.5)*.061;
    float3 pearl=lerp(float3(.999,.961,.804),float3(1,.857,.688),t)+stone;
    c+=float3(.22,.238,.192)*exp(-r*5.91);
    c+=float3(.115,.137,.134)*exp(-abs(r-.144)*192);
    c=lerp(c,pearl,(1-smoothstep(.091,.093,r))*.93);
    // A broken bank of sunlit cloud. Offset samples shade the leeward faces.
    float2 uv=d.xz/(.262+y)*.285;
    uv+=.022*tex2D(_NoiseTex,uv*.73+.28).gb;
    float a=billows(uv);
    float b=billows(uv+_Sol.xz*.018);
    float lift=a-.04*max(y-.26,0)+.024;
    float cloud=smoothstep(.49,.532,lift)*smoothstep(.008,.124,y);
    float edge=1-smoothstep(.513,.589,lift);
    float shade=saturate((b-a)*6.2+(a-.51)*3.63+.284);
    float3 silver=lerp(float3(1.081,.979,.823),float3(1.095,.661,.444),t);
    float3 shadow=lerp(float3(.584,.703,.78),float3(.467,.303,.559),t);
    float3 puffs=lerp(silver,shadow,shade);
    puffs+=edge*float3(.201,.13,.094)+halo*float3(.52,.35,.202);
    cloud*=.45+.54*smoothstep(.11,.198,min(s,r));
    c=lerp(c,puffs,cloud);
    c+=float3(.54,.364,.25)*exp(-s*6);
    return float4(c,1);
 }
 ENDCG
 } }
}
