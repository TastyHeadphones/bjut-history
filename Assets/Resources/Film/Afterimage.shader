Shader "Pingleyuan/Afterimage" {
 Properties { _MainTex("Scene", 2D)="white"{} }
 SubShader { Pass { Cull Off ZWrite Off ZTest Always
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 float4 _MainTex_TexelSize;
 float _Pulse;
 float4 frag(v2f_img i):SV_Target {
  float2 p=i.uv-.5;
  float r=dot(p,p);
  float2 h=p*(.0028+_Pulse*.012)*r;
  float3 c=tex2D(_MainTex,i.uv).rgb;
  c.r=tex2D(_MainTex,i.uv+h).r;
  c.b=tex2D(_MainTex,i.uv-h).b;
  float3 glow=0;
  [unroll] for(int j=0;j<8;j++){
    float2 xy=float2(cos(j*2.4),sin(j*2.4))*_MainTex_TexelSize.xy*(3+j*1.44);
    float3 a=tex2D(_MainTex,i.uv+xy).rgb;
    glow+=a*smoothstep(.68,1.0,dot(a,float3(.28,.62,.1)));
  }
  c+=glow*.018;
  c=c*(1.06-.55*r)+float3(.024,.025,.039);
  c=lerp(c,c*c*(3.-2.*c),.23);
  float f=frac(52.982*frac(dot(i.uv*_ScreenParams.xy+floor(_Time.y*18),float2(.06711056,.00583715))));
  c+=(f-.5)*.042;
  c+=_Pulse*float3(.48,.39,.25);
  return float4(c,1);
 }
 ENDCG
 } }
}
