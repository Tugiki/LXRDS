using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.IO;

[InitializeOnLoad]
public static class Smoke
{
    const string Key="Lxrds.Smoke";
    static Smoke() { EditorApplication.update+=Step; }
    public static void Rebuild(){ Steelwork.Upgrade(); Run(); }
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/LXRDS.unity");
        SessionState.SetInt(Key,1);
        EditorApplication.EnterPlaymode();
    }
    static void Capture(Game game,string name)
    {
        var cam=game.view;
        var canvas=game.ui.GetComponent<Canvas>();
        var rt=RenderTexture.GetTemporary(720,1440,24);
        cam.targetTexture=rt;
        cam.aspect=.5f;
        canvas.renderMode=RenderMode.ScreenSpaceCamera;
        canvas.worldCamera=cam;
        canvas.planeDistance=.05f;
        canvas.GetComponent<CanvasScaler>().enabled=false;
        canvas.scaleFactor=1;
        if(game.ui.Find("Fight/Damage flash")) ((RectTransform)game.ui.Find("Fight/Damage flash")).sizeDelta=new Vector2(720,1440);
        Canvas.ForceUpdateCanvases();
        cam.Render();
        RenderTexture.active=rt;
        var tex=new Texture2D(720,1440,TextureFormat.RGB24,false);
        tex.ReadPixels(new Rect(0,0,720,1440),0,0);
        tex.Apply();
        string destination=Environment.GetEnvironmentVariable("LXRDS_PREVIEW");
        if(!string.IsNullOrEmpty(destination)) File.WriteAllBytes(Path.Combine(destination,name+".png"),tex.EncodeToPNG());
        UnityEngine.Object.Destroy(tex);
        RenderTexture.active=null;
        cam.targetTexture=null;
        RenderTexture.ReleaseTemporary(rt);
        canvas.renderMode=RenderMode.ScreenSpaceOverlay;
    }
    static void Step()
    {
        int step=SessionState.GetInt(Key,0);
        if(step==0 || !Application.isPlaying || Time.frameCount<8) return;
        try
        {
            Game game=UnityEngine.Object.FindAnyObjectByType<Game>();
            string[] clicks={"Intro/Continue","Lobby/Classes","Classes/Back","Lobby/Equipment","Gear/Slot0","Items/Back","Gear/Back","Lobby/Play","Modes/Practice","Fight/Left"};
            if(step<=clicks.Length)
            {
                var button=game.ui.Find(clicks[step-1]).GetComponent<Button>();
                if(!button.isActiveAndEnabled) throw new Exception(clicks[step-1]);
                button.onClick.Invoke();
                if(step==1) Capture(game,"lobby3d");
                if(step==2) Capture(game,"classes3d");
                if(step==4) Capture(game,"gear3d");
                if(step==10)
                {
                    const System.Reflection.BindingFlags flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
                    var duel=(Duel)typeof(Game).GetField("duel",flags).GetValue(game);
                    var tick=typeof(Game).GetMethod("TickHud",flags);
                    var animate=typeof(Game).GetMethod("Animate",flags);
                    float now=Time.unscaledTime;
                    animate.Invoke(game,new object[]{now});
                    tick.Invoke(game,new object[]{now,1.45f});
                    Capture(game,"fight3d");
                    var choice=typeof(Game).GetField("choice",flags);
                    var end=typeof(Game).GetField("deadline",flags);
                    var target=game.ui.Find("Fight/Left").gameObject;
                    var pointer=new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current);
                    void Press() => UnityEngine.EventSystems.ExecuteEvents.Execute(target,pointer,UnityEngine.EventSystems.ExecuteEvents.pointerDownHandler);
                    end.SetValue(game,now+.6f);
                    Press();
                    if((Move)choice.GetValue(game)!=Move.None) throw new Exception("Early move");
                    end.SetValue(game,now+.33f);
                    tick.Invoke(game,new object[]{now,.33f});
                    Capture(game,"window3d");
                    Press();
                    if((Move)choice.GetValue(game)!=Move.Left) throw new Exception("Missed press");
                    typeof(Game).GetMethod("Choose",flags).Invoke(game,new object[]{Move.Right});
                    if((Move)choice.GetValue(game)!=Move.Left) throw new Exception("Choice overwritten");
                    choice.SetValue(game,Move.None);
                    end.SetValue(game,now);
                    Press();
                    if((Move)choice.GetValue(game)!=Move.None) throw new Exception("Late move");
                    Debug.Log("PASS clash press timing and lock");
                    string movie=Environment.GetEnvironmentVariable("LXRDS_RECORD");
                    if(!string.IsNullOrEmpty(movie)){DuelPreview.Record(game,duel,movie);EditorApplication.Exit(0);return;}
                    foreach(var moves in new[]{new[]{Move.Left,Move.None},new[]{Move.None,Move.Right},new[]{Move.Right,Move.Left},new[]{Move.Left,Move.Left}})
                    {
                        duel.Resolve(moves[0],moves[1]);
                        typeof(Game).GetMethod("Resolve",flags).Invoke(game,null);
                        if(moves[1]==Move.Right){
                            animate.Invoke(game,new object[]{now+.3f});
                            Capture(game,"coil3d");
                        }
                        animate.Invoke(game,new object[]{now+.58f});
                        tick.Invoke(game,new object[]{now+.58f,2.1f});
                        var hit=game.ui.Find("Fight/Damage flash").GetComponent<Image>();
                        bool me=moves[1]!=Move.None && !duel.clash;
                        bool foe=moves[0]!=Move.None && !duel.clash;
                        if((hit.color.a>0)!=me || game.ui.Find("Fight/Player hit").GetComponent<Text>().enabled!=me ||
                           game.ui.Find("Fight/Enemy hit").GetComponent<Text>().enabled!=foe) throw new Exception("Wrong damage target");
                        Capture(game,duel.clash?"clash3d":me?foe?"both3d":"self3d":"enemy3d");
                        animate.Invoke(game,new object[]{now+1.15f});
                        if(hit.color.a!=0) throw new Exception("Red vignette did not clear");
                    }
                    Debug.Log("PASS damage attribution and recovery");
                    var rival=(Hero)typeof(Game).GetField("model",flags).GetValue(game);
                    Vector3 start=game.view.transform.position;
                    foreach(var move in new[]{Move.Left,Move.Right,Move.Up})
                    foreach(bool clash in new[]{false,true})
                    {
                        duel.fighters[0].last=clash?move:Move.None;
                        duel.fighters[1].last=move;
                        duel.clash=clash;
                        float longest=0, jump=0, angle=0, gap=0;
                        var blade=((Hero)typeof(Game).GetField("arms",flags).GetValue(game)).mounts[0];
                        Vector3 prev=Vector3.zero;
                        Quaternion rotation=Quaternion.identity;
                        for(int i=0;i<=66;i++)
                        {
                            animate.Invoke(game,new object[]{now+i/60f});
                            var hand=rival.mounts[0];
                            if(i>0){
                                jump=Mathf.Max(jump,Vector3.Distance(prev,hand.position-rival.transform.position));
                                angle=Mathf.Max(angle,Quaternion.Angle(rotation,hand.rotation));
                            }
                            rotation=hand.rotation;
                            prev=hand.position-rival.transform.position;
                            longest=Mathf.Max(longest,(hand.position-rival.rightArm.position).magnitude,
                                (rival.mounts[1].position-rival.leftArm.position).magnitude);
                            if(i==28 && Mathf.Abs(game.view.transform.position.z-start.z-(clash?game.attackStep:0))>.001f)
                                throw new Exception("Step timing");
                            if((i==18 || i==28 || i==38) && !clash) Capture(game,"pose"+move+i+"3d");
                            if(i==28 && clash) Capture(game,"contact"+move+"3d");
                            if(clash && (i==28 || i==41))
                            {
                                Vector3 point=blade.TransformPoint(Vector3.up*.68f);
                                float separation=Vector3.Distance(point,hand.TransformPoint(Vector3.up*.68f));
                                if(i==28) gap=separation;
                                else
                                {
                                    if(separation<gap+.25f) throw new Exception("Blades failed to rebound");
                                    Capture(game,"bounce"+move+"3d");
                                }
                            }
                        }
                        Debug.Log($"Motion {move} {clash} max reach {longest} jump {jump} angle {angle}");
                        if(Vector3.Distance(start,game.view.transform.position)>.001f || longest>.586f || jump>.16f || angle>40)
                            throw new Exception("Motion discontinuity");
                    }
                    Debug.Log("PASS step, rebound, recovery and arm continuity");
                    EditorApplication.Exit(0);
                }
                Debug.Log("PASS "+clicks[step-1]);
            }
            else
            {
                if(game.ui.Find("Fight/Round").GetComponent<Text>().text.StartsWith("TUR  2"))
                {
                    Debug.Log("PASS practice");
                    EditorApplication.Exit(0);
                }
                if(Time.realtimeSinceStartup>35) throw new Exception("Timeout");
                return;
            }
            SessionState.SetInt(Key,step+1);
        }
        catch(Exception e){Debug.LogException(e); EditorApplication.Exit(1);}
    }
}
