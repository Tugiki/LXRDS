using UnityEngine;

public partial class Game
{
    [Range(0,.5f)] public float trailStrength=.21f;
    BladePath nearTrail,farTrail;
    sealed class BladePath
    {
        const int Segments=7;
        readonly Mesh mesh;
        readonly Transform grip;
        readonly GameObject ribbon;
        readonly Material glow;
        readonly Vector3[] points=new Vector3[2*Segments];
        readonly float end;
        int samples;
        public BladePath(Hero actor, Fighter fighter,Color hue)
        {
            grip=actor.mounts[0];
            end=fighter.ability==Ability.Dodge?.6f:fighter.ability==Ability.Parry?1.16f:.87f;
            ribbon=new GameObject("Blade path");
            mesh=new Mesh();
            mesh.MarkDynamic();
            ribbon.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=ribbon.AddComponent<MeshRenderer>();
            glow=new Material(Shader.Find("UI/Default"));
            renderer.sharedMaterial=glow;
            var tones=new Color[points.Length];
            var tris=new int[6*(Segments-1)];
            for(int j=0;j<Segments;j++)
            {
                int i=j*2;
                hue.a=0;tones[i]=hue;
                hue.a=1-(float)j/(Segments-1);tones[i+1]=hue;
                if(j==Segments-1)continue;
                int n=6*j;
                tris[n]=i;tris[n+1]=i+1;tris[n+2]=i+2;
                tris[n+3]=i+1;tris[n+4]=i+3;tris[n+5]=i+2;
            }
            mesh.vertices=points;mesh.colors=tones;mesh.triangles=tris;
            ribbon.SetActive(false);
        }
        public void Update(float alpha)
        {
            if(alpha<=0){samples=0;ribbon.SetActive(false);return;}
            for(int i=points.Length-1;i>=2;i--)points[i]=points[i-2];
            points[0]=grip.TransformPoint(Vector3.up*.19f);
            points[1]=grip.TransformPoint(Vector3.up*end);
            if(samples++==0)for(int i=2;i<points.Length;i++)points[i]=points[i%2];
            mesh.vertices=points;mesh.RecalculateBounds();
            glow.color=new Color(1,1,1,alpha);
            ribbon.SetActive(true);
        }
        public void Release(){Destroy(ribbon);Destroy(mesh);Destroy(glow);}
    }
    void PrepareTrails()
    {
        nearTrail=new BladePath(arms,Me,new Color(.6f,.88f,1));
        farTrail=new BladePath(model,Rival,new Color(1,.7f,.31f));
    }
    void SweepTrails(float t)
    {
        float opacity=trailStrength*Ease(.28f,.4f,t)*(1-Ease(.51f,.68f,t));
        nearTrail.Update(Striking(Me)?opacity:0);
        farTrail.Update(Striking(Rival)?opacity:0);
    }
    void ClearTrails()
    {
        nearTrail?.Release();farTrail?.Release();
        nearTrail=farTrail=null;
    }
}
