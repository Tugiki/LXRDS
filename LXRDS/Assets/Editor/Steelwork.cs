using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using System.Linq;
using static UnityEngine.Mathf;

// Each rigid part is a single mesh. Profiles run from bottom to top in metres.
public static partial class Steelwork
{
    const string Folder="Assets/Foundry/";
    const int Steel=0x465569, Rim=0x9EAFBE, Gold=0xC1883F, Bronze=0x81502C, Iron=0x232A39;
    const int Cloth=0x181A24, Shadow=0x070910, Leather=0x45281D, Ruby=0xAD1E32;
    static Material mat;
    static Game game;
    static Transform Group(Transform parent,string name,float x=0,float y=0,float z=0)
    {
        var t=new GameObject(name).transform;
        t.SetParent(parent,false);
        t.localPosition=new Vector3(x,y,z);
        return t;
    }
    static Color32 Pigment(int c,float m)=>new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,(byte)(m*255));
    sealed class Shape
    {
        readonly List<Vector3> v=new List<Vector3>();
        readonly List<int> indices=new List<int>();
        readonly List<Color32> colors=new List<Color32>();
        readonly List<Vector2> uv=new List<Vector2>();
        public void Ring(int c,float x,float y,float z,float w,float h,float d,float m=.72f,float angle=0,int count=24)
        {
            Loft(c,x,y,z,m,angle,count,-h/2,w*.82f,d*.82f,0,-h*.36f,w,d,0,h*.36f,w,d,0,h/2,w*.82f,d*.82f,0);
        }
        public void Loft(int c,float x,float y,float z,float m,float angle,int count,params float[] rows)
        {
            var rotation=Quaternion.Euler(0,0,angle);
            int start=v.Count;
            for(int j=0;j<rows.Length;j+=4)
            {
                for(int i=0;i<count;i++)
                {
                    float a=i*2*PI/count;
                    var p=rotation*new Vector3(Sin(a)*rows[j+1],rows[j],-Cos(a)*rows[j+2]+rows[j+3])+new Vector3(x,y,z);
                    v.Add(p);uv.Add(new Vector2(p.x+p.z*.71f,p.y+p.z*.48f)*1.95f);
                    colors.Add(Pigment(c,m));
                    int k=start+(j/4)*count+i,b=start+(j/4)*count+(i+1)%count;
                    if(j>0)indices.AddRange(new[]{k-count,k,b,b,b-count,k-count});
                }
            }
            int top=v.Count-count;
            for(int i=1;i<count-1;i++)
                indices.AddRange(new[]{start,start+i,start+i+1,top,top+i+1,top+i});
        }
        public void Bar(int c,float x,float y,float z,float w,float h,float d,float angle=0,float m=.64f)
        {
            var q=Quaternion.Euler(0,0,angle);
            for(int face=0;face<6;face++)
            {
                int k=v.Count;
                for(int j=0;j<4;j++)
                {
                    Vector3 p=Vector3.zero;
                    p[face%3]=face<3?1:-1;
                    p[(face+1)%3]=(j==1||j==2)?1:-1;
                    p[(face+2)%3]=j>=2?1:-1;
                    p=q*Vector3.Scale(p,new Vector3(w,h,d))*.5f+new Vector3(x,y,z);
                    v.Add(p);colors.Add(Pigment(c,m));uv.Add(new Vector2(p.x+p.z*.81f,p.y+p.z*.57f)*1.3f);
                }
                indices.AddRange(face<3?new[]{k,k+1,k+2,k,k+2,k+3}:new[]{k,k+2,k+1,k,k+3,k+2});
            }
        }
        public void Stud(int c,float x,float y,float z,float r)
        {
            Ring(c,x,y,z,r,r*1.8f,r,.83f,0,8);
        }
        public void Bake(Transform target,string name)
        {
            if(v.Count==0)return;
            string path=Folder+name+".asset";
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(!mesh){mesh=new Mesh{name=name};AssetDatabase.CreateAsset(mesh,path);}
            mesh.Clear();mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(v);mesh.SetTriangles(indices,0);mesh.SetUVs(0,uv);mesh.SetColors(colors);
            mesh.RecalculateNormals();mesh.RecalculateBounds(); EditorUtility.SetDirty(mesh);
            var part=Group(target,name);
            part.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            part.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;
        }
    }
    static void Refit(string path)
    {
        var obj=PrefabUtility.LoadPrefabContents(path);
        var root=obj.transform;
        while(root.childCount>0) Object.DestroyImmediate(root.GetChild(0).gameObject);
        root.localScale=Vector3.one;
        var hero=obj.GetComponent<Hero>();
        if(hero) Body(hero); else Equipment(obj.GetComponent<Gear>());
        PrefabUtility.SaveAsPrefabAsset(obj,path);
        PrefabUtility.UnloadPrefabContents(obj);
    }
    public static void Upgrade()
    {
        var scene=EditorSceneManager.OpenScene("Assets/LXRDS.unity");
        game=Object.FindAnyObjectByType<Game>();
        mat=AssetDatabase.LoadAssetAtPath<Material>(Folder+"Tempered.mat");
        if(!mat){mat=new Material(Shader.Find("LXRDS/Tempered"));AssetDatabase.CreateAsset(mat,Folder+"Tempered.mat");}
        var grain=AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"Grain.asset");
        if(!grain)
        {
            grain=new Texture2D(256,256,TextureFormat.RGBA32,true);
            Random.InitState(38);
            for(int i=0;i<256;i++)for(int j=0;j<256;j++)
            {
                float f=PerlinNoise(i*.06f,j*.06f);
                grain.SetPixel(i,j,new Color(f*.58f+Random.value*.42f,PerlinNoise(i*.015f,j*.8f),0));
            }
            grain.Apply();AssetDatabase.CreateAsset(grain,Folder+"Grain.asset");
        }
        mat.SetTexture("_Grain",grain);EditorUtility.SetDirty(mat);
        var paths=game.heroes.Select(h=>AssetDatabase.GetAssetPath(h)).Concat(game.items.Select(g=>AssetDatabase.GetAssetPath(g))).ToArray();
        foreach(var path in paths)Refit(path);
        Arena();
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
    }
}

