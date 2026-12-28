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
        // Keep the shared hilt inside both reach limits without sliding either palm.
        if(!local)
        {
            Vector3 second=rotation*Vector3.up*.142f;
            for(int pass=0;pass<3;pass++)
            {
                Vector3 right=actor.rightArm.position;
                position=right+Vector3.ClampMagnitude(position-right,.573f);
                if(!heavy) break;
                Vector3 left=actor.leftArm.position+second;
                position=left+Vector3.ClampMagnitude(position-left,.573f);
            }
        }
        Arm(actor.rightArm,actor.mounts[0],position,rotation,-1);
        Vector3 off=heavy?position-rotation*Vector3.up*.142f:
            root.TransformPoint(local?new Vector3(.238f,1.088f,-.55f-shieldThrust):
            new Vector3(.23f,1.14f,-.32f-shieldThrust));
        if(!heavy && !local)
        {
            Vector3 left=actor.leftArm.position;
            off=left+Vector3.ClampMagnitude(off-left,.573f);
        }
        Arm(actor.leftArm,actor.mounts[1],off,heavy?rotation:root.rotation,1);
    }

    static void Arm(Transform shoulder,Transform mount,Vector3 target,Quaternion orientation,int side)
    {
        Transform elbow=shoulder.Find("Elbow");
        Transform hand=mount.parent;
        Vector3 reach=target-shoulder.position;
        Vector3 axis=reach.normalized;
        Vector3 plane=Vector3.ProjectOnPlane(shoulder.parent.right*side*.88f-Vector3.up+shoulder.parent.forward*.32f,axis).normalized;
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
            local?.108f*reach-recoil*.057f:-.72f*reach-.38f*bash+recoil*.22f+.075f*(swing-reach));
        actor.body.localPosition=Vector3.up*(1+breath-.058f*reach+.026f*up);
        // Coil at the hip, turn through contact, then follow through across the body.
        float arc=duel.clash?.5f*Ease(.28f,Contact,time):Ease(.29f,.63f,time);
        float coil=side*wind*(1-2*arc);
        actor.body.localRotation=Quaternion.Euler(19*recoil-9*reach,local?twist*31:-coil*56,impact*12-9*dodge+(local?0:coil*8));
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
            // Drive the hands from the rotated chest, keeping the blade outside the torso.
            Vector3 carry=upper?
                new Vector3(-.036f,Mathf.Lerp(.62f,.055f,arc),-.31f-.065f*Mathf.Sin(arc*Mathf.PI)):
                new Vector3(.086f*coil-.024f,.135f+.14f*Mathf.Sin(arc*Mathf.PI),-.35f);
            Vector3 grip=actor.transform.InverseTransformPoint(actor.body.TransformPoint(carry));
            p=Vector3.Lerp(new Vector3(-.085f,1.138f+breath,-.33f),grip,swing);
            p.y-=.085f*recoil;
            Vector3 aim;
            if(upper)
            {
                float pitch=Mathf.Lerp(119,-34,arc)*Mathf.Deg2Rad;
                aim=new Vector3(-.09f,Mathf.Sin(pitch),-Mathf.Cos(pitch));
            }
            else
            {
                float yaw=side*Mathf.Lerp(111,-94,arc)*Mathf.Deg2Rad;
                aim=new Vector3(Mathf.Sin(yaw),.2f+.28f*(1-arc),-Mathf.Cos(yaw));
            }
            axis=Vector3.Slerp(new Vector3(-.66f,.88f,-.12f),aim,swing);
        }
        if(duel.clash)
        {
            float lockAmount=Ease(.315f,Contact,time);
            float sign=upper?1:-side;
            if(!local) actor.transform.localPosition+=Vector3.forward*(view.transform.position.z+3.50f)*Ease(.19f,Contact,time)*(1-Ease(.56f,.97f,time));
            p=Vector3.Lerp(p,new Vector3((local?-.3f:-.205f)*sign,local?1.11f:1.035f,local?-.54f:-.35f),lockAmount);
            Vector3 crossing=view.transform.position+new Vector3(0,.146f,1.79f);
            axis=Vector3.Slerp(axis,actor.transform.InverseTransformPoint(crossing)-p,lockAmount);
            if(time>Contact)
            {
                // The mirrored rigs deflect toward opposite edges of the screen.
                float t=time-Contact;
                float kick=1-Mathf.Pow(1-Mathf.Clamp01(t/.155f),2);
                float settle=Ease(.15f,.53f,t);
                float lift=upper?.18f:.105f;
                Vector3 back=local?new Vector3(-.157f*sign,1.08f+lift,-.385f):
                    new Vector3(-.27f*sign,1.035f+lift,-.235f);
                Vector3 away=new Vector3(-sign*(local?.093f:upper?.28f:.61f),upper?1:.78f,local?-.76f:-.28f);
                p=Vector3.Lerp(p,back,kick);
                axis=Vector3.Slerp(axis,away,kick);
                p=Vector3.Lerp(p,local?new Vector3(-.157f,1.083f+breath,-.49f):
                    new Vector3(-.085f,1.138f+breath,-.33f),settle);
                axis=Vector3.Slerp(axis,local?new Vector3(-.08f,.612f,-1):new Vector3(-.66f,.88f,-.12f),settle);
            }
        }
        Grip(actor,p,axis,local,.16f*bash);
    }
}
