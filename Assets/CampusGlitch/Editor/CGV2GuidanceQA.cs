#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
namespace CampusGlitch.Editor {
public static class CGV2GuidanceQA {
 [Serializable] public class Row {public string level,status;public int guidedObjectives,puzzleSteps;public string[] failures;}
 [Serializable] public class Report {public string scope;public Row[] results;}
 public static string Run(){
  var rows=new List<Row>();
  foreach(var layout in CGLevelDesignV2.All){
   var state=new CGMissionState(layout);var failures=new List<string>();int guided=0,steps=0;
   foreach(var goal in layout.objectives){
    if(string.IsNullOrWhiteSpace(goal.routeHint)||string.IsNullOrWhiteSpace(goal.instruction)||string.IsNullOrWhiteSpace(goal.hint))failures.Add(goal.id+": ayuda incompleta");
    if(!state.Available(goal)&&string.IsNullOrWhiteSpace(CGLevelGuidance.Prerequisites(layout,state,goal)))failures.Add(goal.id+": dependencia sin nombre legible");
    for(int i=0;i<goal.solution.Length;i++){steps++;if(!CGLevelGuidance.StepHint(goal,i).Contains(goal.choices[goal.solution[i]]))failures.Add(goal.id+": pista no corresponde al paso "+i);}
   }
   for(int i=0;i<layout.objectives.Length&&!state.Finished;i++){
    var next=CGLevelGuidance.Next(layout,state);
    if(next==null||next.optional||!state.Available(next)||!state.Complete(next.id)){failures.Add("Plan detenido o apuntando a una tarea opcional");break;}guided++;
   }
   if(!state.Finished||CGLevelGuidance.Next(layout,state)!=null)failures.Add("El plan no termina en la salida");
   rows.Add(new Row{level=layout.id,status=failures.Count==0?"PASA":"FALLA",guidedObjectives=guided,puzzleSteps=steps,failures=failures.ToArray()});
  }
  string json=JsonUtility.ToJson(new Report{scope="Progresión del plan en diez niveles, dependencias legibles, pistas de cada respuesta y transición a salida. No sustituye comprensión con jugadores reales.",results=rows.ToArray()},true);
  Directory.CreateDirectory("Docs/QA/V2");File.WriteAllText("Docs/QA/V2/guia_unity.json",json);return json;
 }
}
}
#endif
