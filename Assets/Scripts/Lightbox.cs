using UnityEngine;
using static Model;

[RequireComponent(typeof(Camera))]
public sealed class Lightbox : MonoBehaviour
{
    Material lens;
    public float pulse;
    public Material paint, pane;
    public void Expose()
    {
        var noise=new Texture2D(256,256,TextureFormat.RGBA32,true);
        var pixels=new Color32[256*256];
        for(int y=0;y<256;y++) for(int x=0;x<256;x++){
            float u=x/256f,v=y/256f;
            float n=Periodic(u,v,5)*.58f+Periodic(u,v,12)*.27f+Periodic(u,v,30)*.15f;
            pixels[x+y*256]=new Color(Random.value,Periodic(u,v,48),Mathf.Clamp01((n-.5f)*1.55f+.5f));
        }
        noise.SetPixels32(pixels);
        noise.Apply(true,true);
        Material Load(string name)=>new Material(Resources.Load<Shader>("Film/"+name));
        paint=Load("Emulsion");
        pane=Load("Pane");
        lens=Load("Afterimage");
        RenderSettings.skybox=Load("Heaven");
        paint.SetTexture("_NoiseTex",noise);
        pane.SetTexture("_NoiseTex",noise);
        RenderSettings.skybox.SetTexture("_NoiseTex",noise);
        var sun=new GameObject("Last afternoon").AddComponent<Light>();
        sun.type=LightType.Directional;
        sun.shadows=LightShadows.Soft;
        sun.shadowStrength=.95f;
        sun.shadowBias=.033f;
        sun.shadowNormalBias=.26f;
        sun.shadowNearPlane=.1f;
        var direction=V(-.76f,.49f,.59f).normalized;
        sun.transform.rotation=Quaternion.LookRotation(-direction);
        Shader.SetGlobalVector("_Sol",direction);
        RenderSettings.sun=sun;
        QualitySettings.shadows=ShadowQuality.All;
        QualitySettings.shadowCascades=2;
        QualitySettings.shadowCascade2Split=.26f;
        QualitySettings.shadowDistance=90;
        QualitySettings.shadowResolution=ShadowResolution.High;
        QualitySettings.pixelLightCount=1;
        QualitySettings.antiAliasing=2;
        var cam=GetComponent<Camera>();
        cam.clearFlags=CameraClearFlags.Skybox;
        cam.nearClipPlane=.065f;
        cam.farClipPlane=600;
        cam.allowHDR=false;
    }
    static float Periodic(float x,float y,int frequency) {
        float Noise(float a,float b)=>Mathf.PerlinNoise(a*frequency+51.44f,b*frequency+81.13f);
        return Mathf.Lerp(Mathf.Lerp(Noise(x,y),Noise(x-1,y),x),Mathf.Lerp(Noise(x,y-1),Noise(x-1,y-1),x),y);
    }
    // Window projection, in metres. For the wings and hall the long axis is Z.
    // Only pay for the interior light field while a building is in reach.
    public float indoors { get; private set; }
    void OnPreCull() {
        var p=transform.position;
        bool Within(float x,float z,float w,float d,float h) {
            return Mathf.Abs(p.x-x)<w+.9f && Mathf.Abs(p.z-z)<d+.9f && p.y<h;
        }
        void Room(float x,float z,float w,float d,float h,float window,bool turn=false) {
            float edge=Mathf.Min(w-Mathf.Abs(p.x-x),d-Mathf.Abs(p.z-z));
            indoors=Mathf.SmoothStep(0,1,(edge+.9f)*.77f);
            float level=.04f+h*Mathf.Max(0,Mathf.Floor((p.y-.04f)/h));
            Shader.SetGlobalVector("_Plan",new Vector4(x,z,turn?d:w,turn?w:d));
            Shader.SetGlobalVector("_Section",new Vector4(level,h,window,turn?1:0));
        }
        float wing=p.x< -48?-88.25f:-7.75f;
        float bx=p.x>25?94:-48,bz=p.z>44?62:27;
        if(Within(-48,-40,47.25f,9,18.3f))Room(-48,-40,47.25f,9,Buildings.Storey,2.13f);
        else if(Within(wing,-18.75f,7,12.25f,14.6f))Room(wing,-18.75f,7,12.25f,Buildings.Storey,2.22f,true);
        else if(Within(27,40,17.5f,21,9.28f))Room(27,40,17.5f,21,4.64f,2.53f,true);
        else if(Within(bx,bz,40.25f,8,18.3f) && (bx<0||campus.future.activeSelf))
            Room(bx,bz,40.25f,8,Buildings.Storey,1.86f);
        else indoors=0;
        Shader.SetGlobalFloat("_Inside",indoors);
    }
    public Campus campus;
    void OnRenderImage(RenderTexture src, RenderTexture dst) {
        // Scatter a soft highlight over two scales, with no HDR target on WebGL.
        RenderTexture Buffer(int divisor) {
            var rt=RenderTexture.GetTemporary(Mathf.Max(1,src.width/divisor),Mathf.Max(1,src.height/divisor),0,RenderTextureFormat.ARGB32);
            rt.filterMode=FilterMode.Bilinear;
            rt.wrapMode=TextureWrapMode.Clamp;
            return rt;
        }
        var a=Buffer(3);var b=Buffer(6);var c=Buffer(12);var d=Buffer(12);
        Graphics.Blit(src,a,lens,0);
        Graphics.Blit(a,b,lens,1);
        Graphics.Blit(b,c,lens,1);
        Graphics.Blit(c,d,lens,1);
        lens.SetTexture("_Bloom",b);
        lens.SetTexture("_Mist",d);
        lens.SetFloat("_Pulse",pulse);
        Graphics.Blit(src,dst,lens,2);
        RenderTexture.ReleaseTemporary(a);RenderTexture.ReleaseTemporary(b);
        RenderTexture.ReleaseTemporary(c);RenderTexture.ReleaseTemporary(d);
    }
}
