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
  #include "Rooms.cginc"
  v2f vert(appdata_full v) {
    v2f o;
    float3 world=mul(unity_ObjectToWorld,v.vertex).xyz;
    if (v.texcoord.x>5.5 && v.texcoord.x<7.5)
      v.vertex.x += (.05+.08*v.texcoord.y)*sin(world.z*1.8+world.x+_Time.y*2);
    if (v.texcoord.x>12.5 && v.texcoord.x<13.5) {
      float wind=sin(world.x*1.85+world.z+_Time.y*1.38)+.4*cos(world.x*5.2+_Time.y*1.11);
      v.vertex.z+=wind*(1-v.texcoord.y)*.27;
      v.vertex.y+=wind*(1-v.texcoord.y)*.046;
    }
    if (v.texcoord.x>15.5 && v.texcoord.x<16.5) {
      float sway=_Time.y*.68+world.x*.57+world.z*1.028;
      v.vertex.y+=sin(sway)*.107+cos(sway*2.9)*.031;
      v.vertex.x+=.118*cos(sway);
      v.vertex.z+=.12*sin(sway*.82);
    }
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
      // Maple, worn across the grain and darkened in the cuts.
      float2 wood=uv;
      wood.y+=.019*grain.b+.034*broad.g;
      float3 annual=tex2D(_NoiseTex,wood*float2(.17,2.76)).rgb;
      float streak=sin(wood.y*235+annual.b*22);
      age+=(annual.g-.5)*.34+(annual.b-.5)*.31+streak*.074*saturate(1-dist*.18);
      age+=.23*smoothstep(.71,.88,annual.g)*grain.g;
    } else if(k>2.5 && k<3.5){
      float2 brick=uv*float2(3.4,8.3);
      brick.x+=floor(brick.y)*.5;
      float2 edges=abs(frac(brick)-.5);
      age+=.108*(smoothstep(.44,.50,max(edges.x,edges.y))-.4)*saturate(1-dist*.034);
      age-=.17*saturate(1-p.y*.68)*broad.g;
      float patina=grain.b*.34+grain.g*.23+.43*broad.b;
      base=lerp(base,half3(.64,.51,.36),smoothstep(.61,.75,patina)*.47);
      age-=.32*smoothstep(.59,.77,patina);
    } else if(k>3.5 && k<4.5) {
      float2 cell=uv*1.95;
      float2 edge=abs(frac(cell)-.5);
      float joint=max(edge.x,edge.y);
      float wear=tex2D(_NoiseTex,uv*.87).r;
      float square=frac(dot(floor(cell),float2(.5,.5)))*2;
      if(n.y>.92)base*=lerp(half3(.64,.80,.79),half3(1,.96,.91),square);
      else if(n.y<-.92)base=half3(.823,.765,.672);
      age-=.32*smoothstep(.478,.499,joint)*saturate(1-dist*.042);
      age+=.112*(wear-.5)+.32*(grain.b-.49);
      age+=.16*(tex2D(_NoiseTex,floor(cell)*.128).g-.5);
      age+=.107*smoothstep(.46,.47,joint)*(1-smoothstep(.47,.48,joint));
    } else if(k>7.5 && k<8.5) {
      float w=tex2D(_NoiseTex,uv*float2(.1,1.3)+_Time.y*.023).g;
      base=lerp(half3(.24,.48,.46),half3(1,.807,.62),saturate(w-.18+ray.y*.7+.44));
      age+=.27*step(.78,w);
    } else if(k>8.5 && k<9.5) {
      float2 thread=abs(frac(uv*6.8+.021*grain.b)-.5);
      float2 check=1-smoothstep(.048,.067,thread);
      float2 pinstripe=1-smoothstep(.009,.026,abs(thread-.122));
      base=lerp(base,half3(.99,.87,.66),(.32*(check.x+check.y)+.48*(pinstripe.x+pinstripe.y))*saturate(1.36-dist*.22));
      age+=.19*(grain.r-.5);
    } else if(k>9.5 && k<10.5) {
      float chalk=tex2D(_NoiseTex,uv*float2(.14,.73)).b;
      base+=half3(.12,.121,.10)*saturate(3*(chalk-.46)+.44*grain.g-.08);
    } else if(k>12.5 && k<13.5) {
      float2 stripe=frac(uv*float2(9,23));
      age+=.19*(stripe.x-.5)+.11*(stripe.y-.5);
      base=lerp(base,half3(.97,.88,.74),.53*step(.964,stripe.x));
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
    // Aerial views in the gallery look through a thinner layer of ground fog.
    mist*=lerp(1,.39,smoothstep(21,78,_WorldSpaceCameraPos.y));
    float3 fog=lerp(half3(.89,.774,.719),half3(.99,.637,.59),_Dusk);
    fog=lerp(fog,half3(1.1,.83,.54),glow);
    c=lerp(c,fog,mist);
    c+=half3(1,.52,.2)*glow*(.036+mist*.28);
    UNITY_BRANCH if(_Inside>.001)c=exposeRoom(p,n,ray,dist,base,c,occlusion,k,grain,i.pos.xy,shadow);
    if(k>15.5 && k<16.5)c=lerp(c,base*half3(1,.83,.54),.59);
    if(k>16.5) {
      float glass=grain.b*.19+grain.r*.17;
      c=base*(.84+glass+.05*sin(.94*_Time.y+p.x));
    }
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
