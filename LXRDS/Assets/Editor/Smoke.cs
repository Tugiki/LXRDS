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
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/LXRDS.unity");
        SessionState.SetInt(Key,1);
        EditorApplication.EnterPlaymode();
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
