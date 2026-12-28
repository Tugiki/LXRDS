using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class HudStyle
{
    public Color player=new Color32(52,228,194,255);
    public Color enemy=new Color32(255,99,79,255);
    public Color countdown=new Color32(255,200,84,255);
    public Color urgent=new Color32(255,98,51,255);
    public Color go=new Color32(112,255,204,255);
    public string playerLabel="SEN", goLabel="GO", clashLabel="CLASH";
    [Range(0,.4f)] public float punch=.24f;
    [Range(0,1)] public float tickVolume=.28f;
    public AudioClip tick, finalTick, release;
}

public partial class Game
{
    public HudStyle hud=new HudStyle();
    HealthBar myBar, rivalBar;
    Text clockFace, roundText;
    DuelDial dial;
    int lastBeat;
    float beatStart, fraction;

    static RectTransform HudRect(Transform parent,string name,float x,float y,float w,float h)
    {
        var rect=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent,false);
        rect.anchoredPosition=new Vector2(x,y);
        rect.sizeDelta=new Vector2(w,h);
        return rect;
    }
    static Image Plate(Transform parent,string name,float x,float y,float width,float height,Color color)
    {
        var im=HudRect(parent,name,x,y,width,height).gameObject.AddComponent<Image>();
        im.raycastTarget=false;
        im.color=color;
        return im;
    }
    static Text HudText(Transform parent,Font font,string id,float x,float y,float width,int size)
    {
        var text=HudRect(parent,id,x,y,width,54).gameObject.AddComponent<Text>();
        text.raycastTarget=false;
        text.alignment=TextAnchor.MiddleCenter;
        text.font=font;
        text.fontStyle=FontStyle.Bold;
        text.resizeTextForBestFit=true;
        text.resizeTextMinSize=14;
        text.resizeTextMaxSize=text.fontSize=size;
        return text;
    }

    sealed class HealthBar
    {
        readonly Text label, value, delta;
        readonly Image trail, fill, shine;
        readonly RectTransform[] ticks=new RectTransform[19];
        readonly Color accent;
        readonly int sign;
        const float Width=238;
        int current, maximum;
        float changedAt, startWidth, target;
        public HealthBar(Transform parent,Font font,Color tint,int direction)
        {
            accent=tint;
            sign=direction;
            var root=HudRect(parent,sign<0?"Player":"Opponent",sign*212,0,256,100);
            label=HudText(root,font,"Name",sign*57,22,126,25);
            label.color=accent;
            value=HudText(root,font,"HP",-sign*65,22,113,34);
            value.color=Color.white;
            Plate(root,"Bezel",0,-20,246,39,new Color32(153,132,95,255));
            Plate(root,"Track",0,-20,244,37,new Color32(19,26,43,255));
            trail=Strip(root,"Lost HP",Color.white,30,-20);
            fill=Strip(root,"Remaining HP",accent,30,-20);
            shine=Strip(root,"Highlight",new Color(1,1,1,.32f),6,-8);
            for(int i=0;i<ticks.Length;i++)
                ticks[i]=Plate(root,"Division",0,-20,2,30,new Color32(8,17,32,155)).rectTransform;
            delta=HudText(root,font,"Change",-sign*75,-64,82,31);
            delta.gameObject.AddComponent<Outline>().effectColor=new Color(0,0,0,.9f);
        }
        Image Strip(Transform root,string id,Color color,float height,float y)
        {
            var image=Plate(root,id,sign*Width/2,y,Width,height,color);
            image.rectTransform.pivot=new Vector2(sign<0?0:1,.5f);
            return image;
        }
        static void Resize(Image image,float width)
        {
            image.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,width);
        }
        public void Reset(Fighter fighter,string name)
        {
            label.text=name;
            maximum=Mathf.Max(1,fighter.maxHealth);
            int divisions=maximum<=20?maximum:10;
            for(int i=0;i<ticks.Length;i++)
            {
                ticks[i].gameObject.SetActive(i+1<divisions);
                ticks[i].anchoredPosition=new Vector2(Width*((i+1f)/divisions-.5f),-20);
            }
            current=-1;
            Sync(fighter.health);
        }
        public void Sync(int hp)
        {
            if(current==hp) return;
            int diff=hp-current;
            bool initial=current<0;
            current=hp;
            value.text=hp+" / "+maximum;
            target=Width*Mathf.Clamp01((float)hp/maximum);
            startWidth=initial?target:fill.rectTransform.rect.width;
            changedAt=initial?-10:Time.unscaledTime;
            delta.text=initial?"":diff>0?"+"+diff:diff.ToString();
            delta.color=diff>0?new Color(.4f,1,.65f):new Color(1,.8f,.58f);
            Tick(Time.unscaledTime);
        }
        public void Tick(float now)
        {
            float age=now-changedAt;
            float width=Mathf.Lerp(startWidth,target,Ease(0,.16f,age));
            Resize(fill,width);
            Resize(shine,width);
            Resize(trail,Mathf.Lerp(Mathf.Max(target,startWidth),target,Ease(.18f,.59f,age)));
            float flash=1-Ease(0,.25f,age);
            bool low=current>0 && current*4<=maximum;
            float warning=low?.16f+.14f*Mathf.Sin(now*7):0;
            fill.color=Color.Lerp(accent,Color.white,flash+warning);
            value.color=low?new Color(1,.56f,.36f):Color.white;
            value.transform.localScale=Vector3.one*(1+.14f*flash+warning*.15f);
            delta.rectTransform.anchoredPosition=new Vector2(-sign*75,-60-29*Ease(0,.65f,age));
            Color color=delta.color;
            color.a=1-Ease(.36f,.65f,age);
            delta.color=color;
        }
    }

    void InitHud()
    {
        if(!dial)
        {
            var health=Get<Text>("Fight/Health");
            health.enabled=false;
            health.rectTransform.anchoredPosition=new Vector2(0,522);
            myBar=new HealthBar(health.transform,health.font,hud.player,-1);
            rivalBar=new HealthBar(health.transform,health.font,hud.enemy,1);
            clockFace=Get<Text>("Fight/Clock");
            var parent=clockFace.transform.parent;
            var frame=HudRect(parent,"Countdown dial",0,522,150,150);
            frame.SetSiblingIndex(clockFace.transform.GetSiblingIndex());
            dial=frame.gameObject.AddComponent<DuelDial>();
            dial.raycastTarget=false;
            clockFace.rectTransform.anchoredPosition=frame.anchoredPosition+Vector2.up*2;
            clockFace.rectTransform.sizeDelta=new Vector2(86,110);
            clockFace.fontStyle=FontStyle.Bold;
            clockFace.resizeTextMaxSize=84;
            roundText=Get<Text>("Fight/Round");
            var badge=Plate(parent,"Round plate",0,408,238,50,new Color32(9,17,31,239));
            badge.transform.SetSiblingIndex(roundText.transform.GetSiblingIndex());
            roundText.rectTransform.anchoredPosition=badge.rectTransform.anchoredPosition;
            roundText.rectTransform.sizeDelta=new Vector2(224,44);
            roundText.fontStyle=FontStyle.Bold;
            roundText.color=new Color32(255,223,165,255);
            if(!hud.tick) hud.tick=Tone(520,.09f);
            if(!hud.finalTick) hud.finalTick=Tone(780,.11f);
            if(!hud.release) hud.release=Tone(1040,.17f);
        }
        myBar.Reset(Me,hud.playerLabel);
        rivalBar.Reset(Rival,heroes[Rival.hero].title);
        lastBeat=-1;
        fraction=1;
    }

    void TickHud(float now,float left)
    {
        myBar.Tick(now);
        rivalBar.Tick(now);
        bool resolving=now<reveal || left<=0;
        float countdownLeft=left-Duel.ClashSeconds;
        int beat=resolving?-2:countdownLeft<=0?0:Mathf.Clamp(Mathf.CeilToInt(countdownLeft),1,2);
        // Network updates may move the deadline by a few milliseconds.
        if(lastBeat==1 && beat==2) beat=1;
        bool clash=beat==0;
        if(beat!=lastBeat)
        {
            lastBeat=beat;
            beatStart=now;
            fraction=1;
            clockFace.text=resolving?(duel.clash?"×":"–"):clash?"!":beat.ToString();
            RefreshFight();
            if(clash) roundText.text=hud.clashLabel;
            if(!resolving) audioSource.PlayOneShot(beat==2?hud.tick:beat==1?hud.finalTick:hud.release,hud.tickVolume);
        }
        if(clash)
        {
            roundText.text=hud.clashLabel;
            roundText.color=hud.go;
        }
        else roundText.color=new Color32(255,223,165,255);
        float age=now-beatStart;
        float pulse=1-Ease(0,.32f,age);
        float scale=1+hud.punch*(pulse-.22f*Mathf.Sin(Mathf.PI*Ease(.1f,.36f,age)));
        clockFace.transform.localScale=Vector3.one*scale;
        Color tint=clash?hud.go:resolving?hud.countdown:beat==1?hud.urgent:hud.countdown;
        clockFace.color=Color.Lerp(tint,Color.white,.32f+pulse*.68f);
        fraction=resolving?0:Mathf.Min(fraction,Mathf.Clamp01(clash?left/Duel.ClashSeconds:countdownLeft*1000/duel.duration));
        roundText.transform.localScale=Vector3.one*(clash?1.32f+pulse*.18f:1);
        dial.Draw(fraction,pulse,tint);
    }
}
