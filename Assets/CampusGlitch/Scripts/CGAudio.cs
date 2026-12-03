using UnityEngine;
namespace CampusGlitch {
public class CGAudio:MonoBehaviour {
 public static string Caption {get;private set;}="";
 public static float CaptionUntil {get;private set;}
 public static void Describe(string name){
   string text=name=="Jump"?"":name=="Attack"?"[Ataque]":name=="Damage"?"[Golpe recibido]":name=="Pickup"?"[Fragmento recuperado]":name=="Checkpoint"?"[Señal restaurada]":name=="Win"?"[Victoria]":name=="Denied"?"[Acceso denegado]":"";
   if(text.Length==0)return;Caption=text;CaptionUntil=Time.unscaledTime+1.8f;
 }
 public static CGAudio Instance;AudioSource music,alternate,fx,ui;float crossfade=1;int zone=-2;
 readonly float[] a=new float[128],b=new float[128],c=new float[128];
 void Awake(){Instance=this;music=gameObject.AddComponent<AudioSource>();fx=gameObject.AddComponent<AudioSource>();ui=gameObject.AddComponent<AudioSource>();alternate=gameObject.AddComponent<AudioSource>();alternate.playOnAwake=false;alternate.loop=true;music.playOnAwake=false;music.loop=true;fx.playOnAwake=ui.playOnAwake=false;
   music.clip=Resources.Load<AudioClip>("CG/Sound/Music");music.volume=.4f;if(music.clip!=null)music.Play();}
 void Update(){var options=CGSettingsRuntime.Options;crossfade=Mathf.MoveTowards(crossfade,1,Time.unscaledDeltaTime/1.4f);music.volume=.4f*options.musicVolume*Mathf.Sin(crossfade*Mathf.PI*.5f);alternate.volume=.4f*options.musicVolume*Mathf.Cos(crossfade*Mathf.PI*.5f);if(crossfade>=1&&alternate.isPlaying)alternate.Stop();fx.volume=options.effectsVolume;ui.volume=options.interfaceVolume;CGSettingsRuntime.Audio();}
 public static void SetZone(int level){if(Instance!=null)Instance.ChangeZone(level);}
 void ChangeZone(int level){if(zone==level)return;zone=level;var clip=Resources.Load<AudioClip>(level<0?"CG/Sound/Music":"CG/Sound/V2/Level"+(level+1).ToString("00"));if(clip==null)return;
  var previous=alternate;alternate=music;music=previous;music.clip=clip;music.volume=0;music.Play();crossfade=0;
 }
 public static bool Play(string name){Describe(name);if(Instance==null)return false;AudioClip clip=Resources.Load<AudioClip>("CG/Sound/"+name);if(clip==null)return false;Instance.fx.volume=CGSettingsRuntime.Options.effectsVolume;Instance.fx.PlayOneShot(clip,.8f);return true;}
 public static void Spectrum(float[] result){
   if(Instance==null){System.Array.Clear(result,0,result.Length);return;}var self=Instance;self.music.GetSpectrumData(self.a,0,FFTWindow.BlackmanHarris);self.fx.GetSpectrumData(self.b,0,FFTWindow.BlackmanHarris);self.ui.GetSpectrumData(self.c,0,FFTWindow.BlackmanHarris);
   for(int i=0;i<result.Length;i++){int bin=Mathf.Min(127,1+i*3);result[i]=CGSettingsRuntime.Options.muted?0:Mathf.Clamp01(Mathf.Sqrt(self.a[bin]+self.b[bin]+self.c[bin])*5*CGSettingsRuntime.Master);}
 }
 static AudioClip menuMove,menuConfirm;
 public static void Menu(bool confirm=false){
   if(Instance==null)return;var clip=confirm?menuConfirm:menuMove;
   if(clip==null){int count=confirm?2205:1102;var samples=new float[count];
     for(int i=0;i<count;i++){float t=i/22050f,envelope=Mathf.Pow(1-i/(float)count,2);samples[i]=Mathf.Sin(2*Mathf.PI*(confirm?880:560)*t)*envelope*.14f;}
     clip=AudioClip.Create(confirm?"Menu_Confirmar":"Menu_Navegar",count,1,22050,false);clip.SetData(samples,0);clip.hideFlags=HideFlags.HideAndDontSave;
     if(confirm)menuConfirm=clip;else menuMove=clip;
   }
   Instance.ui.volume=CGSettingsRuntime.Options.interfaceVolume;Instance.ui.PlayOneShot(clip,.6f);
 }
 void OnDestroy(){if(Instance==this)Instance=null;}
}
}
