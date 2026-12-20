using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Linq;
using System.IO;

public static class Setup
{
    static Transform canvas, page;
    static Font font;
    static Game game;
    const string Ivory="FFF2D5", Amber="F7BD60", Ink="101A2C";
    static RectTransform Rect(string name, Transform parent,float x,float y,float w,float h)
    {
        var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(parent,false);
        r.sizeDelta=new Vector2(w,h); r.anchoredPosition=new Vector2(x,y);
        return r;
    }
    static Image Box(string name,Transform parent,float x,float y,float w,float h,string color)
    {
        var im=Rect(name,parent,x,y,w,h).gameObject.AddComponent<Image>();
        im.color=Forge.Tint(color);
        return im;
    }
    static Text Label(string id,string caption,float y,int size=34,float x=0,float w=660,float h=90,Transform parent=null,string color=Ivory)
    {
        var text=Rect(id,parent?parent:page,x,y,w,h).gameObject.AddComponent<Text>();
        text.font=font; text.fontSize=size; text.color=Forge.Tint(color);
        text.text=caption; text.alignment=TextAnchor.MiddleCenter;
        text.resizeTextForBestFit=true; text.resizeTextMinSize=13; text.resizeTextMaxSize=size;
        text.raycastTarget=false;
        return text;
    }
    static Button Btn(string key,string title,float x,float y,float w=500,float h=100,bool main=false,int size=34)
    {
        var plate=Box(key,page,x,y,w,h,main?Amber:"17273AF8");
        Box("Edge",plate.transform,0,-h/2+2,w,4,main?"AE6A29":"BD9353").raycastTarget=false;
        var button=plate.gameObject.AddComponent<Button>();
        button.targetGraphic=plate;
        Label("Caption",title,0,size,0,w-18,h-8,plate.transform,main?Ink:Ivory);
        return button;
    }
    static void Input(string key,string placeholder,float y,bool numeric)
    {
        var bg=Box(key,page,0,y,550,86,"080F1EFF");
        var input=bg.gameObject.AddComponent<InputField>();
        input.textComponent=Label("Value","",0,28,0,520,74,bg.transform);
        input.placeholder=Label("Hint",placeholder,0,25,0,520,74,bg.transform,"94ABBD");
        if(numeric) { input.characterLimit=5; input.contentType=InputField.ContentType.Pin; }
    }
    static void Page(string id,string title="",bool dim=true)
    {
        page=Rect(id,canvas,0,0,720,1280);
        if(dim) Box("Shade",page,0,0,2000,3000,"080E1CCC");
        else
        {
            Box("Top",page,0,600,2000,280,"081122DA");
            Box("Base",page,0,-620,2000,400,"081122DA");
        }
        if(title!="") Label("Heading",title,536,42,0,640,90,null,Amber);
        if(id!="Intro" && id!="Fight" && id!="Result") Btn("Back","<   Geri",-230,-548,190,76,false,27);
    }
    public static void Generate()
    {
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        game=Forge.Root("LXRDS").gameObject.AddComponent<Game>();
        game.audioSource=game.gameObject.AddComponent<AudioSource>();
        Forge.Make(game);
        game.view=Forge.Root("Main Camera").gameObject.AddComponent<Camera>();
        game.view.tag="MainCamera";
        game.view.gameObject.AddComponent<AudioListener>();
        game.view.clearFlags=CameraClearFlags.SolidColor;
        game.view.backgroundColor=Forge.Tint("627F9B");
        game.view.nearClipPlane=.03f;
        game.view.transform.position=new Vector3(0,1.3f,-3);
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight=Forge.Tint("95A4BA");
        RenderSettings.fog=true; RenderSettings.fogColor=Forge.Tint("687F96");
        RenderSettings.fogMode=FogMode.Linear; RenderSettings.fogStartDistance=4; RenderSettings.fogEndDistance=13;
        var sun=Forge.Root("Sun").gameObject.AddComponent<Light>();
        sun.type=LightType.Directional; sun.intensity=1.28f;
        sun.transform.rotation=Quaternion.Euler(36,38,0);
        sun.shadows=LightShadows.Soft;
        var ui=Forge.Root("Interface").gameObject.AddComponent<Canvas>();
        canvas=game.ui=ui.transform;
        ui.renderMode=RenderMode.ScreenSpaceOverlay;
        var scale=ui.gameObject.AddComponent<CanvasScaler>();
        scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scale.referenceResolution=new Vector2(720,1280);
        scale.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
        ui.gameObject.AddComponent<GraphicRaycaster>();
        Forge.Root("Event System").gameObject.AddComponent<EventSystem>().gameObject.AddComponent<StandaloneInputModule>();
        font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        Page("Intro","",false);
        Label("Logo","L X R D S",532,94,0,700,135,null,Amber).fontStyle=FontStyle.Bold;
        Btn("Continue","PRESS TO CONTINUE",0,-508,565,100);
        Page("Lobby","",false);
        Label("Wins","",537,29,-188,300,65,null,Amber);
        Btn("Settings","Ayarlar",215,540,210,72,false,28);
        Btn("Equipment","Ekipmanlar",-161,389,300,88);
        Btn("Classes","Sınıflar",161,389,300,88);
        Label("HeroName","",-309,47).gameObject.AddComponent<Shadow>();
        Btn("Play","O Y N A",0,-435,532,112,true,42);
        Btn("Save","Kaydet",220,-548,202,76,false,27);
        Page("Settings","AYARLAR");
        Label("ServerTitle","PvP sunucu adresi",255);
        Input("Server","http://192.168.1.10:5080",155,false);
        Btn("Sound","Ses",0,-10);
        Btn("Apply","Kaydet",0,-160,500,100,true);
        Page("Modes","OYUN MODU");
        Btn("Pvp","P V P",0,175,520,182,true,50);
        Btn("Story","Story   /   Yakında",0,-35,520,158).interactable=false;
        Btn("Practice","Antrenman",0,-236);
        Page("Match","P V P");
        Btn("Join","MATCHMAKE",0,143,550,210,true,47);
        Input("Code","5 haneli oda kodu  •  İsteğe bağlı",-52,true);
        Label("Status","",-209,28);
        Page("Classes","SINIFLAR");
        for(int i=0;i<4;i++)
        {
            var card=Btn("Card"+i,"",i%2==0?-163:163,i<2?230:-148,304,346);
            var pic=Rect("Portrait",card.transform,0,13,185,194).gameObject.AddComponent<RawImage>();
            pic.raycastTarget=false;
            Label("Cost","",139,24,0,290,48,card.transform,Amber);
            Label("Class","",-125,30,0,290,62,card.transform);
        }
        Label("Details","",-407,26);
        Page("Gear","EKİPMANLAR",false);
        string[] slots={"Silah","İkinci el","Kask","Zırh","Eldiven","Pantolon","Bot"};
        for(int i=0;i<7;i++)
        {
            bool left=i<2||i==6;
            int[] ys={185,-33,295,148,0,-163,-307};
            Btn("Slot"+i,left?slots[i]+"  >":"<  "+slots[i],left?-259:259,ys[i],186,85,false,25);
        }
        Label("Stats","",-465,28);
        Page("Items","KUŞAN");
        Btn("Item","",0,300,540,100);
        Btn("Previous","<",-130,-410,140,74);
        Btn("Next",">",130,-410,140,74);
        Page("Fight","",false);
        Label("Health","",555,31);
        Label("Clock","",423,85,0,660,128,null,Amber).gameObject.AddComponent<Shadow>();
        Label("Round","",326,25);
        Btn("Left","<",-231,-460,177,141,false,70);
        Btn("Right",">",231,-460,177,141,false,70);
        Btn("Up","^",0,-285,185,115,false,78);
        Btn("Skill","",0,-460,242,141,true,31);
        Btn("Leave","Çık",-269,424,124,68,false,25);
        Page("Result","L X R D S");
        Label("Outcome","",90,64);
        Btn("Home","Lobi",0,-148,450,108,true);
        foreach(Transform child in canvas) child.gameObject.SetActive(child.name=="Intro");
        PlayerSettings.companyName="Lxrds";
        PlayerSettings.productName="LXRDS";
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
        PlayerSettings.insecureHttpOption=InsecureHttpOption.DevelopmentOnly;
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android,"com.lxrds.duel");
        PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
        EditorSceneManager.SaveScene(scene,"Assets/LXRDS.unity");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/LXRDS.unity",true)};
        Export();
        AssetDatabase.SaveAssets();
    }
    [MenuItem("LXRDS/Export catalog")]
    public static void Export()
    {
        game=Object.FindAnyObjectByType<Game>();
        File.WriteAllText("../Server/catalog.json",JsonUtility.ToJson(game.Data(),true));
    }
    public static void Android()
    {
        var report=BuildPipeline.BuildPlayer(new[]{"Assets/LXRDS.unity"},"../LXRDS.apk",BuildTarget.Android,BuildOptions.Development);
        if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded) throw new System.Exception("Android build failed");
    }
}
