Shader "Pingleyuan/Pane" {
 SubShader { Tags {"Queue"="Transparent" "RenderType"="Transparent"} Pass {
  Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"
  struct v2f { float4 pos:SV_POSITION; float3 p:TEXCOORD0; half3 n:TEXCOORD1; half4 tint:COLOR; };
  v2f vert(appdata_full v){
    v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.p=mul(unity_ObjectToWorld,v.vertex).xyz;
    o.n=UnityObjectToWorldNormal(v.normal);o.tint=v.color;return o;
  }
  fixed4 frag(v2f i):SV_Target {
    float3 v=normalize(i.p-_WorldSpaceCameraPos);
    float3 r=reflect(v,i.n);
    float flare=pow(saturate(dot(r,normalize(_WorldSpaceLightPos0.xyz))),48);
    float3 c=lerp(i.tint.rgb,float3(.40,.66,.73),saturate(r.y*2.4));
    float alpha=.1+.42*smoothstep(-.1,.42,r.y)+.15*(1-abs(dot(v,i.n)));
    return half4(lerp(c,half3(1,.79,.44),flare),alpha+flare*.44);
  }
  ENDCG
 } }
}
