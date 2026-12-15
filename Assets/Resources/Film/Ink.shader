Shader "Pingleyuan/Ink" {
 Properties { _MainTex("Font",2D)="white"{} }
 SubShader { Tags {"Queue"="Transparent+5" "RenderType"="Transparent"}
  Pass {
   ZWrite Off ZTest LEqual Blend SrcAlpha OneMinusSrcAlpha
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _MainTex;
   struct output { float4 pos:SV_POSITION;half4 color:COLOR;float2 uv:TEXCOORD0; };
   output vert(appdata_full v){
     output o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord;o.color=v.color;return o;
   }
   half4 frag(output i):SV_Target {return half4(i.color.rgb,i.color.a*tex2D(_MainTex,i.uv).a);}
   ENDCG
  }
 }
}
