using UnityEngine;

public partial class Game
{
    // Weapon coordinates are expressed relative to the fighter, independent of camera depth.
    static void Grip(Hero actor,Vector3 hand,Vector3 direction,bool local,float shieldThrust)
    {
        var root=actor.transform;
        var rotation=root.rotation*Quaternion.FromToRotation(Vector3.up,direction.normalized);
        var position=root.TransformPoint(hand);
        bool heavy=actor.stats.ability==Ability.Parry || actor.stats.ability==Ability.Heal;
        Arm(actor.rightArm,actor.mounts[0],position,rotation,-1);
        Vector3 off=heavy?position-rotation*Vector3.up*.142f:
            root.TransformPoint(local?new Vector3(.238f,1.088f,-.55f-shieldThrust):
            new Vector3(.23f,1.14f,-.32f-shieldThrust));
        Arm(actor.leftArm,actor.mounts[1],off,heavy?rotation:root.rotation,1);
    }

    static void Arm(Transform shoulder,Transform mount,Vector3 target,Quaternion orientation,int side)
    {
        Transform elbow=shoulder.Find("Elbow");
        Transform hand=mount.parent;
        Vector3 reach=target-shoulder.position;
        Vector3 axis=reach.normalized;
        Vector3 plane=Vector3.ProjectOnPlane(shoulder.parent.right*side*.81f-Vector3.up,axis).normalized;
        const float length=.292f;
        Vector3 joint=shoulder.position+reach*.5f+plane*Mathf.Sqrt(Mathf.Max(.0005f,length*length-reach.sqrMagnitude*.25f));
        shoulder.rotation=Quaternion.FromToRotation(Vector3.down,joint-shoulder.position);
        elbow.position=joint;
        elbow.rotation=Quaternion.FromToRotation(Vector3.down,target-joint);
        elbow.localScale=new Vector3(1,(target-joint).magnitude/.29f,1);
        hand.SetPositionAndRotation(target,orientation);
    }
    static void Ready(Hero hero,float t)
    {
        Grip(hero,new Vector3(-.086f,1.133f+.009f*Mathf.Sin(2.8f*t),-.343f),
            new Vector3(-.72f,1,-.15f),false,0);
    }

    void Pose(Rig rig,Fighter f,float time,float flash,float recoil,bool local)
    {
        var actor=rig.actor;
        bool hit=f.damageTaken>0;
        if(!hit) recoil=0;
        rig.Flash(hitColor,hit && !local?flash:0);
        float reset=1-Ease(.59f,.996f,time);
        float wind=Ease(0,.315f,time)*reset;
        float cut=Ease(.31f,.59f,time);
        float side=f.last==Move.Left?-1:f.last==Move.Right?1:0;
        bool skill=f.last==Move.Skill;
        bool upper=f.last==Move.Up;
        float guard=skill?wind:0;
        float dodge=skill && f.ability==Ability.Dodge?guard:0;
        float reach=Striking(f)?Ease(.28f,.48f,time)*reset:0;
        float twist=side*wind*(1-2*cut);
        float up=upper?wind*(1-cut):0;
        float parry=skill && f.ability==Ability.Parry?guard:0;
        float bash=skill && f.ability==Ability.Bash?guard:0;
        float swing=Striking(f)?wind:0;
        float impact=Mathf.Sin(22*(time-Contact))*recoil;
        float breath=.008f*Mathf.Sin(2.9f*time);
        actor.transform.localPosition=rig.start+new Vector3(
            dodge*(local?.19f:.54f)+impact*.05f,-.054f*reach-.074f*dodge,
            local?.048f*reach-recoil*.057f:-.72f*reach-.38f*bash+recoil*.22f+.075f*(swing-reach));
        actor.body.localPosition=Vector3.up*(1+breath-.058f*reach+.026f*up);
        // Coil at the hip, turn through contact, then follow through across the body.
        float arc=Ease(.30f,.62f,time);
        float coil=side*wind*(1-2*arc);
        actor.body.localRotation=Quaternion.Euler(19*recoil-9*reach,local?twist*31:-coil*59,impact*12-9*dodge+(local?0:coil*8));
        actor.mounts[2].localRotation=Quaternion.Euler(16*recoil,local?-twist*18:coil*36,impact*12);
        Vector3 p=local?new Vector3(-.157f,1.083f+breath,-.49f):new Vector3(-.085f,1.138f+breath,-.33f);
        p+=new Vector3(.199f*twist+.052f*reach,.15f*swing+.23f*up+.125f*parry-.105f*recoil,
             -.129f*reach+.072f*swing-.082f*parry);
        Vector3 axis=local?new Vector3(-.08f,.612f,-1):new Vector3(-.66f,.88f,-.12f);
        Vector3 stroke=new Vector3(1.29f*twist,upper?1-1.54f*cut:.31f+.34f*(1-cut),-.19f-.94f*cut);
        axis=Vector3.Slerp(axis,stroke,swing);
        axis=Vector3.Slerp(axis,new Vector3(.94f,.29f,-.37f),parry);
        if(!local && Striking(f))
        {
            float stop=duel.clash?1-Ease(Contact,.59f,time):1;
            float follow=duel.clash?Ease(Contact,.59f,time):0;
            float theta=(upper?0:side)*Mathf.Lerp(126,-113,arc)*Mathf.Deg2Rad;
            float pitch=upper?Mathf.Lerp(132,-39,arc)*Mathf.Deg2Rad:0;
            Vector3 aim=upper?new Vector3(-.09f,Mathf.Sin(pitch),-Mathf.Cos(pitch)):
                new Vector3(Mathf.Sin(theta),.18f+.28f*(1-arc),-Mathf.Cos(theta));
            Vector3 grip=upper?new Vector3(-.035f,Mathf.Lerp(1.67f,1.01f,arc),-.29f-.18f*Mathf.Sin(arc*Mathf.PI)):
                new Vector3(.36f*Mathf.Sin(theta)-.027f,1.08f+.23f*Mathf.Sin(arc*Mathf.PI),
                    -.14f-.32f*Mathf.Cos(theta));
            p=Vector3.Lerp(p,grip,swing*stop);
            axis=Vector3.Slerp(new Vector3(-.66f,.88f,-.12f),aim,swing*stop);
            p+=new Vector3(.19f*side,.16f,.094f)*follow*reset;
            axis=Vector3.Slerp(axis,new Vector3(side,.9f,-.3f),follow*reset);
        }
        if(duel.clash)
        {
            float lockAmount=Ease(.35f,Contact,time)*(1-Ease(Contact+.015f,.565f,time));
            float sign=upper?1:side;
            if(!local) actor.transform.localPosition+=Vector3.forward*(view.transform.position.z+3.50f)*Ease(.23f,Contact,time)*(1-Ease(Contact+.015f,.84f,time));
            p=Vector3.Lerp(p,new Vector3(-.32f*sign,local?1.11f:1.013f,local?-.54f:-.45f),lockAmount);
            Vector3 crossing=view.transform.position+new Vector3(0,.146f,1.79f);
            axis=Vector3.Slerp(axis,actor.transform.InverseTransformPoint(crossing)-p,lockAmount);
        }
        Grip(actor,p,axis,local,.16f*bash);
    }
}
