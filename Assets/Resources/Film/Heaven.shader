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
 float _Dusk,_Modern;
 #include "Exposure.cginc"
 struct v2f { float4 pos:SV_POSITION; float3 dir:TEXCOORD0; };
 v2f vert(float4 pos:POSITION) { v2f o; o.pos=UnityObjectToClipPos(pos);o.dir=pos.xyz;return o; }
 float billows(float2 st) {
    float2 drift=_Time.y*float2(.00062,-.00019);
    float2 puff=tex2D(_NoiseTex,st+drift).bg;
    float small=tex2D(_NoiseTex,st*3.17-drift*.61).b;
    float detail=tex2D(_NoiseTex,st*7.21+drift).b;
    return .67*puff.x+.073*puff.y+.18*small+.077*detail;
 }
 // The later reel rolls from a clear blue afternoon into peach and indigo.
 float3 autumn(float3 d,float t) {
    float y=max(0,d.y);
    float s=length(d-_Sol.xyz);
    float3 moon=normalize(float3(.15,.41,-1));
    float r=length(d-moon);
    float3 low=lerp(float3(1,.864,.64),float3(1,.424,.314),t);
    float3 high=lerp(float3(.024,.208,.409),float3(.056,.04,.202),t);
    float3 band=lerp(float3(.276,.67,.798),float3(.451,.274,.594),t);
    float3 c=lerp(low,band,smoothstep(.014,.37,y));
    c=lerp(c,high,smoothstep(.248,.764,y));
    float halo=exp(-s*3.44);
    float2 cirrus=d.xz/(.146+y)*float2(.128,.563)+_Time.y*float2(.00067,-.00031);
    float stria=tex2D(_NoiseTex,cirrus).b+.34*tex2D(_NoiseTex,cirrus*float2(1.26,4.1)).b;
    c=lerp(c,lerp(float3(.91,.97,1),float3(1,.483,.526),t),
           (.14+.3*smoothstep(.6,.95,stria))*saturate(stria-.34));
    float2 points=d.xz/(.76+y)*107;
    float star=tex2D(_NoiseTex,(floor(points)+.5)/256).r;
    float core=1-smoothstep(.028,.155,length(frac(points)-.5));
    c+=float3(1,.935,.843)*smoothstep(.931,.996,star)*core*t*t*smoothstep(.21,.48,y);
    c+=float3(.26,.212,.27)*exp(-r*5.36);
    float2 lunar=d.xy*1.52;
    float crater=.146*(tex2D(_NoiseTex,lunar).b-.5)+.072*(tex2D(_NoiseTex,lunar*2.3).g-.5);
    float disc=1-smoothstep(.129,.131,r);
    c=lerp(c,float3(1,.963,.809)+crater-.09*r,disc*(.71+.28*t));
    c+=float3(.205,.177,.105)*exp(-abs(r-.168)*165);
    c+=float3(.112,.113,.148)*exp(-abs(r-.179)*300);
    // Two cloud decks. The slow offset of the upper deck gives a moving,
    // sun-facing lip to the lower bank, including in the lake camera.
    float2 uv=d.xz/(.244+y)*.361+float2(.27,-.105);
    float2 twist=tex2D(_NoiseTex,uv*1.6).bg-.5;
    uv+=.047*twist;
    float a=billows(uv);
    float b=billows(uv+_Sol.xz*.026);
    float bank=a+.062*(.47-y)+.058*twist.y;
    float shadow=saturate((b-a)*4.16+(bank-.52)*4.9+.22);
    float3 silver=lerp(float3(1.028,.94,.815),float3(1,.585,.394),t);
    float3 deep=lerp(float3(.501,.65,.753),float3(.309,.195,.452),t);
    float3 cloud=lerp(silver,deep,shadow);
    cloud+=float3(.35,.205,.12)*(1-smoothstep(.49,.555,bank));
    cloud+=float3(.486,.286,.16)*halo;
    float cover=smoothstep(.49,.524,bank)*smoothstep(.021,.121,y);
    c=lerp(c,cloud,cover*(1-.76*disc));
    c+=float3(1,.405,.243)*exp(-abs(.137-y)*13)*(.246+.38*t);
    c+=float3(1,.536,.267)*(.58*halo+.48*exp(-s*9));
    c+=float3(.224,.165,.091)*exp(-abs(s-.228)*100);
    c+=float3(.105,.09,.061)*exp(-abs(s-.241)*217);
    return lerp(c,float3(1.175,1.046,.718),1-smoothstep(.082,.085,s));
 }
 float4 frag(v2f i):SV_Target {
    float3 d=normalize(i.dir);
    float y=max(0,d.y);
    float s=length(d-_Sol.xyz);
    float t=smoothstep(.1,1,_Dusk);
    if(_Real>.5)return float4(skyLight(d,0),1);
    if(_Modern>.5)return float4(autumn(d,t),1);
    float3 upper=lerp(float3(.024,.332,.529),float3(.154,.091,.364),t);
    float3 mid=lerp(float3(.246,.672,.777),float3(.553,.34,.625),t);
    float3 lower=lerp(float3(1,.843,.66),float3(1.07,.55,.344),t);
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
