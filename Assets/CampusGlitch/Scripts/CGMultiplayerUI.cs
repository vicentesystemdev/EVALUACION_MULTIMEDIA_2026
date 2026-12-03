using System;
using System.Linq;
using UnityEngine;

namespace CampusGlitch {
public partial class CGGame {
 bool networkEditing;
 string networkName="Guardián",networkAddress="192.168.1.10",networkPort="47777",networkCode="";
 public bool NetworkSession {get{return CGMultiplayer.Instance!=null&&CGMultiplayer.Instance.InRound;}}
 public bool NetworkFinished {get;private set;}
 public int NetworkRound {get{return NetworkSession?CGMultiplayer.Instance.Round:0;}}
 public int RoundDifficulty {get{return NetworkSession?CGMultiplayer.Instance.Difficulty:CGSettingsRuntime.Options.difficulty;}}
 public int CollectedFragments {get{return chips;}}
 public bool NetworkTerminal {get{return Missions!=null&&Missions.Finished;}}
 public bool NetworkBoss {get{return Missions!=null&&Missions.Finished;}}
 public void OpenMultiplayer(){CGMultiplayer.Ensure();page=Page.Multiplayer;selection=0;Time.timeScale=1;}
 public void StartNetworkLevel(int level){
  Time.timeScale=1;NetworkFinished=false;puzzle=null;
  if(world!=null)Destroy(world.gameObject);
  sceneLevel=Mathf.Clamp(level,0,9);CreateLevel();
 }
 public void ReturnFromNetwork(){
  Time.timeScale=1;NetworkFinished=false;puzzle=null;activeObjective=null;
  if(world!=null)Destroy(world.gameObject);world=null;sceneLevel=-1;page=Page.Multiplayer;selection=0;
 }
 // Shared button geometry keeps mouse, touch, keyboard and controller activation aligned.
 bool Button(Rect rect,string label,int order){return Button(label,order,rect.x,rect.y,rect.width,rect.height);}
 void HandleMultiplayer(){
  var net=CGMultiplayer.Ensure();
  if(CGControl.Back()){net.Stop(false);ToMain();return;}
  if(networkEditing)return;
  selection=menuNavigation.Read(selection,7,false);selection=(selection%7+7)%7;
  if(CGControl.Confirm())NetworkChoice(selection);
 }
 void NetworkChoice(int choice){
  var net=CGMultiplayer.Ensure();
  int port; if(!int.TryParse(networkPort,out port))port=0;
  if(choice==6){net.Stop(false);ToMain();return;}
  if(!net.Active&&!net.Connecting){
   if(choice==0)net.Host(networkName,port);
   if(choice==1)net.Join(networkName,networkAddress,port,networkCode);
  }else if(net.Active&&net.Phase==CGRoomPhase.Lobby){
   if(choice==0)net.Ready();
   if(choice==1&&net.CanStart)net.BeginRound();
   if(choice==2)net.SelectLevel((net.Level+9)%10);
   if(choice==3)net.SelectLevel((net.Level+1)%10);
   if(choice==4)net.SelectDifficulty((net.Difficulty+1)%3);
  }
 }
 string NetworkField(string label,string value,int max,float y){
  CGUIDraw.Text(new Rect(100,y,260,40),label,textStyle);
  GUI.SetNextControlName("LAN_"+label);
  return GUI.TextField(new Rect(370,y,380,44),value,max,new GUIStyle(GUI.skin.textField){fontSize=24,padding=new RectOffset(12,12,7,7)});
 }
 void DrawMultiplayer(){
  var net=CGMultiplayer.Ensure();Header("MULTIJUGADOR · SALA LAN");
  Panel(new Rect(70,155,1140,485),new Color(.62f,.56f,.44f));
  if(!net.Active&&!net.Connecting){
   networkName=NetworkField("Nombre",networkName,18,180);
   networkAddress=NetworkField("IP del anfitrión",networkAddress,15,240);
   networkPort=NetworkField("Puerto",networkPort,5,300);
   networkCode=NetworkField("Código de sala",networkCode,6,360);networkEditing=(GUI.GetNameOfFocusedControl()??"").StartsWith("LAN_");
   if(Button("CREAR SALA",0,100,440,330,60))NetworkChoice(0);
   if(Button("UNIRME",1,460,440,330,60))NetworkChoice(1);
   CGUIDraw.Text(new Rect(100,520,1040,44),"2–4 jugadores · PC y Android en el mismo Wi-Fi · contrarreloj con avatares compartidos",tinyStyle);
  }else if(net.Connecting)CGUIDraw.Text(new Rect(100,230,1040,70),"Conectando con la sala...",titleStyle);
  else{
   CGUIDraw.Text(new Rect(90,165,1100,40),(net.IsHost?"ANFITRIÓN · ":"SALA · ")+net.Code+" · "+CGMultiplayer.LocalAddresses()+":"+networkPort,textStyle);
   CGUIDraw.Text(new Rect(100,215,1080,40),CGLevelDesignV2.Get(net.Level).title+" · "+CGLevelDesignV2.ModeName(net.Difficulty),titleStyle);
   for(int i=0;i<net.Players.Count;i++){var p=net.Players[i];CGUIDraw.Text(new Rect(130,275+i*42,1000,38),p.name+" · "+p.platform+" · "+(p.ready?"LISTO":"Preparando"),textStyle);}
   if(Button("LISTO / CAMBIAR",0,100,460,300,60))NetworkChoice(0);
   bool enabled=GUI.enabled;GUI.enabled=enabled&&net.CanStart;
   if(Button("INICIAR",1,430,460,300,60))NetworkChoice(1);GUI.enabled=enabled;
   if(net.IsHost){
    if(Button("NIVEL ANTERIOR",2,100,535,250,50))NetworkChoice(2);
    if(Button("SIGUIENTE NIVEL",3,370,535,250,50))NetworkChoice(3);
    if(Button("DIFICULTAD",4,640,535,250,50))NetworkChoice(4);
   }
  }
  CGUIDraw.Text(new Rect(90,590,1100,40),net.Status,tinyStyle);
  if(Button("VOLVER",6,930,645,260,52))NetworkChoice(6);
 }
 void DrawNetworkOverlay(){
  if(!NetworkSession)return;var net=CGMultiplayer.Instance;
  if(net.Phase==CGRoomPhase.Countdown||net.Phase==CGRoomPhase.Loading){
   Panel(new Rect(420,270,440,110));CGUIDraw.Text(new Rect(430,278,420,90),net.Phase==CGRoomPhase.Loading?"ESPERANDO GUARDIANES":Mathf.CeilToInt(net.Remaining).ToString(),titleStyle);
  }
  Panel(new Rect(895,125,365,85));CGUIDraw.Text(new Rect(905,130,345,70),"LAN · "+net.Elapsed.ToString("0.0")+" s\n"+net.Players.Count+" guardianes",textStyle);
  if(net.Phase==CGRoomPhase.Results){
   Panel(new Rect(260,180,760,400));CGUIDraw.Text(new Rect(280,195,720,50),"RESULTADOS DE LA SALA",titleStyle);
   var standings=net.Players.OrderBy(p=>p.finish<0?float.MaxValue:p.finish).ToArray();
   for(int i=0;i<standings.Length;i++)CGUIDraw.Text(new Rect(300,260+i*44,680,40),(i+1)+". "+standings[i].name+" · "+(standings[i].finish<0?"SIN FINALIZAR":standings[i].finish.ToString("0.00")+" s"),textStyle);
   if(net.IsHost&&Button("VOLVER A LA SALA",8,390,500,500,60))net.ReturnLobby();
  }
 }
 void HandleDifficulty(){
  selection=menuNavigation.Read(selection,5,false);selection=(selection%5+5)%5;
  if(CGControl.Back()){page=Page.Main;return;}
  if(CGControl.Confirm())DifficultyChoice(selection);
 }
 void DifficultyChoice(int choice){if(choice==3){CGStore.Data.settings.reduceMotion=!CGStore.Data.settings.reduceMotion;CGStore.Save();return;}if(choice<3){CGStore.Data.settings.difficulty=choice;CGStore.Save();}page=Page.Main;selection=6;}
 void DrawDifficulty(){
  Header("DIFICULTAD");
  string[] descriptions={"ASISTIDO · Pistas desde el inicio","NORMAL · Pistas después de intentarlo","EXPERTO · Secuencias completas y rutas opcionales"};
  for(int i=0;i<3;i++)if(Button(descriptions[i],i,220,220+i*100,840,72))DifficultyChoice(i);
  if(Button("MOVIMIENTO REDUCIDO: "+(CGSettingsRuntime.Options.reduceMotion?"SÍ":"NO"),3,300,545,680,55))DifficultyChoice(3);
  if(Button("VOLVER",4,440,615,400,55))DifficultyChoice(4);
 }
}
}
