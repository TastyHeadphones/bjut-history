using System.IO;
using UnityEngine;
using static Model;

// Unity Pipeline, Editor Play Mode, 2024 Realistic. Bake only the narrow
// horizon band. Sky, specular sun and exposure are evaluated in the player.
// Eight square views per row keep the file portable to WebGL 2.
public static class WindowHorizon {
    public static string Bake(string output) {
        var film=Object.FindAnyObjectByType<Lightbox>();
        var site=film.campus;
        if(!site.modern || Shader.GetGlobalFloat("_Real")<.5f)
            throw new System.InvalidOperationException("Enter the 2024 campus in Realistic style first.");
        const int size=256;
        var atlas=new Texture2D(size*8,size*4,TextureFormat.RGBA32,false);
        var buffer=RenderTexture.GetTemporary(size,size,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var previous=RenderTexture.active;
        var cam=new GameObject("Horizon capture").AddComponent<Camera>();
        cam.enabled=false;
        cam.targetTexture=buffer;
        cam.backgroundColor=Color.clear;
        cam.clearFlags=CameraClearFlags.SolidColor;
        cam.nearClipPlane=.45f;
        cam.farClipPlane=210;
        cam.fieldOfView=45;
        cam.aspect=1;
        var saved=Shader.GetGlobalTexture("_CampusHorizon");
        var inside=Shader.GetGlobalFloat("_Inside");
        var dusk=Shader.GetGlobalFloat("_Dusk");
        var main=film.GetComponent<Camera>();
        var active=main.targetTexture;
        try {
            Shader.SetGlobalTexture("_CampusHorizon",Texture2D.blackTexture);
            Shader.SetGlobalFloat("_Dusk",.21f);
            main.targetTexture=buffer;
            main.Render();
            Shader.SetGlobalFloat("_Inside",0);
            var zones=new[] {
                V(-209.8f,3.4f,-317.6f), // Rixin Square
                V(-140,3.4f,68),       // Ginkgo Avenue
                V(103,3.4f,-409),      // sports precinct
                V(-207,3.4f,-156)      // library
            };
            for(int row=0;row<zones.Length;row++) {
                cam.transform.position=zones[row];
                site.Cull(zones[row]);
                for(int i=0;i<8;i++) {
                    cam.transform.rotation=Quaternion.Euler(0,i*45,0);
                    cam.Render();
                    RenderTexture.active=buffer;
                    atlas.ReadPixels(new Rect(0,0,size,size),size*i,row*size,false);
                }
            }
            atlas.Apply();
            File.WriteAllBytes(output,atlas.EncodeToPNG());
        } finally {
            Shader.SetGlobalTexture("_CampusHorizon",saved);
            Shader.SetGlobalFloat("_Dusk",dusk);
            Shader.SetGlobalFloat("_Inside",inside);
            main.targetTexture=active;
            RenderTexture.active=previous;
            site.Cull(main.transform.position);
            cam.targetTexture=null;
            RenderTexture.ReleaseTemporary(buffer);
            Object.Destroy(cam.gameObject);
            Object.Destroy(atlas);
        }
        return output;
    }
}
