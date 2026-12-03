using UnityEngine;
namespace CampusGlitch {
public static class CGCampusHUD {
 static GUIStyle small,title,number;static float life=1,restoration;static int lastFrame=-1,lastWorld=-1;
 static readonly Color Ink=new Color(.075f,.11f,.13f,.96f),Paper=new Color(.96f,.94f,.87f,.97f),Amber=new Color(.84f,.57f,.28f),Green=new Color(.42f,.64f,.44f);
 static void Fill(Rect r,Color c){var old=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;}
 static void Card(Rect r,Color color){Fill(new Rect(r.x+4,r.y+5,r.width,r.height),new Color(.025f,.04f,.04f,.32f));Fill(r,Ink);Fill(new Rect(r.x,r.y,5,r.height),color);Fill(new Rect(r.x+5,r.y+1,r.width-6,1),new Color(1,1,1,.14f));}
 static void Styles(){if(small!=null)return;small=new GUIStyle(GUI.skin.label){font=CGMenuTheme.Body,fontSize=17,alignment=TextAnchor.MiddleLeft,wordWrap=true};small.normal.textColor=new Color(.89f,.9f,.87f);title=new GUIStyle(small){font=CGMenuTheme.Interface,fontSize=23};title.normal.textColor=Color.white;number=new GUIStyle(title){fontSize=27};}
 public static void Draw(CGWorld world,CGHero hero,int chips,bool[] taken,bool terminalSolved,bool bossDead){
  Styles();if(lastWorld!=world.GetInstanceID()){lastWorld=world.GetInstanceID();life=hero.hearts/3f;restoration=world.game.Restoration;}
  if(lastFrame!=Time.frameCount){lastFrame=Time.frameCount;float speed=CGSettingsRuntime.Options.reduceMotion?1:1-Mathf.Exp(-Time.unscaledDeltaTime*9);life=Mathf.Lerp(life,hero.hearts/3f,speed);restoration=Mathf.Lerp(restoration,world.game.Restoration,speed);}
  Color lifeColor=hero.hearts<=1?new Color(.85f,.3f,.24f):Amber;
  Card(new Rect(18,18,326,109),lifeColor);Fill(new Rect(32,31,78,82),new Color(.21f,.26f,.26f));
  CGGuardianArt.DrawPortrait(new Rect(35,33,72,77),CGArt.Player(CGStore.Data.purpleEquipped,0,CGStore.Data.useOriginalWolf));
  GUI.Label(new Rect(125,25,202,27),"LOBO GUARDIÁN",title);
  for(int i=0;i<3;i++){var heart=CGArt.Get("01_Nuevos_Modulares/Global_UI/"+(i<hero.hearts?"HeartFull":"HeartEmpty"));if(heart!=null)CGGuardianArt.DrawFit(new Rect(125+i*35,58,30,28),heart);}
  GUI.Label(new Rect(242,57,85,30),hero.hearts+" / 3",number);
  Fill(new Rect(125,96,196,8),new Color(.25f,.29f,.3f));Fill(new Rect(125,96,196*life,8),lifeColor);
  GUI.Label(new Rect(126,107,197,18),hero.hearts<=1?"BUSCA UN DESCANSO":"VITALIDAD",new GUIStyle(small){fontSize=15});
  if(!world.game.ActivityOpen&&GUI.Button(new Rect(18,140,270,46),"PLAN Y MOCHILA · "+world.game.ToolCount,new GUIStyle(GUI.skin.button){fontSize=19}))world.game.OpenJournal();
  world.game.DrawGuidanceCard();
  Card(new Rect(18,204,326,94),Amber);int skill=CGStore.Data.equippedAbility;
  GUI.DrawTexture(new Rect(32,225,48,48),CGAbilityArt.Card(skill));GUI.Label(new Rect(94,215,235,28),CGAbilities.Names[skill],title);
  float remaining=hero.Skills.Remaining(skill,Time.time);GUI.Label(new Rect(94,247,230,28),remaining>0?"RECARGA · "+remaining.ToString("0.0")+" s":"CARGA · "+Mathf.FloorToInt(hero.Skills.Energy)+" / 100",small);
  Fill(new Rect(94,281,230,5),new Color(.25f,.29f,.3f));Fill(new Rect(94,281,230*hero.Skills.Energy/100,5),world.Layout.accent);
  if(!CGTouch.Enabled&&!world.game.ActivityOpen){Card(new Rect(1010,650,252,51),Green);GUI.Label(new Rect(1025,658,225,34),"HALLAZGOS · "+chips+" / 3",small);}
 }
}
}
