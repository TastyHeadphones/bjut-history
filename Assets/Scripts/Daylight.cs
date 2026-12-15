using UnityEngine;
using static UnityEngine.Mathf;

// Shared material scans, two HDR panoramas, and one seed-stable leaf mask.
// No network requests or per-tree textures in the player.
public static class Daylight
{
    public static Texture2D Load() {
        void Map(string property,string asset) =>
            Shader.SetGlobalTexture(property,Resources.Load<Texture2D>("Daylight/"+asset));
        Map("_Afternoon","kloofendal_38d_partly_cloudy_puresky_2k");
        Map("_Sunset","belfast_sunset_puresky_1k");
        Map("_Aggregate","asphalt_04_diff_1k");
        Map("_AggregateN","asphalt_04_nor_gl_1k");
        Map("_Slabs","concrete_pavement_02_diff_1k");
        Map("_SlabsN","concrete_pavement_02_nor_gl_1k");
        Map("_Meadow","leafy_grass_diff_1k");
        Map("_RenderWall","grey_plaster_02_diff_1k");
        Map("_Joinery","wood_table_001_diff_1k");
        Map("_Clay","brick_wall_001_diffuse_1k");
        Map("_Rind","chinese_hackberry_bark_diff_1k");
        var sprays=Twigs();
        Shader.SetGlobalTexture("_Twigs",sprays);
        return sprays;
    }

    // Rasterize leaf clusters, with one bright side and a midrib. Red stores
    // relative exposure, green distinguishes wood, blue stores the side of
    // the fold. A single alpha channel drives the visible and shadow passes.
    static Texture2D Twigs() {
        const int N=512;
        var map=new Texture2D(N,N,TextureFormat.RGBA32,true,true){
            name="Autumn foliage",filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Clamp
        };
        var pixels=new Color32[N*N];
        var rng=new System.Random(6424);
        float Range(float min,float max)=>Lerp(min,max,(float)rng.NextDouble());
        Vector2 Axis(float t)=>new Vector2(Cos(t),Sin(t));
        void Stroke(Vector2 a,Vector2 b,float r,bool stem,float exposure) {
            var axis=b-a;
            float len=axis.magnitude;
            if(len<1)return;
            axis/=len;
            int x0=Max(1,FloorToInt(Min(a.x,b.x)-r)),x1=Min(N-2,CeilToInt(Max(a.x,b.x)+r));
            int y0=Max(1,FloorToInt(Min(a.y,b.y)-r)),y1=Min(N-2,CeilToInt(Max(a.y,b.y)+r));
            for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++) {
                var q=new Vector2(x-a.x,y-a.y);
                float t=Vector2.Dot(q,axis)/len;
                if(t<=0||t>=1)continue;
                float side=(axis.x*q.y-axis.y*q.x)/r;
                float width=stem?1-.39f*t:4*t*(1-t)*(.79f+.33f*t);
                if(Abs(side)>width)continue;
                float light=exposure*(.78f+.18f*t+.15f*side);
                if(!stem&&Abs(side)<.066f)light+=.23f;
                pixels[y*N+x]=new Color(light,stem?1:0,side*.5f+.5f,1);
            }
        }
        void Grow(Vector2 p,float angle,float len,int depth) {
            var b=p+Axis(angle)*len;
            Stroke(p,b,depth==2?3.44f:depth==1?1.86f:1.04f,true,.43f);
            if(depth>0) {
                int count=depth==2?6:5;
                for(int n=0;n<count;n++) {
                    var start=Vector2.Lerp(p,b,.24f+.74f*n/count);
                    float heading=angle+(n%2==0?1:-1)*Range(.24f,1.13f);
                    Grow(start,heading,len*Range(.53f,.83f),depth-1);
                }
            }else{
                for(int n=0;n<10;n++) {
                    var a=Vector2.Lerp(p,b,.06f+n*.101f);
                    float heading=angle+Range(.41f,1.27f)*(n%2==0?1:-1);
                    float size=Range(13,23);
                    Stroke(a,a+Axis(heading)*size,size*Range(.211f,.39f),false,Range(.46f,1));
                }
            }
        }
        for(int i=0;i<9;i++)
            Grow(new Vector2(256,243)+Axis(i*2.4f)*Range(12,39),i*2.4f+Range(-.26f,.26f),Range(86,122),2);
        map.SetPixels32(pixels);map.Apply(true,true);
        return map;
    }
}
