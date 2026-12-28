using UnityEngine;
public partial class Game
{
    readonly Transform[] embers=new Transform[42];
    void Ignite()
    {
        var texture=new Texture2D(96,96,TextureFormat.RGBA32,false);
        for(int y=0;y<96;y++) for(int x=0;x<96;x++)
        {
            float r=Vector2.Distance(new Vector2(47.5f,47.5f),new Vector2(x,y))/48;
            texture.SetPixel(x,y,new Color(1,.35f+.39f*Mathf.Exp(-r*9),.094f,Mathf.Pow(Mathf.Max(0,1-r),3)));
        }
        texture.Apply();
        var halo=Sprite.Create(texture,new Rect(0,0,96,96),Vector2.one*.5f,96);
        for(int i=0;i<embers.Length;i++)
        {
            var glow=new GameObject("Torch light").AddComponent<SpriteRenderer>();
            glow.sprite=halo;
            embers[i]=glow.transform;
            embers[i].SetParent(transform);
        }
        LightBraziers(0);
    }
    void LightBraziers(float t)
    {
        for(int i=0;i<embers.Length;i++)
        {
            int sign=i%2==0?-1:1;
            float phase=Mathf.Repeat(i*.631f+t*(.59f+.09f*(i%5)),1);
            bool baseLight=i<2;
            float size=baseLight?1.44f+.1f*Mathf.Sin(12*t+i):.058f*Mathf.Sin(phase*Mathf.PI);
            float drift=baseLight?0:Mathf.Sin(2*t+i*17)*(.12f+.23f*phase);
            embers[i].position=new Vector3(1.12f*sign+drift,1.425f+(baseLight?.02f:phase*.91f),1.25f);
            embers[i].localScale=new Vector3(size,size*(baseLight?1.31f:1.88f),1);
        }
    }
}
