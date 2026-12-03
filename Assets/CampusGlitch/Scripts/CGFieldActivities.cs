using System.Collections.Generic;
using UnityEngine;
namespace CampusGlitch {
[System.Serializable] public struct CGEnemySpec {public Vector2 point;public string kind;public float patrol;}
public sealed class CGToolPickup:MonoBehaviour {
 public CGGame game;public int kind;Vector3 origin;
 void Start(){origin=transform.position;}
 void Update(){transform.position=origin+(CGSettingsRuntime.Options.reduceMotion?Vector3.zero:Vector3.up*(Mathf.Sin(Time.time*2.2f)*.08f));}
 void OnTriggerEnter2D(Collider2D other){if(game==null||!game.Playing||other.GetComponent<CGHero>()==null)return;game.CollectTool(kind);Destroy(gameObject);}
}
public sealed class CGMovingPlatform:MonoBehaviour {
 public Vector2 travel;public float period=5;Vector2 origin;Rigidbody2D body;
 readonly HashSet<CGHero> riders=new HashSet<CGHero>();
 void Awake(){origin=transform.position;body=gameObject.AddComponent<Rigidbody2D>();body.bodyType=RigidbodyType2D.Kinematic;body.interpolation=RigidbodyInterpolation2D.Interpolate;}
 void FixedUpdate(){if(body==null)return;var next=origin+travel*Mathf.Sin(Time.fixedTime*Mathf.PI*2/Mathf.Max(2,period));Vector2 delta=next-body.position;
  foreach(var hero in riders)if(hero!=null&&hero.Body!=null&&hero.Grounded)hero.Body.position+=delta;
  body.MovePosition(next);
 }
 void OnCollisionStay2D(Collision2D collision){var hero=collision.gameObject.GetComponent<CGHero>();if(hero!=null&&hero.transform.position.y>=transform.position.y)riders.Add(hero);}
 void OnCollisionExit2D(Collision2D collision){var hero=collision.gameObject.GetComponent<CGHero>();if(hero!=null)riders.Remove(hero);}
}
public partial class CGGame {
 int medkits,cells,lenses,defeats;
 public void RecordDefeat(){defeats++;Hint("Anomalía resuelta · "+defeats);}bool toolHints;
 public int ToolCount {get{return medkits+cells+lenses;}}
 public void CollectTool(int kind){if(kind==0)medkits++;else if(kind==1)cells++;else lenses++;CGAudio.Play("Pickup");Hint((kind==0?"Botiquín":kind==1?"Celda de energía":"Lupa de pistas")+" guardado en la mochila.",true);}
 public void OpenJournal(){if(world==null)return;Hero.StopActions();page=Page.Journal;selection=0;Time.timeScale=NetworkSession?1:0;}
 void HandleJournal(){selection=menuNavigation.Read(selection,4,false);selection=(selection%4+4)%4;if(CGControl.Back()){CloseJournal();return;}if(CGControl.Confirm())UseTool(selection);}
 void CloseJournal(){page=Page.Playing;Time.timeScale=1;resumedInputFrame=Time.frameCount;}
 void UseTool(int index){
  if(index==3){CloseJournal();return;}
  if(index==0&&medkits>0&&Hero.hearts<3){medkits--;Hero.hearts=Mathf.Min(3,Hero.hearts+1);Hint("Vitalidad recuperada.");}
  else if(index==1&&cells>0&&Hero.Skills.Energy<100){cells--;Hero.Skills.RestoreEnergy(45);Hint("Carga de habilidades recuperada.");}
  else if(index==2&&lenses>0){lenses--;toolHints=true;Hint("Lupa activa: pistas ampliadas en esta zona.");}
 }
 void DrawJournal(){
  DrawActivityPanel("MOCHILA Y APRENDIZAJE");
  CGUIDraw.Text(new Rect(876,90,365,72),"Prepara tus herramientas antes del siguiente tramo.",new GUIStyle(textStyle){fontSize=22,alignment=TextAnchor.UpperLeft});
  if(Button("BOTIQUINES · "+medkits,0,876,190,365,60))UseTool(0);
  if(Button("CELDAS · "+cells,1,876,270,365,60))UseTool(1);
  if(Button("LUPAS · "+lenses,2,876,350,365,60))UseTool(2);
  DrawLevelPlan();
  if(Button("VOLVER AL MAPA",3,876,614,365,60))CloseJournal();
 }
}
}
