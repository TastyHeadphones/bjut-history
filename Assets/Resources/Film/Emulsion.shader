Shader "Pingleyuan/Emulsion" {
 Properties { _NoiseTex("Film", 2D)="gray"{} }
 SubShader {
 Tags { "RenderType"="Opaque" "Queue"="Geometry" }
 Pass {
  Tags { "LightMode"="ForwardBase" }
  Cull Off
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #pragma target 3.0
  #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
  #include "UnityCG.cginc"
  #include "AutoLight.cginc"
  struct v2f {
    float4 pos:SV_POSITION;
    float3 world:TEXCOORD0;
    half3 n:TEXCOORD1;
    half4 tint:COLOR;
    float2 mat:TEXCOORD2;
    SHADOW_COORDS(3)
  };
  sampler2D _NoiseTex;
  float _Dusk;
  v2f vert(appdata_full v) {
    v2f o;
    float3 world=mul(unity_ObjectToWorld,v.vertex).xyz;
    if (v.texcoord.x>5.5 && v.texcoord.x<7.5)
      v.vertex.x += (.05+.08*v.texcoord.y)*sin(world.z*1.8+world.x+_Time.y*2);
    o.world=world;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.n=UnityObjectToWorldNormal(v.normal);
    o.tint=v.color;
    o.mat=v.texcoord.xy;
    TRANSFER_SHADOW(o)
    return o;
  }
  half4 frag(v2f i, half face:VFACE):SV_Target {
    float3 p=i.world;
    float3 view=_WorldSpaceCameraPos-p;
    float dist=length(view);
    float3 ray=-view/max(.001,dist);
    half3 n=normalize(i.n)*(face<0?-1:1);
    float2 uv=abs(n.y)>.7?p.xz:float2(abs(n.x)>.7?p.z:p.x,p.y);
    float2 detail=uv*.21;
    float3 grain=tex2D(_NoiseTex,detail).rgb;
    float3 broad=tex2D(_NoiseTex,uv*.028).rgb;
    half3 base=i.tint.rgb;
    float k=i.mat.x;
    float occlusion=i.mat.y;
    if(k>6.5 && k<7.5) {
      float blade=tex2D(_NoiseTex,(uv+.21*p.zy)*.27).g;
      clip(blade-.485);
      base*=.92+.26*blade;
    }
    float age=(grain.r-.5)*.118+(grain.g-.5)*.14+(broad.g-.5)*.13;
    UNITY_BRANCH if(k>.5 && k<1.5) {
      // Grass and the mottled silt of the roads.
      age*=2.25;
      age+=(broad.b-.5)*.29;
      base=lerp(base,base*half3(.83,1.08,.92),broad.g);
    } else if(k>1.5 && k<2.5) {
      age+=.144*(tex2D(_NoiseTex,uv*float2(.22,3.7)).g-.5);
    } else if(k>2.5 && k<3.5){
      float2 brick=uv*float2(3.4,8.3);
      brick.x+=floor(brick.y)*.5;
      float2 edges=abs(frac(brick)-.5);
      age+=.072*(smoothstep(.44,.50,max(edges.x,edges.y))-.4)*saturate(1-dist*.034);
      age-=.17*saturate(1-p.y*.68)*broad.g;
    } else if(k>3.5 && k<4.5) {
      float2 edge=abs(frac(uv*1.66)-.5);
      age-=.12*smoothstep(.476,.499,max(edge.x,edge.y))*saturate(1-dist*.074);
      age+=.08*grain.r;
    } else if(k>7.5 && k<8.5) {
      float w=tex2D(_NoiseTex,uv*float2(.1,1.3)+_Time.y*.023).g;
      base=lerp(half3(.24,.48,.46),half3(1,.807,.62),saturate(w-.18+ray.y*.7+.44));
      age+=.27*step(.78,w);
    }
    base=max(.006,base*(1+age));
    half shadow=SHADOW_ATTENUATION(i);
    half3 sun=normalize(_WorldSpaceLightPos0.xyz);
    float nl=dot(n,sun);
    float sunlit=saturate(nl)*shadow;
    float sky=n.y*.5+.5;
    half3 ambient=lerp(half3(.44,.335,.36),half3(.62,.717,.83),sky);
    half3 diffuse=lerp(half3(1.03,.739,.44),half3(1.07,.53,.257),_Dusk);
    if(k>5.5 && k<7.5) {
      sunlit=(.30+.62*abs(nl))*shadow;
      base*=lerp(half3(.50,.63,.61),half3(1.15,1.08,.94),occlusion);
      occlusion=1;
    }
    half3 c=base*(ambient*(1-_Dusk*.21)+sunlit*diffuse)*occlusion;
    if(k>4.5 && k<5.5) c=base*1.22;
    if(k>3.5 && k<4.5)
      c+=half3(1,.74,.49)*pow(saturate(dot(reflect(ray,n),sun)),9)*(.22+.13*grain.b)*shadow;
    float glow=pow(saturate(dot(ray,sun)),7.0);
    float mist=1-exp(-max(0,dist-4)*(.0068+.002*_Dusk)*(.76+.40*exp(-max(0,p.y)*.19)));
    float3 fog=lerp(half3(.89,.774,.719),half3(.99,.637,.59),_Dusk);
    fog=lerp(fog,half3(1.1,.83,.54),glow);
    c=lerp(c,fog,mist);
    c+=half3(1,.52,.2)*glow*(.036+mist*.28);
    return half4(c,1);
  }
  ENDCG
 }
 Pass {
  Tags { "LightMode"="ShadowCaster" }
  Cull Off
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #pragma multi_compile_shadowcaster
  #include "UnityCG.cginc"
  struct v2f { V2F_SHADOW_CASTER; };
  v2f vert(appdata_base v) { v2f o; TRANSFER_SHADOW_CASTER_NORMALOFFSET(o) return o; }
  float4 frag(v2f i):SV_Target { SHADOW_CASTER_FRAGMENT(i) }
  ENDCG
 }
 }
}
