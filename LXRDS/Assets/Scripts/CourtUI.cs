using UnityEngine;
using UnityEngine.UI;
public partial class Game
{
    [Header("Injury feedback")]
    [Range(.2f,1)] public float redScreen=.9f;
    [Range(0,1)] public float shake=.55f;
    Texture2D wound;
    Text personalDamage, enemyDamage;
    void ApplyVignette()
    {
        var rt=hitOverlay.rectTransform;
        rt.anchorMin=rt.anchorMax=new Vector2(.5f,.5f);
        rt.sizeDelta=new Vector2(720,1600);
        wound=new Texture2D(192,320,TextureFormat.RGBA32,false);
        for(int y=0;y<320;y++)for(int x=0;x<192;x++)
        {
            float u=x/191f,v=y/319f;
            float border=Mathf.Max(Mathf.Abs(2*u-1),Mathf.Abs(2*v-1));
            float ring=Mathf.Pow(border,3.9f);
            float noise=Mathf.PerlinNoise(x*.071f,y*.056f);
            wound.SetPixel(x,y,new Color(.92f,.008f,.021f,.14f+ring*(.44f+.7f*noise)));
        }
        wound.Apply();hitOverlay.sprite=Sprite.Create(wound,new Rect(0,0,192,320),Vector2.one*.5f);
        var font=Get<Text>("Fight/Health").font;
        personalDamage=HudText(Page("Fight"),font,"Player hit",0,-174,540,39);
        enemyDamage=HudText(Page("Fight"),font,"Enemy hit",0,128,459,41);
        foreach(var label in new[]{personalDamage,enemyDamage})
        {
            var line=label.gameObject.AddComponent<Outline>();
            line.effectDistance=new Vector2(2,-2);line.effectColor=new Color(.13f,.004f,.013f,1);
        }
    }
    void ShowImpact(float age,float now)
    {
        float alpha=age<0?0:1-Ease(.115f,.636f,age);
        float mine=Me.damageTaken>0?alpha:0;
        float theirs=Rival.damageTaken>0?alpha:0;
        hitOverlay.rectTransform.sizeDelta=((RectTransform)ui).rect.size;
        hitOverlay.color=new Color(1,1,1,mine*redScreen);
        view.transform.localRotation=Quaternion.Euler(mine*shake*(2.7f+1.5f*Mathf.Sin(45*age)),0,mine*shake*Mathf.Sin(age*36)*2);
        personalDamage.enabled=mine>0;
        enemyDamage.enabled=theirs>0;
        if(mine>0)
        {
            personalDamage.text="SEN   -"+Me.damageTaken;
            personalDamage.color=new Color(1,.65f,.58f,mine);
            personalDamage.rectTransform.anchoredPosition=new Vector2(0,-133-40*age);
        }
        if(theirs>0)
        {
            enemyDamage.text="RAKİP   -"+Rival.damageTaken;
            enemyDamage.color=new Color(1,.88f,.68f,theirs);
            enemyDamage.rectTransform.anchoredPosition=new Vector2(Me.last==Move.Left?-145:145,100+111*age);
        }
    }
    void StyleCourt()
    {
        var plate=new Texture2D(128,96,TextureFormat.RGBA32,false);
        for(int x=0;x<128;x++)for(int y=0;y<96;y++)
        {
            int u=Mathf.Min(x,127-x),v=Mathf.Min(y,95-y);
            float distance=Mathf.Min(u,v,(u+v-14)*.707f);
            float tone=.66f+.27f*y/96f+.059f*Mathf.Sin(.1f*y);
            Color c=distance<0?Color.clear:distance<2?new Color(.045f,.032f,.02f):
                distance<4?new Color(1,.81f,.51f):distance<7?new Color(.09f,.06f,.04f):
                distance<8?new Color(.77f,.56f,.28f):new Color(tone,tone,tone);
            if(u+v>18 && u+v<22 && u<18 && v<18)c=new Color(1,.88f,.57f);
            plate.SetPixel(x,y,c);
        }
        plate.Apply();
        var sprite=Sprite.Create(plate,new Rect(0,0,128,96),Vector2.one*.5f,100,0,SpriteMeshType.FullRect,new Vector4(22,22,22,22));
        foreach(var b in ui.GetComponentsInChildren<Button>(true))
        {
            b.image.sprite=sprite;b.image.type=Image.Type.Sliced;
            b.transform.Find("Edge").gameObject.SetActive(false);
            var text=b.transform.Find("Caption").GetComponent<Text>();
            text.rectTransform.sizeDelta-=new Vector2(17,6);
        }
        var logo=Get<Text>("Intro/Logo");
        var outline=logo.gameObject.AddComponent<Outline>();
        outline.effectColor=new Color(.12f,.06f,.018f);
        outline.effectDistance=new Vector2(3,-3);
        Get<Text>("Lobby/HeroName").gameObject.AddComponent<Outline>();
        Say("Fight/Left/Caption","←");Say("Fight/Right/Caption","→");
    }
}
