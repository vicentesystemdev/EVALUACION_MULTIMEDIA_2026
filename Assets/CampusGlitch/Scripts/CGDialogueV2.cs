using UnityEngine;
namespace CampusGlitch {
public partial class CGGame {
 CGCampusNPC conversationNpc;CGObjectiveSpec conversationGoal;
 float toastAt;
 string conversationText;float conversationAt;bool conversationRevealed;int conversationPage;
 public bool ActivityOpen {get{return page==Page.Dialogue||page==Page.Quiz||page==Page.Journal;}}
 System.Collections.Generic.List<string> conversationPages;
 string ConversationPageText {get{return conversationPages[conversationPage];}}
 void TickActivityViewport(){if(world==null||world.ViewCamera==null||Screen.width<=0||Screen.height<=0)return;var target=CGMenuViewport.GameCameraRect(Screen.width,Screen.height,Screen.safeArea,ActivityOpen);var rect=world.ViewCamera.rect;target.width=CGSettingsRuntime.Options.reduceMotion?target.width:Mathf.MoveTowards(rect.width,target.width,Time.unscaledDeltaTime*3.5f);world.ViewCamera.rect=target;}
 float nearbyAlpha,nextFocusSound,focusChangedAtV2,focusTick;int focusId;bool controllerPrompt;
 public void ShowConversation(CGCampusNPC npc,CGObjectiveSpec goal=null){
  if(npc==null||world==null)return;
  conversationNpc=npc;conversationGoal=goal;conversationAt=Time.unscaledTime;conversationRevealed=false;conversationPage=0;
  conversationText=goal==null?npc.dialogue:Missions.IsDone(goal.id)?goal.explanation:
   goal.kind=="explore"?npc.dialogue:goal.instruction;
  if(string.IsNullOrWhiteSpace(conversationText))conversationText="Observa el entorno y recupera esta conexión. "+(goal!=null?goal.title:"");
  conversationPages=new System.Collections.Generic.List<string>();string remainingText=conversationText;while(remainingText.Length>125){int cut=remainingText.LastIndexOf(' ',125);if(cut<30)cut=125;conversationPages.Add(remainingText.Substring(0,cut));remainingText=remainingText.Substring(cut).TrimStart();}conversationPages.Add(remainingText);
  npc.BeginTalking();Hero.StopActions();page=Page.Dialogue;Time.timeScale=NetworkSession?1:0;selection=0;
 }
 int ConversationCharacters {get{return conversationRevealed||CGSettingsRuntime.Options.reduceMotion?ConversationPageText.Length:Mathf.Clamp((int)((Time.unscaledTime-conversationAt)*42),0,ConversationPageText.Length);}}
 void HandleConversation(){
  if(CGControl.Back()){EndConversation(false);return;}
  selection=menuNavigation.Read(selection,2,false);selection=(selection%2+2)%2;
  if(CGControl.Confirm()||CGControl.Interact()){if(selection==1)EndConversation(false);else ContinueConversation();}
 }
 void ContinueConversation(){
  if(ConversationCharacters<ConversationPageText.Length){conversationRevealed=true;return;}
  if(conversationPage+1<conversationPages.Count){conversationPage++;conversationRevealed=false;conversationAt=Time.unscaledTime;return;}
  EndConversation(true);
 }
 void EndConversation(bool advance){
  var goal=conversationGoal;conversationGoal=null;conversationNpc=null;page=Page.Playing;Time.timeScale=1;resumedInputFrame=Time.frameCount;
  if(!advance||goal==null||Missions.IsDone(goal.id))return;
  if(goal.kind=="explore"){Missions.Complete(goal.id);Hint(goal.explanation,true);}
  else{activeObjective=goal;puzzle=new CGPuzzleSession(goal);ResetPuzzleGuidance();page=Page.Quiz;selection=0;Time.timeScale=NetworkSession?1:0;}
 }
 void DrawToastV2(){
  if(ActivityOpen||Time.unscaledTime>=toastUntil||!CGStore.Data.subtitles&&!toastCritical)return;
  float age=Time.unscaledTime-toastAt,remaining=toastUntil-Time.unscaledTime;
  float fade=CGSettingsRuntime.Options.reduceMotion?1:Mathf.Min(Mathf.Clamp01(age/.18f),Mathf.Clamp01(remaining/.22f));
  float y=18;Color prior=CGUIDraw.Color;CGUIDraw.Color=new Color(1,1,1,fade);
  RectColor(new Rect(360,y+(1-fade)*10,434,104),new Color(.075f,.11f,.13f,.97f));RectColor(new Rect(360,y+(1-fade)*10,4,104),world!=null?world.Layout.accent:new Color(.8f,.58f,.3f));
  CGUIDraw.Text(new Rect(377,y+5,400,22),"SEÑAL DEL GUARDIÁN",new GUIStyle(tinyStyle){fontSize=15,alignment=TextAnchor.MiddleLeft});
  CGUIDraw.Text(new Rect(377,y+30,400,65),toast,new GUIStyle(textStyle){fontSize=18,alignment=TextAnchor.MiddleLeft});CGUIDraw.Color=prior;

 }
 void DrawActivityPanel(string label){
  RectColor(new Rect(846,0,434,720),new Color(.075f,.11f,.13f,.99f));RectColor(new Rect(846,0,5,720),world.Layout.accent);
  CGUIDraw.Text(new Rect(875,25,376,35),label,new GUIStyle(titleStyle){fontSize=21,alignment=TextAnchor.MiddleLeft});
 }
 void DrawConversation(){
  if(conversationNpc==null)return;DrawActivityPanel("COMUNIDAD DEL CAMPUS");
  var portrait=CGCampusActors.Frame(false,conversationNpc.PortraitRow,1);
  RectColor(new Rect(874,81,116,143),new Color(.22f,.27f,.27f));if(portrait!=null)CGGuardianArt.DrawFit(new Rect(882,88,100,128),portrait);
  CGUIDraw.Text(new Rect(1008,90,241,112),conversationNpc.role,new GUIStyle(titleStyle){fontSize=22,alignment=TextAnchor.MiddleLeft});
  int visible=ConversationCharacters;string body=ConversationPageText;
  CGUIDraw.Text(new Rect(876,260,366,180),body.Substring(0,Mathf.Min(visible,body.Length)),new GUIStyle(textStyle){fontSize=23,alignment=TextAnchor.UpperLeft});
  CGUIDraw.Text(new Rect(876,464,366,34),"MENSAJE "+(conversationPage+1)+" / "+conversationPages.Count,tinyStyle);
  string next=visible<body.Length?"MOSTRAR TEXTO":conversationPage+1<conversationPages.Count?"SIGUIENTE":conversationGoal!=null?(conversationGoal.kind!="explore"?"COMENZAR ACTIVIDAD":"RECUPERAR ENLACE"):"CONTINUAR";
  if(Button(next,0,876,535,365,60))ContinueConversation();
  if(Button("VOLVER AL MAPA",1,876,613,365,55))EndConversation(false);
 }
 void DrawNearbyPrompt(){
  if(Hero==null||world==null)return;
  if(UnityEngine.InputSystem.Keyboard.current!=null&&UnityEngine.InputSystem.Keyboard.current.anyKey.wasPressedThisFrame)controllerPrompt=false;
  var pad=UnityEngine.InputSystem.Gamepad.current;
  if(pad!=null&&(pad.buttonNorth.wasPressedThisFrame||pad.buttonWest.wasPressedThisFrame||pad.buttonSouth.wasPressedThisFrame||pad.dpad.up.wasPressedThisFrame))controllerPrompt=true;
  // Use the same target ranking as actual interaction: the cue always names what E will use.
  CGInteractionV2 best=FindNearbyInteraction();CGEnemy foe=null;float nearest=1.8f;
  if(best==null)foreach(var enemy in world.foes){if(enemy==null||!enemy.isActiveAndEnabled)continue;float distance=Vector2.Distance(Hero.transform.position,enemy.transform.position);if(distance<nearest){nearest=distance;foe=enemy;}}
  int id=best!=null?best.GetInstanceID():foe!=null?foe.GetInstanceID():0;
  if(focusId!=id){focusId=id;nearbyAlpha=0;focusChangedAtV2=Time.unscaledTime;if(id!=0&&Time.unscaledTime>nextFocusSound){nextFocusSound=Time.unscaledTime+.7f;CGAudio.Menu();}}
  if(id==0)return;
  // OnGUI can run several times per frame; derive animation from time, never accumulate per event.
  nearbyAlpha=CGSettingsRuntime.Options.reduceMotion?1:Mathf.SmoothStep(0,1,(Time.unscaledTime-focusChangedAtV2)/.2f);
  focusTick=CGSettingsRuntime.Options.reduceMotion?0:Mathf.Sin((Time.unscaledTime-focusChangedAtV2)*3.1f);
  Vector2 point=best!=null?best.point:(Vector2)foe.transform.position+Vector2.up*.8f;
  var screen=world.ViewCamera.WorldToViewportPoint(point+Vector2.up*1.5f);
  if(screen.z<0||screen.x<.02f||screen.x>.98f||screen.y<.1f||screen.y>.78f)return;
  float x=screen.x*1280,y=(1-screen.y)*720+(1-nearbyAlpha)*8-focusTick*1.5f;
  int action=foe!=null?4:5;string key=CGStore.Data.actionKeys[action];
  if(controllerPrompt){string binding=CGStore.Data.padBindings[action];bool sony=pad!=null&&(pad.name.Contains("Dual")||pad.name.Contains("PlayStation"));key=binding=="buttonNorth"?(sony?"△":"Y"):binding=="buttonWest"?(sony?"□":"X"):binding=="buttonSouth"?(sony?"×":"A"):binding=="buttonEast"?(sony?"○":"B"):"•";}
  // A world-space affordance, not an IMGUI button: no hit box, hover or mouse action.
  string label=foe!=null?"AMENAZA":best.objective!=null?"CONVERSAR":best.kind=="exit"?"VIAJAR":"GUARDAR";
  Color accent=foe!=null?new Color(.9f,.47f,.33f):world.Layout.accent;
  Color prior=CGUIDraw.Color;CGUIDraw.Color=new Color(1,1,1,nearbyAlpha);
  float spread=26+(1-nearbyAlpha)*8;
  var focusArt=CGArt.Get("ArtV2/Shared/FocusFrame_"+(CGSettingsRuntime.Options.reduceMotion?0:(int)(Time.unscaledTime*8)%8).ToString("00"));
  if(focusArt!=null){CGUIDraw.Color=new Color(accent.r,accent.g,accent.b,nearbyAlpha);CGGuardianArt.DrawFit(new Rect(x-spread,y-spread,spread*2,spread*2),focusArt);CGUIDraw.Color=new Color(1,1,1,nearbyAlpha);}
  DrawWorldFocusIcon(new Vector2(x,y),foe!=null?"combat":best.objective!=null?"talk":best.kind,accent);
  string cue=foe!=null||CGTouch.Enabled?label:key+" · "+label;
  var caption=new Rect(x+(x>1010?-218:32),y-13,186,26);
  FocusText(caption,cue,17,new Color(.98f,.95f,.87f),x>1010?TextAnchor.MiddleRight:TextAnchor.MiddleLeft);
  // On mobile the existing touch/gesture input owns the action, never this decoration.
  CGUIDraw.Color=prior;
 }
 void FocusText(Rect rect,string value,int size,Color tint,TextAnchor alignment){
  var style=new GUIStyle(tinyStyle){fontSize=size,alignment=alignment,wordWrap=false};
  style.normal.textColor=new Color(.025f,.035f,.04f);
  for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j++)if(i!=0||j!=0)CGUIDraw.Text(new Rect(rect.x+i,rect.y+j,rect.width,rect.height),value,style);
  style.normal.textColor=tint;CGUIDraw.Text(rect,value,style);
 }
 void FocusStroke(Vector2 from,Vector2 to,Color tint,float width=2){
  // Axis-aligned small segments keep pixel art crisp and work in the editor drawing stream too.
  int steps=Mathf.Max(1,Mathf.CeilToInt(Vector2.Distance(from,to)/2));
  for(int i=0;i<=steps;i++){var p=Vector2.Lerp(from,to,i/(float)steps);RectColor(new Rect(p.x-width*.5f,p.y-width*.5f,width,width),tint);}
 }
 void DrawWorldFocusIcon(Vector2 p,string kind,Color accent){
  var ink=new Color(.98f,.95f,.87f);
  if(kind=="combat"){
   FocusStroke(p+new Vector2(-10,-10),p+new Vector2(10,10),ink,3);FocusStroke(p+new Vector2(10,-10),p+new Vector2(-10,10),ink,3);
   FocusStroke(p+new Vector2(-13,6),p+new Vector2(-5,14),accent,3);FocusStroke(p+new Vector2(13,6),p+new Vector2(5,14),accent,3);
  }else if(kind=="talk"){
   Outline(new Rect(p.x-12,p.y-10,24,17),ink,2);FocusStroke(p+new Vector2(-6,7),p+new Vector2(-9,13),ink);
   for(int i=-1;i<=1;i++)RectColor(new Rect(p.x+i*6-1,p.y-3,2,2),accent);
  }else if(kind=="exit"){
   RectColor(new Rect(p.x-10,p.y-12,2,24),ink);RectColor(new Rect(p.x-10,p.y-12,18,2),ink);RectColor(new Rect(p.x+6,p.y-12,2,24),ink);
   FocusStroke(p+new Vector2(-2,0),p+new Vector2(15,0),accent);FocusStroke(p+new Vector2(10,-5),p+new Vector2(15,0),accent);FocusStroke(p+new Vector2(10,5),p+new Vector2(15,0),accent);
  }else{
   FocusStroke(p+Vector2.up*12,p+Vector2.right*10,ink);FocusStroke(p+Vector2.right*10,p+Vector2.down*12,ink);FocusStroke(p+Vector2.down*12,p+Vector2.left*10,ink);FocusStroke(p+Vector2.left*10,p+Vector2.up*12,ink);
   RectColor(new Rect(p.x-3,p.y-3,6,6),accent);
  }

 }

}
}
