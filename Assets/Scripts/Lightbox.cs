using UnityEngine;
using static Model;

[RequireComponent(typeof(Camera))]
public sealed class Lightbox : MonoBehaviour
{
    Material lens;
    Camera eye, reflection;
    RenderTexture canal;
    Texture2D sprays, ginkgo;
    Light sun;
    float lastDusk=-1;
    bool lastEra,real;
    public void Style(bool daylight) {
        real=daylight;
        if(real&&!sprays)sprays=Daylight.Load();
        if(real && campus.modern && !ginkgo) {
            ginkgo=Resources.Load<Texture2D>("Daylight/Ginkgo");
            Shader.SetGlobalTexture("_CampusHorizon",Resources.Load<Texture2D>("Daylight/CampusHorizon"));
        }
        // Swap the cutout for both geometry and shadow passes in one binding.
        if(real)Shader.SetGlobalTexture("_Twigs",campus.modern?ginkgo:sprays);
        Shader.SetGlobalFloat("_Real",real?1:0);
        lastDusk=-1;
        bool autumn=real&&campus.modern;
        sun.shadowStrength=autumn?.96f:real?.84f:.95f;
        sun.shadowBias=autumn?.021f:.033f;
        QualitySettings.shadowDistance=autumn?115:90;
        QualitySettings.shadowCascade2Split=autumn?.285f:.26f;
        sun.shadowNormalBias=autumn?.085f:real?.15f:.26f;
        eye.depthTextureMode=real?DepthTextureMode.Depth:DepthTextureMode.None;
    }
    Vector3 lastEye;
    Quaternion lastTurn;
    float lastFov, lastAspect, reflectedAt;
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
        sun=new GameObject("Last afternoon").AddComponent<Light>();
        sun.type=LightType.Directional;
        sun.shadows=LightShadows.Soft;
        sun.shadowStrength=.95f;
        sun.shadowBias=.033f;
        sun.shadowNormalBias=.26f;
        sun.shadowNearPlane=.1f;
        RenderSettings.sun=sun;
        QualitySettings.shadows=ShadowQuality.All;
        QualitySettings.shadowCascades=2;
        QualitySettings.shadowCascade2Split=.26f;
        QualitySettings.shadowDistance=90;
        QualitySettings.shadowResolution=ShadowResolution.High;
        QualitySettings.pixelLightCount=1;
        QualitySettings.antiAliasing=2;
        eye=GetComponent<Camera>();
        eye.clearFlags=CameraClearFlags.Skybox;
        eye.nearClipPlane=.065f;
        eye.farClipPlane=600;
        eye.allowHDR=false;
    }
    // The canal is the lowest surface in the scene. A second, reflected
    // view can omit its water layer and keep the ordinary near plane.
    void CanalView(Vector3 p,bool changed) {
        float range=campus.modern?Vector3.Distance(p,Present.Lake)*.59f:Mathf.Abs(p.z-Garden.CanalZ);
        float plane=campus.modern?.082f:Garden.Waterline;
        float blend=Mathf.Clamp01((24-range)/7)*Mathf.Clamp01((9-p.y)/5)*(1-indoors);
        Shader.SetGlobalFloat("_Bank",blend);
        if(blend<=0)return;
        if(!reflection) {
            reflection=new GameObject("Below the bridge").AddComponent<Camera>();
            reflection.enabled=false;
            canal=new RenderTexture(576,336,16,RenderTextureFormat.ARGB32);
            canal.wrapMode=TextureWrapMode.Clamp;
            reflection.targetTexture=canal;
            reflection.allowHDR=false;
            reflection.clearFlags=CameraClearFlags.Skybox;
            reflection.nearClipPlane=.07f;
            reflection.farClipPlane=eye.farClipPlane;
            reflection.cullingMask=eye.cullingMask & ~(1<<Garden.WaterLayer);
        }
        if(!changed && (p-lastEye).sqrMagnitude<.0009f && Quaternion.Angle(lastTurn,transform.rotation)<.26f
            && lastFov==eye.fieldOfView && lastAspect==eye.aspect && Time.time-reflectedAt<.16f)return;
        lastEye=p;lastTurn=transform.rotation;reflectedAt=Time.time;
        reflection.fieldOfView=lastFov=eye.fieldOfView;
        reflection.aspect=lastAspect=eye.aspect;
        Vector3 Flip(Vector3 d)=>V(d.x,-d.y,d.z);
        reflection.transform.SetPositionAndRotation(V(p.x,2*plane-p.y,p.z),
            Quaternion.LookRotation(Flip(transform.forward),-Flip(transform.up)));
        var projection=reflection.projectionMatrix;
        Shader.SetGlobalMatrix("_RippleVP",projection*reflection.worldToCameraMatrix);
        // WebGL disallows binding the active render target as a sampler.
        paint.SetTexture("_Canal",Texture2D.blackTexture);
        reflection.Render();
        paint.SetTexture("_Canal",canal);
    }
    void OnDestroy() {
        if(sprays)Destroy(sprays);
        if(reflection)Destroy(reflection.gameObject);
        if(canal) {canal.Release();Destroy(canal);}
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
        float dusk=Shader.GetGlobalFloat("_Dusk");
        bool changed=dusk!=lastDusk || lastEra!=campus.modern;
        if(changed) {
            lastDusk=dusk;
            lastEra=campus.modern;
            var direction=V(-.76f,.536f-.176f*dusk,.53f+.094f*dusk).normalized;
            if(lastEra)direction=V(-.79f,.508f-.30f*dusk,.533f+.065f*dusk).normalized;
            if(real) {
                float t=Mathf.InverseLerp(.18f,1,dusk);
                float angle=Mathf.Lerp(lastEra?32f:34f,2.1f,t)*Mathf.Deg2Rad;
                float west=Mathf.Lerp(lastEra?.795f:.73f,lastEra?1.54f:1.25f,t);
                direction=V(-Mathf.Sin(west)*Mathf.Cos(angle),Mathf.Sin(angle),-Mathf.Cos(west)*Mathf.Cos(angle));
            }
            sun.transform.rotation=Quaternion.LookRotation(-direction);
            Shader.SetGlobalVector("_Sol",direction);
        }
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
        if(campus.modern) {
            var lot=campus.now.RoomAt(p,.68f);
            if(lot!=null){
                int f=lot.Floor(p.y);
                float level=lot.Level(f);
                float high=lot.Level(f+1)-level;
                indoors=Mathf.SmoothStep(0,1,(lot.Edge(p)+.68f)*.84f);
                Shader.SetGlobalVector("_Plan",new Vector4(lot.Origin.x,lot.Origin.z,lot.X,lot.Z));
                Shader.SetGlobalVector("_Section",new Vector4(level+.074f,high,3.29f,lot.Turn?1:0));
                // Same dimensions as Windows. The projection remains in compass
                // axes for a south-facing residence, even with a reversed corridor.
                int front=lot.Turn||lot.Wing?0:f==0?1:lot.Reverse?2:
                    lot.kind=="library"||lot.kind=="humanities"?3:4;
                Shader.SetGlobalVector("_Bays",new Vector4(front,Present.Curtain(lot),
                    lot.Reverse?-lot.RightRoom:0,lot.Reverse?lot.BayWidth:0));
                Shader.SetGlobalVector("_Court",new Vector4(lot.kind=="library"?1:0,lot.Roof,
                    lot.kind=="library"||lot.kind=="business"?1:0,lot.Reverse?-lot.LeftRoom:0));
            }else indoors=0;
        }
        else if(Within(-48,-40,47.25f,9,18.3f))Room(-48,-40,47.25f,9,Buildings.Storey,2.13f);
        else if(Within(wing,-18.75f,7,12.25f,14.6f))Room(wing,-18.75f,7,12.25f,Buildings.Storey,2.22f,true);
        else if(Within(27,40,17.5f,21,9.28f))Room(27,40,17.5f,21,4.64f,2.53f,true);
        else if(Within(bx,bz,40.25f,8,18.3f) && (bx<0||campus.future.activeSelf))
            Room(bx,bz,40.25f,8,Buildings.Storey,1.86f);
        else indoors=0;
        Shader.SetGlobalFloat("_Inside",indoors);
        CanalView(p,changed);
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
        var point=eye.WorldToViewportPoint(transform.position-sun.transform.forward*30);
        bool throughLeaves=!real && lastEra && indoors<1 && point.z>11;
        RenderTexture rays=null;
        if(throughLeaves) {
            rays=Buffer(4);
            lens.SetVector("_SunView",point);
            Graphics.Blit(b,rays,lens,3);
        }
        lens.SetTexture("_Rays",throughLeaves?(Texture)rays:Texture2D.blackTexture);
        if(real) {
            // Depth silhouettes soften the contacts under eaves and furniture.
            rays=Buffer(2);
            Graphics.Blit(src,rays,lens,4);
            lens.SetTexture("_Occlusion",rays);
        }
        Graphics.Blit(src,dst,lens,2);
        if(rays)RenderTexture.ReleaseTemporary(rays);
        RenderTexture.ReleaseTemporary(a);RenderTexture.ReleaseTemporary(b);
        RenderTexture.ReleaseTemporary(c);RenderTexture.ReleaseTemporary(d);
    }
}
