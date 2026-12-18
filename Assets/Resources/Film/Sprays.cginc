sampler2D _Twigs;
// Card-space UVs stay attached to the fluttering tips. Use the same cutout
// for depth and shadow maps so gaps between the leaves transmit daylight.
half3 leafMask(float2 q) {
    float2 uv=.5+.5*float2(q.x-q.y,q.x+q.y);
    half4 shape=tex2D(_Twigs,uv);
    if(_Modern>.5) {
        clip(shape.a-.495);
        // Ginkgo is a straight-alpha leaf texture. Use the warm channels
        // for transmitted light and reserve the dark twigs for bark.
        float light=dot(shape.rgb,half3(.48,.48,.04));
        float stem=1-smoothstep(.19,.41,light);
        return half3(light,stem,saturate(.5+(shape.g-.65)*1.12));
    }
    clip(shape.a-.413);
    return shape.rgb/max(.001,shape.a);
}
