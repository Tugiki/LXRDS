using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Linq;

public static class Forge
{
    const string Steel="7891A5", Light="C1D2D9", Dark="182338", Gold="E7AE54", Black="090E19";
    static Dictionary<string,Material> materials = new Dictionary<string,Material>();
    public static Color Tint(string hex)
    {
        ColorUtility.TryParseHtmlString("#"+hex, out Color c);
        return c;
    }
    public static Transform Root(string name, Transform parent=null,float x=0,float y=0,float z=0)
    {
        var t=new GameObject(name).transform;
        t.SetParent(parent,false);
        t.localPosition=new Vector3(x,y,z);
        return t;
    }
    static Transform Part(Transform parent,string color,float x,float y,float z,float w,float h,float depth,float angle=0,bool round=false)
    {
        var obj=GameObject.CreatePrimitive(round ? PrimitiveType.Cylinder : PrimitiveType.Cube);
        Object.DestroyImmediate(obj.GetComponent<Collider>());
        obj.name="Plate "+color;
        var t=obj.transform;
        t.SetParent(parent,false);
        t.localPosition=new Vector3(x,y,z);
        t.localScale=new Vector3(w,round?h/2:h,depth);
        t.localRotation=Quaternion.Euler(0,0,angle);
        if (!materials.TryGetValue(color,out var mat))
        {
            mat=new Material(Shader.Find("Standard")) {color=Tint(color)};
            mat.SetFloat("_Glossiness",.22f);
            AssetDatabase.CreateAsset(mat,"Assets/Kit/"+color+".mat");
            materials[color]=mat;
        }
        obj.GetComponent<Renderer>().sharedMaterial=mat;
        return t;
    }
    static T Save<T>(T component) where T:Component
    {
        var asset=PrefabUtility.SaveAsPrefabAsset(component.gameObject,"Assets/Kit/"+component.name+".prefab");
        Object.DestroyImmediate(component.gameObject);
        return asset.GetComponent<T>();
    }
    public static void Make(Game game)
    {
        materials.Clear();
        AssetDatabase.CreateFolder("Assets","Kit");
        var items=new List<Gear>();
        string[] names={"Warrior","Rogue","Knight","Cleric"};
        string[] colors={"B72D36","6741A7","20688B","E7DBBE"};
        string[] skills={"Parry","Dodge","Shield Bash","Heal"};
        string[] descriptions={"Üst saldırıyı savuştur ve 3 kat hasarla karşılık ver.","Kaçın. Başarıdan sonraki tur kritik vur.","Saldırıyı engelle ve kalkanla vur.","3 can yenile."};
        game.heroes=new Hero[4];
        for(int i=0;i<4;i++)
        {
            var root=Root(names[i]);
            root.localScale=new Vector3(.89f,1f,.95f);
            var hero=root.gameObject.AddComponent<Hero>();
            hero.title=names[i]; hero.skill=skills[i]; hero.description=descriptions[i];
            hero.stats=new Entry {health=10,damage=1,critical=2,wins=i,ability=(Ability)i};
            hero.cloth=Tint(colors[i]);
            var body=hero.body=Root("Torso",root,0,1,0);
            Part(body,colors[i],0,.07f,.18f,.62f,1.12f,.08f);
            Part(body,Dark,0,.13f,0,.46f,.59f,.28f);
            Part(body,Black,0,.72f,0,.31f,.38f,.31f);
            for(int s=-1;s<=1;s+=2)
            {
                Part(root,Dark,s*.157f,.48f,0,.225f,.88f,.25f,s*4);
                var arm=Root(s<0?"Main arm":"Off arm",body,s*.39f,.32f);
                if(s<0) hero.rightArm=arm; else hero.leftArm=arm;
                Part(arm,colors[i],0,-.14f,0,.19f,.37f,.24f);
                Part(arm,Steel,0,-.32f,-.14f,.2f,.19f,.37f);
                Part(arm,Dark,0,-.32f,-.35f,.18f,.2f,.19f);
                Part(arm,Gold,0,-.32f,-.22f,.21f,.2f,.045f);
            }
            hero.mounts=new[]{Root("Weapon",hero.rightArm,0,-.32f,-.36f),Root("Offhand",hero.leftArm,0,-.32f,-.36f),
                Root("Head",body,0,.72f),Root("Chest",body),Root("Gloves",body),Root("Legs",root),Root("Feet",root)};
            if(i==0||i==3)
            {
                hero.rightArm.localRotation=Quaternion.Euler(12,-37,0);
                hero.leftArm.localRotation=Quaternion.Euler(-15,40,0);
                hero.mounts[0].rotation=Quaternion.Euler(-12,0,23);
            }
            else hero.mounts[0].localRotation=Quaternion.Euler(-15,0,25);
            game.heroes[i]=Save(hero);
            for(int j=0;j<2;j++)
            {
                var weapon=Root(names[i]+" "+(j==0?new[]{"Greatsword","Dagger","Sword","Hammer"}[i]:"Axe"));
                Part(weapon,Dark,0,.05f,0,.065f,.7f,.065f);
                Part(weapon,Gold,0,-.29f,0,.1f,.1f,.1f,45);
                if(j==1 || i==3)
                {
                    Part(weapon,Steel,0,.49f,0,.075f,.6f,.075f);
                    Part(weapon,Light,j*.12f,.73f,0,.4f,.26f,.22f,j*18);
                    Part(weapon,Gold,0,.73f,0,.11f,.32f,.24f);
                }
                else
                {
                    float len=i==1?.46f:i==0?1.16f:.83f;
                    Part(weapon,Gold,0,.18f,0,.42f,.06f,.11f);
                    Part(weapon,Light,0,.18f+len/2,0,.118f,len,.05f);
                    Part(weapon,Steel,.025f,.18f+len/2,0,.055f,len,.056f);
                    Part(weapon,Light,0,.18f+len,0,.083f,.083f,.05f,45);
                }
                items.Add(Item(weapon,0,i,j));
            }
            var off=Root(names[i]+" Support");
            if(i==2)
            {
                Part(off,Gold,0,.09f,-.13f,.68f,.68f,.09f,45);
                Part(off,Dark,0,.09f,-.19f,.59f,.59f,.06f,45);
                Part(off,Gold,0,.09f,-.24f,.12f,.32f,.04f);
                Part(off,Gold,0,.14f,-.24f,.32f,.08f,.04f);
            }
            items.Add(Item(off,1,i,0));
        }
        for(int j=0;j<2;j++)
        {
            string metal=j==0?Steel:"895735", trim=j==0?Light:Gold;
            string prefix=j==0?"Steel ":"Sun ";
            var head=Root(prefix+"Helm");
            Part(head,metal,0,.111f,0,.407f,.23f,.41f,0,true);
            Part(head,metal,0,-.102f,0,.39f,.16f,.39f,0,true);
            Part(head,trim,0,.026f,0,.43f,.045f,.43f,0,true);
            Part(head,Gold,0,-.048f,-.211f,.044f,.18f,.043f);
            for(int s=-1;s<=1;s+=2)
            {
                Part(head,"FFBA44",s*.079f,-.015f,-.163f,.083f,.017f,.02f,s*8);
                Part(head,Dark,s*.074f,-.101f,-.18f,.022f,.09f,.026f);
            }
            Part(head,j==0?"B72D36":Gold,0,.267f,.025f,.066f,.106f,.33f);
            items.Add(Item(head,2,-1,j));
            var chest=Root(prefix+"Cuirass");
            var gloves=Root(prefix+"Bracers");
            var legs=Root(prefix+"Legs");
            var boots=Root(prefix+"Boots");
            Part(chest,metal,0,.22f,0,.57f,.36f,.36f);
            Part(chest,Dark,0,-.07f,0,.54f,.119f,.36f);
            Part(chest,Gold,0,-.07f,-.19f,.13f,.1f,.04f);
            Part(chest,Gold,0,.23f,-.212f,.14f,.14f,.04f,45);
            for(int s=-1;s<=1;s+=2)
            {
                Part(chest,trim,s*.15f,.25f,-.19f,.31f,.08f,.045f,s*25);
                Part(gloves,metal,s*.4f,.37f,0,.29f,.22f,.41f,-s*16);
                Part(gloves,Gold,s*.41f,.29f,0,.31f,.043f,.42f,-s*16);
                Part(legs,metal,s*.14f,.701f,0,.25f,.305f,.3f,s*5);
                Part(boots,metal,s*.18f,.234f,0,.24f,.37f,.29f);
                Part(boots,Dark,s*.18f,.09f,-.056f,.26f,.18f,.42f);
                Part(boots,trim,s*.17f,.43f,-.106f,.19f,.19f,.12f,45);
            }
            items.Add(Item(chest,3,-1,j)); items.Add(Item(gloves,4,-1,j));
            items.Add(Item(legs,5,-1,j)); items.Add(Item(boots,6,-1,j));
        }
        game.items=items.ToArray();
        Arena();
    }
    static Gear Item(Transform t,int slot,int owner,int tier)
    {
        var g=t.gameObject.AddComponent<Gear>();
        g.title=t.name;
        g.stats=new Entry{slot=slot,owner=owner,wins=tier,damage=slot==0?tier:0,
            health=slot==3?tier:0,shield=slot==1 && owner==2?2:0};
        return Save(g);
    }
    static void Arena()
    {
        var stage=Root("Citadel");
        Part(stage,"344557",0,-.19f,0,15,.29f,17);
        for(int x=-4;x<=4;x++) for(int z=-4;z<=5;z++)
            Part(stage,(x+z)%2==0?"475469":"425164",x*1.21f,-.061f,z*1.21f,1.2f,.12f,1.2f);
        Part(stage,Gold,0,.001f,0,3.7f,.012f,3.7f,0,true);
        Part(stage,"374357",0,.01f,0,3.62f,.014f,3.62f,0,true);
        for(int s=-1;s<=1;s+=2)
        {
            for(int j=0;j<5;j++)
            {
                float x=s*(1.83f+j*.9f),z=3-j*1.4f;
                Part(stage,Dark,x,2,z,.88f,5,.88f);
                Part(stage,Steel,x,.44f,z,1,1,1);
                Part(stage,"872435",x,2.52f,z-.5f,.71f,2.8f,.04f);
                Part(stage,Gold,x,1.84f,z-.54f,.33f,.33f,.04f,45);
            }
            var fire=Root("Amber",stage,s*1.72f,1.24f,1.97f).gameObject.AddComponent<Light>();
            fire.color=Tint("FF9238"); fire.range=4; fire.intensity=4;
            Part(stage,Gold,s*1.72f,1,1.97f,.34f,.13f,.34f);
        }
        for(int i=-10;i<=10;i++)
            Part(stage,"25334B",i*.9f,0,6,.87f,4+Mathf.Cos(i*4),1);
    }
}
