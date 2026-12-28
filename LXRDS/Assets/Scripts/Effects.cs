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
    Vector3 stance;
    [Range(0,.65f)] public float attackStep=.46f;

    void StepForward(float t)
    {
        bool attack=Striking(Me) || (Me.last==Move.Skill && Me.ability==Ability.Bash);
        float stride=attack?Ease(.12f,Contact,t)*(1-Ease(.58f,1,t)):0;
        float lift=.032f*Mathf.Sin(Mathf.PI*stride)-.023f*stride;
        view.transform.position=stance+new Vector3(0,lift,attackStep*stride);
    }
    Image hitOverlay;
    Transform[] particles;
    Vector3[] velocities;
    readonly Vector3[] origins=new Vector3[48];
    readonly float[] radius=new float[48];
    Material sparks, blood;
    int activeCount;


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
                if(colored) tint.SetColor("_Color",Color.LerpUnclamped(Color.white,new Color(2.45f,.27f,.22f),amount));
                part.SetPropertyBlock(colored?tint:null);
            }
        }
    }
    void RememberPose()
    {
        stance=view.transform.position;
        playerRig=new Rig(arms);
        PrepareTrails();
        enemyRig=new Rig(model);
        pendingImpact=false;
        if(!hitOverlay)
        {
            var layer=new GameObject("Damage flash",typeof(RectTransform),typeof(Image));
            hitOverlay=layer.GetComponent<Image>();
            layer.transform.SetParent(Page("Fight"),false);
            layer.transform.SetAsFirstSibling();
            ApplyVignette();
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
        // Slow only the blades, footwork and sparks. The server clock never changes.
        if(duel.clash && elapsed>Contact)
        {
            float t=elapsed-Contact;
            // 55% speed for 160 ms, smoothly return to full speed over 100 ms.
            float blend=Mathf.Clamp01((t-.16f)/.1f);
            elapsed-=.45f*(Mathf.Min(t,.16f)+.1f*blend*(1-.5f*blend));
        }
        StepForward(elapsed);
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
        float flash=after<0?0:1-Ease(.085f,.345f,after);
        float recoil=Ease(0,.075f,after)*(1-Ease(.075f,.45f,after));
        Pose(playerRig,Me,elapsed,flash,recoil,true);
        Pose(enemyRig,Rival,elapsed,flash,recoil,false);
        SweepTrails(elapsed);
        ShowImpact(after,now);
        float age=after;
        if(duel.clash && age>=0)
        {
            float kick=1-Ease(0,.19f,age);
            view.transform.localRotation*=Quaternion.Euler(-1.6f*kick,0,1.15f*kick*Mathf.Cos(age*52));
            sparks.color=Color.Lerp(new Color(1,.48f,.065f),new Color(1,1,.83f),1-Ease(0,.14f,age));
        }
        UpdateBurst(Mathf.Max(0,age));
    }
    void CreateParticles()
    {
        sparks=new Material(Shader.Find("UI/Default")) {color=new Color(1,.68f,.16f)};
        blood=new Material(sparks) {color=new Color(.66f,.011f,.025f)};
        particles=new Transform[48];
        velocities=new Vector3[particles.Length];
        for(int i=0;i<particles.Length;i++)
        {
            var bit=GameObject.CreatePrimitive(PrimitiveType.Sphere);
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

        int count=Mathf.Clamp(bloodDrops,0,24);
        activeCount=clash?42:count*(localHit && Rival.damageTaken>0?2:1);
        for(int i=0;i<activeCount;i++)
        {
            bool near=!clash && localHit && i<count;
            var bit=particles[i];
            bit.gameObject.SetActive(true);
            bit.GetComponent<Renderer>().sharedMaterial=clash?sparks:blood;
            bit.position=clash?view.transform.position+new Vector3(0,.146f,1.79f):
                near?view.transform.position+new Vector3(-.123f,-.096f,.88f):
                new Vector3(Me.last==Move.Left?-.144f:.144f,Me.last==Move.Up?1.55f:1.25f,-1.08f);
            velocities[i]=new Vector3(Random.Range(-1.6f,1.6f),Random.Range(-.55f,1.75f),
                Random.Range(-.85f,.2f))*(near?.46f:clash?1.6f:1);
            if(clash)
            {
                float angle=Random.Range(0,Mathf.PI*2);
                velocities[i]=new Vector3(Mathf.Cos(angle),Mathf.Sin(angle)*.69f+.25f,Random.Range(-.36f,.36f))*Random.Range(1.3f,4.9f);
            }
            origins[i]=bit.position+Random.insideUnitSphere*(near?.029f:.074f);
            radius[i]=(near?.012f:clash?.012f:.027f)*Random.Range(.51f,1.3f);
        }
    }
    void UpdateBurst(float age)
    {
        if(age>.57f || screen!="Fight"){HideBurst(); return;}

        for(int i=0;i<activeCount;i++)
        {
            var bit=particles[i];
            bit.position=origins[i]+velocities[i]*age-Vector3.up*(3*age*age);
            bit.rotation=Quaternion.LookRotation(velocities[i]-Vector3.up*(6*age));
            float width=radius[i]*(1-Ease(.27f,.57f,age));
            bit.localScale=new Vector3(width,width,width*(duel.clash?7:2.65f)*(1-age/.57f));
        }
    }
    void OnDestroy()
    {
        ClearTrails();
        if(wound) Destroy(wound);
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
