// The same autumn gust reaches the tree crowns, flag, reeds and drying line.
// Both the forward and shadow passes use the displacement.
void breeze(inout float4 vertex,float3 p,float2 material) {
    float k=material.x;
    float influence=material.y;
    if(k>37.5) {
        // Each star travels with its strip of cloth. The pole seam stays fixed.
        float u=frac((p.x+207.36+.035)/3.02)*3.02-.035;
        float phase=4.16*u-_Time.y*5.36+.46*p.y;
        float roll=sin(phase)+.38*sin(phase*1.48+.67*p.y);
        vertex.z+=u*.113*roll;
        vertex.y+=u*.041*sin(2.42*u-_Time.y*3.5+.47*p.z);
    } else if((k>30.5 && k<31.5) || (k>5.5 && k<7.5) || (k>21.5 && k<23.5)) {
        float sweep=sin(_Time.y*1.53+.46*p.x-.36*p.z)+.34*sin(_Time.y*3.11+p.z*1.4);
        float wild=sin(p.x*6.6+p.y*2.2+_Time.y*2.71);
        float weight=k>30.5?saturate(influence*.89):k>22.5?1:saturate((influence-.13)*1.3);
        vertex.x+=weight*(.128*sweep+.042*wild);
        vertex.y+=weight*(.029*wild-.031*abs(sweep));
        vertex.z+=weight*.064*sweep;
    } else if(k>19.5 && k<20.5) {
        float t=saturate((p.x+39)/3.5);
        vertex.z+=t*(.28*sin(2.62*_Time.y-p.x*2.5)+.112*sin(5*_Time.y-p.x*4.63+p.y));
        vertex.y+=t*.155*sin(p.x*1.62-_Time.y*2.63);
    } else if(k>20.5 && k<21.5) {
        float sway=(1-influence)*sin(.95*_Time.y+p.x*1.22+p.y)*.68;
        vertex.z+=sway;
        vertex.y+=sway*.165;
    } else if(k>25.5 && k<27.5) {
        float phase=_Time.y*.79+p.z*.104;
        vertex.x+=.542*sin(phase);
        vertex.y+=.388*cos(phase*1.24)+.161*sin(phase*2.46);
        vertex.z+=.192*sin(phase*.626);
        if(k>26.5) {
            vertex.x+=(1-influence)*.924*sin(_Time.y*2.17+p.y*2.61);
            vertex.z+=(1-influence)*.412*sin(_Time.y*1.856+p.y*1.53);
        }
    } else if(k>23.5 && k<24.5) {
        vertex.y+=influence*.352*sin(_Time.y*7.41+p.x*.29+p.z*.71);
    }
}
