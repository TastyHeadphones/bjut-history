Shader "Pingleyuan/Emulsion" {
 Properties { _NoiseTex("Film", 2D)="gray"{} _Canal("Water reflection",2D)="black"{} }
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
    float2 crown:TEXCOORD4;
  };
  sampler2D _NoiseTex;
  float _Dusk, _Modern;
  #include "Exposure.cginc"
  #include "Sprays.cginc"
  #include "Rooms.cginc"
  #include "Breeze.cginc"
  #include "Fields.cginc"
  #include "Daylight.cginc"
  v2f vert(appdata_full v) {
    v2f o;
    float3 world=mul(unity_ObjectToWorld,v.vertex).xyz;
    breeze(v.vertex,world,v.texcoord.xy);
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
    o.crown=v.texcoord1.xy;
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
    // Match the projected windows to the modelled openings inside this lot.
    if(k>28.5&&k<30.5&&i.crown.x>.5)
      uv=float2(0,.89)+i.crown*lerp(float2(3.14,3.46),float2(1.51,1.73),step(29.5,k));
    if(_Real>.5)return daylight(p,n,ray,dist,uv,grain,broad,i.tint.rgb,i.mat,i.crown,SHADOW_ATTENUATION(i),i.pos.xy);
    if(k>30.5 && k<31.5){
      float r=length(i.crown);
      float2 sampleLeaf=(uv+.23*p.zy);
      float3 leaf=tex2D(_NoiseTex,sampleLeaf*.091).rgb;
      float detailLeaf=tex2D(_NoiseTex,sampleLeaf*.245).g;
      float boundary=.39+.47*leaf.b+.62*(leaf.g-.5)+.45*(detailLeaf-.5);
      clip(boundary-r);
      clip(.53*leaf.g+.47*detailLeaf-.285-.225*r);
      base*=.52+.39*leaf.g+.51*leaf.b+.21*detailLeaf;
      k=6;
    }
    if(k>6.5 && k<7.5) {
      float blade=tex2D(_NoiseTex,(uv+.21*p.zy)*.27).g;
      clip(blade-.485);
      base*=.92+.26*blade;
    }
    float age=(grain.r-.5)*.118+(grain.g-.5)*.14+(broad.g-.5)*.13;
    UNITY_BRANCH if(k>.5 && k<1.5) {
      // Grass and the mottled silt of the roads.
      float field=tex2D(_NoiseTex,uv*.011).b;
      age*=1.94;
      age+=(broad.b-.5)*.38+(field-.5)*.39;
      float growth=smoothstep(.26,.692,field*.6+broad.b*.47);
      base=lerp(base*half3(1.13,.947,.91),base*half3(.476,.868,.84),growth);
      base*=.91+.17*grain.b;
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
    // Window bays, glass towers and lit rooms on the later campus.
    half3 sun=normalize(_WorldSpaceLightPos0.xyz);
    float glazing=0;
    half3 window=0;
    if(k>28.5 && k<30.5 && abs(n.y)<.65) {
      if(k<29.5)joints(base,age,uv,grain,broad,dist,36);
      window=glassFront(uv,n,ray,p,sun,grain,step(29.5,k),dist,base,glazing);
    }
    if((k>31.5 && k<33.5) || k>35.5)joints(base,age,uv,grain,broad,dist,k);
    if(k>33.5 && k<34.5){
      float2 ribs=abs(frac(uv*14)-.5);
      age+=saturate(1-dist*.054)*(.26-.61*smoothstep(.22,.29,length(ribs)));
    }
    if(k>34.5 && k<35.5){
      float bark=tex2D(_NoiseTex,uv*float2(1.77,.081)).b;
      age+=.89*(bark-.5)+.37*(grain.g-.5);
    }
    if(k>17.5 && k<18.5)gravel(base,age,uv,grain,broad,dist);
    if(k>18.5 && k<19.5)masonry(base,age,uv,grain,broad,dist);
    base=max(.006,base*(1+age));
    half shadow=SHADOW_ATTENUATION(i);
    float nl=dot(n,sun);
    float sunlit=saturate(nl)*shadow;
    float sky=n.y*.5+.5;
    half3 ambient=lerp(half3(.44,.335,.36),half3(.62,.717,.83),sky);
    half3 diffuse=lerp(half3(1.03,.739,.44),half3(1.07,.53,.257),_Dusk);
    if((k>5.5 && k<7.5)||(k>21.5 && k<23.5)) {
      sunlit=(.30+.62*abs(nl))*shadow;
      base*=lerp(half3(.50,.63,.61),half3(1.15,1.08,.94),occlusion);
      occlusion=1;
    }
    float outdoor=1-_Inside;
    float clear=lerp(.97,1.14,saturate(2.33*(broad.b-.252)));
    ambient=lerp(ambient,lerp(half3(.42,.281,.289),half3(.468,.671,.76),sky),outdoor);
    diffuse=lerp(diffuse,lerp(half3(1.23,.873,.444),half3(1.48,.604,.251),_Dusk),outdoor);
    float later=outdoor*_Modern;
    ambient=lerp(ambient,lerp(half3(.427,.529,.655),half3(.292,.29,.536),_Dusk)*(.76+.38*sky),later);
    diffuse=lerp(diffuse,lerp(half3(1.262,.92,.50),half3(1.494,.554,.239),_Dusk),later);
    sunlit*=lerp(1,clear,outdoor);
    half3 c=base*(ambient*(1-_Dusk*.21)+sunlit*diffuse)*occlusion;
    if(k>4.5 && k<5.5) c=base*1.22;
    if(k>7.5 && k<8.5)c=waterSurface(p,ray,sun,_Dusk,shadow);
    if((k>5.5 && k<7.5)||(k>21.5 && k<23.5)) {
        float thin=.13+.58*pow(saturate(dot(ray,sun)),4);
        c+=half3(1,.635,.221)*thin*(.17+shadow*.77)*saturate(i.mat.y+.3);
    }
    if(k>19.5 && k<20.5)c=flagColor(p)*(.762+.237*abs(nl));
    if(k>20.5 && k<21.5)c+=base*half3(.378,.256,.129);
    if(k>25.5 && k<27.5)c=base*half3(1.168,1.05,.901)*(.91+sunlit*.262);
    if(k>24.5 && k<25.5) {
       float2 ripples=tex2D(_NoiseTex,uv*float2(.13,.462)).gb;
       float3 wet=lerp(half3(.299,.51,.542),half3(.782,.427,.33),_Dusk);
       wet+=half3(.59,.38,.185)*(1+ray.y);
       float shine=pow(saturate(dot(reflect(ray,n),sun)+.09*(ripples.x-.44)),28);
       float wetness=smoothstep(.177,.46,broad.b*.33+grain.b*.39+ripples.y*.28);
       wet*=.71+.41*smoothstep(.38,.576,ripples.y);
       wet+=half3(.08,.13,.18)*sin(uv.y*48+grain.b*4)*.127;
       c=lerp(c,wet,saturate((1+ray.y)*.73+.14*ripples.y)*wetness);
       c+=half3(1,.761,.467)*shine*shadow;
    }
    if(k>3.5 && k<4.5)
      c+=half3(1,.74,.49)*pow(saturate(dot(reflect(ray,n),sun)),9)*(.22+.13*grain.b)*shadow;
    if(k>31.5 && k<33.5 && n.y>.75)c=rain(uv,ray,sun,shadow,grain,broad,c);
    c=lerp(c,window,glazing);
    float glow=pow(saturate(dot(ray,sun)),7.0);
    float mist=1-exp(-max(0,dist-4)*(.0068+.002*_Dusk)*(.76+.40*exp(-max(0,p.y)*.19)));
    // Aerial views in the gallery look through a thinner layer of ground fog.
    mist*=1-.41*_Modern;
    mist*=lerp(1,.39,smoothstep(21,78,_WorldSpaceCameraPos.y));
    float3 fog=lerp(half3(.89,.774,.719),half3(.99,.637,.59),_Dusk);
    fog=lerp(fog,half3(1.1,.83,.54),glow);
    float closeGround=exp(-max(0,p.y)*.34);
    float dust=tex2D(_NoiseTex,p.xz*.018+_Time.y*.002).b;
    float haze=smoothstep(8,75,dist)*closeGround*(.101+.242*dust)*outdoor;
    haze*=1-smoothstep(18,52,_WorldSpaceCameraPos.y);
    float3 low=lerp(half3(1.04,.839,.651),half3(1.08,.553,.334),_Dusk);
    haze*=1+.51*later*smoothstep(.3,.91,_Dusk);
    low=lerp(low,half3(.996,.60,.653),later*_Dusk*.62);
    c=lerp(c,low,haze);
    fog=lerp(fog,lerp(half3(.923,.797,.697),half3(.977,.496,.429),_Dusk),outdoor*.64);
    fog=lerp(fog,half3(.61,.72,.882)+_Dusk*half3(.24,-.13,-.07),.58*_Modern);
    c=lerp(c,fog,mist);
    c+=half3(1,.52,.2)*glow*(.036+mist*.28);
    UNITY_BRANCH if(_Inside>.001)c=exposeRoom(p,n,ray,dist,base,c,occlusion,k,grain,i.pos.xy,shadow);
    if(k>15.5 && k<16.5)c=lerp(c,base*half3(1,.83,.54),.59);
    if(k>16.5 && k<17.5) {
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
  #include "Breeze.cginc"
  float _Real, _Modern;
  #include "Sprays.cginc"
  struct v2f { V2F_SHADOW_CASTER; float3 leaf:TEXCOORD1; };
  v2f vert(appdata_full v) {
    v2f o;
    o.leaf=float3(v.texcoord1.xy,v.texcoord.x);
    breeze(v.vertex,mul(unity_ObjectToWorld,v.vertex).xyz,v.texcoord.xy);
    TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)
    return o;
  }
  float4 frag(v2f i):SV_Target {
    bool crown=abs(i.leaf.z-31)<.5;
    if(_Real>.5 && (crown||abs(i.leaf.z-7)<.5))leafMask(i.leaf.xy);
    else if(crown)clip(.334-dot(i.leaf.xy,i.leaf.xy));
    SHADOW_CASTER_FRAGMENT(i)
  }
  ENDCG
 }
 }
}
