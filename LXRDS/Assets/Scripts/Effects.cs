using UnityEngine;
using UnityEngine.UI;

public partial class Game
{
    [Header("Combat feedback")]
    public AudioClip hurtSound;
    [Range(0,1)] public float hurtVolume=.82f;
    [Range(0,24)] public int bloodDrops=13;
    public Color hitColor=new Color(1,.025f,.025f);
    const float AnimationSeconds=Duel.AnimationMs*.001f;
    const float Contact=.46f;
    bool pendingImpact;
    Rig playerRig, enemyRig;
    Image hitOverlay;
    Transform[] particles;
    Vector3[] velocities;
    Material sparks, blood;
    int activeCount;
    float burstTime;

    sealed class Rig
    {
        public readonly Hero actor;
        public readonly Quaternion main, off, weapon;
        public readonly Vector3 start;
        readonly Renderer[] parts;
        readonly MaterialPropertyBlock tint=new MaterialPropertyBlock();
        bool colored;
        public Rig(Hero hero)
        {
            actor=hero;
            main=hero.rightArm.localRotation;
            off=hero.leftArm.localRotation;
            weapon=hero.mounts[0].localRotation;
            start=hero.transform.localPosition;
            parts=hero.GetComponentsInChildren<Renderer>();
        }
        public void Flash(Color color,float amount)
        {
            if(amount<=0 && !colored) return;
            colored=amount>0;
            foreach(var part in parts)
            {
                if(!part.enabled) continue;
                if(colored) tint.SetColor("_Color",Color.LerpUnclamped(part.sharedMaterial.color,color*2.3f,amount));
                part.SetPropertyBlock(colored?tint:null);
            }
        }
    }
    void RememberPose()
    {
        playerRig=new Rig(arms);
        enemyRig=new Rig(model);
        pendingImpact=false;
        if(!hitOverlay)
        {
            var layer=new GameObject("Damage flash",typeof(RectTransform),typeof(Image));
            hitOverlay=layer.GetComponent<Image>();
            layer.transform.SetParent(Page("Fight"),false);
            layer.transform.SetAsFirstSibling();
            hitOverlay.rectTransform.sizeDelta=new Vector2(2500,3200);
            hitOverlay.raycastTarget=false;
            CreateParticles();
        }
        hitOverlay.color=Color.clear;
        HideBurst();
    }
    [Header("Sword audio")]
    public AudioClip[] swings, clangs;
    bool swingQueued;
    static bool Striking(Fighter f) => f.last>=Move.Left && f.last<=Move.Up;
    void PlayVariation(AudioClip[] clips)
    {
        PlayClip(clips[Random.Range(0,clips.Length)]);
    }
    void Impact()
    {
        swingQueued=Striking(Me)||Striking(Rival);
        pendingImpact=Me.last!=Move.None || Rival.last!=Move.None;
    }
    static float Ease(float start,float end,float time)
    {
        return Mathf.SmoothStep(0,1,Mathf.InverseLerp(start,end,time));
    }
    void Animate(float now)
    {
        float elapsed=AnimationSeconds+now-reveal;
        // Keep the contact frame nearly still for 100 ms, then blend back to guard.
        if(duel.clash) elapsed-=Mathf.Clamp(elapsed-Contact,0,.1f)*.94f;
        float after=elapsed-Contact;
        if(pendingImpact && swingQueued && elapsed>=.316f)
        {
            PlayVariation(swings);
            swingQueued=false;
        }
        if(pendingImpact && after>=0)
        {
            pendingImpact=false;
            RefreshFight();
            bool parried=(Striking(Me) && Rival.Blocks(Me.last) && Rival.ability!=Ability.Dodge) ||
                         (Striking(Rival) && Me.Blocks(Rival.last) && Me.ability!=Ability.Dodge);
            if(duel.clash || parried)
            {
                if(clashSound) PlayClip(clashSound);
                else PlayVariation(clangs);
            }
            if(Me.damageTaken+Rival.damageTaken>0) PlayClip(attackSound);
            if(duel.clash) Burst(true,false,now);
            else if(Me.damageTaken>0 || Rival.damageTaken>0)
            {
                audioSource.PlayOneShot(hurtSound,hurtVolume);
                Burst(false,Me.damageTaken>0,now);
            }
        }
        float flash=after<0?0:1-Ease(.035f,.255f,after);
        float recoil=Ease(0,.075f,after)*(1-Ease(.075f,.45f,after));
        Pose(playerRig,Me,elapsed,flash,recoil,true);
        Pose(enemyRig,Rival,elapsed,flash,recoil,false);
        hitOverlay.color=new Color(1,0,0,Me.damageTaken>0?.21f*flash:0);
        UpdateBurst(now-burstTime);
    }
    void Pose(Rig rig,Fighter f,float time,float flash,float recoil,bool local)
    {
        var actor=rig.actor;
        bool hit=f.damageTaken>0;
        if(!hit) recoil=0;
        rig.Flash(hitColor,hit?flash:0);
        float wind=Ease(0,.34f,time);
        float cut=Ease(.34f,.57f,time);
        float reset=1-Ease(.60f,1f,time);
        float reach=Ease(.31f,.5f,time)*reset;
        float arc=(wind-2*cut)*reset;
        float guard=wind*reset;
        bool upper=f.last==Move.Up;
        bool skill=f.last==Move.Skill;
        bool dodge=skill && f.ability==Ability.Dodge;
        bool attack=f.last!=Move.None && !skill;
        float side=f.last==Move.Left?-1:f.last==Move.Right?1:0;
        float twist=side*arc;
        float raise=upper?wind*(1-cut)*reset:0;
        float thrust=attack?reach:skill && f.ability==Ability.Bash?reach*.55f:0;
        float block=skill && !dodge?guard:0;
        float retreat=(attack?wind*(1-cut)*reset*.12f:0)+recoil*.23f;
        // The camera rig faces the opposite way and has less space for its swing.
        float travel=thrust*.69f-retreat;
        actor.transform.localPosition=rig.start+new Vector3(
            dodge?guard*(local?.14f:.61f):0,-.06f*reach,
            local?travel*.24f:-travel);
        actor.body.localRotation=Quaternion.Euler(9*recoil-7*thrust,twist*(local?19:32),-7*recoil);
        float lift=raise*(local?42:94)+guard*(attack?18:0)+block*36-12*recoil;
        float sweep=twist*(local?36:58);
        actor.rightArm.localRotation=Quaternion.Euler(lift,sweep,-twist*27)*rig.main;
        bool heavy=f.ability==Ability.Parry || f.ability==Ability.Heal;
        actor.leftArm.localRotation=Quaternion.Euler(heavy?lift:block*51-9*reach,
            heavy?sweep:9*reach,heavy?-twist*27:0)*rig.off;
        actor.mounts[0].localRotation=Quaternion.Euler(raise*28-reach*(local?21:48),0,
            twist*54+block*48)*rig.weapon;
    }
    void CreateParticles()
    {
        sparks=new Material(Shader.Find("UI/Default")) {color=new Color(1,.68f,.16f)};
        blood=new Material(sparks) {color=new Color(.8f,.018f,.033f)};
        particles=new Transform[48];
        velocities=new Vector3[particles.Length];
        for(int i=0;i<particles.Length;i++)
        {
            var bit=GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(bit.GetComponent<Collider>());
            bit.name="Impact particle";
            bit.transform.SetParent(transform);
            bit.SetActive(false);
            particles[i]=bit.transform;
        }
    }
    void HideBurst()
    {
        for(int i=0;i<activeCount;i++) particles[i].gameObject.SetActive(false);
        activeCount=0;
    }
    void Burst(bool clash,bool localHit,float now)
    {
        HideBurst();
        burstTime=now;
        int count=Mathf.Clamp(bloodDrops,0,24);
        activeCount=clash?18:count*(localHit && Rival.damageTaken>0?2:1);
        for(int i=0;i<activeCount;i++)
        {
            bool near=!clash && localHit && i<count;
            var bit=particles[i];
            bit.gameObject.SetActive(true);
            bit.GetComponent<Renderer>().sharedMaterial=clash?sparks:blood;
            bit.position=clash?view.transform.position+Vector3.forward*2:
                near?view.transform.position+new Vector3(.06f,-.12f,.92f):
                model.transform.position+new Vector3(0,1.32f,-.43f);
            velocities[i]=new Vector3(Random.Range(-1.6f,1.6f),Random.Range(-.55f,1.75f),
                Random.Range(-.85f,.2f))*(near?.46f:clash?1.6f:1);
            bit.localScale=Vector3.one*(near?.014f:clash?.012f:.033f);
        }
    }
    void UpdateBurst(float age)
    {
        if(age>.4f || screen!="Fight"){HideBurst(); return;}
        float dt=Time.unscaledDeltaTime;
        for(int i=0;i<activeCount;i++)
        {
            var bit=particles[i];
            velocities[i].y-=dt*6;
            bit.position+=velocities[i]*dt;
            bit.rotation=Quaternion.LookRotation(velocities[i]);
            float width=bit.localScale.x;
            bit.localScale=new Vector3(width,width,width*(duel.clash?7:2.2f)*(1-age/.4f));
        }
    }
    void OnDestroy()
    {
        if(sparks) Destroy(sparks);
        if(blood) Destroy(blood);
    }
    // A short falling voiced grunt with three vocal formants and a breath tail.
    AudioClip Grunt()
    {
        const int rate=24000;
        var samples=new float[8160];
        var random=new System.Random(53);
        float phase=0, peak=.001f;
        for(int i=0;i<samples.Length;i++)
        {
            float t=i/(float)rate;
            float pitch=133+29*Ease(0,.025f,t)-77*Ease(.025f,.23f,t)+4*Mathf.Sin(t*107);
            phase+=2*Mathf.PI*pitch/rate;
            float noise=(float)random.NextDouble()*2-1;
            float voice=0;
            for(int n=1;n<=32;n++)
            {
                float hz=n*pitch;
                float gain=.65f/n+Band(hz,580-170*Ease(.08f,.24f,t),95)
                    +.35f*Band(hz,1100,155)+.13f*Band(hz,2460,210);
                voice+=gain*Mathf.Sin(n*phase);
            }
            float envelope=Ease(0,.018f,t)*(1-Ease(.055f,.325f,t));
            samples[i]=envelope*(voice*(.84f+.12f*Mathf.Sin(phase*.5f)+noise*.12f)
                +noise*(.12f+.55f*Ease(.14f,.27f,t)));
            peak=Mathf.Max(peak,Mathf.Abs(samples[i]));
        }
        for(int i=0;i<samples.Length;i++) samples[i]=.94f*samples[i]/peak;
        var clip=AudioClip.Create("Ugh",samples.Length,1,rate,false);
        clip.SetData(samples,0);
        return clip;
    }
    static float Band(float frequency,float center,float width)
    {
        float distance=(frequency-center)/width;
        return 1/(1+distance*distance);
    }

    void PlayClip(AudioClip clip){ if(clip) audioSource.PlayOneShot(clip); }
    static AudioClip[] LoadSet(string name)
    {
        var clips=new AudioClip[3];
        for(int i=0;i<clips.Length;i++) clips[i]=Resources.Load<AudioClip>("Combat/"+name+i);
        return clips;
    }
    void PrepareSounds()
    {
        if(!hurtSound) hurtSound=Grunt();
        if(swings==null || swings.Length==0) swings=LoadSet("Swing");
        if(clangs==null || clangs.Length==0) clangs=LoadSet("Steel");
        if(!attackSound) attackSound=Resources.Load<AudioClip>("Combat/Impact");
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
