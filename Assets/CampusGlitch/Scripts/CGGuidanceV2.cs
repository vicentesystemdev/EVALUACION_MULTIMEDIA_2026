using System;
using UnityEngine;
namespace CampusGlitch {
// A shared plan drives the HUD, world marker, journal and dependency feedback.
public static class CGLevelGuidance {
 public static CGObjectiveSpec Next(CGLevelLayout layout,CGMissionState state){
  if(layout==null||state==null)return null;
  foreach(var goal in layout.objectives)if(!goal.optional&&!state.IsDone(goal.id)&&state.Available(goal))return goal;
  return null;
 }
 public static string Prerequisites(CGLevelLayout layout,CGMissionState state,CGObjectiveSpec goal){
  var names=new System.Collections.Generic.List<string>();
  foreach(var id in (goal.requires??"").Split(',')){
   var required=Array.Find(layout.objectives,o=>o.id==id.Trim());
   if(required!=null&&!state.IsDone(required.id))names.Add(required.title);
  }
  return string.Join(" → ",names);
 }
 public static string StepHint(CGObjectiveSpec goal,int step){
  if(goal.stepHints!=null&&step>=0&&step<goal.stepHints.Length)return goal.stepHints[step];
  return goal.hint;
 }
}
public sealed class CGGuidanceBeacon:MonoBehaviour {
 public CGGame game;public CGInteractionV2 target;[SerializeField]SpriteRenderer view;
 void Bind(){if(view==null)view=GetComponent<SpriteRenderer>();if(view==null)view=gameObject.AddComponent<SpriteRenderer>();view.sortingOrder=45;}
 void Awake(){Bind();transform.localScale=Vector3.one*.7f;}
 void Update(){
   Bind();if(game==null||target==null||game.Hero==null||game.Missions==null){view.enabled=false;return;}
  var goal=game.GuidanceGoal;
  view.enabled=game.Playing&&(goal!=null?target.objective==goal:game.Missions.Finished&&target.kind=="exit")&&!target.InReach(game.Hero);
  if(!view.enabled)return;
  bool reduced=CGSettingsRuntime.Options.reduceMotion;
  view.sprite=CGArt.Get("ArtV2/Shared/FocusFrame_"+(reduced?0:(int)(Time.unscaledTime*8)%8).ToString("00"));
  view.color=new Color(.95f,.77f,.43f,reduced?1:.8f+.2f*Mathf.Sin(Time.unscaledTime*3));
  transform.localPosition=new Vector3(0,1.7f+(reduced?0:.05f*Mathf.Sin(Time.unscaledTime*3)),0);
 }
}
public partial class CGGame {
 bool puzzleHintExpanded;string puzzleFeedback="";
 public CGObjectiveSpec GuidanceGoal {get{return world!=null?CGLevelGuidance.Next(world.Layout,Missions):null;}}
 public void DrawGuidanceCard(){
  if(world==null||Hero==null||Missions==null||ActivityOpen)return;
  var goal=GuidanceGoal;Vector2 target=goal!=null?goal.point:world.Layout.exit;
  Vector2 delta=target-((Vector2)Hero.transform.position+Vector2.up*.8f);
  bool close=Mathf.Abs(delta.x)<=1.6f&&Mathf.Abs(delta.y)<=.95f;
  string direction=close?(goal!=null?"Habla con el personaje señalado":"Activa el portal para terminar"):
   (Mathf.Abs(delta.x)>1.6f?(delta.x>0?"A la derecha":"A la izquierda"):"Misma zona")+
   (delta.y>1.2f?" · sube por los descansos":delta.y< -1.2f?" · baja con cuidado":"");
  RectColor(new Rect(810,18,452,156),new Color(.075f,.11f,.13f,.96f));RectColor(new Rect(810,18,4,156),world.Layout.accent);
  CGUIDraw.Text(new Rect(828,25,320,24),(sceneLevel==9?"EXTRA":"N"+(sceneLevel+1).ToString("00"))+" · "+world.Layout.title,new GUIStyle(titleStyle){fontSize=19,alignment=TextAnchor.MiddleLeft});
  CGUIDraw.Text(new Rect(1150,25,94,24),Missions.Count+" / "+Missions.Total,new GUIStyle(titleStyle){fontSize=21,alignment=TextAnchor.MiddleRight});
  CGUIDraw.Text(new Rect(828,54,418,31),goal!=null?goal.title:"Zona recuperada · busca la salida",new GUIStyle(titleStyle){fontSize=22,alignment=TextAnchor.MiddleLeft});
  CGUIDraw.Text(new Rect(828,87,418,27),direction,new GUIStyle(textStyle){fontSize=17,alignment=TextAnchor.MiddleLeft});
  string route=goal!=null?goal.routeHint:"Los fragmentos son opcionales. El portal cierra este nivel.";
  CGUIDraw.Text(new Rect(828,117,418,43),route,new GUIStyle(textStyle){fontSize=16,alignment=TextAnchor.UpperLeft});
  RectColor(new Rect(828,166,416,3),new Color(.25f,.29f,.3f));RectColor(new Rect(828,166,416*Restoration,3),new Color(.42f,.64f,.44f));
 }
 void DrawLevelPlan(){
  if(world==null||Missions==null)return;var next=GuidanceGoal;
  CGUIDraw.Text(new Rect(876,432,365,26),"PLAN DEL NIVEL",new GUIStyle(titleStyle){fontSize=19,alignment=TextAnchor.MiddleLeft});
  int row=0;foreach(var goal in world.Layout.objectives){
   string prefix=Missions.IsDone(goal.id)?"LISTO":goal==next?"AHORA":goal.optional?"OPCIONAL":"DESPUÉS";
   CGUIDraw.Text(new Rect(876,464+row++*31,365,30),prefix+" · "+goal.title,new GUIStyle(textStyle){fontSize=16,alignment=TextAnchor.MiddleLeft});
  }
 }
 void ResetPuzzleGuidance(){puzzleHintExpanded=false;puzzleFeedback="";}
 void HandlePuzzleV2(){
  if(CGControl.Back()){CloseQuiz();return;}
  if(puzzle==null){CloseQuiz();return;}
  bool observing=puzzle.Spec.kind=="memory"&&puzzle.ShowMemory;int count=observing?2:6;
  selection=menuNavigation.Read(selection,count,false);selection=(selection%count+count)%count;
  if(!CGControl.Confirm())return;CGAudio.Menu(true);
  if(observing){if(selection==0){PuzzleAnswer(0);selection=0;}else CloseQuiz();return;}
  if(selection<3)QuizAnswer(selection);
  else if(selection==3)puzzleHintExpanded=!puzzleHintExpanded;
  else if(selection==4){puzzle.Reset();ResetPuzzleGuidance();selection=0;}
  else CloseQuiz();
 }
}
}
