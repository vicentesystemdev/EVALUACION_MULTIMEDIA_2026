#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace CampusGlitch.Editor {
public static class CGV2PhysicsQA {
 [Serializable] public class Row {public string level,status;public string[] unreachable;public int testedJumps;}
 [Serializable] public class Report {public string scope;public Row[] results;}
 [MenuItem("Campus Glitch/V2/Simular alcanzabilidad con físicas reales")]
 public static string Run(){
  var rows=new List<Row>();
  foreach(var def in CGLevelDesignV2.All){
   Scene scene=SceneManager.CreateScene("V2_Physics_"+def.index,new CreateSceneParameters(LocalPhysicsMode.Physics2D));
   var surfaces=new List<CGPlatformSpec>(def.ground);surfaces.AddRange(def.platforms);
   var physics=scene.GetPhysicsScene2D();int attempts=0;
   try {
    int surfaceIndex=0;foreach(var p in surfaces){var obj=new GameObject("Plataforma");SceneManager.MoveGameObjectToScene(obj,scene);obj.transform.position=new Vector3(p.x,p.y);var col=obj.AddComponent<BoxCollider2D>();col.size=new Vector2(p.width,p.height);if(surfaceIndex++>=def.ground.Length){col.usedByEffector=true;var effector=obj.AddComponent<PlatformEffector2D>();effector.useOneWay=true;effector.useOneWayGrouping=true;effector.surfaceArc=165;}}
    var hero=new GameObject("Capsula_con_medidas_reales");SceneManager.MoveGameObjectToScene(hero,scene);
    var body=hero.AddComponent<Rigidbody2D>();body.gravityScale=3.2f;body.freezeRotation=true;body.collisionDetectionMode=CollisionDetectionMode2D.Continuous;
    var shape=hero.AddComponent<CapsuleCollider2D>();shape.size=new Vector2(.76f,1.64f);shape.offset=new Vector2(0,.82f);
    var material=new PhysicsMaterial2D("Movimiento_QA"){friction=0,bounciness=0};shape.sharedMaterial=material;
    var reachable=new HashSet<int>();for(int i=0;i<surfaces.Count;i++){var p=surfaces[i];if(Mathf.Abs(p.x-def.spawn.x)<p.width*.5f&&Mathf.Abs(p.y+p.height*.5f-def.spawn.y)<1)reachable.Add(i);}
    bool changed=true;
    while(changed){
     changed=false;
     for(int i=0;i<surfaces.Count;i++)if(reachable.Contains(i))for(int j=0;j<surfaces.Count;j++){
      if(reachable.Contains(j))continue;var a=surfaces[i];var b=surfaces[j];float dy=b.y+b.height*.5f-a.y-a.height*.5f;
      if(dy>3.3f||dy< -12||Mathf.Abs(a.x-b.x)>(a.width+b.width)*.5f+5)continue;
      bool landed=false;float sign=Mathf.Sign(b.x-a.x);
      foreach(float edge in new[]{0f,-1f,1f}){if(landed)break;
       float candidate=edge==0?b.x-sign*(b.width*.5f+1.55f):edge<0?a.x-a.width*.5f+.45f:a.x+a.width*.5f-.45f;
       float start=Mathf.Clamp(candidate,a.x-a.width*.5f+.45f,a.x+a.width*.5f-.45f);float direction=Mathf.Sign(b.x-start);
       foreach(float speed in new[]{3.5f,5.8f,0f}){if(landed)break;attempts++;
        body.position=new Vector2(start,a.y+a.height*.5f+.025f);body.linearVelocity=new Vector2(direction*speed,14.4f);body.angularVelocity=0;
        for(int frame=0;frame<90;frame++){
         physics.Simulate(1/60f);var pos=body.position;
         if(frame>7&&body.linearVelocity.y<=.01f&&Mathf.Abs(pos.y-(b.y+b.height*.5f))<.12f&&Mathf.Abs(pos.x-b.x)<b.width*.5f-.3f){landed=true;break;}
         if(pos.y<-3)break;
        }
       }
      }
      if(landed){reachable.Add(j);changed=true;}
     }
    }
    var missing=new List<string>();
    var targets=new List<CGObjectiveSpec>(def.objectives);targets.Add(new CGObjectiveSpec{id="SALIDA",point=def.exit});targets.Add(new CGObjectiveSpec{id="CHECKPOINT",point=def.checkpointPoint+Vector2.up*.8f});
    foreach(var goal in targets){if(goal.optional)continue;bool found=false;foreach(int i in reachable){var p=surfaces[i];if(Mathf.Abs(p.x-goal.point.x)<p.width*.5f&&goal.point.y-(p.y+p.height*.5f)>=-.2f&&goal.point.y-(p.y+p.height*.5f)<1.8f){found=true;break;}}if(!found)missing.Add(goal.id);}
    rows.Add(new Row{level=def.id,status=missing.Count==0?"PASA":"FALLA",unreachable=missing.ToArray(),testedJumps=attempts});
    UnityEngine.Object.DestroyImmediate(material);
   }finally{if(Application.isPlaying)SceneManager.UnloadSceneAsync(scene);else UnityEditor.SceneManagement.EditorSceneManager.CloseScene(scene,true);}
  }
  string json=JsonUtility.ToJson(new Report{scope="Unity PhysicsScene2D: cápsula, gravedad y velocidad reales. Geometría estática; no sustituye control humano ni temporización de plataformas.",results=rows.ToArray()},true);
  Directory.CreateDirectory("Docs/QA/V2");File.WriteAllText("Docs/QA/V2/fisicas_unity.json",json);return json;
 }
}
}
#endif
