#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
namespace CampusGlitch.Editor {
[InitializeOnLoad] public static class CGV2FunctionalQA {
 [Serializable] public class Row {public int level;public string status,scope;public int objectives;public bool fallCheckpoint,gameOverRecovery;}
 [Serializable] public class Report {public string engine,saveIsolation;public Row[] results;}
 static CGProgress original;static FieldInfo directory;static object oldDirectory;static readonly List<Row> rows=new List<Row>();
 static bool active,passed,fallPassed,recoveryPassed;static int level,goal,phase;static double next;static CGGame game;static CGWorld world;
 static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
 static CGV2FunctionalQA(){AssemblyReloadEvents.beforeAssemblyReload+=Restore;EditorApplication.playModeStateChanged+=s=>{if(s==PlayModeStateChange.ExitingPlayMode)Restore();};}
 public static string StartRun(){
  if(!Application.isPlaying||active)throw new InvalidOperationException("Inicia Play y espera cualquier QA anterior.");
  original=CGStore.Data;directory=typeof(CGStore).GetField("TestSaveDirectory",BindingFlags.Static|BindingFlags.NonPublic);oldDirectory=directory.GetValue(null);
  directory.SetValue(null,Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),".codex","qa","CampusGlitchV2_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")));
  CGStore.Data=new CGProgress{latestUnlocked=8,extraUnlocked=true,reduceFlash=true};CGStore.Data.settings.reduceMotion=true;
  Directory.CreateDirectory("Docs/QA/V2");rows.Clear();active=true;phase=goal=level=0;next=0;EditorApplication.update+=Tick;return "QA iniciado; consultar funcional_unity.json.";
 }
 static void Capture(string suffix){ScreenCapture.CaptureScreenshot(Path.GetFullPath("Docs/QA/V2/Level"+(level+1).ToString("00")+"_"+suffix+"_automatizado.png"));}
 static void Tick(){
  if(!active||!Application.isPlaying){Restore();return;}if(EditorApplication.timeSinceStartup<next)return;next=EditorApplication.timeSinceStartup+.3;
  try {
   if(phase==0){game=UnityEngine.Object.FindFirstObjectByType<CGGame>();game.StartNetworkLevel(level);world=game.Hero.GetComponentInParent<CGWorld>();goal=0;passed=game.Missions.Count==0;phase=1;next+=.4;return;}
   if(phase==1){Capture("inicio");phase=2;return;}
   if(phase==2){if(goal>=world.Layout.objectives.Length){phase=5;return;}var spec=world.Layout.objectives[goal];var target=world.interactions.Find(t=>t.objective==spec);if(target==null){passed=false;goal++;return;}game.Hero.RespawnAt(spec.point-Vector2.up*.8f,true);game.InteractV2(target);phase=3;return;}
   if(phase==3){Capture("dialogo_"+goal);typeof(CGGame).GetMethod("EndConversation",Private).Invoke(game,new object[]{true});phase=4;return;}
   if(phase==4){var spec=world.Layout.objectives[goal];if(spec.kind!="explore"){var answer=typeof(CGGame).GetMethod("PuzzleAnswer",Private);if(spec.kind=="memory")answer.Invoke(game,new object[]{0});foreach(int choice in spec.solution)answer.Invoke(game,new object[]{choice});}passed&=game.Missions.IsDone(spec.id);goal++;phase=2;return;}
   if(phase==5){passed&=game.Missions.Finished;Capture("restaurado");game.InteractV2(world.interactions.Find(t=>t.kind=="checkpoint"));game.Hero.hearts=3;game.Hero.RespawnAt(new Vector3(world.checkpointPosition.x,-10,0),false);game.HandleHeroFall();fallPassed=game.Hero.hearts==2&&Vector2.Distance(game.Hero.transform.position,world.checkpointPosition)<.3f;game.Hero.hearts=1;game.Hero.RespawnAt(new Vector3(world.checkpointPosition.x,-10,0),false);game.HandleHeroFall();phase=7;return;}
   if(phase==7){Capture("derrota");typeof(CGGame).GetMethod("GameOverChoice",Private).Invoke(game,new object[]{0});recoveryPassed=game.Hero.hearts==3&&game.Playing&&Vector2.Distance(game.Hero.transform.position,world.checkpointPosition)<.3f;passed&=fallPassed&&recoveryPassed;phase=8;return;}
   if(phase==8){game.InteractV2(world.interactions.Find(t=>t.kind=="exit"));passed&=CGStore.Data.completed[level];phase=6;return;}
   if(phase==6){Capture("victoria");rows.Add(new Row{level=level+1,status=passed?"PASA":"FALLA",objectives=world.Layout.objectives.Length,fallCheckpoint=fallPassed,gameOverRecovery=recoveryPassed,scope="Interacciones, diálogo, entradas de puzle, restauración y salida con teletransporte; no recorrido humano."});if(++level<10){phase=0;return;}File.WriteAllText("Docs/QA/V2/funcional_unity.json",JsonUtility.ToJson(new Report{engine=Application.unityVersion,saveIsolation="Partida sintética temporal; original restaurada.",results=rows.ToArray()},true));Restore();game.StartNetworkLevel(0);}
  }catch(Exception error){File.WriteAllText("Docs/QA/V2/funcional_error.txt",error.ToString());Restore();Debug.LogException(error);}
 }
 static void Restore(){EditorApplication.update-=Tick;active=false;if(original==null)return;CGStore.Data=original;original=null;directory.SetValue(null,oldDirectory);Time.timeScale=1;}
}
}
#endif
