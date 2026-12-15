sampler2D _Twigs;
// Card-space UVs stay attached to the fluttering tips. Use the same cutout
// for depth and shadow maps so gaps between the leaves transmit daylight.
half3 leafMask(float2 q) {
    float2 uv=.5+.5*float2(q.x-q.y,q.x+q.y);
    half4 shape=tex2D(_Twigs,uv);
    clip(shape.a-.413);
    return shape.rgb/max(.001,shape.a);
}
