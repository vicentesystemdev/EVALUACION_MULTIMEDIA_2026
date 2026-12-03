using System;
using UnityEngine;
namespace CampusGlitch {
public class CGSurface:MonoBehaviour{}
public class CGFrameAnimator:MonoBehaviour {
 public SpriteRenderer view;
 public string npcKind="",enemyKind="",assistantMode="idle";
 public bool hero=false, assistant=false;
 public int forced=-1;
 float timer; string lastState="";
 public void Update(){if(view==null)return;timer+=Time.deltaTime; int frame=(int)(timer*9);
   Sprite sprite=null;
   if(hero){CGHero h=GetComponentInParent<CGHero>(); if(h!=null){
       bool official=CGStore.Data.useOriginalWolf;
       if(!official && CGGuardianArt.Available)return;
       int startFrame=0,count=2;
       bool hurt=h.hurtUntil>Time.time;
       bool attacking=h.attackUntil>Time.time;
       bool ascending=h.Body!=null&&h.Body.linearVelocity.y>0f;
       string state=hurt?"damage":attacking?"attack":!h.Grounded?(ascending?"jump":"fall"):Mathf.Abs(h.moveInput)>.15f?(h.running?"run":"walk"):"idle";
       if(state!=lastState){lastState=state;timer=0f;frame=0;}
       if(official){
         if(hurt||attacking){startFrame=13;count=4;}
         else if(!h.Grounded){startFrame=10;count=3;}
         else if(Mathf.Abs(h.moveInput)>.15f){startFrame=h.running?6:2;count=4;}
       }else{
         if(hurt){startFrame=19;count=2;}
         else if(attacking){startFrame=15;count=4;}
         else if(!h.Grounded){startFrame=ascending?10:13;count=ascending?3:2;}
         else if(Mathf.Abs(h.moveInput)>.15f){startFrame=h.running?6:2;count=4;}
       }
       float fps=state=="idle"?4:state=="walk"?10:state=="run"?14:state=="attack"?18:state=="damage"?16:8;frame=(int)(timer*fps);
       Sprite next=CGArt.Player(CGStore.Data.purpleEquipped,startFrame+frame%count,official);
       if(next!=null)view.sprite=next;
       view.color=hurt&&!CGStore.Data.reduceFlash?new Color(1f,.72f,.72f,1f):Color.white;
       view.flipX=!h.facesRight;
       // Light body bounce: active when running, idle breathing. Discrete pixel art stays crisp.
       float bob=h.Grounded?(Mathf.Abs(h.moveInput)>.1f?Mathf.Round(Mathf.Sin(Time.time*(h.running?19:13)))*.023f:Mathf.Round(Mathf.Sin(Time.time*3f))*.012f):0f;
       view.transform.localPosition=new Vector3(0,(official ? .82f : 1.0f)+bob,0);
       float height=official?1.85f:2.05f;
       if(view.sprite!=null){float spriteH=Mathf.Max(.01f,view.sprite.bounds.size.y);float sc=height/spriteH;view.transform.localScale=Vector3.one*sc;}
   }}
   else if(assistant){sprite=CGArt.Get("Playable/Assistant_"+assistantMode+"_"+(frame%3).ToString("00"));}
   else if(!string.IsNullOrEmpty(npcKind)){sprite=CGArt.NPC(npcKind,frame%4);}
   else if(!string.IsNullOrEmpty(enemyKind)){sprite=CGArt.Enemy(enemyKind,frame%4);}
   if(sprite!=null)view.sprite=sprite;
 }
}
public class CGHero:MonoBehaviour {
 const float JumpSpeed=14.4f; // Clears the raised first tier (up to 3.00 units) with the existing gravity.
 static PhysicsMaterial2D movementMaterial;
 public Rigidbody2D Body {get;private set;}
 public float moveInput;public bool facesRight=true,running,Grounded;
 public int hearts=3; public float hurtUntil,attackUntil;float lastGrounded=-999f,queuedJump=-999f,lastAttack;
 int inputBlockedThroughFrame=-1; // Marcelo #13: ignore the key that closed Game Over/Pause.
 public CGAbilityState Skills {get;private set;}=new CGAbilityState();
 readonly System.Collections.Generic.List<RaycastHit2D> groundHits=new System.Collections.Generic.List<RaycastHit2D>();
 CGGame game;CGFrameAnimator anim;
 public void Setup(CGGame g){game=g;Body=gameObject.AddComponent<Rigidbody2D>();Body.gravityScale=3.2f;Body.freezeRotation=true;Body.collisionDetectionMode=CollisionDetectionMode2D.Continuous;
   CapsuleCollider2D co=gameObject.AddComponent<CapsuleCollider2D>();co.size=new Vector2(0.76f,1.64f);co.offset=new Vector2(0,0.82f);
   // Horizontal input must not create enough wall friction to hold the body in the air.
   if(movementMaterial==null)movementMaterial=new PhysicsMaterial2D("Lobo_Movimiento"){friction=0f,bounciness=0f};
   co.sharedMaterial=movementMaterial;
   GameObject art=new GameObject("LoboGuardián_Sprite");art.transform.SetParent(transform,false);art.transform.localPosition=new Vector3(0,1.0f,0);
   SpriteRenderer sr=art.AddComponent<SpriteRenderer>();sr.sortingOrder=25;sr.sprite=CGArt.Player(CGStore.Data.purpleEquipped,0,CGStore.Data.useOriginalWolf);
   anim=gameObject.AddComponent<CGFrameAnimator>();anim.view=sr;anim.hero=true;
   gameObject.AddComponent<CGGuardianVisual>().Configure(this,sr);
   gameObject.AddComponent<CGAbilityVisual>().Configure(this);
   // Keep the artwork legible; collider geometry remains independent from the sprite.
   art.transform.localScale=Vector3.one;
 }
 void Update(){if(game==null||!game.AcceptsPlayerInput||Time.frameCount<=inputBlockedThroughFrame){moveInput=0;running=false;return;}
   Skills.Tick(Time.deltaTime);
   moveInput=CGControl.Axis(); running=CGControl.HoldRun();if(Mathf.Abs(moveInput)>0.07f)facesRight=moveInput>0;
   if(Grounded)lastGrounded=Time.time;
   bool jumpPressed=CGControl.Jump();if(jumpPressed)queuedJump=Time.time;
   if(Time.time-queuedJump<0.15f&&Time.time-lastGrounded<0.14f){Body.linearVelocity=new Vector2(Body.linearVelocity.x,JumpSpeed);queuedJump=-999;lastGrounded=-999;CGAudio.Play("Jump");}
   if(CGControl.Attack())TryAttack();
   if(CGControl.Ability())ActivateAbility(CGStore.Data.equippedAbility);
   if(CGControl.Interact())game.InteractNearPlayer();
 }
 void FixedUpdate(){if(Body==null||game==null)return;
    Grounded=false;groundHits.Clear();gameObject.scene.GetPhysicsScene2D().Raycast(transform.position+new Vector3(0,0.08f,0),Vector2.down,0.23f,ContactFilter2D.noFilter,groundHits);
    foreach(var hit in groundHits){if(hit.collider!=null&&!hit.collider.isTrigger&&hit.collider.GetComponent<CGSurface>()!=null){Grounded=true;break;}}
    if(!game.Playing)return;
    float speed=running?5.8f:3.5f;
    Body.linearVelocity=new Vector2(Skills.Active(0,Time.time)?(facesRight?1:-1)*CGAbilities.Stats(CGStore.Data,0).speed:moveInput*speed,Body.linearVelocity.y);
    if(transform.position.y<-9f)game.HandleHeroFall();
 }
 public bool TryAttack(){if(game==null||!game.AcceptsPlayerInput||Time.time-lastAttack<=.48f)return false;lastAttack=Time.time;attackUntil=Time.time+.23f;CGAudio.Play("Attack");game.Attack(transform.position+new Vector3(facesRight?.85f:-.85f,.7f,0));return true;}
 public bool ActivateAbility(int id){
   if(game==null||!game.AcceptsPlayerInput)return false;
   var stats=CGAbilities.Stats(CGStore.Data,id);
   if(!Skills.TryActivate(id,CGAbilities.Unlocked(CGStore.Data,id),Time.time,stats)){game.Hint(!CGAbilities.Unlocked(CGStore.Data,id)?"Habilidad bloqueada: "+CGAbilities.Gate(Mathf.Clamp(id,0,3)):Skills.Energy<stats.cost?"Carga insuficiente: necesitas "+stats.cost+" puntos":"Habilidad recargando");return false;}
   if(id==1){attackUntil=Time.time+.3f;CGPowerProjectile.Spawn(game,this,stats);}
   if(id==3){attackUntil=Time.time+.25f;game.AttackPulse(transform.position+new Vector3(facesRight?1.1f:-1.1f,.8f,0),stats.range,stats.damage);}
   CGAudio.Play(id==3?"Attack":"Checkpoint");game.Hint(CGAbilities.Names[id]);return true;
 }
 public void Damage(int n){ApplyDamage(n,false);}
 public bool DamageFromFall(){return ApplyDamage(1,true);}
 bool ApplyDamage(int n,bool fromFall){
   if(n<=0||game==null||!game.Playing||hearts<=0||(!fromFall&&Time.time<hurtUntil))return false;
   // Victor: the shield absorbs enemy hits, never falls out of the level.
   if(!fromFall&&Skills.Absorb(Time.time)){GetComponent<CGAbilityVisual>()?.ShieldImpact();game.Hint("Escudo: golpe absorbido");return false;}
   hearts=Mathf.Max(0,hearts-n);hurtUntil=Time.time+1.1f;
   if(Body!=null&&!fromFall&&hearts>0)Body.AddForce(new Vector2(facesRight?-3f:3f,4f),ForceMode2D.Impulse);
   if(hearts==0)game.KillHero();
   else{CGAudio.Play("Damage");game.Hint("¡Cuidado! Señal de vida reducida.");}
   return true;
 }
 public void StopActions(){
   moveInput=0;running=false;queuedJump=-999;lastGrounded=-999;
   attackUntil=0;inputBlockedThroughFrame=Time.frameCount;Skills.Cancel();
   if(Body!=null){Body.linearVelocity=Vector2.zero;Body.angularVelocity=0;}
 }
 public void RespawnAt(Vector3 position,bool restoreHearts){
   StopActions();transform.position=position;
   if(Body!=null)Body.position=new Vector2(position.x,position.y);
   Grounded=false;if(restoreHearts)hearts=3;
   hurtUntil=Time.time+1.1f;lastAttack=Time.time-1;
 }
}
public class CGEnemy:MonoBehaviour {
  public string kind;public bool boss;public int hp=2;public float left,right;CGGame game;float direction=-1,phase,attackTimer,originY,windupUntil,damageUntil;bool winding;SpriteRenderer[] combatViews;
  public void Setup(CGGame g,string k,bool isBoss){game=g;kind=k;boss=isBoss;hp=isBoss?7+g.sceneLevel/2+g.RoundDifficulty*2:1+g.RoundDifficulty+(g.sceneLevel>=6?1:0);phase=(g.sceneLevel*.37f+transform.position.x*.1f)%3;originY=transform.position.y;
    var sr=gameObject.AddComponent<SpriteRenderer>();sr.sortingOrder=21;sr.sprite=CGArt.Enemy(kind,0);
    var anim=gameObject.AddComponent<CGFrameAnimator>();anim.view=sr;anim.enemyKind=kind;
    var col=gameObject.AddComponent<CircleCollider2D>();col.radius=isBoss?0.95f:0.5f;col.isTrigger=true;
    left=transform.position.x-2.3f;right=transform.position.x+2.3f;
  }
  void Start(){combatViews=GetComponentsInChildren<SpriteRenderer>();}
  void Update(){if(game==null||!game.Playing)return;
    phase+=Time.deltaTime; float x=transform.position.x;
    if(!boss&&!winding){x+=direction*Time.deltaTime*(kind=="Bug_Saltador"?2:1.2f)*(1+game.sceneLevel*.035f+(game.RoundDifficulty-1)*.18f);if(x<left||x>right){direction*=-1;x=Mathf.Clamp(x,left,right);}}
    float baseY=originY;
    if(kind=="Bug_Saltador")baseY+=Mathf.Abs(Mathf.Sin(phase*3f))*1.1f;
    if(kind=="Centinela"||boss)baseY+=Mathf.Sin(phase*2.1f)*0.25f;
    transform.position=new Vector3(x,baseY,0);
    if(game.Hero!=null){float d=Vector2.Distance(game.Hero.transform.position+Vector3.up*0.6f,transform.position);
     if(!winding&&d<(boss?2.4f:1.6f)&&Time.time>attackTimer){winding=true;windupUntil=Time.time+(game.RoundDifficulty==0?.7f:.45f);}
     if(winding&&Time.time>=windupUntil){winding=false;attackTimer=Time.time+(boss?1.6f:1.1f);if(d<(boss?1.8f:.95f))game.Hero.Damage(1);}
     if(combatViews!=null)foreach(var view in combatViews)if(view!=null)view.color=Time.time<damageUntil?new Color(1,.7f,.6f):winding?new Color(1,.85f,.45f):Color.white;
     if(boss && Time.time>attackTimer && d<7f && Mathf.RoundToInt(phase)%3==0){attackTimer=Time.time+1.6f;game.Hint("¡Esquiva el pulso del jefe!");}
    }
  }
  public void Hurt(int damage){damageUntil=Time.time+.18f;hp-=damage;game.Hint(boss?"Núcleo dañado":"Bug eliminado");if(hp<=0){if(boss)game.BossDown();else game.RecordDefeat();Destroy(gameObject);}}
}
public class CGPickup:MonoBehaviour {
 public int id;CGGame game;
 public void Setup(CGGame g,int number){game=g;id=number;var c=gameObject.AddComponent<CircleCollider2D>();c.isTrigger=true;c.radius=1.35f;
   var sr=gameObject.AddComponent<SpriteRenderer>();sr.sprite=CGArt.Get("01_Nuevos_Modulares/Global_UI/CoinIcon");sr.sortingOrder=20;transform.localScale=Vector3.one*.35f;
 }
 void Update(){transform.localScale=Vector3.one*(.35f+0.03f*Mathf.Sin(Time.time*4f));}
 void OnTriggerEnter2D(Collider2D c){if(game!=null&&game.Playing&&c.GetComponent<CGHero>()!=null){game.TakeChip(id);Destroy(gameObject);}}
}
public class CGParallax:MonoBehaviour {
 public Transform cameraTransform;public float startX;public float factor=.24f;
 void LateUpdate(){if(cameraTransform!=null)transform.position=new Vector3(startX+cameraTransform.position.x*factor,transform.position.y,transform.position.z);}
}
public class CGCamera:MonoBehaviour {
 public Transform follow; public float levelWidth=73,levelHeight=14;public bool vertical;
 void LateUpdate(){if(follow==null)return;var cam=GetComponent<Camera>();float halfY=cam!=null?cam.orthographicSize:5.7f,halfX=halfY*(cam!=null?cam.aspect:1.78f);
    float minX=Mathf.Min(halfX,levelWidth*.5f),maxX=Mathf.Max(minX,levelWidth-halfX);
    float minY=halfY-1.2f,maxY=Mathf.Max(minY,levelHeight-halfY);
    float lead=vertical?0:CGSettingsRuntime.ReduceFlash?1:2.5f;
    Vector3 target=new Vector3(Mathf.Clamp(follow.position.x+lead,minX,maxX),Mathf.Clamp(follow.position.y+2,minY,maxY),-10);
    transform.position=Vector3.Lerp(transform.position,target,1-Mathf.Exp(-Time.unscaledDeltaTime*4f));}
}
}
