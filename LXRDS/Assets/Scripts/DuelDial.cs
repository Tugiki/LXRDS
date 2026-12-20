using UnityEngine;
using UnityEngine.UI;

// One UI mesh for the clock face, brass rim, seconds arc and pulse rays.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class DuelDial : Image
{
    float remaining, pulse;
    Color accent;
    static readonly Color Brass = new Color32(222, 170, 92, 255);
    static readonly Color Ink = new Color32(9, 16, 31, 255);

    public void Draw(float fraction, float beat, Color tint)
    {
        if(remaining==fraction && pulse==beat && accent==tint) return;
        remaining=fraction;
        pulse=beat;
        accent=tint;
        SetVerticesDirty();
    }
    static Vector2 Point(float degrees, float radius)
    {
        float angle=degrees*Mathf.Deg2Rad;
        return new Vector2(Mathf.Sin(angle), Mathf.Cos(angle))*radius;
    }
    static void Band(VertexHelper mesh,float start,float end,float inner,float outer,Color from,Color to,int steps)
    {
        int first=mesh.currentVertCount;
        for(int i=0;i<=steps;i++)
        {
            float angle=Mathf.Lerp(start,end,(float)i/steps);
            mesh.AddVert(Point(angle,inner),from,Vector2.one*.5f);
            mesh.AddVert(Point(angle,outer),to,Vector2.one*.5f);
            if(i==0) continue;
            int j=first+2*i;
            mesh.AddTriangle(j-2,j-1,j);
            mesh.AddTriangle(j,j-1,j+1);
        }
    }
    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        Color glow=accent;
        glow.a=.28f+.45f*pulse;
        Band(mesh,0,360,70,90+13*pulse,glow,Color.clear,80);
        Band(mesh,0,360,0,74,Ink,Ink,80);
        Band(mesh,0,360,71,73,Brass,Brass,80);
        Band(mesh,0,360,56,65,new Color32(46,59,78,255),Ink,80);
        Band(mesh,0,remaining*360,56,65,accent,Color.Lerp(accent,Color.white,.46f),80);
        Band(mesh,0,360,0,53,Color.Lerp(Ink,accent,.19f+pulse*.23f),Ink,64);
        for(int i=0;i<24;i++)
        {
            float angle=i*15;
            Band(mesh,angle-1,angle+1,66,i%6==0?77:70,Brass,Brass,1);
            if(pulse>.01f && i%2==0)
                Band(mesh,angle-1,angle+1,74,76+pulse*(i%6==0?30:15),glow,Color.clear,1);
        }
    }
}
