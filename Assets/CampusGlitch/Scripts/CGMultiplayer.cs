using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

namespace CampusGlitch {
[Serializable] public sealed class CGNetworkPlayer {
    public int id,level=-1,chips,hearts=3,frame,round;
    public string name="Guardian",platform="";
    public float x=2,y,finish=-1;
    public bool ready,loaded,facing=true,purple,original,terminal,boss,done;
}
[Serializable] public sealed class CGNetworkPacket {
    public int version=2,round,level,id,phase,difficulty=1,revision;
    public string type,code;
    public float remaining,elapsed;
    public CGNetworkPlayer player;
    public CGNetworkPlayer[] players;
}
public enum CGRoomPhase { Lobby,Loading,Countdown,Racing,Results }
// LAN time trial: each player has their own enemies/pickups. Avatars and standings are shared.
// No cloud credentials, purchases or third-party lobby service are required.
public sealed class CGMultiplayer : MonoBehaviour {
    public static CGMultiplayer Instance {get;private set;}
    public const int DefaultPort=47777;
    public bool Active {get;private set;}
    public bool Connecting {get;private set;}
    public bool IsHost {get;private set;}
    public int LocalId {get;private set;}
    public int Level {get;private set;}
    public int Round {get;private set;}
    public int Difficulty {get;private set;}=1;
    public int RoomRevision {get;private set;}
    public CGRoomPhase Phase {get;private set;}
    public string Code {get;private set;}="";
    public string Status {get;private set;}="Crea una sala o introduce la IP del anfitrion.";
    public float Remaining {get;private set;}
    public float Elapsed {get;private set;}
    public bool InRound {get{return Active&&Phase!=CGRoomPhase.Lobby;}}
    public bool BlocksMovement {get{return InRound&&Phase!=CGRoomPhase.Racing;}}
    public readonly List<CGNetworkPlayer> Players=new List<CGNetworkPlayer>();
    readonly Dictionary<int,float> seen=new Dictionary<int,float>();
    readonly Dictionary<int,CGRemoteGuardian> ghosts=new Dictionary<int,CGRemoteGuardian>();
    CGNetworkTransport transport;
    CGGame game;
    float nextSend,lastSnapshot,phaseAt,raceAt,loadAt;
    bool requestedLobby,previousBackground;
    string nickname="Guardian";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic(){Instance=null;}
    public static CGMultiplayer Ensure(){
        if(Instance!=null)return Instance;
        var obj=new GameObject("CAMPUS_GLITCH_MULTIPLAYER");return obj.AddComponent<CGMultiplayer>();
    }
    void Awake(){previousBackground=Application.runInBackground;if(Instance!=null&&Instance!=this){Destroy(gameObject);return;}Instance=this;DontDestroyOnLoad(gameObject);}
    public static string CleanName(string value){
        if(string.IsNullOrWhiteSpace(value))return "Guardian";
        var chars=new List<char>();foreach(char c in value.Trim())if(char.IsLetterOrDigit(c)||c==' '||c=='_'||c=='-'){chars.Add(c);if(chars.Count==18)break;}
        return chars.Count==0?"Guardian":new string(chars.ToArray());
    }
    static string PlatformName(){return Application.platform==RuntimePlatform.Android?"Android":"PC";}
    CGNetworkPlayer MakeLocal(){return new CGNetworkPlayer{id=LocalId,name=nickname,platform=PlatformName()};}
    public void Host(string name,int port=DefaultPort){
        Stop(false);nickname=CleanName(name);
        if(port<1024||port>65535){Status="Usa un puerto entre 1024 y 65535.";return;}
        Difficulty=CGSettingsRuntime.Options.difficulty;
        try{transport=new CGNetworkTransport();transport.Listen(port);Active=true;IsHost=true;LocalId=0;
            Code=Guid.NewGuid().ToString("N").Substring(0,6).ToUpperInvariant();Phase=CGRoomPhase.Lobby;Level=0;
            Players.Add(MakeLocal());Application.runInBackground=true;Status="Sala abierta. Comparte IP, puerto y codigo.";
        }catch(Exception){Stop(false);Status="No se pudo abrir el puerto. Prueba otro puerto disponible.";}
    }
    public void Join(string name,string address,int port,string code){
        Stop(false);nickname=CleanName(name);Code=(code??"").Trim().ToUpperInvariant();
        if(!IPAddress.TryParse(address,out var ip)||ip.AddressFamily!=AddressFamily.InterNetwork||port<1024||port>65535||Code.Length!=6){Status="Introduce una IPv4, puerto 1024-65535 y codigo de 6 caracteres.";return;}
        Connecting=true;IsHost=false;LocalId=-1;lastSnapshot=Time.unscaledTime;Status="Conectando con la sala...";
        transport=new CGNetworkTransport();_=transport.Connect(address,port);Application.runInBackground=true;
    }
    public void Stop(bool returnToMenu=true){
        bool hadRound=InRound;transport?.Dispose();transport=null;
        Active=false;Connecting=false;IsHost=false;Phase=CGRoomPhase.Lobby;Round=0;Code="";LocalId=-1;
        Players.Clear();seen.Clear();ClearGhosts();Remaining=Elapsed=0;requestedLobby=false;RoomRevision=0;game=null;Application.runInBackground=previousBackground;
        if(returnToMenu&&hadRound){Time.timeScale=1;FindFirstObjectByType<CGGame>()?.ReturnFromNetwork();}
    }
    void Fail(string reason){Stop();Status=reason;}
    public CGNetworkPlayer Local {get{return Players.Find(p=>p.id==LocalId);}}
    public void Ready(){var local=Local;if(!Active||Phase!=CGRoomPhase.Lobby||local==null)return;local.ready=!local.ready;SendLocal();}
    public void SelectLevel(int level){if(!IsHost||Phase!=CGRoomPhase.Lobby)return;Level=Mathf.Clamp(level,0,9);RoomRevision++;foreach(var p in Players)p.ready=false;}
    public void SelectDifficulty(int difficulty){if(!IsHost||Phase!=CGRoomPhase.Lobby)return;Difficulty=Mathf.Clamp(difficulty,0,2);RoomRevision++;foreach(var p in Players)p.ready=false;}
    public bool CanStart {get{return IsHost&&Phase==CGRoomPhase.Lobby&&Players.Count>=2&&Players.TrueForAll(p=>p.ready);}}
    public void BeginRound(){if(!CanStart)return;Round++;Remaining=Elapsed=0;Phase=CGRoomPhase.Loading;loadAt=Time.unscaledTime;
        foreach(var p in Players){p.loaded=false;p.done=false;p.finish=-1;p.chips=0;p.terminal=false;p.boss=false;p.round=Round;p.level=Level;p.x=CGLevelDesignV2.Get(Level).spawn.x;p.y=CGLevelDesignV2.Get(Level).spawn.y;}
        Broadcast(new CGNetworkPacket{type="prepare",round=Round,level=Level,difficulty=Difficulty});LoadRound();}
    void LoadRound(){ClearGhosts();game=FindFirstObjectByType<CGGame>();if(game==null){Fail("No se encontro la escena del juego.");return;}game.StartNetworkLevel(Level);}
    public void ReturnLobby(){
        if(!IsHost||!InRound)return;
        Phase=CGRoomPhase.Lobby;foreach(var p in Players){p.ready=false;p.loaded=false;p.level=-1;}
        Broadcast(new CGNetworkPacket{type="lobby",round=Round});Time.timeScale=1;game?.ReturnFromNetwork();ClearGhosts();requestedLobby=true;
    }
    void Update(){
        if(transport==null)return;
        transport.Pump(Receive);if(transport==null)return;
        float now=Time.unscaledTime;
        if(!IsHost&&now-lastSnapshot>12){Fail("Se perdio la conexion con el anfitrion. Vuelve a unirte.");return;}
        if(IsHost){var stale=new List<int>();foreach(var pair in seen)if(now-pair.Value>12)stale.Add(pair.Key);foreach(int id in stale)transport.Close(id);}
        if(InRound){
            if(game==null)game=FindFirstObjectByType<CGGame>();
            SampleLocal();UpdateGhosts();
            if(IsHost){
                if(Phase==CGRoomPhase.Loading&&Players.TrueForAll(p=>p.loaded)){Phase=CGRoomPhase.Countdown;phaseAt=now;}
                if(Phase==CGRoomPhase.Loading&&now-loadAt>35){ReturnLobby();Status="Un jugador no cargo a tiempo. La sala sigue abierta.";}
                if(Phase==CGRoomPhase.Countdown){Remaining=Mathf.Max(0,3-(now-phaseAt));if(Remaining<=0){Phase=CGRoomPhase.Racing;raceAt=now;}}
                if(Phase==CGRoomPhase.Racing){Elapsed=now-raceAt;if(Players.TrueForAll(p=>p.done)||Elapsed>=600){Phase=CGRoomPhase.Results;}}
            }else if(Phase==CGRoomPhase.Countdown)Remaining=Mathf.Max(0,Remaining-Time.unscaledDeltaTime);
        }
        if(now>=nextSend){nextSend=now+.1f;
            if(IsHost)Broadcast(new CGNetworkPacket{type="snapshot",round=Round,level=Level,phase=(int)Phase,difficulty=Difficulty,revision=RoomRevision,remaining=Remaining,elapsed=Elapsed,players=Players.ToArray()});
            else if(Active)SendLocal();
        }
        if(requestedLobby&&game!=null&&game.sceneLevel<0){requestedLobby=false;game.OpenMultiplayer();}
    }
    void SampleLocal(){
        var p=Local;if(p==null||game==null||game.NetworkRound!=Round||game.sceneLevel!=Level||game.Hero==null)return;
        var hero=game.Hero;p.loaded=true;p.level=Level;p.round=Round;p.x=hero.transform.position.x;p.y=hero.transform.position.y;
        p.hearts=hero.hearts;p.chips=game.CollectedFragments;p.terminal=game.NetworkTerminal;p.boss=game.NetworkBoss;
        p.facing=hero.facesRight;p.purple=CGStore.Data.purpleEquipped;p.original=CGStore.Data.useOriginalWolf;
        p.frame=hero.attackUntil>Time.time?15:!hero.Grounded?10:Mathf.Abs(hero.moveInput)>.1f?(hero.running?6:2):0;
        p.done=game.NetworkFinished;if(IsHost&&p.done&&p.finish<0)p.finish=Elapsed;
    }
    void SendLocal(){if(IsHost)return;var p=Local;if(p!=null)Send(1,new CGNetworkPacket{type="state",round=Round,level=Level,revision=RoomRevision,player=p});}
    void Send(int id,CGNetworkPacket packet){transport?.Send(id,JsonUtility.ToJson(packet));}
    void Broadcast(CGNetworkPacket packet){foreach(var p in Players)if(p.id!=0)Send(p.id,packet);}
    void Receive(CGNetworkTransport.Notice notice){
        if(transport==null)return;
        if(notice.kind=="error"){Fail("No se pudo conectar. Revisa IP, Wi-Fi y puerto del anfitrion.");return;}
        if(notice.kind=="connected"){
            if(IsHost){if(InRound){transport.Close(notice.peer);return;}seen[notice.peer]=Time.unscaledTime;}
            else Send(1,new CGNetworkPacket{type="hello",code=Code,player=new CGNetworkPlayer{name=nickname,platform=PlatformName()}});
            return;
        }
        if(notice.kind=="disconnected"){
            if(IsHost){Players.RemoveAll(p=>p.id==notice.peer);seen.Remove(notice.peer);Status="Un jugador salio de la sala.";}
            else Fail("Sala cerrada o codigo/version incorrectos. Comprueba los datos y vuelve a entrar.");return;
        }
        if(notice.kind!="message")return;
        CGNetworkPacket packet;try{packet=JsonUtility.FromJson<CGNetworkPacket>(notice.text);}catch{transport.Close(notice.peer);return;}
        if(packet==null||packet.version!=2){transport.Close(notice.peer);return;}
        if(IsHost)ReceiveHost(notice.peer,packet);else ReceiveClient(packet);
    }
    void ReceiveHost(int peer,CGNetworkPacket packet){
        var p=Players.Find(v=>v.id==peer);
        if(p==null){
            if(packet.type!="hello"||packet.code!=Code||packet.player==null||InRound||Players.Count>=4){transport.Close(peer);return;}
            p=new CGNetworkPlayer{id=peer,name=CleanName(packet.player.name),platform=packet.player.platform=="Android"?"Android":"PC"};Players.Add(p);
            Send(peer,new CGNetworkPacket{type="welcome",id=peer,code=Code});Status="Jugador conectado. Marquen LISTO para comenzar.";
        }else if(packet.type=="state"&&packet.player!=null){
            var s=packet.player;
            if(Phase==CGRoomPhase.Lobby&&packet.revision==RoomRevision&&packet.level==Level)p.ready=s.ready;
            else if(packet.round==Round&&s.round==Round&&s.level==Level&&ValidPosition(s.x,s.y,Level)){
                p.level=Level;p.round=Round;p.loaded=s.loaded;p.x=s.x;p.y=s.y;p.hearts=Mathf.Clamp(s.hearts,0,3);
                p.chips=Mathf.Clamp(s.chips,0,3);p.terminal=s.terminal;p.boss=s.boss;p.facing=s.facing;p.purple=s.purple;p.original=s.original;
                p.frame=s.frame==2||s.frame==6||s.frame==10||s.frame==15?s.frame:0;
                if(Phase==CGRoomPhase.Racing&&s.done&&p.terminal&&p.boss&&Vector2.Distance(new Vector2(p.x,p.y+.8f),CGLevelDesignV2.Get(Level).exit)<3){p.done=true;if(p.finish<0)p.finish=Elapsed;}
            }
        }
        seen[peer]=Time.unscaledTime;
    }
    public static bool ValidPosition(float x,float y,int level){return !float.IsNaN(x)&&!float.IsInfinity(x)&&!float.IsNaN(y)&&!float.IsInfinity(y)&&x>=-5&&x<=CGLevelDesignV2.Get(level).length+5&&y>=-15&&y<=CGLevelDesignV2.Get(level).height+5;}
    void ReceiveClient(CGNetworkPacket p){
        lastSnapshot=Time.unscaledTime;
        if(p.type=="welcome"){LocalId=p.id;Active=true;Connecting=false;Phase=CGRoomPhase.Lobby;Players.Clear();Players.Add(MakeLocal());Status="Conectado. Marca LISTO cuando quieras jugar.";}
        else if(!Active)return;
        else if(p.type=="prepare"&&p.round>Round&&p.level>=0&&p.level<10&&p.difficulty>=0&&p.difficulty<=2){Round=p.round;Level=p.level;Difficulty=p.difficulty;Phase=CGRoomPhase.Loading;Elapsed=0;LoadRound();}
        else if(p.type=="lobby"){Phase=CGRoomPhase.Lobby;ClearGhosts();Time.timeScale=1;game?.ReturnFromNetwork();requestedLobby=true;}
        else if(p.type=="snapshot"&&p.round==Round&&p.players!=null&&p.players.Length<=4&&p.phase>=0&&p.phase<=4&&p.level>=0&&p.level<10&&p.difficulty>=0&&p.difficulty<=2&&!float.IsNaN(p.elapsed)&&!float.IsInfinity(p.elapsed)&&!float.IsNaN(p.remaining)&&!float.IsInfinity(p.remaining)){
            var local=Local;Players.Clear();foreach(var other in p.players){if(other==null||!ValidPosition(other.x,other.y,p.level))continue;other.name=CleanName(other.name);
                if(other.id==LocalId&&local!=null){local.finish=other.finish;if(p.revision!=RoomRevision)local.ready=false;Players.Add(local);}else Players.Add(other);}
            Level=p.level;Difficulty=p.difficulty;RoomRevision=p.revision;Phase=(CGRoomPhase)p.phase;Remaining=Mathf.Clamp(p.remaining,0,3);Elapsed=Mathf.Clamp(p.elapsed,0,600);
        }
    }
    void UpdateGhosts(){
        if(game==null||game.NetworkRound!=Round||game.sceneLevel!=Level||game.Hero==null)return;
        foreach(var p in Players){if(p.id==LocalId||!p.loaded||p.level!=Level)continue;
            if(!ghosts.TryGetValue(p.id,out var ghost)||ghost==null){var obj=new GameObject("Guardian_Remoto_"+p.id);ghost=obj.AddComponent<CGRemoteGuardian>();ghosts[p.id]=ghost;}
            ghost.Apply(p);
        }
        var removed=new List<int>();foreach(var entry in ghosts)if(!Players.Exists(p=>p.id==entry.Key&&p.loaded))removed.Add(entry.Key);
        foreach(int id in removed){if(ghosts[id]!=null)Destroy(ghosts[id].gameObject);ghosts.Remove(id);}
    }
    void ClearGhosts(){foreach(var ghost in ghosts.Values)if(ghost!=null)Destroy(ghost.gameObject);ghosts.Clear();}
    public static string LocalAddresses(){
        try{var addresses=new List<string>();foreach(var ip in Dns.GetHostAddresses(Dns.GetHostName()))if(ip.AddressFamily==AddressFamily.InterNetwork&&!IPAddress.IsLoopback(ip))addresses.Add(ip.ToString());return addresses.Count==0?"IP Wi-Fi del dispositivo":string.Join(" / ",addresses);}
        catch{return "Consulta la IPv4 del Wi-Fi";}
    }
    void OnApplicationPause(bool pause){if(pause&&(Active||Connecting))Fail("La app paso a segundo plano. Vuelve a unirte a la sala.");}
    void OnApplicationQuit(){Stop(false);}
    void OnDestroy(){transport?.Dispose();if(Instance==this)Instance=null;}
}
public sealed class CGRemoteGuardian : MonoBehaviour {
    SpriteRenderer view;TextMesh label;CGNetworkPlayer state;Vector3 target;bool first=true;
    public void Apply(CGNetworkPlayer player){state=player;target=new Vector3(player.x,player.y,0);if(first){transform.position=target;first=false;}}
    void Awake(){
        var art=new GameObject("Avatar_Sin_Colision");art.transform.SetParent(transform,false);art.transform.localPosition=Vector3.up;
        view=art.AddComponent<SpriteRenderer>();view.sortingOrder=24;
        var tag=new GameObject("Nombre");tag.transform.SetParent(transform,false);tag.transform.localPosition=new Vector3(0,2.6f,0);
        label=tag.AddComponent<TextMesh>();label.anchor=TextAnchor.MiddleCenter;label.characterSize=.065f;label.fontSize=42;tag.GetComponent<MeshRenderer>().sortingOrder=40;
    }
    void Update(){if(state==null)return;float distance=Vector3.Distance(transform.position,target);transform.position=distance>4?target:Vector3.Lerp(transform.position,target,1-Mathf.Exp(-Time.unscaledDeltaTime*18));
        bool guardian=!state.original&&CGGuardianArt.Available;
        int frame=state.frame+(int)(Time.unscaledTime*8)%(state.frame==0?2:3);
        view.sprite=guardian?CGGuardianArt.Get(state.purple,state.frame==2||state.frame==6?1:state.frame==10?3:state.frame==15?4:0,(int)(Time.unscaledTime*8)%8):CGArt.Player(state.purple,frame,state.original);
        view.flipX=!state.facing;Color tint=Color.HSVToRGB((state.id*.23f)%1,.3f,1);view.color=tint;label.color=tint;label.text=state.name+(state.done?"  META":"");
        if(view.sprite!=null)view.transform.localScale=Vector3.one*(2f/Mathf.Max(.01f,view.sprite.bounds.size.y));
    }
}
}
