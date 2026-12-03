using CampusGlitch;
using System.Net.Sockets;
using System.Text;
using System.Collections.Concurrent;
class Program {
 static int checks;
 static void Check(bool value,string name){if(!value)throw new Exception(name);checks++;Console.WriteLine("PASA "+name);}
 static async Task Until(Func<bool> condition,Action pump){var deadline=DateTime.UtcNow.AddSeconds(5);while(!condition()){pump();if(DateTime.UtcNow>deadline)throw new Exception("Tiempo agotado");await Task.Delay(5);}}
 static async Task Main(){
  Check(CGNetworkTransport.DecodeLength(new byte[]{0,0,0,1})==1,"longitud válida");
  Check(CGNetworkTransport.DecodeLength(new byte[]{0,0,32,0})==8192,"límite exacto");
  Check(CGNetworkTransport.DecodeLength(new byte[]{0,0,32,1})==-1,"exceso rechazado");
  Check(CGNetworkTransport.DecodeLength(new byte[]{255,255,255,255})==-1,"longitud negativa rechazada");
  Check(CGNetworkTransport.DecodeLength(new byte[0])==-1,"cabecera incompleta rechazada");
  using var host=new CGNetworkTransport();host.Listen(0);
  using var client=new CGNetworkTransport();await client.Connect("127.0.0.1",host.Port);
  var messages=new List<CGNetworkTransport.Notice>();var incoming=new List<CGNetworkTransport.Notice>();
  Action pump=()=>{host.Pump(messages.Add);client.Pump(incoming.Add);};
  await Until(()=>messages.Exists(n=>n.kind=="connected")&&incoming.Exists(n=>n.kind=="connected"),pump);
  Check(true,"conexión loopback real");
  Check(client.Send(1,"Guardián · áéíóú"),"envío Unicode");
  await Until(()=>messages.Exists(n=>n.text=="Guardián · áéíóú"),pump);
  Check(true,"mensaje íntegro UTF-8");
  int id=messages.First(n=>n.kind=="connected").peer;
  Check(host.Send(id,"snapshot"),"respuesta anfitrión");
  await Until(()=>incoming.Exists(n=>n.text=="snapshot"),pump);
  Check(true,"respuesta recibida");
  Check(!client.Send(1,new string('x',8193)),"payload excesivo no se envía");
  client.Dispose();await Until(()=>messages.Exists(n=>n.kind=="disconnected"),pump);
  Check(true,"salida de jugador detectada");
  using(var raw=new TcpClient()){
   await raw.ConnectAsync("127.0.0.1",host.Port);
   await Until(()=>messages.Count(n=>n.kind=="connected")==2,pump);
   await raw.GetStream().WriteAsync(new byte[]{127,255,255,255});
   await Until(()=>messages.Count(n=>n.kind=="disconnected")==2,pump);
   Check(true,"cabecera hostil cierra solo su conexión");
  }
  using var a=new CGNetworkTransport();using var b=new CGNetworkTransport();using var c=new CGNetworkTransport();using var extra=new CGNetworkTransport();
  var peerA=new List<CGNetworkTransport.Notice>();var peerB=new List<CGNetworkTransport.Notice>();var peerC=new List<CGNetworkTransport.Notice>();var rejected=new List<CGNetworkTransport.Notice>();
  await a.Connect("127.0.0.1",host.Port);await b.Connect("127.0.0.1",host.Port);await c.Connect("127.0.0.1",host.Port);
  Action all=()=>{pump();a.Pump(peerA.Add);b.Pump(peerB.Add);c.Pump(peerC.Add);extra.Pump(rejected.Add);};
  await Until(()=>messages.Count(n=>n.kind=="connected")==5,all);
  Check(true,"tres clientes más anfitrión");
  await extra.Connect("127.0.0.1",host.Port);await Until(()=>rejected.Exists(n=>n.kind=="disconnected"),all);
  Check(true,"quinto jugador rechazado");
  a.Dispose();await Until(()=>messages.Count(n=>n.kind=="disconnected")==3,all);
  using var replacement=new CGNetworkTransport();await replacement.Connect("127.0.0.1",host.Port);
  await Until(()=>messages.Count(n=>n.kind=="connected")==6,all);
  Check(true,"plaza recuperada tras desconexión");
  Console.WriteLine("TOTAL "+checks+" comprobaciones reales; no incluye Android ni dos dispositivos.");
 }
}
