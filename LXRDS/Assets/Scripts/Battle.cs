using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.Collections;
using System.Text;

public partial class Game
{
    Duel duel;
    Move choice;
    bool online;
    int seat, session;
    float deadline, reveal;
    Fighter Me => duel.fighters[seat];
    Fighter Rival => duel.fighters[1-seat];
    void MatchStatus(string message)
    {
        Say("Match/Status",message);
        Get<Button>("Match/Join").interactable=!online;
        Get<InputField>("Match/Code").interactable=!online;
    }
    void Practice()
    {
        online=false;
        seat=0;
        Begin(new Duel { fighters=new[]{catalog.Create(selected,loadout,wins),catalog.Create(selected,loadout,wins)} });
        deadline=Time.unscaledTime+duel.duration*.001f+Duel.ClashSeconds;
    }
    void Begin(Duel state)
    {
        Show("Fight");
        duel=state;
        choice=Move.None;
        model=Spawn(Rival.hero,Rival.gear);
        arms=Spawn(Me.hero,Me.gear);
        foreach(Renderer part in arms.GetComponentsInChildren<Renderer>())
            part.enabled=part.transform.IsChildOf(arms.leftArm)||part.transform.IsChildOf(arms.rightArm);
        arms.transform.SetParent(view.transform,false);
        arms.transform.localPosition=new Vector3(0,-1.354f,.488f);
        arms.transform.localRotation=Quaternion.Euler(0,180,0);
        reveal=0;
        RememberPose();
        Animate(Time.unscaledTime);
        InitHud();
        RefreshFight();
    }
    void Choose(Move move)
    {
        float now=Time.unscaledTime;
        if(screen!="Fight" || now<reveal || duel.Finished || choice!=Move.None ||
           !Duel.CanChoose((deadline-now)*1000) || !Me.Allows(move)) return;
        choice=move;
        PlayClip(buttonSound);
        RefreshFight();
        if(online) StartCoroutine(SubmitNow(duel.round,move));
    }
    IEnumerator SubmitNow(int round,Move move)
    {
        // Do not wait for an in-flight status request. Polling also retries this choice.
        using(var req=Post(new Request{token=token,command="poll",round=round,move=move}))
            yield return req.SendWebRequest();
    }
    void RefreshFight()
    {
        if(!pendingImpact)
        {
            myBar.Sync(Me.health);
            rivalBar.Sync(Rival.health);
        }
        Say("Fight/Round","TUR  "+duel.round+(Me.empowered?"    •    KRİTİK":""));
        foreach(Move m in new[]{Move.Left,Move.Right,Move.Up,Move.Skill})
        {
            var button=Get<Button>("Fight/"+m);
            button.interactable=lastBeat==0 && choice==Move.None && Me.Allows(m);
            var colors=button.colors;
            colors.fadeDuration=.035f;
            colors.disabledColor=choice==m?Color.white:new Color(.52f,.52f,.56f,.72f);
            button.colors=colors;
            button.transform.localScale=Vector3.one*(choice==m?1.14f:1);
            button.image.color=choice==m?new Color(.21f,.71f,.68f):
                m==Move.Skill?new Color(.97f,.74f,.37f):new Color(.09f,.15f,.23f);
        }
        Say("Fight/Up/Caption",Me.upLock>0?Me.upLock.ToString():"↑");
        Say("Fight/Skill/Caption",heroes[Me.hero].skill+(Me.skillLock>0?"  "+Me.skillLock:""));
    }
    void Resolve()
    {
        choice=Move.None;
        reveal=Time.unscaledTime+AnimationSeconds;
        Impact();
        RefreshFight();
    }
    void Update()
    {
        float now=Time.unscaledTime;
        LightBraziers(now);
        if(screen=="Intro") Get<Text>("Intro/Continue/Caption").color=new Color(1,.94f,.8f,.63f+.37f*Mathf.Sin(now*3));
        if(screen!="Fight")
        {
            if(model){model.body.localPosition=Vector3.up*(1+.012f*Mathf.Sin(now*2));Ready(model,now);}
            return;
        }
        float left=deadline-now;
        Animate(now);
        TickHud(now,left);
        if(now<reveal) return;
        if(duel.Finished)
        {
            online=false;
            End(Me.health==Rival.health?"Berabere":Me.health>0?"Zafer":"Yenilgi");
            return;
        }
        if(left<=0 && !online)
        {
            var bot=(Move)Random.Range(1,5);
            duel.Resolve(choice,Rival.Allows(bot)?bot:Move.Left);
            Resolve(); deadline=reveal+duel.duration*.001f+Duel.ClashSeconds;
        }
    }
    void End(string message)
    {
        Save(); Show("Result"); Say("Result/Outcome",message);
    }
    void Join()
    {
        string code=Get<InputField>("Match/Code").text;
        if(code.Length!=0 && code.Length!=5){ MatchStatus("Oda kodu 5 haneli olmalı."); return; }
        online=true; duel=null; choice=Move.None;
        MatchStatus("Rakip aranıyor…");
        StartCoroutine(Poll(++session,code));
    }
    UnityWebRequest Post(Request data)
    {
        var req=new UnityWebRequest(server+"/play","POST");
        req.uploadHandler=new UploadHandlerRaw(Encoding.UTF8.GetBytes(JsonUtility.ToJson(data)));
        req.downloadHandler=new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type","application/json");
        req.timeout=3;
        return req;
    }
    IEnumerator Poll(int id,string code)
    {
        bool first=true;
        while(online && id==session)
        {
            var request=new Request{token=token,command=first?"join":"poll",code=code,
                hero=selected,gear=loadout,round=duel?.round??0,move=choice};
            float sent=Time.unscaledTime;
            using(var req=Post(request))
            {
                yield return req.SendWebRequest();
                if(id!=session) yield break;
                if(req.result!=UnityWebRequest.Result.Success)
                {
                    online=false;
                    if(duel==null) MatchStatus("Bağlantı veya profil hatası. Ayarları kontrol et.");
                    else End("Bağlantı kesildi");
                    yield break;
                }
                var state=JsonUtility.FromJson<Snapshot>(req.downloadHandler.text);
                if(first || wins!=state.wins)
                {
                    token=state.token; wins=state.wins; Save(); first=false;
                }
                if(state.duel!=null && state.duel.fighters!=null && state.duel.fighters.Length==2)
                {
                    seat=state.seat;
                    if(duel==null) Begin(state.duel);
                    else if(duel.round!=state.duel.round || state.duel.Finished)
                    {
                        duel=state.duel; Resolve();
                    }
                    float estimated=(sent+Time.unscaledTime)*.5f+state.remaining*.001f;
                    // Freeze the synchronized deadline near the window to avoid reopening input.
                    if(request.round!=state.duel.round || deadline-Time.unscaledTime>.65f)
                        deadline=estimated;
                    if(duel.Finished){online=false; yield break;}
                }
            }
            yield return new WaitForSecondsRealtime(duel==null?.18f:.045f);
        }
    }
    void Leave()
    {
        if(!online) return;
        online=false; session++;
        StartCoroutine(Forfeit());
    }
    IEnumerator Forfeit()
    {
        using(var req=Post(new Request{token=token,command="quit"})) yield return req.SendWebRequest();
    }
    void OnApplicationPause(bool paused)
    {
        if(paused && online){ Leave(); if(screen=="Fight") End("Hükmen yenilgi"); else MatchStatus(""); }
    }
}
