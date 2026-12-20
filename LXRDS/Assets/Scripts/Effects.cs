using UnityEngine;

public partial class Game
{
    Quaternion[] rest;
    float hitTime;
    void RememberPose()
    {
        rest=new[]{arms.rightArm.localRotation,arms.leftArm.localRotation,model.rightArm.localRotation,model.leftArm.localRotation};
    }
    void Animate(float now)
    {
        float elapsed=.8f+now-reveal;
        if(duel.clash && elapsed>.26f) elapsed-=Mathf.Min(.1f,elapsed-.26f)*.94f;
        float pulse=Mathf.Sin(Mathf.Clamp01(elapsed/.65f)*Mathf.PI);
        if(now>=reveal) pulse=0;
        Pose(arms,Me,0,pulse);
        Pose(model,Rival,2,pulse);
        model.transform.position=new Vector3(Rival.last==Move.Skill && Rival.ability==Ability.Dodge?.55f*pulse:0,0,-.52f*pulse);
        if(hitTime>0 && now>=hitTime)
        {
            hitTime=0;
            PlayClip(duel.clash?clashSound:attackSound);
            if(duel.clash) StartCoroutine(Sparks());
        }
    }
    void Pose(Hero actor,Fighter fighter,int index,float t)
    {
        Move move=fighter.last;
        int side=move==Move.Left?-1:move==Move.Right?1:0;
        float lift=move==Move.Up?64:move==Move.Skill?35:move==Move.None?0:20;
        actor.rightArm.localRotation=Quaternion.Euler(lift*t,side*54*t,-side*35*t)*rest[index];
        actor.leftArm.localRotation=Quaternion.Euler(lift*t,side*38*t,0)*rest[index+1];
    }
    void Impact()
    {
        if(duel.clash || Me.last!=Move.None || Rival.last!=Move.None) hitTime=Time.unscaledTime+.24f;
    }
    System.Collections.IEnumerator Sparks()
    {
        var bits=new Transform[18];
        var velocity=new Vector3[bits.Length];
        var mat=new Material(Shader.Find("UI/Default")) {color=new Color(1,.68f,.16f)};
        for(int i=0;i<bits.Length;i++)
        {
            var bit=GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(bit.GetComponent<Collider>());
            bit.GetComponent<Renderer>().sharedMaterial=mat;
            bits[i]=bit.transform;
            velocity[i]=Random.onUnitSphere*Random.Range(1f,3f);
            bits[i].rotation=Quaternion.LookRotation(velocity[i]);
        }
        for(float t=0;t<.44f;t+=Time.unscaledDeltaTime)
        {
            foreach(var bit in bits) bit.localScale=new Vector3(.012f,.012f,.09f)*(1-t/.44f);
            for(int i=0;i<bits.Length;i++)
                bits[i].position=view.transform.position+Vector3.forward*2+velocity[i]*t+Vector3.down*(3*t*t);
            yield return null;
        }
        foreach(var bit in bits) Destroy(bit.gameObject);
        Destroy(mat);
    }
    void PlayClip(AudioClip clip){ if(clip) audioSource.PlayOneShot(clip); }
    void PrepareSounds()
    {
        if(!clashSound) clashSound=Tone(980, .53f);
        if(!attackSound) attackSound=Tone(116,.19f);
        if(!buttonSound) buttonSound=Tone(425,.066f);
    }
    AudioClip Tone(float hz,float duration)
    {
        var samples=new float[(int)(44100*duration)];
        for(int i=0;i<samples.Length;i++)
        {
            float time=i/44100f, phase=time*hz*2*Mathf.PI;
            samples[i]=.17f*Mathf.Exp(-6*time/duration)*(Mathf.Sin(phase)+
                Mathf.Sin(phase*2.71f)+Mathf.Sin(phase*4.12f)+Random.Range(-1f,1f)*Mathf.Exp(-90*time));
        }
        var clip=AudioClip.Create("Metal",samples.Length,1,44100,false);
        clip.SetData(samples,0);
        return clip;
    }
}
