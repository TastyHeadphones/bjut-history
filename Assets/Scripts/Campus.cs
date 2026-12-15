using UnityEngine;
using System.Collections.Generic;
using static Model;

public class Campus : MonoBehaviour
{
    public readonly List<GameObject> furniture = new();
    public Model site { get; private set; }
    public GameObject future;
    public void Build(Lightbox film) {
        site=new Model("Pingleyuan",transform,Vector3.zero,film.paint,film.pane,Resources.Load<Font>("NotoSerifSC"));
        Buildings.Block(site,0,-48,-40);
        Buildings.Block(site,1,-48,62);
        Buildings.Block(site,2,-48,27);
        Buildings.Dining(site);
        var east=site.Child("1961",Vector3.zero);
        Buildings.Block(east,3,94,62);
        Buildings.Block(east,4,94,27);
        future=east.root;
        future.SetActive(false);
        Garden.Grow(site);
    }
    public void Cull(Vector3 p) {
        foreach(var o in furniture) {
            var d=o.transform.position-p;
            bool show=d.sqrMagnitude<30*30 && Mathf.Abs(d.y+1.6f)<5.1f;
            if(o.activeSelf!=show)o.SetActive(show);
        }
    }
}
