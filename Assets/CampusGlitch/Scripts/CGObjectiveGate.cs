using UnityEngine;
namespace CampusGlitch {
public sealed class CGObjectiveGate:MonoBehaviour {
 public CGGame game;public string requires;
 bool last=true;Renderer[] visuals;Collider2D[] colliders;
 void Awake(){visuals=GetComponentsInChildren<Renderer>();colliders=GetComponentsInChildren<Collider2D>();}
 void Update(){
  bool available=game!=null&&game.Missions!=null;
  if(available)foreach(string id in requires.Split(','))if(!game.Missions.IsDone(id)){available=false;break;}
  if(available==last)return;last=available;
  foreach(var c in colliders)c.enabled=available;foreach(var r in visuals)r.enabled=available;
 }
}
}
