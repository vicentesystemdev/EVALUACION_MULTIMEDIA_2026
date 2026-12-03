using UnityEngine;
namespace CampusGlitch {
public class CGWorld : MonoBehaviour {
  public CGGame game; public CGLevelSpec spec;public int index;
  public Transform root;public CGHero hero;public CGEnemy boss;
  public float spawnX=2,checkpointX=2;
  public bool checkpoint=false;
  public Vector2 checkpointPosition;
  public readonly System.Collections.Generic.List<CGEnemy> foes=new System.Collections.Generic.List<CGEnemy>();
  public readonly System.Collections.Generic.List<CGInteractionV2> interactions=new System.Collections.Generic.List<CGInteractionV2>();
  public CGLevelLayout Layout {get{return CGLevelDesignV2.Get(index);}}
  public int Difficulty {get{return game!=null?game.RoundDifficulty:1;}}
  public Camera ViewCamera {get;private set;}
  Texture2D solidTex;
  static string TilePath(int level){
    string[] tiles={"Floor_ExteriorStone","Floor_GrayVinyl","Floor_Technical","Floor_WhiteClinic","Floor_Technical","Floor_GrayVinyl","Floor_WoodGray","Floor_GreenTurf","Floor_WhiteClinic","Floor_WhiteClinic"};
    return "01_Nuevos_Modulares/00_Global/Arquitectura/"+tiles[level];
  }
  public void Setup(CGGame g,int level,bool editorPreview=false){game=g;index=level;spec=CGLevels.All[level];root=new GameObject("CG_Level"+level+"_Root").transform;root.SetParent(transform);
    Camera cam=editorPreview?null:Camera.main;
    if(editorPreview){var cameraObject=new GameObject("Camara_Vista_Previa");cameraObject.transform.SetParent(root,false);cam=cameraObject.AddComponent<Camera>();cam.enabled=false;}
    if(cam==null){GameObject cg=new GameObject("Gameplay_Camera");cg.tag="MainCamera";cam=cg.AddComponent<Camera>();cam.orthographic=true;cam.orthographicSize=5.65f;cg.AddComponent<AudioListener>();}
    ViewCamera=cam;
    cam.orthographic=true;cam.orthographicSize=5.7f;cam.clearFlags=CameraClearFlags.SolidColor;cam.transform.rotation=Quaternion.identity;cam.transform.position=new Vector3(8f,2.2f,-10f);cam.backgroundColor=new Color(.055f,.10f,.18f);
    CGLevelOneStage.Quad(root,"Volumen_Fondo",new Vector3(36.5f,4,0),new Vector2(200,60),new Color(.018f,.028f,.065f),-250);
    CGLevelOneStage.Quad(root,"Profundidad_Bajo_Suelo",new Vector3(36.5f,-7,0),new Vector2(200,12),new Color(.018f,.028f,.065f),-9);
    bool updatedCampus=CGCampusStageV2.Build(this);
    if(!updatedCampus){CreateBackground();AddArchitecture();AddAmbientDecorations();}
    checkpointPosition=Layout.spawn;spawnX=checkpointX=Layout.spawn.x;
    if(!editorPreview&&game!=null&&!game.NetworkSession&&CGStore.Data.missions!=null){
      var saved=System.Array.Find(CGStore.Data.missions,s=>s!=null&&s.levelId==Layout.id&&s.version==3&&s.hasCheckpoint);
      if(saved!=null&&Vector2.Distance(saved.checkpoint,Layout.checkpointPoint)<.1f){checkpoint=true;checkpointPosition=saved.checkpoint;checkpointX=checkpointPosition.x;}
    }
    foreach(var hole in Layout.holes){CGLevelOneStage.Quad(root,"Caida_Visible",new Vector3(hole.x,-4,0),new Vector2(hole.width,8),new Color(.045f,.055f,.055f),8);}
    foreach(var ground in Layout.ground)Platform(ground.x,ground.y,ground.width,ground.height,false);
    foreach(var platform in Layout.platforms){var block=Platform(platform.x,platform.y,platform.width,platform.height,true);if(platform.moveX!=0||platform.moveY!=0){var motion=block.AddComponent<CGMovingPlatform>();motion.travel=new Vector2(platform.moveX,platform.moveY);motion.period=platform.period;}if(!string.IsNullOrEmpty(platform.requires)){var gate=block.AddComponent<CGObjectiveGate>();gate.game=game;gate.requires=platform.requires;}}
    foreach(var stair in Layout.stairs)Staircase(stair);
    // Side boundaries prevent walking outside the authored map; art does not define collision.
    Boundary(-.5f);Boundary(Layout.length+.5f);
    for(int x=5;x<Layout.length-5;x+=5+(index%3)){
      string prop=spec.props[(x/4+index)%spec.props.Length];
      if(prop.Contains("Floor")||prop.Contains("Rail")||prop.Contains("Entrance"))continue;
      Prop(prop,x,.8f,prop.Contains("Bench")||prop.Contains("Stool")?.9f:1.6f,false);
    }
    Prop("UNIFRANZ_Sign",2,3.8f,1.8f,false);

    for(int n=0;n<3;n++){
      float x=Layout.fragments[n].x,y=Layout.fragments[n].y;
      var item=new GameObject("Fragmento_Datos_"+(n+1));item.transform.SetParent(root);item.transform.position=new Vector3(x,y,0);item.AddComponent<CGPickup>().Setup(game,n);
    }

    SpawnAssistant();
    foreach(var encounter in Layout.encounters){SpawnEnemy(encounter.point.x,encounter.kind,false,encounter.point.y,encounter.patrol);}
    SpawnTool(0,Layout.spawn+new Vector2(3,.9f));SpawnTool(1,Layout.checkpointPoint+new Vector2(1,.9f));
    if(Layout.fragments.Length>1)SpawnTool(2,Layout.fragments[1]+Vector2.right);
    // Boss identities are resolved through their level's staged puzzles, not repeated combat gates.
    AddInteraction("checkpoint",Layout.checkpointPoint+Vector2.up*.8f,null);
    AddInteraction("exit",Layout.exit,null);
    foreach(var objective in Layout.objectives)AddInteraction("objective",objective.point,objective);
    var objectPlayer=new GameObject("PLAYER_Lobo_Guardian");objectPlayer.transform.SetParent(root);objectPlayer.transform.position=checkpointPosition;hero=objectPlayer.AddComponent<CGHero>();hero.Setup(game);
    var cameraFollow=cam.gameObject.GetComponent<CGCamera>(); if(cameraFollow==null)cameraFollow=cam.gameObject.AddComponent<CGCamera>();cameraFollow.follow=hero.transform;cameraFollow.levelWidth=Layout.length;cameraFollow.levelHeight=Layout.height;cameraFollow.vertical=Layout.height>20;cam.orthographicSize=Layout.cameraSize;
  }
  void Boundary(float x){var wall=new GameObject("Limite_Del_Mapa");wall.transform.SetParent(root);wall.transform.position=new Vector3(x,Layout.height*.5f,0);wall.AddComponent<BoxCollider2D>().size=new Vector2(1,Layout.height+20);}
  void Staircase(CGStairSpec stair){
    var stairs=new GameObject("Gradas_Transitables");stairs.transform.SetParent(root,false);stairs.transform.position=stair.start;
    int count=Mathf.Max(2,stair.steps);float tread=stair.width/count,step=stair.rise/count;
    var stairArt=CGArt.Get(index==0?"01_Nuevos_Modulares/01_Exterior/EntranceStaircase":"01_Nuevos_Modulares/03_Mezanine/MezanineStair");
    if(stairArt!=null){var art=new GameObject("Arte_Original_Gradas");art.transform.SetParent(stairs.transform,false);art.transform.localPosition=new Vector3(stair.width*.5f,stair.rise*.5f,0);art.transform.localScale=new Vector3(Mathf.Abs(stair.width)/stairArt.bounds.size.x,stair.rise/stairArt.bounds.size.y,1);var sr=art.AddComponent<SpriteRenderer>();sr.sprite=stairArt;sr.flipX=stair.width<0;sr.sortingOrder=7;}
    else
    for(int i=0;i<count;i++){
      float height=(i+1)*step;
      CGLevelOneStage.Quad(stairs.transform,"Peldaño_"+i,new Vector3((i+.5f)*tread,height*.5f,0),new Vector2(Mathf.Abs(tread),height),new Color(.52f,.52f,.47f),6,true);
      CGLevelOneStage.Quad(stairs.transform,"Huella_"+i,new Vector3((i+.5f)*tread,height,0),new Vector2(Mathf.Abs(tread),.035f),new Color(.81f,.78f,.65f),7,true);
    }
    // A continuous collision ramp prevents snagging on tiny risers while the treads stay visible.
    var surface=stairs.AddComponent<PolygonCollider2D>();surface.points=new[]{new Vector2(0,0),new Vector2(stair.width,0),new Vector2(stair.width,stair.rise)};
    stairs.AddComponent<CGSurface>();
  }
  void AddInteraction(string kind,Vector2 point,CGObjectiveSpec objective){
    var obj=new GameObject(kind+"_"+(objective!=null?objective.id:""));obj.transform.SetParent(root);obj.transform.position=point;
    var interaction=obj.AddComponent<CGInteractionV2>();interaction.kind=kind;interaction.point=point;interaction.objective=objective;interactions.Add(interaction);
    var beacon=new GameObject("Guia_Siguiente_Objetivo");beacon.transform.SetParent(obj.transform,false);var guide=beacon.AddComponent<CGGuidanceBeacon>();guide.game=game;guide.target=interaction;
    if(objective!=null){
      string[] kinds={"Guardia_U","Recepcionista","Director","Tecnica_Lab","Docente","Estudiante","Unifranzito","Estudiante","Noemi_Moller","Docente"};
      int station=System.Array.IndexOf(Layout.objectives,objective);string npcKind=station==0?kinds[index]:station%3==1?"Estudiante":station%3==2?"Docente":"Unifranzito";var npcObj=new GameObject("PERSONAJE_"+objective.id);npcObj.transform.SetParent(obj.transform,false);npcObj.transform.localPosition=Vector3.zero;
      var baseSprite=npcObj.AddComponent<SpriteRenderer>();baseSprite.sortingOrder=21;baseSprite.sprite=CGArt.NPC(npcKind,0);
      CGCampusActors.Npc(npcObj,npcKind,this);
      var npc=npcObj.GetComponent<CGCampusNPC>();if(npc==null){npc=npcObj.AddComponent<CGCampusNPC>();npc.Configure(this,npcKind);}
      npc.objective=objective;return;
    }
    string prop=kind=="exit"?"PortalTransition":kind=="checkpoint"?"CheckpointPillar":"TerminalHacking";
    var visual=new GameObject("Estado_Visible");visual.transform.SetParent(obj.transform,false);
    var sr=visual.AddComponent<SpriteRenderer>();sr.sprite=CGCampusVisual.Prop(prop)??CGArt.Get("01_Nuevos_Modulares/Global_Gameplay/"+prop);sr.sortingOrder=17;
    if(sr.sprite!=null)visual.transform.localScale=Vector3.one*(1.5f/Mathf.Max(.01f,sr.sprite.bounds.size.y));

  }
  void CreateBackground(){Sprite sky=CGArt.Get("Backgrounds/Background_"+index.ToString("00"));if(sky==null)return;
    for(int j=0;j<5;j++){GameObject obj=new GameObject("Fondo_Parallax_"+j);obj.transform.SetParent(root);var sr=obj.AddComponent<SpriteRenderer>();sr.sprite=sky;sr.sortingOrder=-100+j;obj.transform.position=new Vector3(j*19,3f,0);
     float w=sr.sprite.bounds.size.x;obj.transform.localScale=new Vector3(25/Mathf.Max(.1f,w),12/Mathf.Max(.1f,sr.sprite.bounds.size.y),1);
     CGParallax par=obj.AddComponent<CGParallax>();par.cameraTransform=ViewCamera!=null?ViewCamera.transform:null;par.startX=j*19;par.factor=.12f;
    }
  }
  GameObject Platform(float x,float y,float w,float h,bool raised){var obj=new GameObject(raised?"Plataforma_Elevada":"Ground");obj.transform.SetParent(root);obj.transform.position=new Vector3(x,y,0);
    GameObject visual=new GameObject("Arte_Tile_2D");visual.transform.SetParent(obj.transform,false);
    var sr=visual.AddComponent<SpriteRenderer>();sr.sortingOrder=raised?5:6;
    sr.sprite=CGArt.Get(raised?"01_Nuevos_Modulares/00_Global/Arquitectura/Platform_Thick":TilePath(index));
    if(sr.sprite!=null)visual.transform.localScale=new Vector3(w/Mathf.Max(.01f,sr.sprite.bounds.size.x),h/Mathf.Max(.01f,sr.sprite.bounds.size.y),1);
    else {sr.sprite=MakeSolid(raised?new Color(.35f,.4f,.46f):new Color(.45f,.47f,.52f));visual.transform.localScale=new Vector3(w,h,1);}
    // Collider dimensions must be world units, never derived from sprite pixel size.
    BoxCollider2D col=obj.AddComponent<BoxCollider2D>();col.size=new Vector2(w,h);obj.AddComponent<CGSurface>();
    if(raised){col.usedByEffector=true;var oneWay=obj.AddComponent<PlatformEffector2D>();oneWay.useOneWay=true;oneWay.useOneWayGrouping=true;oneWay.surfaceArc=165;}

    if(raised)CGLevelOneStage.Quad(obj.transform,"Borde_Legible",new Vector3(0,h*.5f-.02f,0),new Vector2(w,.04f),new Color(.74f,.63f,.43f),7,true);
    return obj;
  }
  // All elements are real SpriteRenderers in side view; objects and collision geometry remain separate.
  void Piece(Transform parent,string id,string asset,float x,float y,float width,float height,int sorting) {
    Sprite sprite=CGArt.Get(asset);
    if(sprite==null)return;
    GameObject part=new GameObject(id);part.transform.SetParent(parent,false);
    part.transform.localPosition=new Vector3(x,y,0);
    SpriteRenderer sr=part.AddComponent<SpriteRenderer>();sr.sprite=sprite;sr.sortingOrder=sorting;
    part.transform.localScale=new Vector3(width/Mathf.Max(.01f,sprite.bounds.size.x),height/Mathf.Max(.01f,sprite.bounds.size.y),1);
  }
  void AddArchitecture(){
    Transform backdrop=new GameObject("Arquitectura_2D_Modular").transform;
    backdrop.SetParent(root,false);
    string prefix="Environment/L"+index.ToString("00")+"_";
    // Interior levels have modular architecture rather than an exterior panorama pasted behind them.
    for(int block=0;block<12;block++){
      float x=block*6.4f;
      Piece(backdrop,"ARTE_ESPECIFICO_"+spec.key+"_"+block,"Themes/Level"+index.ToString("00")+"_Panel"+(block%6),x+2.2f,3.7f,6.4f,5.8f,-31);
      if(block%4==2 && index!=6 && index!=7) {
        Piece(backdrop,"Ventanal_"+block,prefix+"Window",x+2.2f,3.0f,3.0f,2.8f,-24);
        Piece(backdrop,"Iluminacion_"+block,prefix+"Light",x+4.9f,5.0f,.95f,.95f,-8);
      } else {
        Piece(backdrop,"Acceso_Modular_"+block,prefix+"Door",x+2.1f,1.1f,1.75f,2.75f,-20);
        Piece(backdrop,"Bandera_Campus_"+block,prefix+"Banner",x+5.1f,2.65f,1.15f,2.2f,-7);
      }
      if(block%2==0)Piece(backdrop,"Pilar_"+block,prefix+"Column",x+5.95f,2.80f,.52f,5.55f,-19);
      Piece(backdrop,"Zocalo_"+block,prefix+"FloorCap",x+2.2f,.0f,6.4f,.45f,-12);
      if(block%3==0 && index!=9)Piece(backdrop,"Maceta_"+block,prefix+"Plant",x+5.6f,.78f,1.0f,1.15f,9);
    }
    // Elevated railings are attached to their physical platforms in Platform().
  }
  void AddAmbientDecorations() {
    Transform extras=new GameObject("Efectos_Ambientales_2D").transform;
    extras.SetParent(root,false);
    string prefix="Environment/L"+index.ToString("00")+"_";
    for(int x=6;x<70;x+=9){
      GameObject fx=new GameObject("Brillo_Digital_"+x);fx.transform.SetParent(extras,false);
      fx.transform.position=new Vector3(x,3.6f,0);
      var sr=fx.AddComponent<SpriteRenderer>();sr.sprite=CGArt.Get(prefix+"Glow");sr.sortingOrder=18;
      fx.transform.localScale=Vector3.one*.3f;
      var flicker=fx.AddComponent<CGAmbientGlow>();flicker.seed=x;
    }
  }
  static Sprite fallSprite;
  static Sprite MakeSolid(Color c){if(fallSprite!=null)return fallSprite;Texture2D t=new Texture2D(1,1);t.SetPixel(0,0,c);t.Apply();fallSprite=Sprite.Create(t,new Rect(0,0,1,1),new Vector2(.5f,.5f),1);return fallSprite;}
  public void Prop(string name,float x,float y,float height,bool interactive,string fixedPath=null){Sprite updated=CGCampusVisual.Prop(name);Sprite s=updated??(!string.IsNullOrEmpty(fixedPath)?CGArt.Get(fixedPath):CGArt.Prop(spec,name));
    if(s==null)return;
    if(updated!=null){if(name=="PortalTransition")height=2.65f;y=height*.5f;}
    GameObject go=new GameObject("PROP_"+name);go.transform.SetParent(root);go.transform.position=new Vector3(x,y,0);SpriteRenderer sr=go.AddComponent<SpriteRenderer>();sr.sprite=s;sr.sortingOrder=interactive?16:-4;
    float aspect=s.bounds.size.x/Mathf.Max(.01f,s.bounds.size.y);float visibleH=Mathf.Max(0.55f,height);go.transform.localScale=new Vector3(visibleH/Mathf.Max(.01f,s.bounds.size.y),visibleH/Mathf.Max(.01f,s.bounds.size.y),1);
    if(interactive){
      var inter=go.AddComponent<CGMarker>();inter.game=game;inter.kind=name;
      string clip=name=="CheckpointPillar"?"Checkpoint_Active":name=="TerminalHacking"?"Terminal_Screen":name=="PortalTransition"?"Portal_Transition":"";
      if(updated==null&&!string.IsNullOrEmpty(clip)){
         GameObject animated=new GameObject("EFECTO_ANIMADO_"+clip);
         animated.transform.SetParent(go.transform,false);
         animated.transform.localPosition=new Vector3(0,.13f,0);
         animated.transform.localScale=Vector3.one*.62f;
         SpriteRenderer overlay=animated.AddComponent<SpriteRenderer>();overlay.sortingOrder=20;
         CGAnimatedProp frames=animated.AddComponent<CGAnimatedProp>();
         frames.Configure(clip,clip=="Terminal_Screen"?4:5,8f);
      }
    }
  }
  void SpawnNPC(float x,string kind){GameObject npc=new GameObject("NPC_"+kind);npc.transform.SetParent(root);npc.transform.position=new Vector3(x,1.02f,0);SpriteRenderer s=npc.AddComponent<SpriteRenderer>();s.sortingOrder=15;s.sprite=CGArt.NPC(kind,0);var anim=npc.AddComponent<CGFrameAnimator>();anim.view=s;anim.npcKind=kind;
    if(s.sprite!=null)npc.transform.localScale=Vector3.one*(1.65f/s.sprite.bounds.size.y);npc.transform.position=new Vector3(x,.825f,0);var actor=npc.AddComponent<CGMarker>();actor.kind="NPC";actor.game=game;CGCampusActors.Npc(npc,kind,this);}
  void SpawnAssistant(){GameObject npc=new GameObject("Asistente_Digital");npc.transform.SetParent(root);npc.transform.position=new Vector3(4,2f);var sr=npc.AddComponent<SpriteRenderer>();sr.sortingOrder=18;sr.sprite=CGArt.Get("Playable/Assistant_idle_00");var an=npc.AddComponent<CGFrameAnimator>();an.assistant=true;an.view=sr;if(sr.sprite!=null)npc.transform.localScale=Vector3.one*(.72f/sr.sprite.bounds.size.y);
    var follow=npc.AddComponent<CGAssistantFollow>();follow.game=game;CGCampusActors.Assistant(npc,this);}
  void SpawnEnemy(float x,string name,bool isBoss,float floor=0,float patrol=2.3f){GameObject en=new GameObject("ENEMY_"+name);en.transform.SetParent(root);en.transform.position=new Vector3(x,floor+(name=="Centinela"?1.4f:isBoss?0.65f:0.45f),0);CGEnemy enemy=en.AddComponent<CGEnemy>();enemy.Setup(game,name,isBoss);foes.Add(enemy);enemy.left=x-patrol;enemy.right=x+patrol;if(floor<.1f)foreach(var ground in Layout.ground)if(x>=ground.x-ground.width*.5f&&x<=ground.x+ground.width*.5f){enemy.left=Mathf.Max(enemy.left,ground.x-ground.width*.5f+.55f);enemy.right=Mathf.Min(enemy.right,ground.x+ground.width*.5f-.55f);break;}if(isBoss)boss=enemy;CGCampusActors.Enemy(en,enemy,this);}
  void SpawnTool(int type,Vector2 point){
    var obj=new GameObject(type==0?"Herramienta_Botiquin":type==1?"Herramienta_Celda":"Herramienta_Lupa");obj.transform.SetParent(root);obj.transform.position=point;
    var view=obj.AddComponent<SpriteRenderer>();view.sortingOrder=20;
    view.sprite=CGArt.Get(type==0?"01_Nuevos_Modulares/Global_UI/HeartFull":type==1?"Abilities/EnergyBurst":"01_Nuevos_Modulares/Global_UI/CoinIcon");
    if(view.sprite!=null)obj.transform.localScale=Vector3.one*(.55f/view.sprite.bounds.size.y);
    var pickup=obj.AddComponent<CGToolPickup>();pickup.game=game;pickup.kind=type;
    var area=obj.AddComponent<CircleCollider2D>();area.isTrigger=true;area.radius=view.sprite!=null?.7f/Mathf.Max(.01f,obj.transform.localScale.x):.7f;
  }
  void PlaceSign(string text,float x,float y){
    var board=new GameObject("Señal_Del_Nivel");board.transform.SetParent(root,false);board.transform.position=new Vector3(x,y,0);
    CGLevelOneStage.Quad(board.transform,"Panel",Vector3.zero,new Vector2(4.7f,.92f),new Color(.035f,.065f,.13f),-3,true);
    CGLevelOneStage.Quad(board.transform,"Borde_Institucional",new Vector3(0,.45f,0),new Vector2(4.7f,.035f),new Color(1,.6f,.1f),-2,true);
    var label=new GameObject("Nombre");label.transform.SetParent(board.transform,false);
    var mesh=label.AddComponent<TextMesh>();mesh.text=text.Replace(" / ","\n").ToUpperInvariant();mesh.fontSize=40;mesh.characterSize=.065f;mesh.anchor=TextAnchor.MiddleCenter;mesh.alignment=TextAlignment.Center;mesh.color=new Color(1,.84f,.55f);
    label.GetComponent<MeshRenderer>().sortingOrder=-1;
  }
}
public class CGAssistantFollow:MonoBehaviour {
 public CGGame game;
 void Update(){if(game==null||game.Hero==null)return;Vector3 target=game.Hero.transform.position+new Vector3(-1.2f,2.05f+0.19f*Mathf.Sin(Time.time*3),0);transform.position=Vector3.Lerp(transform.position,target,Time.deltaTime*3f);}
}
public class CGMarker:MonoBehaviour {public CGGame game;public string kind;}
}

namespace CampusGlitch {
public class CGAmbientGlow:UnityEngine.MonoBehaviour {
 public float seed;
 UnityEngine.SpriteRenderer sr;
 void Awake(){sr=GetComponent<UnityEngine.SpriteRenderer>();}
 void Update(){if(sr==null)return;
    float alpha=.35f+.27f*UnityEngine.Mathf.Sin(UnityEngine.Time.time*2f+seed);
    sr.color=new UnityEngine.Color(1,1,1,alpha);
    transform.localScale=UnityEngine.Vector3.one*(.28f+.035f*UnityEngine.Mathf.Sin(UnityEngine.Time.time*3.7f+seed));
 }
}
}
