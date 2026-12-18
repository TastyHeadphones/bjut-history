using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
using static UnityEngine.Mathf;

// Small architectural mesh builder. All coordinates are metres. +Z points north.
public sealed class Model
{
    public static Vector3 V(float x,float y,float z) => new Vector3(x,y,z);
    public static Color32 Dye(int c) => new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255);
    public static int Pick(params int[] colors) => colors[Random.Range(0,colors.Length)];
    public static float R(float low,float high) => Random.Range(low,high);
    public const int Dirt=1, Wood=2, Brick=3, Tile=4, Lit=5, Grass=6, Leaf=7, Water=8,
                     Check=9, Chalk=10, Glass=11, Enamel=12, Veil=13, ShadePass=14,
                     Mote=15, PaperLeaf=16, Transom=17, Gravel=18, Masonry=19,
                     Banner=20, Linen=21, Reed=22, AutumnLeaf=23, Pigeon=24, Pool=25, Kite=26, Ribbon=27, Lantern=28, Crown=31, Asphalt=32, Granite=33, Tactile=34, Bark=35, Cladding=36, Lamplight=37, Pennant=38;
    readonly List<Vector3> verts = new(), normals = new(), hull = new();
    readonly List<Color32> colors = new();
    readonly List<Vector2> data = new();
    readonly List<int> foliage=new();
    readonly List<(int first,int columns,int floor,bool glazed)> panels=new();
    public void Panel(Vector3 a,Vector3 b,float height,int columns,int floor,int mat,int color) {
        panels.Add((verts.Count,columns,floor,mat==30));
        Quad(a,b,b+Vector3.up*height,a+Vector3.up*height,color,mat,.91f);
    }
    readonly List<int> indices = new(), panes = new(), col = new();
    public readonly GameObject root;
    readonly Material paint, glass;
    readonly Font font;
    public Model(string name,Transform parent,Vector3 p,Material paint,Material glass,Font font) {
        root=new GameObject(name);
        root.transform.SetParent(parent,false);
        root.transform.localPosition=p;
        this.paint=paint; this.glass=glass; this.font=font;
    }
    public Model Child(string name,Vector3 p,float yaw=0) {
        var child=new Model(name,root.transform,p,paint,glass,font);
        child.root.transform.localRotation=Quaternion.Euler(0,yaw,0);
        return child;
    }
    static void Indices(List<int> ids,int n,bool tri=false) {
        ids.Add(n);ids.Add(n+1);ids.Add(n+2);
        if(tri)return;
        ids.Add(n+2);ids.Add(n+3);ids.Add(n);
    }
    void Point(Vector3 p,Vector3 n,Color32 c,int m,float ao) {
        verts.Add(p); normals.Add(n); colors.Add(c);data.Add(new Vector2(m,ao));
    }
    public void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int color,int mat=0,float ao=1,float top=1) {
        Vector3 n=Vector3.Cross(b-a,c-a).normalized;
        var dye=Dye(color);
        if(mat==Crown||mat==Leaf)foliage.Add(verts.Count);
        Indices(mat==Glass?panes:indices,verts.Count);
        Point(a,n,dye,mat,ao);Point(b,n,dye,mat,ao);
        Point(c,n,dye,mat,top);Point(d,n,dye,mat,top);
    }
    // A soft contact shadow, packed into the same transparent pass as glass.
    public void Shade(float x,float y,float z,float w,float d,float strength=.64f) {
        Indices(panes,verts.Count);
        void Corner(float u,float v) {
            Point(V(x+(u-.5f)*w,y+.007f,z+(v-.5f)*d),Vector3.up,new Color(u,v,0,1),ShadePass,strength);
        }
        Corner(0,0);Corner(0,1);Corner(1,1);Corner(1,0);
    }
    public void Dust(Vector3 centre,Vector3 size,int count) {
        var random=Random.state;
        for(int j=0;j<count;j++) {
            var p=centre+Vector3.Scale(size,V(R(-.5f,.5f),R(-.5f,.5f),R(-.5f,.5f)));
            Indices(panes,verts.Count);
            float radius=R(.008f,.028f);
            void Corner(float u,float v) {
                Point(p,Vector3.up,new Color(u,v,0,1),Mote,radius);
            }
            Corner(0,0);Corner(0,1);Corner(1,1);Corner(1,0);
        }
        Random.state=random;
    }
    public void Spill(float x,float z,float strength) {
        Indices(panes,verts.Count);
        void Corner(float u,float v) {
            Point(V(x+(u-.5f)*12,.088f,z+(v-.5f)*12),Vector3.up,new Color(u,v,0,1),Lamplight,strength);
        }
        Corner(0,0);Corner(0,1);Corner(1,1);Corner(1,0);
    }
    public void Glow(Vector3 p,float radius) {
        Indices(panes,verts.Count);
        void Corner(float u,float v) {
            Point(p,Vector3.up,new Color(u,v,0,1),Lantern,radius);
        }
        Corner(0,0);Corner(0,1);Corner(1,1);Corner(1,0);
    }
    public void Triangle(Vector3 a,Vector3 b,Vector3 c,int color,int mat=0,float ao=1) {
        Vector3 n=Vector3.Cross(b-a,c-a).normalized;
        var dye=Dye(color);
        Indices(indices,verts.Count,true);
        Point(a,n,dye,mat,ao);Point(b,n,dye,mat,ao);Point(c,n,dye,mat,1);
    }
    public void Collision(Vector3 a,Vector3 b,Vector3 c,Vector3 d) {
        Indices(col,hull.Count);hull.Add(a);hull.Add(b);hull.Add(c);hull.Add(d);
    }
    public void Barrier(float x,float y,float z,float w,float h,float d) {
        var o=V(x-w/2,y-h/2,z-d/2);
        var u=V(w,0,0);var v=V(0,h,0);var r=V(0,0,d);
        Collision(o+r,o+r+u,o+r+u+v,o+r+v);
        Collision(o+u,o,o+v,o+v+u);
        Collision(o,o+r,o+r+v,o+v);
        Collision(o+r+u,o+u,o+v+u,o+v+r+u);
        Collision(o+v,o+v+r,o+v+r+u,o+v+u);
        Collision(o,o+u,o+u+r,o+r);
    }
    public void Block(float x,float y,float z,float w,float h,float d,int color,int mat=0,float ao=.83f) {
        Box(x,y,z,w,h,d,color,mat,ao);
        Barrier(x,y,z,w,h,d);
    }
    public void Box(float x,float y,float z,float w,float h,float d,int color,int mat=0,float ao=.83f) {
        Cuboid(V(x,y,z),V(w,0,0),V(0,h,0),V(0,0,d),color,mat,ao);
    }
    public void Cuboid(Vector3 p,Vector3 u,Vector3 v,Vector3 r,int color,int mat=0,float ao=.8f) {
        var o=p-(u+v+r)*.5f;
        Quad(o+r,o+r+u,o+r+u+v,o+r+v,color,mat,ao);
        Quad(o+u,o,o+v,o+v+u,color,mat,ao);
        Quad(o,o+r,o+r+v,o+v,color,mat,ao);
        Quad(o+r+u,o+u,o+v+u,o+v+r+u,color,mat,ao);
        Quad(o+v,o+v+r,o+v+r+u,o+v+u,color,mat);
        Quad(o,o+u,o+u+r,o+r,color,mat,.86f,.86f);
    }
    public void Beam(Vector3 a,Vector3 b,float width,int color,int mat=0,float depth=0) {
        var dir=(b-a).normalized;
        var x=Vector3.Cross(dir,Abs(dir.z)<.95f?Vector3.forward:Vector3.right).normalized;
        Cuboid((a+b)*.5f,x*width,b-a,Vector3.Cross(x,dir)*(depth>0?depth:width),color,mat,.96f);
    }
    public void Tube(Vector3 a,Vector3 b,float start,float end,int color,int mat=0,int segments=7,bool cap=true) {
        var dir=(b-a).normalized;
        var x=Vector3.Cross(dir,Abs(dir.z)<.95f?Vector3.forward:Vector3.right).normalized;
        var y=Vector3.Cross(dir,x);
        var t=x;
        for(int j=1;j<=segments;j++) {
            float angle=j*(2*PI/segments);
            var u=Cos(angle)*x+Sin(angle)*y;
            Quad(a+start*t,a+start*u,b+end*u,b+end*t,color,mat,.78f);
            if(cap)Triangle(b,b+t*end,b+u*end,color,mat);
            t=u;
        }
    }
    public void Sign(string label,float x,float y,float z,float height,int ink,float yaw=0,TextAnchor anchor=TextAnchor.MiddleCenter) {
        var go=new GameObject(label);
        go.transform.SetParent(root.transform,false);
        go.transform.localPosition=V(x,y,z);
        go.transform.localRotation=Quaternion.Euler(0,yaw,0);
        var tm=go.AddComponent<TextMesh>();
        var renderer=go.GetComponent<MeshRenderer>();
        tm.font=font;
        if(font.material.shader.name!="Pingleyuan/Ink")font.material.shader=Resources.Load<Shader>("Film/Ink");
        renderer.sharedMaterial=font.material;
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        tm.fontSize=56;
        tm.characterSize=height/5.6f;
        tm.color=Dye(ink);
        tm.anchor=anchor;
        tm.alignment=TextAlignment.Center;
        tm.text=label;
    }
    public GameObject Finish(bool shadow=true) {
        if(verts.Count>0){
            var mesh=new Mesh{name=root.name};
            if(verts.Count>=65535)mesh.indexFormat=IndexFormat.UInt32;
            mesh.SetVertices(verts);mesh.SetNormals(normals);
            mesh.SetColors(colors);mesh.SetUVs(0,data);
            if(foliage.Count!=0||panels.Count!=0) {
                var uv=new Vector2[verts.Count];
                foreach(int i in foliage) {
                    uv[i]=Vector2.left;uv[i+1]=Vector2.down;uv[i+2]=Vector2.right;uv[i+3]=Vector2.up;
                }
                foreach(var (i,n,f,glazed) in panels) {
                    float rows=glazed?2:1;
                    // Positive x distinguishes the measured grid from legacy
                    // skyline boxes, which retain world-space UVs.
                    uv[i]=new Vector2(1,f*rows);
                    uv[i+1]=new Vector2(1+n,f*rows);
                    uv[i+2]=new Vector2(1+n,(f+1)*rows);
                    uv[i+3]=new Vector2(1,(f+1)*rows);
                }
                mesh.uv2=uv;
            }
            mesh.subMeshCount=panes.Count==0?1:2;
            mesh.SetTriangles(indices,0);
            if(panes.Count!=0)mesh.SetTriangles(panes,1);
            root.AddComponent<MeshFilter>().sharedMesh=mesh;
            var mr=root.AddComponent<MeshRenderer>();
            mr.sharedMaterials=panes.Count>0?new[]{paint,glass}:new[]{paint};
            if(!shadow)mr.shadowCastingMode=ShadowCastingMode.Off;
            mesh.UploadMeshData(true);
        }
        if(hull.Count>0) {
            var mesh=new Mesh{name=root.name+" walk"};
            if(hull.Count>=65535)mesh.indexFormat=IndexFormat.UInt32;
            mesh.SetVertices(hull);mesh.SetTriangles(col,0);
            var solid=new GameObject("Collision"); solid.transform.SetParent(root.transform,false);
            var collider=solid.AddComponent<MeshCollider>();
            collider.sharedMesh=mesh;
        }
        return root;
    }
}
