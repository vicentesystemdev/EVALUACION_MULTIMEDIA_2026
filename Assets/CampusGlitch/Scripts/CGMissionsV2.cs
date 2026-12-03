using System;
using System.Collections.Generic;
using UnityEngine;

namespace CampusGlitch {
[Serializable] public sealed class CGMissionSave {
 public string levelId; public int version=3; public string[] completed=new string[0];
 public Vector2 checkpoint; public bool hasCheckpoint;
}
public sealed class CGMissionState {
 readonly CGLevelLayout layout; readonly HashSet<string> done=new HashSet<string>();
 public event Action<string> Changed;
 public CGMissionState(CGLevelLayout definition,CGMissionSave save=null){
  layout=definition;
  if(save!=null&&save.version==3&&save.completed!=null)foreach(string id in save.completed)if(Array.Exists(layout.objectives,o=>o.id==id))done.Add(id);
 }
 public bool IsDone(string id){return done.Contains(id);}
 public bool Available(CGObjectiveSpec goal){
  if(string.IsNullOrEmpty(goal.requires))return true;
  foreach(string id in goal.requires.Split(','))if(!done.Contains(id.Trim()))return false;
  return true;
 }
 public bool Complete(string id){
  var goal=Array.Find(layout.objectives,o=>o.id==id);
  if(goal==null||!Available(goal)||!done.Add(id))return false;
  Changed?.Invoke(id);return true;
 }
 public int Count {get{int n=0;foreach(var o in layout.objectives)if(!o.optional&&done.Contains(o.id))n++;return n;}}
 public int Total {get{int n=0;foreach(var o in layout.objectives)if(!o.optional)n++;return n;}}
 public bool Finished {get{return Count==Total;}}
 public float Restoration {get{return Total==0?0:(float)Count/Total;}}
 public string Next {get{foreach(var o in layout.objectives)if(!o.optional&&!done.Contains(o.id)&&Available(o))return o.title;return Finished?"Accede al portal de salida":"Explora para recuperar conexiones";}}
 public CGMissionSave Save(Vector2 checkpoint,bool hasCheckpoint){var ids=new List<string>();foreach(var o in layout.objectives)if(done.Contains(o.id))ids.Add(o.id);return new CGMissionSave{levelId=layout.id,completed=ids.ToArray(),checkpoint=checkpoint,hasCheckpoint=hasCheckpoint};}
}
public sealed class CGPuzzleSession {
 public readonly CGObjectiveSpec Spec;
 public readonly List<int> Input=new List<int>();
 public int Mistakes {get;private set;}
 public bool ShowMemory=true;
 public bool Solved {get;private set;}
 public CGPuzzleSession(CGObjectiveSpec spec){Spec=spec;}
 public void Reset(){Input.Clear();Solved=false;ShowMemory=true;}
 public bool Submit(int choice){
  if(Solved||ShowMemory&&Spec.kind=="memory"||choice<0||Spec.choices==null||choice>=Spec.choices.Length)return false;
  int step=Input.Count;
  if(Spec.solution==null||step>=Spec.solution.Length)return false;
  if(Spec.solution[step]!=choice){Mistakes++;Input.Clear();return false;}
  Input.Add(choice);Solved=Input.Count==Spec.solution.Length;return true;
 }
 public string Progress {get{return string.Join(" → ",Input.ConvertAll(i=>Spec.choices[i]).ToArray());}}
}
// Interaction is tied to a world component and BOTH coordinates, including vertical levels.
public sealed class CGInteractionV2:MonoBehaviour {
 public string kind; public CGObjectiveSpec objective; public Vector2 point; public float radius=1.6f;
 public bool InReach(CGHero hero){return hero!=null&&Mathf.Abs(hero.transform.position.x-point.x)<=radius&&Mathf.Abs(hero.transform.position.y-(point.y-.8f))<=.95f;}
}
public sealed class CGObjectiveVisual:MonoBehaviour {
 public CGGame game; public string id; public SpriteRenderer view; public Color accent;
 void Update(){if(view==null||game==null||game.Missions==null)return;view.color=game.Missions.IsDone(id)?new Color(.48f,.68f,.42f):accent;}
}
public partial class CGGame {
 public CGMissionState Missions {get;private set;}
 public float Restoration {get{return Missions!=null?Missions.Restoration:0;}}
 CGPuzzleSession puzzle;CGObjectiveSpec activeObjective;
 void BeginMissions(){
  var def=CGLevelDesignV2.Get(sceneLevel);
  CGMissionSave save=null;
  if(!NetworkSession&&CGStore.Data.missions!=null)save=Array.Find(CGStore.Data.missions,s=>s!=null&&s.levelId==def.id);
  Missions=new CGMissionState(def,save);Missions.Changed+=OnMissionChanged;
 }
 void OnMissionChanged(string id){
  if(Missions.Finished){terminalSolved=true;bossDead=true;if(world!=null&&world.boss!=null)Destroy(world.boss.gameObject);}
  CGAudio.Play("Checkpoint");PersistMissions();
 }
 void PersistMissions(){
  if(NetworkSession||Missions==null||world==null)return;
  var list=new List<CGMissionSave>(CGStore.Data.missions??new CGMissionSave[0]);
  var next=Missions.Save(world.checkpointPosition,world.checkpoint);int found=list.FindIndex(s=>s!=null&&s.levelId==next.levelId);
  if(found<0)list.Add(next);else list[found]=next;CGStore.Data.missions=list.ToArray();CGStore.Save();
 }
 public void InteractV2(CGInteractionV2 target){
  if(target.kind=="checkpoint"){world.checkpoint=true;world.checkpointPosition=world.Layout.checkpointPoint;world.checkpointX=world.checkpointPosition.x;PersistMissions();Hint("Checkpoint activado.");return;}
  if(target.kind=="exit"){if(!Missions.Finished){Hint("Pendiente: "+Missions.Next,true);return;}CompleteLevel();return;}
  var goal=target.objective;if(goal==null)return;
  if(Missions.IsDone(goal.id)){var finishedNpc=target.GetComponentInChildren<CGCampusNPC>();if(finishedNpc!=null)ShowConversation(finishedNpc,goal);else Hint(goal.explanation,true);return;}
  if(!Missions.Available(goal)){Hint("Primero completa: "+CGLevelGuidance.Prerequisites(world.Layout,Missions,goal),true);return;}
  var npc=target.GetComponentInChildren<CGCampusNPC>();if(npc!=null){ShowConversation(npc,goal);return;}
  if(goal.kind=="explore"){Missions.Complete(goal.id);Hint(goal.explanation,true);return;}
  activeObjective=goal;puzzle=new CGPuzzleSession(goal);ResetPuzzleGuidance();page=Page.Quiz;selection=0;
  Time.timeScale=NetworkSession?1:0;Hero.StopActions();
 }
 void PuzzleAnswer(int choice){
  if(puzzle==null)return;
  if(puzzle.Spec.kind=="memory"&&puzzle.ShowMemory){puzzle.ShowMemory=false;puzzleFeedback="Ahora repite la secuencia que observaste.";return;}
  int mistakes=puzzle.Mistakes;
  if(puzzle.Submit(choice)&&puzzle.Solved){Missions.Complete(activeObjective.id);Hint(activeObjective.explanation,true);puzzle=null;activeObjective=null;CloseQuiz();}
  else if(puzzle.Mistakes>mistakes){puzzleFeedback="Esa opción no corresponde. Volvemos al primer paso.";CGAudio.Play("Denied");}
  else puzzleFeedback="Paso correcto. Continúa con el siguiente elemento.";
 }
 void DrawPuzzleV2(){
  var current=puzzle;if(current==null)return;var spec=current.Spec;
  string label=spec.kind=="order"?"ORDENAMIENTO":spec.kind=="connect"?"CONECTAR NODOS":spec.kind=="memory"?"MEMORIA":spec.kind=="classify"?"CLASIFICAR":spec.kind=="match"?"ASOCIAR":spec.kind=="conditional"?"LÓGICA":"SECUENCIAS";DrawActivityPanel("DESAFÍO · "+label);
  CGUIDraw.Text(new Rect(876,79,365,49),spec.title,new GUIStyle(titleStyle){fontSize=23,alignment=TextAnchor.UpperLeft});
  CGUIDraw.Text(new Rect(876,139,365,94),spec.instruction,new GUIStyle(textStyle){fontSize=19,alignment=TextAnchor.UpperLeft});
  if(spec.kind=="memory"&&current.ShowMemory){
   CGUIDraw.Text(new Rect(876,246,365,28),"1 · OBSERVA ANTES DE RESPONDER",new GUIStyle(titleStyle){fontSize=18,alignment=TextAnchor.MiddleLeft});
   CGUIDraw.Text(new Rect(876,285,365,100),string.Join(" → ",System.Array.ConvertAll(spec.solution,i=>spec.choices[i])),new GUIStyle(textStyle){fontSize=25,alignment=TextAnchor.MiddleLeft});
   if(Button("YA LO RECUERDO",0,876,412,365,60)){PuzzleAnswer(0);selection=0;}
   CGUIDraw.Text(new Rect(876,496,365,82),"Después elegirás cada símbolo, uno por uno. REINICIAR permite volver a observar.",new GUIStyle(textStyle){fontSize=19,alignment=TextAnchor.UpperLeft});
   if(Button("VOLVER AL MAPA",1,876,620,365,55))CloseQuiz();return;
  }
  CGUIDraw.Text(new Rect(876,236,365,44),string.IsNullOrEmpty(puzzleFeedback)?"Elige una opción en cada paso.":puzzleFeedback,new GUIStyle(textStyle){fontSize=17,alignment=TextAnchor.UpperLeft});
  CGUIDraw.Text(new Rect(876,284,365,44),"PASO "+(current.Input.Count+1)+" / "+spec.solution.Length+(current.Input.Count>0?" · "+current.Progress:""),new GUIStyle(titleStyle){fontSize=19,alignment=TextAnchor.MiddleLeft});
  for(int i=0;i<3;i++){if(Button(spec.choices[i],i,876,341+i*68,365,56)){PuzzleAnswer(i);if(puzzle==null)return;}}
  bool showHint=puzzleHintExpanded||toolHints||RoundDifficulty==0||current.Mistakes>=(RoundDifficulty==2?4:2);
  string hint=showHint?(puzzleHintExpanded?CGLevelGuidance.StepHint(spec,current.Input.Count):spec.hint):"¿Te atascaste? PISTA explica el siguiente paso. Los fragmentos son opcionales.";
  CGUIDraw.Text(new Rect(876,548,365,65),hint,new GUIStyle(textStyle){fontSize=16,alignment=TextAnchor.UpperLeft});
  if(Button(puzzleHintExpanded?"OCULTAR":"PISTA",3,876,626,112,51))puzzleHintExpanded=!puzzleHintExpanded;
  if(Button("REINICIAR",4,998,626,122,51)){current.Reset();ResetPuzzleGuidance();selection=0;}
  if(Button("VOLVER",5,1130,626,112,51))CloseQuiz();
 }

}
}
