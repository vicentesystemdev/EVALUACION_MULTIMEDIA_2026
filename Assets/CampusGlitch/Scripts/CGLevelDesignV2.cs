using System;
using UnityEngine;
namespace CampusGlitch {
[Serializable] public struct CGPlatformSpec {
 public string id,requires; public float x,y,width,height,moveX,moveY,period;
 public CGPlatformSpec(float x,float y,float width=3.2f){this.x=x;this.y=y;this.width=width;height=.28f;id=requires="";moveX=moveY=0;period=5;}
}
[Serializable] public sealed class CGObjectiveSpec {
 public string id,title,kind,instruction,hint,explanation,requires,routeHint; public Vector2 point; public bool optional;
 public string[] stepHints=new string[0];
 public string[] choices; public int[] solution;
}
[Serializable] public struct CGGapSpec {public float x,width;}
[Serializable] public struct CGStairSpec {public Vector2 start;public float width,rise;public int steps;}
[Serializable] public sealed class CGLevelLayout {
 public int schemaVersion=3,index;public float difficultyRank; public string id,identity,mechanic,title,background,introduction;
 public float length,height=14,checkpoint,terminal,portal,cameraSize=5.7f,parallax=.045f;
 public Color accent=Color.cyan; public Vector2 spawn,exit,checkpointPoint;
 public CGEnemySpec[] encounters=new CGEnemySpec[0];
 public float[] gaps=new float[0],enemies=new float[0];
 public Vector2[] fragments=new Vector2[0];
 public CGPlatformSpec[] ground=new CGPlatformSpec[0],platforms=new CGPlatformSpec[0];
 public CGGapSpec[] holes=new CGGapSpec[0];
 public CGStairSpec[] stairs=new CGStairSpec[0];
 public CGObjectiveSpec[] objectives=new CGObjectiveSpec[0];
 public Rect Bounds {get{return new Rect(0,-3,length,height+3);}}
}
public static class CGLevelDesignV2 {
 static CGLevelLayout[] cached;
 public static CGLevelLayout[] All {get{
  if(cached==null){cached=new CGLevelLayout[10];for(int i=0;i<10;i++){
   var asset=Resources.Load<TextAsset>("CG/LevelDefinitions/Level"+(i+1).ToString("00"));
   if(asset==null)throw new InvalidOperationException("Falta definición de nivel "+i);
   cached[i]=JsonUtility.FromJson<CGLevelLayout>(asset.text);
   if(cached[i]==null||cached[i].index!=i||cached[i].schemaVersion!=3)throw new InvalidOperationException("Definición inválida "+i);
  }}return cached;
 }}
 public static CGLevelLayout Get(int level){return All[Mathf.Clamp(level,0,9)];}
 public static float GapWidth(int difficulty){return difficulty==0?1:difficulty==2?2.2f:1.6f;}
 public static string ModeName(int difficulty){return difficulty==0?"ASISTIDO":difficulty==2?"EXPERTO":"NORMAL";}
}
}
