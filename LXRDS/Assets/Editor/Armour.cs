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
        b.Ring(cloth,0,.408f,-.016f,.189f,.103f,.164f,.16f,-6);
        b.Ring(cloth,0,.442f,0,.17f,.049f,.159f,.12f,8);
        b.Ring(Shadow,0,.61f,0,.135f,.29f,.143f,.02f);
        b.Bake(body,h.name+" mantle");
        var crest=new Shape();
        if(type==0)
        {
            for(int j=0;j<10;j++)
                crest.Ring(j%2==0?cloth:0x6B0D21,0,.225f+.027f*Sin(j*.36f),-.092f+j*.03f,.021f,.103f,.024f,.06f);
        }
        if(type==1) crest.Loft(cloth,0,0,0,.12f,0,20,.044f,.184f,.191f,0,.16f,.144f,.151f,.011f,.234f,.034f,.04f,.076f);
        if(type>=2) for(int side=-1;side<=1;side+=2)
            for(int k=0;k<3;k++) crest.Ring(type==2?Gold:Rim,side*(.172f+.019f*k),.076f+.028f*k,0,.021f,.12f+.041f*k,.034f,.79f,-side*24);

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
            upper.Ring(Cloth,0,-.136f,0,.072f,.319f,.08f,.13f);
            for(int j=0;j<6;j++)upper.Ring(j%2==0?Iron:Steel,0,-.12f-.025f*j,0,.084f-.002f*j,.03f,.09f-.002f*j);
            upper.Bake(arm,"Upper arm");
            var elbow=Group(arm,"Elbow",0,-.292f);
            var fore=new Shape();
            fore.Ring(Iron,0,0,0,.087f,.123f,.09f);
            fore.Loft(Steel,0,0,0,.77f,0,16,-.274f,.054f,.061f,0,-.19f,.062f,.067f,0,-.082f,.081f,.088f,0,-.046f,.073f,.079f,0);
            for(int j=0;j<4;j++)fore.Ring(j==0||j==3?Gold:Iron,0,-.081f-.061f*j,0,.084f-.008f*j,.016f,.09f-.008f*j);
            fore.Bake(elbow,"Vambrace");
            var palm=Group(arm,"Palm");
            var hand=new Shape();
            hand.Ring(Leather,0,0,0,.064f,.133f,.068f,.16f);
            for(int j=0;j<4;j++)
            {
                hand.Ring(Steel,0,.047f-j*.031f,-.018f,.069f,.029f,.065f,.68f,0,12);
                hand.Stud(Rim,-.02f,.048f-j*.031f,-.079f,.012f);
            }
            hand.Ring(Iron,s*.047f,.025f,-.038f,.032f,.098f,.034f,.59f,s*29);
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
                b.Loft(m,0,0,0,.82f,0,32,.012f,.161f,.177f,0,.071f,.16f,.17f,0,.144f,.121f,.131f,.008f,.18f,.051f,.061f,.01f,.186f,.006f,.006f,.01f);
                b.Ring(Gold,0,.021f,0,.167f,.021f,.181f);
                b.Loft(m,0,0,0,.74f,0,16,-.171f,.089f,.116f,-.02f,-.125f,.14f,.159f,-.016f,-.042f,.157f,.177f,-.016f,-.029f,.16f,.173f,-.012f);
                b.Ring(trim,0,-.034f,-.015f,.16f,.013f,.181f);
                b.Ring(Gold,0,.018f,-.175f,.012f,.201f,.017f);
                b.Bar(Gold,0,.061f,-.171f,.039f,.039f,.015f,45);
                b.Stud(Ruby,0,.061f,-.182f,.013f);
                b.Ring(Gold,0,.144f,0,.016f,.115f,.097f);
                for(int s=-1;s<=1;s+=2)
                {
                    b.Ring(m,s*.144f,-.021f,.02f,.035f,.235f,.103f);
                    b.Stud(Gold,s*.148f,-.011f,-.082f,.018f);
                    b.Bar(0xFFAC35,s*.061f,-.009f,-.146f,.06f,.007f,.006f,s*7,1);
                    for(int k=0;k<4;k++){
                        float x=.026f+k*.022f;
                        b.Bar(Shadow,s*x,-.086f,-.182f+.20f*x,.008f,.053f-.005f*k,.015f,s*5);
                        b.Stud(Gold,s*x,-.127f,-.174f+.44f*x,.006f);
                    }
                }break;
            case 3:
                b.Loft(m,0,0,0,.72f,0,24,-.063f,.174f,.137f,0,.112f,.177f,.139f,0,.241f,.233f,.189f,-.013f,.32f,.247f,.164f,0,.402f,.143f,.121f,0);
                for(int k=0;k<4;k++) b.Ring(k==0?Leather:m,0,-.021f+.049f*k,0,.198f,.056f,.158f+.003f*k);
                b.Bar(Gold,0,-.017f,-.167f,.097f,.071f,.015f);
                b.Bar(Leather,0,-.017f,-.18f,.064f,.044f,.019f);
                for(int s=-1;s<=1;s+=2){
                    for(int j=0;j<3;j++) b.Ring(j==0?Gold:trim,.082f*s,.222f+j*.026f,-.188f+j*.006f,.009f,.177f-.032f*j,.012f,.73f,-s*64,8);
                    for(int j=0;j<5;j++)b.Stud(Gold,s*(.04f+.03f*j),.311f,-.17f+.012f*j,.008f);
                }
                b.Bar(Gold,0,.236f,-.208f,.08f,.08f,.022f,45);
                b.Bar(Ruby,0,.236f,-.224f,.046f,.046f,.017f,45);
                break;
            case 4:
                for(int s=-1;s<=1;s+=2)
                    for(int j=0;j<4;j++)
                    {
                        float x=s*(.266f+j*.012f),y=.396f-.039f*j;
                        b.Ring(m,x,y,0,.123f,.069f,.148f,.73f,-s*17);
                        b.Ring(j==0?Gold:trim,x,y-.026f,0,.123f,.012f,.15f,.78f,-s*17);
                        b.Stud(Gold,x,y,-.15f,.012f);
                    }break;
            case 5:case 6:
                for(int s=-1;s<=1;s+=2){
                    if(g.stats.slot==5){
                        b.Ring(Cloth,s*.127f,.621f,0,.109f,.547f,.106f,.14f,s*7);
                        for(int j=0;j<4;j++)b.Ring(m,s*.139f,.492f+j*.061f,-.006f,.113f,.071f,.126f,.66f,s*6);
                        b.Ring(m,s*.151f,.428f,-.066f,.111f,.155f,.1f);
                        b.Stud(Gold,s*.151f,.432f,-.161f,.026f);
                    }else{
                        b.Ring(m,s*.167f,.233f,0,.084f,.359f,.099f,.7f,s*5);
                        b.Ring(trim,s*.16f,.36f,0,.094f,.029f,.108f);
                        b.Ring(Iron,s*.18f,.06f,-.058f,.097f,.124f,.17f);
                        for(int j=0;j<4;j++)b.Ring(m,s*.18f,.087f+j*.01f,-.164f+j*.046f,.098f,.069f,.066f);
                    }
                }break;
        }
        b.Bake(g.transform,g.name+" forged");
    }
}
