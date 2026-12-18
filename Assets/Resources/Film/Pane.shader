Shader "Pingleyuan/Pane" {
 Properties { _NoiseTex("Glass",2D)="gray"{} }
 SubShader { Tags {"Queue"="Transparent" "RenderType"="Transparent"} Pass {
  Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #pragma target 3.0
  #include "UnityCG.cginc"
  struct v2f { float4 pos:SV_POSITION; float3 p:TEXCOORD0; half3 n:TEXCOORD1; half4 tint:COLOR; float2 mat:TEXCOORD2; };
  v2f vert(appdata_full v){
    v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.p=mul(unity_ObjectToWorld,v.vertex).xyz;
    o.n=UnityObjectToWorldNormal(v.normal);o.tint=v.color;o.mat=v.texcoord.xy;
    if(v.texcoord.x>36.5)return o;
    if(v.texcoord.x>27.5) {
      float3 centre=UnityWorldToViewPos(o.p);
      centre.xy+=(v.color.rg*2-1)*v.texcoord.y;
      o.pos=mul(UNITY_MATRIX_P,float4(centre,1));
    } else if(v.texcoord.x>14.5) {
      float phase=dot(o.p,float3(2.4,6.3,.69));
      float t=_Time.y*.42+phase;
      o.p+=float3(.34*sin(t),.32*sin(t*1.49),.26*cos(t*.92));
      float3 centre=UnityWorldToViewPos(o.p);
      centre.xy+=(v.color.rg*2-1)*v.texcoord.y;
      o.pos=mul(UNITY_MATRIX_P,float4(centre,1));
      o.tint.b=(.62+.33*sin(phase+t*2.7))*saturate(-centre.z-.24)*saturate((14+centre.z)*.25);
    }
    return o;
  }
  float _Inside, _Dusk, _Modern;
  #include "Exposure.cginc"
  sampler2D _NoiseTex;
  fixed4 frag(v2f i):SV_Target {
    if(i.mat.x>36.5) {
      float2 st=i.tint.rg*2-1;
      float3 eye=normalize(_WorldSpaceCameraPos-i.p);
      float2 ripples=tex2D(_NoiseTex,i.p.xz*float2(.091,.34)).gb;
      float2 trail=st+eye.xz*.449+(ripples-.5)*.194;
      float sheen=exp(-dot(trail,trail)*19)*(.38+.81*ripples.x);
      float pool=saturate(1-dot(st,st));
      float a=pool*pool*(.184*pool+.44*sheen)*i.mat.y*smoothstep(.18,.93,_Dusk);
      return half4(1,.49,.136,a*(1-.71*_Real));
    }
    if(i.mat.x>27.5) {
      float2 uv=i.tint.rg*2-1;
      float falloff=saturate(1-length(uv));
      float a=falloff*falloff*falloff*(.13+.86*smoothstep(.315,.89,_Dusk));
      return half4(1,.603,.165,a*(1-.72*_Real));
    }
    if(i.mat.x>14.5) {
      float2 q=i.tint.rg*2-1;
      float soft=saturate(1-dot(q,q));
      return half4(1,.867,.541,_Inside*i.tint.b*soft*soft*(1-.88*_Real));
    }
    if(i.mat.x>13) {
      float2 uv=abs(i.tint.rg*2-1);
      float a=1-smoothstep(.37,1,length(uv*uv));
      return half4(.056,.053,.039,a*i.mat.y);
    }
    float3 v=normalize(i.p-_WorldSpaceCameraPos);
    float3 r=reflect(v,i.n);
    if(_Real>.5) {
      float fresnel=pow(1-saturate(abs(dot(v,i.n))),4);
      float stain=tex2D(_NoiseTex,float2(i.p.x+i.p.z,i.p.y)*float2(.46,.081)).g;
      float3 outside=skyLight(r,2.24)*float3(.693,.821,.926);
      float3 lower=lerp(float3(.105,.169,.179),float3(.32,.374,.349),stain);
      float3 color=lerp(lower,outside,smoothstep(-.037,.24,r.y));
      if(_Modern>.5) {
          float3 glass=campusReflection(r,i.p,skyLight(r,1.65),.64);
          color=lerp(glass*float3(.636,.766,.851),color,_Inside);
      }
      float alpha=lerp(.528,.113,_Inside)+fresnel*.31+.142*stain;
      color+=float3(1,.902,.704)*.32*pow(saturate(dot(r,_Sol.xyz)),112);
      return half4(color,alpha);
    }
    float flare=pow(saturate(dot(r,normalize(_WorldSpaceLightPos0.xyz))),48);
    float3 c=lerp(i.tint.rgb,float3(.40,.66,.73),saturate(r.y*2.4));
    float alpha=.1+.42*smoothstep(-.1,.42,r.y)+.15*(1-abs(dot(v,i.n)));
    float2 uv=float2(i.p.x+i.p.z,i.p.y);
    float streak=tex2D(_NoiseTex,uv*float2(.33,.063)).g;
    bool hall=i.p.x>9 && i.p.x<45 && i.p.z>18;
    float along=abs(i.n.x)<.5?i.p.x-(hall?28.75:(i.p.x<4?-48:94)):i.p.z-(hall?41.75:-18.75);
    float2 windowId=floor(float2(along/3.5+.5,i.p.y/(hall?4.64:3.65)));
    float motif=frac(sin(dot(windowId,float2(12.43,7.66)))*33.41);
    float lit=step(.51,motif);
    float2 pane=float2(along-3.5*windowId.x,i.p.y-(hall?4.64:3.65)*windowId.y);
    float curtain=step(.28,motif)*smoothstep(.037,.148,abs(pane.x+.14)-.19-motif*.55);
    float pleat=sin(pane.x*27.4+motif*17.1)*.084;
    float reflected=tex2D(_NoiseTex,r.xz/(.29+abs(r.y))*.247+_Time.y*.00031).b;
    float sheen=smoothstep(.465,.649,reflected)*smoothstep(-.09,.31,r.y);
    float3 horizon=lerp(float3(.183,.321,.36),float3(.385,.652,.69),saturate(r.y*1.42));
    horizon=lerp(horizon,lerp(float3(.952,.787,.531),float3(.99,.505,.368),_Dusk),sheen*.61);
    c=lerp(c,horizon,.81);
    c=lerp(c,float3(.648,.611,.493)+pleat,curtain*.69);
    c*=.848+.22*saturate(3.0-pane.y);
    alpha=max(alpha,.48+.22*curtain);
    float amber=smoothstep(.36,.91,_Dusk)*lit;
    float lightfall=saturate(.99-.077*dot(pane-float2(.15,1.034),pane-float2(.15,1.034)));
    c=lerp(c,half3(1.18,.672,.28)*lightfall+pleat*curtain,amber);
    alpha=saturate(alpha+amber*.415);
    c=lerp(c,half3(1,.79,.44),flare);
    c=lerp(c,lerp(half3(1,.92,.68),half3(1,.57,.32),_Dusk),_Inside);
    alpha=lerp(alpha+flare*.44,.20+.39*streak,_Inside);
    return half4(c,alpha);
  }
  ENDCG
 } }
}
