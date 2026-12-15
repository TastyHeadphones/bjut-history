Shader "Pingleyuan/Pane" {
 Properties { _NoiseTex("Glass",2D)="gray"{} }
 SubShader { Tags {"Queue"="Transparent" "RenderType"="Transparent"} Pass {
  Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"
  struct v2f { float4 pos:SV_POSITION; float3 p:TEXCOORD0; half3 n:TEXCOORD1; half4 tint:COLOR; float2 mat:TEXCOORD2; };
  v2f vert(appdata_full v){
    v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.p=mul(unity_ObjectToWorld,v.vertex).xyz;
    o.n=UnityObjectToWorldNormal(v.normal);o.tint=v.color;o.mat=v.texcoord.xy;
    if(v.texcoord.x>14.5) {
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
  float _Inside, _Dusk;
  sampler2D _NoiseTex;
  fixed4 frag(v2f i):SV_Target {
    if(i.mat.x>14.5) {
      float2 q=i.tint.rg*2-1;
      float soft=saturate(1-dot(q,q));
      return half4(1,.867,.541,_Inside*i.tint.b*soft*soft);
    }
    if(i.mat.x>13) {
      float2 uv=abs(i.tint.rg*2-1);
      float a=1-smoothstep(.37,1,length(uv*uv));
      return half4(.056,.053,.039,a*i.mat.y);
    }
    float3 v=normalize(i.p-_WorldSpaceCameraPos);
    float3 r=reflect(v,i.n);
    float flare=pow(saturate(dot(r,normalize(_WorldSpaceLightPos0.xyz))),48);
    float3 c=lerp(i.tint.rgb,float3(.40,.66,.73),saturate(r.y*2.4));
    float alpha=.1+.42*smoothstep(-.1,.42,r.y)+.15*(1-abs(dot(v,i.n)));
    float2 uv=float2(i.p.x+i.p.z,i.p.y);
    float streak=tex2D(_NoiseTex,uv*float2(.33,.063)).g;
    bool hall=i.p.x>9 && i.p.x<45 && i.p.z>18;
    float along=abs(i.n.x)<.5?i.p.x-(hall?28.75:(i.p.x<4?-48:94)):i.p.z-(hall?41.75:-18.75);
    float2 windowId=floor(float2(along/3.5+.5,i.p.y/(hall?4.64:3.65)));
    float lit=step(.54,frac(sin(dot(windowId,float2(12.43,7.66)))*33.41));
    float amber=smoothstep(.36,.91,_Dusk)*lit;
    c=lerp(c,half3(1,.657,.264),amber);
    alpha+=amber*.49;
    c=lerp(c,half3(1,.79,.44),flare);
    c=lerp(c,lerp(half3(1,.92,.68),half3(1,.57,.32),_Dusk),_Inside);
    alpha=lerp(alpha+flare*.44,.20+.39*streak,_Inside);
    return half4(c,alpha);
  }
  ENDCG
 } }
}
