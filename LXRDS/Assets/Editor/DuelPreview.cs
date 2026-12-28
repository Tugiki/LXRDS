using UnityEditor.Media;
using UnityEngine;
using UnityEngine.UI;
using Unity.Collections;
using System;
using System.Reflection;
using System.IO;

// Deterministic preview: the game renders each frame and the soundtrack uses
// the same clips as live combat. No recording device or network is needed.
static class DuelPreview
{
    const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    const int Rate=48000, Fps=60, Frames=633;
    static void Mix(float[] track, AudioClip clip,float start,float gain)
    {
        var data=new float[clip.samples*clip.channels];
        if(!clip.GetData(data,0)) throw new Exception("Cannot read "+clip.name);
        int offset=Mathf.RoundToInt(start*Rate);
        for(int i=0;i+offset<track.Length;i++)
        {
            int n=(int)((long)i*clip.frequency/Rate);
            if(n>=clip.samples) break;
            track[offset+i]+=gain*data[n*clip.channels];
        }
    }
    public static void Record(Game game,Duel duel,string file)
    {
        var video=new VideoTrackAttributes{width=720,height=1440,frameRate=new MediaRational(Fps),includeAlpha=false};
        var audio=new AudioTrackAttributes{sampleRate=new MediaRational(Rate),channelCount=2,language="tr"};
        var track=new float[Rate*Frames/Fps];
        Mix(track,game.hud.tick,0,.25f); Mix(track,game.hud.finalTick,1,.25f);
        Mix(track,game.hud.release,2,.22f);
        Mix(track,game.swings[0],2.816f,.78f); Mix(track,game.clangs[0],2.96f,.85f);
        Mix(track,game.hud.tick,3.60f,.25f); Mix(track,game.hud.finalTick,4.10f,.25f);
        Mix(track,game.hud.release,5.1f,.22f);
        Mix(track,game.swings[2],5.916f,.78f); Mix(track,game.attackSound,6.06f,.7f);
        Mix(track,game.hurtSound,6.075f,.66f);
        Mix(track,game.hud.tick,6.71f,.25f); Mix(track,game.hud.finalTick,7.7f,.25f);
        Mix(track,game.hud.release,8.7f,.22f);
        Mix(track,game.swings[1],9.516f,.78f); Mix(track,game.attackSound,9.66f,.7f);
        Mix(track,game.hurtSound,9.675f,.66f);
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
        var tex=new Texture2D(720,1440,TextureFormat.RGBA32,false);
        var type=typeof(Game);
        var tick=type.GetMethod("TickHud",Private);
        var animate=type.GetMethod("Animate",Private);
        var stage=type.GetMethod("LightBraziers",Private);
        var reveal=type.GetField("reveal",Private);
        float start=Time.unscaledTime;
        type.GetField("lastBeat",Private).SetValue(game,-1);
        using(var encoder=new MediaEncoder(file,video,audio))
        using(var samples=new NativeArray<float>(2*Rate/Fps,Allocator.Persistent))
        {
            for(int i=0;i<Frames;i++)
            {
                float t=(float)i/Fps;
                if(i==150 || i==336 || i==552)
                {
                    duel.Resolve(i==150?Move.Left:i==336?Move.Up:Move.None,i==150?Move.Left:i==336?Move.None:Move.Right);
                    type.GetMethod("Resolve",Private).Invoke(game,null);
                    reveal.SetValue(game,start+t+1.1f);
                }
                if(i==316 || i==131)
                {
                    type.GetField("choice",Private).SetValue(game,i==131?Move.Left:Move.Up);
                    type.GetMethod("RefreshFight",Private).Invoke(game,null);
                }
                stage.Invoke(game,new object[]{start+t});
                animate.Invoke(game,new object[]{start+t});

                if(i==364 || i==580)
                {
                    foreach(string field in new[]{"myBar","rivalBar"})
                    {
                        var meter=type.GetField(field,Private).GetValue(game);
                        meter.GetType().GetField("changedAt",Private).SetValue(meter,start+t);
                    }
                }
                tick.Invoke(game,new object[]{start+t,(i<150?2.5f:i<336?5.6f:i<552?9.2f:12.8f)-t});
                Canvas.ForceUpdateCanvases();
                cam.Render();
                RenderTexture.active=rt;
                tex.ReadPixels(new Rect(0,0,720,1440),0,0);
                tex.Apply();
                if(!encoder.AddFrame(tex)) throw new Exception("Cannot encode frame "+i);
                var buffer=samples;
                for(int j=0;j<samples.Length;j++) buffer[j]=Mathf.Clamp(track[i*(Rate/Fps)+j/2],-.98f,.98f);
                if(!encoder.AddSamples(samples)) throw new Exception("Cannot encode sound");
            }
        }
        RenderTexture.active=null;
        cam.targetTexture=null;
        RenderTexture.ReleaseTemporary(rt);
        UnityEngine.Object.Destroy(tex);
        canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        Debug.Log("PASS 633 video frames with audio");
    }
}
