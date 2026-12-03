#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
namespace CampusGlitch.Editor {
public static class CGV2QA {
 [Serializable] public class Result {public string name,status,detail;}
 [Serializable] public class Report {public string engine;public Result[] results;}
 [MenuItem("Campus Glitch/V2/Validar misiones y puzles")]
 public static string Validate(){
  var results=new List<Result>();
  foreach(var def in CGLevelDesignV2.All){
   var state=new CGMissionState(def);bool pass=true;int events=0;state.Changed+=id=>events++;
   foreach(var goal in def.objectives){
    if(!state.Available(goal)){pass=false;continue;}
    if(goal.kind!="explore"){
     var session=new CGPuzzleSession(goal);session.ShowMemory=false;
     foreach(int input in goal.solution)session.Submit(input);
     pass&=session.Solved;
     session.Reset();pass&=!session.Solved&&session.Input.Count==0;
    }
    pass&=state.Complete(goal.id);pass&=!state.Complete(goal.id);
   }
   pass&=state.Finished&&events==def.objectives.Length;
   var saved=JsonUtility.FromJson<CGMissionSave>(JsonUtility.ToJson(state.Save(def.spawn,false)));
   var restored=new CGMissionState(def,saved);pass&=restored.Finished;
   results.Add(new Result{name=def.id+" objetivos, eventos únicos, puzles, persistencia",status=pass?"PASA":"FALLA",detail="Ejecutado en Unity "+Application.unityVersion});
  }
  string folder="Docs/QA/V2";Directory.CreateDirectory(folder);
  string json=JsonUtility.ToJson(new Report{engine=Application.unityVersion,results=results.ToArray()},true);File.WriteAllText(folder+"/misiones_unity.json",json);return json;
 }
 [MenuItem("Campus Glitch/V2/Abrir prototipo nivel 1")]
 public static void OpenPrototype(){if(!EditorApplication.isPlaying)UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/CampusGlitch/Scenes/SC_Level01.unity");}
}
}
#endif
