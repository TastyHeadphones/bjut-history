using UnityEngine;
using System.Collections.Generic;
using static Model;

public class Campus : MonoBehaviour
{
    public readonly List<GameObject> furniture = new();
    public Model site { get; private set; }
    public GameObject future;
    Model original;
    GameObject archivePaper;
    public void Style(bool real) {
        archivePaper.SetActive(!real);
        if(now!=null) {
            now.festival.root.SetActive(!real);
            now.glazing.SetActive(real);
        }
    }
    public Present now {get;private set;}
    public bool modern {get;private set;}
    public void SetEra(bool current,bool east) {
        if(current&&now==null) {
            now=JsonUtility.FromJson<Present>(Resources.Load<TextAsset>("Present").text);
            now.Build(site);
        }
        modern=current;
        original.root.SetActive(!modern);
        if(now!=null)now.root.SetActive(modern);
        future.SetActive(east&&!current);
        Shader.SetGlobalFloat("_Modern",modern?1:0);
    }
    public void Build(Lightbox film) {
        site=new Model("Pingleyuan",transform,Vector3.zero,film.paint,film.pane,Resources.Load<Font>("NotoSerifSC"));
        original=site.Child("The founding campus",Vector3.zero);
        Buildings.Block(original,0,-48,-40);
        Buildings.Block(original,1,-48,62);
        Buildings.Block(original,2,-48,27);
        Buildings.Dining(original);
        var east=original.Child("1961",Vector3.zero);
        Buildings.Block(east,3,94,62);
        Buildings.Block(east,4,94,27);
        future=east.root;
        future.SetActive(false);
        Garden.Grow(original);
        var pages=original.Child("Loose pages and swallows",Vector3.zero);
        Updraft.Build(pages);
        archivePaper=pages.root;
    }
    public void Cull(Vector3 p) {
        if(modern){now.Cull(p);return;}
        foreach(var o in furniture) {
            var d=o.transform.position-p;
            bool show=d.sqrMagnitude<30*30 && Mathf.Abs(d.y+1.6f)<5.1f;
            if(o.activeSelf!=show)o.SetActive(show);
        }
    }
}
