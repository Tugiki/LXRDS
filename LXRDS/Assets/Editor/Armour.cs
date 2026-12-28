using UnityEngine;
using static UnityEngine.Mathf;

public static partial class Steelwork
{
    static void Body(Hero h)
    {
        var t=h.transform;
        var body=h.body=Group(t,"Spine",0,1);
        int type=(int)h.stats.ability;
        int cloth=new[]{0x8F1928,0x4C306E,0x174D85,0xDCBA84}[type];
        var b=new Shape();
        b.Ring(Cloth,0,.14f,0,.192f,.49f,.119f,.1f);
        b.Ring(Iron,0,.46f,0,.105f,.26f,.101f);
        b.Loft(cloth,0,0,0,.06f,0,30,-.74f,.38f,.052f,.305f,-.25f,.315f,.07f,.209f,.26f,.278f,.073f,.149f,.42f,.226f,.064f,.081f);
        for(int i=0;i<10;i++)
            b.Ring(i%2==0?cloth:Cloth,(i-4.5f)*.067f,-.364f,.274f,.045f,.73f,.034f,.08f,(i-4.5f)*1.3f);
        b.Ring(cloth,0,.392f,-.016f,.178f,.078f,.157f,.12f,-6);
        b.Ring(cloth,0,.422f,0,.155f,.047f,.138f,.12f,8);
        b.Ring(Shadow,0,.61f,0,.135f,.29f,.143f,.02f);
        b.Bake(body,h.name+" mantle");
        var crest=new Shape();
        // Brush of horsehair swept from brow to nape, with a curved bronze comb.
        for(int j=0;j<29;j++)
        {
            float a=Lerp(-.81f,1.53f,j/28f);
            float z=.19f*Sin(a), y=.184f*Cos(a);
            float top=.346f+.017f*Cos(a*2);
            int red=j%4==0?0x721021:j%3==0?0xC5232D:0xA00D1C;
            crest.Loft(red,0,0,0,.08f,0,10,
                y,.019f,.014f,z, .254f*Cos(a),.034f,.021f,.254f*Sin(a),
                top*Cos(a),.049f,.022f,top*Sin(a)+.041f);
            crest.Ring(Bronze,0,y,z,.028f,.055f,.025f,.75f,0,10);
            crest.Ring(Gold,0,y+.013f,z,.03f,.019f,.027f,.78f,0,10);
        }

        var skirt=new Shape();
        skirt.Loft(cloth,0,0,0,.1f,0,24,.54f,.255f,.177f,0,.85f,.212f,.16f,0,.99f,.17f,.13f,0);
        skirt.Bar(Gold,0,.554f,-.175f,.124f,.012f,.012f);
        skirt.Bake(t,h.name+" tabard");
        h.mounts=new Transform[7];
        for(int i=0;i<2;i++)
        {
            int s=i*2-1;
            var arm=Group(body,i==0?"Sword arm":"Guard arm",s*.259f,.318f);
            if(i==0) h.rightArm=arm; else h.leftArm=arm;
            var upper=new Shape();
            upper.Ring(cloth,0,-.087f,0,.082f,.259f,.088f,.09f);
            upper.Ring(Cloth,0,-.225f,0,.065f,.155f,.068f,.09f);
            upper.Ring(Leather,0,-.181f,0,.084f,.045f,.091f,.18f);
            upper.Ring(Gold,0,-.17f,0,.085f,.009f,.092f);
            upper.Bake(arm,type==0?"Upper arm":h.name+" sleeve");
            var elbow=Group(arm,"Elbow",0,-.292f);
            var fore=new Shape();
            fore.Ring(Cloth,0,0,0,.071f,.126f,.074f,.09f);
            fore.Loft(Leather,0,0,0,.16f,0,16,-.274f,.051f,.059f,0,-.19f,.059f,.067f,0,-.052f,.077f,.078f,0);
            for(int j=0;j<3;j++)fore.Ring(j==2?Bronze:0x633A22,0,-.075f-.08f*j,0,.08f-.009f*j,.024f,.083f-.009f*j,.31f);
            fore.Bake(elbow,"Vambrace");
            var palm=Group(arm,"Palm");
            var hand=new Shape();
            hand.Ring(Leather,0,0,0,.064f,.133f,.068f,.16f);
            for(int j=0;j<4;j++)
            {
                hand.Ring(0x533222,0,.047f-j*.031f,-.018f,.069f,.029f,.065f,.13f,0,12);
                hand.Stud(Rim,-.02f,.048f-j*.031f,-.079f,.012f);
            }
            hand.Ring(Leather,s*.047f,.025f,-.038f,.032f,.098f,.034f,.59f,s*29);
            hand.Bake(palm,"Gauntlet "+i);
            h.mounts[i]=Group(palm,"Grip");
        }
        h.mounts[2]=Group(body,"Visor",0,.614f);
        crest.Bake(h.mounts[2],h.name+" crest");
        for(int j=3;j<=6;j++)h.mounts[j]=Group(j<=4?body:t,"Slot "+j);
    }
    static void Equipment(Gear g)
    {
        var b=new Shape();
        int m=g.stats.wins>0?Bronze:Steel;
        int trim=g.stats.wins>0?Gold:Rim;
        switch(g.stats.slot)
        {
            case 0:
                b.Ring(Leather,0,-.039f,0,.023f,.406f,.023f,.19f);
                for(int i=0;i<12;i++)b.Ring(i%4==0?Gold:Iron,0,-.2f+i*.028f,0,.024f,.009f,.024f);
                b.Stud(Gold,0,-.256f,0,.045f);
                if(g.stats.damage>0 || g.stats.owner==3)
                {
                    b.Ring(Iron,0,.455f,0,.03f,.72f,.03f);
                    for(int k=0;k<5;k++)b.Ring(Gold,0,.15f+k*.151f,0,.034f,.018f,.034f);
                    if(g.stats.damage>0){
                        b.Loft(Rim,.103f,.69f,0,.8f,0,8,-.17f,.132f,.018f,0,-.042f,.111f,.053f,0,.12f,.144f,.013f,0);
                        b.Bar(Gold,0,.69f,0,.079f,.181f,.103f);
                    }else{
                        b.Bar(Iron,0,.72f,0,.406f,.181f,.157f);
                        for(int s=-1;s<=1;s+=2){
                            b.Bar(trim,s*.191f,.72f,0,.061f,.212f,.193f);
                            b.Bar(Gold,s*.118f,.72f,0,.026f,.193f,.176f);
                        }
                        b.Bar(Gold,0,.72f,-.084f,.083f,.083f,.018f,45);
                    }
                }else{
                    float len=g.stats.owner==1?.61f:g.stats.owner==0?1.18f:.99f;
                    b.Loft(0xA5B2C5,0,0,0,.84f,0,4,.124f,.054f,.014f,0,.28f,.048f,.014f,0,len-.16f,.031f,.009f,0,len,.001f,.001f,0);
                    b.Bar(Steel,0,(len-.05f)/2,-.012f,.011f,len-.39f,.005f);
                    for(int s=-1;s<=1;s+=2)
                    {
                        b.Ring(Gold,s*.101f,.124f,0,.021f,.227f,.028f,.78f,78*s,10);
                        b.Stud(Gold,s*.202f,.102f,0,.029f);
                    }
                    b.Bar(Bronze,0,.142f,0,.097f,.097f,.064f,45);
                    b.Bar(Gold,0,.142f,.037f,.065f,.065f,.02f,45);
                    b.Stud(Ruby,0,.142f,.053f,.025f);
                    b.Bar(Gold,0,.142f,-.037f,.065f,.065f,.02f,45);
                    b.Stud(Ruby,0,.142f,-.053f,.025f);
                }
                break;
            case 1:
                if(g.stats.shield>0){
                    b.Loft(Gold,0,0,0,.78f,0,24,-.38f,.01f,.04f,-.12f,-.14f,.232f,.074f,-.12f,.27f,.292f,.087f,-.12f,.34f,.012f,.056f,-.12f);
                    b.Loft(0x1B3952,0,0,0,.27f,0,24,-.32f,.012f,.026f,-.16f,-.12f,.206f,.078f,-.14f,.25f,.263f,.081f,-.14f,.311f,.01f,.04f,-.16f);
                    b.Bar(Gold,0,.015f,-.227f,.037f,.4f,.024f);
                    b.Bar(Gold,0,.079f,-.227f,.238f,.032f,.024f);
                }break;
            case 2:
                // Corinthian silhouette, open eyes and long tapered cheek pieces.
                int brass=g.stats.wins>0?0xD39944:0xAD6B31;
                b.Loft(brass,0,0,0,.8f,0,32,.005f,.165f,.18f,0,.072f,.165f,.181f,0,
                    .134f,.14f,.152f,.005f,.177f,.087f,.104f,.009f,.195f,.024f,.031f,.01f);
                b.Ring(Gold,0,.05f,0,.169f,.013f,.184f);
                b.Loft(brass,0,0,-.186f,.78f,0,10,-.101f,.022f,.018f,-.016f,
                    -.084f,.018f,.023f,-.01f,.004f,.014f,.017f,0,.064f,.035f,.012f,.006f);
                for(int s=-1;s<=1;s+=2)
                {
                    b.Ring(brass,s*.133f,-.034f,.026f,.041f,.238f,.123f);
                    b.Loft(brass,s*.102f,0,0,.8f,-s*16,12,
                        -.176f,.011f,.021f,-.183f,-.139f,.036f,.045f,-.153f,
                        -.069f,.059f,.054f,-.122f,-.038f,.064f,.048f,-.119f,
                        -.024f,.048f,.038f,-.105f);
                    b.Bar(Gold,s*.067f,.016f,-.174f,.123f,.018f,.019f,s*13);
                    b.Bar(0xFFB44A,s*.06f,-.014f,-.145f,.048f,.006f,.009f,s*7,1);
                    b.Stud(Gold,s*.135f,.017f,-.105f,.014f);
                    b.Ring(brass,s*.137f,-.039f,-.083f,.029f,.127f,.049f,.75f,-s*8,16);
                    b.Stud(Gold,s*.125f,-.041f,-.144f,.009f);
                }
                break;
            case 3:
                int linen=g.stats.wins>0?0xAD8D58:0x393036;
                b.Loft(linen,0,0,0,.09f,0,24,-.08f,.195f,.155f,0,.09f,.181f,.139f,0,
                    .255f,.219f,.166f,-.009f,.32f,.232f,.154f,0,.39f,.14f,.114f,0);
                b.Ring(Leather,0,-.005f,0,.208f,.092f,.164f,.14f);
                b.Bar(Gold,0,-.007f,-.17f,.096f,.067f,.015f);
                b.Bar(Leather,0,-.007f,-.18f,.061f,.04f,.019f);
                b.Bar(Leather,0,.205f,-.164f,.066f,.423f,.032f,-40,.14f);
                b.Bar(0x885132,0,.205f,-.182f,.041f,.416f,.007f,-40,.17f);
                b.Stud(Gold,.098f,.32f,-.188f,.028f);
                break;
            case 4:
                for(int s=-1;s<=1;s+=2){
                    b.Ring(Leather,s*.24f,.328f,0,.09f,.11f,.109f,.17f,-s*12);
                    b.Stud(trim,s*.234f,.343f,-.108f,.02f);
                }break;
            case 5:case 6:
                for(int s=-1;s<=1;s+=2){
                    if(g.stats.slot==5){
                        b.Ring(Cloth,s*.127f,.621f,0,.106f,.547f,.103f,.1f,s*7);
                        b.Ring(Leather,s*.151f,.427f,0,.096f,.059f,.103f,.14f,s*5);
                    }else{
                        b.Ring(Leather,s*.167f,.233f,0,.083f,.359f,.095f,.15f,s*5);
                        b.Ring(0x754129,s*.16f,.36f,0,.093f,.048f,.106f,.12f);
                        b.Ring(Leather,s*.18f,.064f,-.058f,.097f,.131f,.17f,.12f);
                        b.Ring(Cloth,s*.18f,.023f,-.058f,.099f,.04f,.174f,.08f);
                    }
                }break;
        }
        b.Bake(g.transform,g.name+" forged");
    }
}
