using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using System;

public partial class Game
{
    int selected, wins, slot, offset;
    int[] loadout;
    string screen, token;
    Hero model, arms;
    Catalog catalog;
    Transform Page(string id) => ui.Find(id);
    T Get<T>(string path) where T:Component => ui.Find(path).GetComponent<T>();
    void Say(string path,string value) => Get<Text>(path).text=value;
    void Bind(string path,Action action)
    {
        Get<Button>(path).onClick.AddListener(()=>{ PlayClip(buttonSound); action(); });
    }
    void Start()
    {
        Application.targetFrameRate=60;
        catalog=Data();
        wins=PlayerPrefs.GetInt("wins");
        token=PlayerPrefs.GetString("token","");
        server=PlayerPrefs.GetString("server",server);
        audioSource.mute=PlayerPrefs.GetInt("mute")==1;
        selected=Mathf.Clamp(PlayerPrefs.GetInt("hero"),0,heroes.Length-1);
        LoadGear();
        PrepareSounds();
        StyleCourt();
        Ignite();
        Bind("Intro/Continue",()=>Show("Lobby"));
        Bind("Lobby/Back",()=>Show("Intro"));
        Bind("Lobby/Settings",()=>Show("Settings"));
        Bind("Lobby/Save",()=>{Save(); Say("Lobby/Save/Caption","Kaydedildi");});
        Bind("Lobby/Play",()=>Show("Modes"));
        Bind("Lobby/Classes",()=>Show("Classes"));
        Bind("Lobby/Equipment",()=>Show("Gear"));
        foreach(string id in new[]{"Settings","Modes","Classes","Gear"})
            Bind(id+"/Back",()=>{ Save(); Show("Lobby"); });
        Bind("Settings/Apply",()=>{
            server=Get<InputField>("Settings/Server").text.Trim().TrimEnd('/');
            Save(); Show("Lobby");
        });
        Bind("Settings/Sound",()=>{audioSource.mute=!audioSource.mute; SoundLabel();});
        Bind("Modes/Pvp",()=>Show("Match"));
        Bind("Modes/Practice",Practice);
        Bind("Match/Join",Join);
        Bind("Match/Back",()=>{Leave(); Show("Modes");});
        Bind("Items/Back",()=>Show("Gear"));
        Bind("Items/Next",()=>{offset+=5; ListGear();});
        Bind("Items/Previous",()=>{offset-=5; ListGear();});
        for(int i=0;i<7;i++)
        {
            int index=i;
            Bind("Gear/Slot"+i,()=>{slot=index; offset=0; Show("Items");});
        }
        foreach(Move move in new[]{Move.Left,Move.Right,Move.Up,Move.Skill})
            {
            var trigger=Get<Button>("Fight/"+move).gameObject.AddComponent<UnityEngine.EventSystems.EventTrigger>();
            var down=new UnityEngine.EventSystems.EventTrigger.Entry { eventID=UnityEngine.EventSystems.EventTriggerType.PointerDown };
            down.callback.AddListener(e=>{
                if(((UnityEngine.EventSystems.PointerEventData)e).button==UnityEngine.EventSystems.PointerEventData.InputButton.Left)
                    Choose(move);
            });
            trigger.triggers.Add(down);
        }
        Bind("Fight/Leave",()=>{Leave(); End("Hükmen yenilgi");});
        Bind("Result/Home",()=>Show("Lobby"));
        MakeCards();
        Show("Intro");
    }
    void Save()
    {
        PlayerPrefs.SetInt("hero",selected);
        PlayerPrefs.SetInt("wins",wins);
        PlayerPrefs.SetString("server",server);
        PlayerPrefs.SetString("token",token);
        PlayerPrefs.SetInt("mute",audioSource.mute?1:0);
        for(int i=0;i<7;i++) PlayerPrefs.SetInt(selected+"."+i,loadout[i]);
        PlayerPrefs.Save();
    }
    void LoadGear()
    {
        loadout=new int[7];
        for(int i=0;i<7;i++)
        {
            int stored=PlayerPrefs.GetInt(selected+"."+i,-1);
            var options=Options(i).Where(k=>items[k].stats.wins<=wins).ToArray();
            loadout[i]=options.Contains(stored)?stored:options.First();
        }
    }
    int[] Options(int index) => Enumerable.Range(0,items.Length).Where(k=>{
        Entry e=items[k].stats;
        return e.slot==index && (e.owner<0||e.owner==selected);
    }).ToArray();
    void SoundLabel()=>Say("Settings/Sound/Caption",audioSource.mute?"Ses kapalı":"Ses açık");
    void Show(string id)
    {
        if(screen=="Fight"){HideBurst();ClearTrails();view.transform.localRotation=Quaternion.identity;}
        screen=id;
        foreach(Transform t in ui) t.gameObject.SetActive(t.name==id);
        if(model){model.gameObject.SetActive(false);Destroy(model.gameObject);}
        if(arms){arms.gameObject.SetActive(false);Destroy(arms.gameObject);}
        view.fieldOfView=49;
        bool full=id=="Gear" || id=="Fight";
        float ratio=Mathf.Max(1, .5625f/view.aspect);
        float distance=(id=="Gear"?3.9f:id=="Fight"?4.24f:id=="Intro"?1.49f:2.06f)*ratio;
        view.transform.position=new Vector3(0,full?.882f:1.57f,-distance);
        if(id=="Intro"||id=="Lobby"||id=="Gear")
        {
            model=Spawn(id=="Intro"?2:selected,id=="Intro"?null:loadout);
            model.transform.rotation=Quaternion.Euler(0,id=="Intro"?-22:9,0);
            Say("Lobby/HeroName",heroes[selected].title);
            Say("Lobby/Wins",wins+"   ZAFER");
            Say("Lobby/Save/Caption","Kaydet");
            Fighter f=catalog.Create(selected,loadout,wins);
            Say("Gear/Stats",f.maxHealth+" CAN     /     "+f.damage+" HASAR     /     ×"+f.critical+" KRİTİK");
        }
        if(id=="Settings"){ Get<InputField>("Settings/Server").text=server; SoundLabel(); }
        if(id=="Items") ListGear();
        if(id=="Classes") RefreshCards();
        if(id=="Match") MatchStatus("");
    }
    Hero Spawn(int index,int[] gear)
    {
        var actor=Instantiate(heroes[index]);
        for(int i=0;i<7;i++)
        {
            Gear piece=gear!=null?items[gear[i]]:items.First(g=>g.stats.slot==i && (g.stats.owner<0||g.stats.owner==index));
            Instantiate(piece,actor.mounts[i],false);
        }
        Ready(actor,0);
        return actor;
    }
    void MakeCards()
    {
        for(int i=0;i<heroes.Length;i++)
        {
            int n=i;
            var panel=Page("Classes");
            if(i>=4)
            {
                var clone=Instantiate(panel.Find("Card"+i%4),panel);
                clone.name="Card"+i;
            }
            string key="Classes/Card"+i;
            var image=Get<RawImage>(key+"/Portrait");
            if(heroes[i].portrait) image.texture=heroes[i].portrait.texture;
            else
            {
                var preview=Spawn(i,null);
                preview.transform.position=Vector3.right*(50+i*10);
                var cam=new GameObject("Portrait").AddComponent<Camera>();
                cam.CopyFrom(view);
                cam.transform.position=preview.transform.position+new Vector3(0,1.63f,-1.29f);
                cam.backgroundColor=new Color(.15f,.22f,.32f);
                cam.fieldOfView=44;
                cam.targetTexture=new RenderTexture(240,252,16);
                cam.Render();
                image.texture=cam.targetTexture;
                cam.enabled=false;
                Destroy(preview.gameObject);
            }
            Bind(key,()=>{
                if(wins<heroes[n].stats.wins) return;
                selected=n; LoadGear(); Save(); RefreshCards();
            });
        }
        if(heroes.Length>4)
        {
            var next=Instantiate(Get<Button>("Classes/Back"),Page("Classes"));
            next.name="Cycle";
            next.GetComponent<RectTransform>().anchoredPosition=new Vector2(225,-548);
            next.GetComponentInChildren<Text>().text="Sonraki";
            next.onClick=new Button.ButtonClickedEvent();
            next.onClick.AddListener(()=>{cardPage=(cardPage+1)%((heroes.Length+3)/4); RefreshCards();});
        }
    }
    int cardPage;
    void RefreshCards()
    {
        for(int i=0;i<heroes.Length;i++)
        {
            string path="Classes/Card"+i;
            Page(path).gameObject.SetActive(i/4==cardPage);
            var h=heroes[i];
            Say(path+"/Cost",h.stats.wins+" ZAFER"+(selected==i?"   /   SEÇİLİ":""));
            Say(path+"/Class",h.title);
            Get<Button>(path).interactable=wins>=h.stats.wins;
        }
        Say("Classes/Details",heroes[selected].skill+"   •   "+heroes[selected].description);
    }
    void ListGear()
    {
        var choices=Options(slot);
        var panel=Page("Items");
        var source=panel.Find("Item");
        for(int i=0;i<5;i++)
        {
            var row=i==0?source:panel.Find("Row"+i);
            if(!row) {row=Instantiate(source,panel); row.name="Row"+i;}
            row.gameObject.SetActive(offset+i<choices.Length);
            if(!row.gameObject.activeSelf) continue;
            row.GetComponent<RectTransform>().anchoredPosition=new Vector2(0,300-i*130);
            int key=choices[offset+i];
            var item=items[key];
            var b=row.GetComponent<Button>();
            b.interactable=item.stats.wins<=wins;
            b.onClick=new Button.ButtonClickedEvent();
            b.onClick.AddListener(()=>{loadout[slot]=key; Save(); Show("Gear");});
            row.Find("Caption").GetComponent<Text>().text=item.title+
                (loadout[slot]==key?"   /   Kuşanıldı":!b.interactable?"   /   "+item.stats.wins+" zafer":"");
            b.image.sprite=item.icon;
        }
        panel.Find("Next").gameObject.SetActive(offset+5<choices.Length);
        panel.Find("Previous").gameObject.SetActive(offset>0);
    }
}
