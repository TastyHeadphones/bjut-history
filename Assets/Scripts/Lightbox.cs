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
    void OnRenderImage(RenderTexture src, RenderTexture dst) {
        lens.SetFloat("_Pulse",pulse);
        Graphics.Blit(src,dst,lens);
    }
}
