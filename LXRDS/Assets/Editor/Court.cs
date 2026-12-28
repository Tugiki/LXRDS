using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Mathf;

public static partial class Steelwork
{
    static void Arena()
    {
        foreach(string id in new[]{"Citadel","Sanctum","Sun","Warrior crest","Cleric crest","Knight crest","Rogue crest"})
        {
            var old=GameObject.Find(id);
            if(old)Object.DestroyImmediate(old);
        }
        var root=Group(null,"Sanctum");
        var b=new Shape();
        int stone=0x344051,gray=0x536071;
        Random.InitState(15);
        for(int i=-6;i<=6;i++)for(int j=-6;j<15;j++)
            b.Bar(Random.value>.44f?stone:0x384558,i*.754f,-.067f,j*.756f,.75f,.13f,.75f,0,.15f);
        b.Ring(Bronze,0,0,0,1.81f,.013f,1.81f,.49f,0,80);
        b.Ring(0x293649,0,.009f,0,1.78f,.014f,1.78f,.13f,0,80);
        for(int i=0;i<32;i++)
        {
            float a=i*PI/16;
            b.Stud(Gold,Sin(a)*1.7f,.01f,Cos(a)*1.7f,.024f);
        }
        for(int s=-1;s<=1;s+=2)
        {
            for(int j=0;j<5;j++)
            {
                float x=s*(1.82f+j*.28f),z=2.28f+j*2.18f;
                b.Ring(stone,x,2.42f,z,.373f,5.21f,.373f,.13f,0,12);
                for(int i=0;i<6;i++)
                {
                    float y=.105f+i*.109f,r=.6f-i*.041f;
                    b.Ring(i==3?Bronze:gray,x,y,z,r,.122f,r,.25f,0,12);
                    b.Ring(gray,x,3.7f-y,z,r,.122f,r,.19f,0,12);
                }
                for(int i=0;i<11;i++)
                {
                    float a=i*PI/22;
                    b.Bar(i%2==1?gray:stone,x*Cos(a),3.12f+Abs(x)*Sin(a),z,.516f,Abs(x)*.15f,.64f,s*a*Rad2Deg,.12f);
                }
                b.Bar(0x771524,x,2.51f,z-.4f,.61f,2.55f,.04f,0,.08f);
                b.Bar(Gold,x,2.18f,z-.441f,.235f,.235f,.042f,45);
                b.Bar(Gold,x,2.18f,z-.441f,.041f,.774f,.042f);
                b.Bar(Bronze,x-.274f,2.51f,z-.434f,.023f,2.55f,.04f);
                b.Bar(Bronze,x+.274f,2.51f,z-.434f,.023f,2.55f,.04f);
            }
            for(int j=0;j<5;j++)
            {
                float x=s*(1.26f+j*.58f);
                b.Bar(stone,x,1.96f,7.46f,.57f,4,1,0,.14f);
                b.Bar(gray,x,4.35f,7.46f,.35f,.8f,.66f,0,.14f);
            }
            float fire=1.12f*s;
            b.Ring(Iron,fire,.664f,1.45f,.063f,1.36f,.063f);
            b.Ring(Bronze,fire,1.29f,1.45f,.194f,.105f,.194f);
            for(int j=0;j<7;j++)
                b.Loft(j%2==0?0xFF681A:0xFFCB58,fire+Random.Range(-.095f,.095f),1.33f,1.45f+Random.Range(-.08f,.08f),1,Random.Range(-18,18),8,0,.057f,.062f,0,.12f,.041f,.05f,0,Random.Range(.113f,.232f),.001f,.001f,0);
        }
        for(int i=0;i<7;i++)b.Bar(stone,0,.042f*i,4+i*.36f,4,.081f,.37f,0,.16f);
        for(int i=-5;i<=5;i++)
        {
            float x=i*1.19f,y=Random.Range(1.8f,3.32f),z=Random.Range(9f,11f);
            b.Ring(stone,x,y*.5f,z,.642f,y,.64f,.08f,0,8);
            b.Ring(gray,x,y,z,.721f,.2f,.72f,.09f,0,8);
            b.Loft(Iron,x,y,z,.19f,0,10,0,.78f,.78f,0,.46f,.32f,.32f,0,1.63f,.018f,.018f,0);
            for(int k=0;k<3;k++)b.Bar(0xFC9F41,x-.24f+k*.24f,y-.47f,z-.61f,.073f,.27f,.12f,0,1);
        }
        b.Bake(root,"Hall");
        game.view.backgroundColor=Forge.Tint("516681");
        game.view.allowMSAA=true;
        var ui=game.ui;
        foreach(var button in ui.GetComponentsInChildren<Button>(true))
        {
            var text=button.transform.Find("Caption").GetComponent<Text>();
            text.fontStyle=FontStyle.Bold;
        }
    }
}
