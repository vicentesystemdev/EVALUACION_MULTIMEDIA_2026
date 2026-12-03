using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CampusGlitch {
// Unity-free framed TCP transport. Only Pump's caller touches Unity objects.
public sealed class CGNetworkTransport : IDisposable {
    public const int MaxPacketBytes=8192;
    public struct Notice { public int peer; public string kind,text; }
    sealed class Link {
        public int id,closed,queued;
        public TcpClient socket;
        public readonly ConcurrentQueue<byte[]> outbound=new ConcurrentQueue<byte[]>();
        public readonly SemaphoreSlim signal=new SemaphoreSlim(0);
    }
    readonly ConcurrentQueue<Notice> inbox=new ConcurrentQueue<Notice>();
    readonly Dictionary<int,Link> links=new Dictionary<int,Link>();
    readonly object gate=new object();
    TcpListener listener;
    volatile bool disposed;
    int nextId,notices;
    public int Port {get;private set;}
    public bool Listening {get{return listener!=null&&!disposed;}}

    public void Listen(int port) {
        if(disposed||listener!=null)throw new InvalidOperationException("Transporte ya iniciado.");
        listener=new TcpListener(IPAddress.Any,port);
        try{listener.Start(4);Port=((IPEndPoint)listener.LocalEndpoint).Port;}
        catch{listener=null;throw;}
        _=AcceptLoop();
    }
    async Task AcceptLoop() {
        try{while(!disposed){var socket=await listener.AcceptTcpClientAsync().ConfigureAwait(false);
            lock(gate){if(disposed||links.Count>=3){socket.Close();continue;}Attach(socket,++nextId);}
        }}catch(Exception e){if(!disposed)Post(0,"error",e.Message);}
    }
    public async Task Connect(string host,int port) {
        var socket=new TcpClient();
        try{
            var connecting=socket.ConnectAsync(host,port);
            if(await Task.WhenAny(connecting,Task.Delay(5000)).ConfigureAwait(false)!=connecting){socket.Close();try{await connecting.ConfigureAwait(false);}catch{}throw new IOException("Tiempo de conexion agotado.");}
            await connecting.ConfigureAwait(false);
            lock(gate){if(disposed){socket.Close();return;}Attach(socket,1);}
        }catch(Exception e){socket.Close();if(!disposed)Post(0,"error",e.Message);}
    }
    void Attach(TcpClient socket,int id) {
        socket.NoDelay=true;
        var link=new Link{id=id,socket=socket};links.Add(id,link);
        Post(id,"connected","");_=ReadLoop(link);_=WriteLoop(link);
    }
    void Post(int peer,string kind,string text) {
        if(disposed)return;
        if(Interlocked.Increment(ref notices)>128){Interlocked.Decrement(ref notices);Close(peer);return;}
        inbox.Enqueue(new Notice{peer=peer,kind=kind,text=text});
    }
    public void Pump(Action<Notice> receive) {
        int limit=128;
        while(limit-->0&&inbox.TryDequeue(out var notice)){Interlocked.Decrement(ref notices);receive(notice);}
    }
    public bool Send(int peer,string text) {
        if(disposed||text==null)return false;
        byte[] data=Encoding.UTF8.GetBytes(text);
        if(data.Length==0||data.Length>MaxPacketBytes)return false;
        Link link;lock(gate){if(!links.TryGetValue(peer,out link))return false;}
        if(Volatile.Read(ref link.closed)!=0)return false;
        // A stalled peer cannot accumulate an unbounded backlog on Android.
        if(Interlocked.Increment(ref link.queued)>24){Interlocked.Decrement(ref link.queued);Close(peer);return false;}
        link.outbound.Enqueue(data);link.signal.Release();return true;
    }
    static async Task<bool> ReadExact(NetworkStream stream,byte[] data,int size) {
        int offset=0;
        while(offset<size){int n=await stream.ReadAsync(data,offset,size-offset).ConfigureAwait(false);if(n==0)return false;offset+=n;}
        return true;
    }
    public static int DecodeLength(byte[] header) {
        if(header==null||header.Length!=4)return -1;
        int length=(header[0]<<24)|(header[1]<<16)|(header[2]<<8)|header[3];
        return length>0&&length<=MaxPacketBytes?length:-1;
    }
    async Task ReadLoop(Link link) {
        try{var stream=link.socket.GetStream();var header=new byte[4];
            long window=System.Diagnostics.Stopwatch.GetTimestamp();int count=0;
            while(!disposed&&Volatile.Read(ref link.closed)==0){
                if(!await ReadExact(stream,header,4).ConfigureAwait(false))break;
                int size=DecodeLength(header);if(size<0)break;
                long now=System.Diagnostics.Stopwatch.GetTimestamp();if(now-window>=System.Diagnostics.Stopwatch.Frequency){window=now;count=0;}if(++count>40)break;
                var data=new byte[size];if(!await ReadExact(stream,data,size).ConfigureAwait(false))break;
                Post(link.id,"message",new UTF8Encoding(false,true).GetString(data));
            }
        }catch(Exception){/* EOF, bad UTF8 and socket shutdown all close this peer. */}
        finally{Close(link.id);}
    }
    async Task WriteLoop(Link link) {
        try{var stream=link.socket.GetStream();
            while(!disposed&&Volatile.Read(ref link.closed)==0){
                await link.signal.WaitAsync().ConfigureAwait(false);
                if(Volatile.Read(ref link.closed)!=0)break;
                while(link.outbound.TryDequeue(out var data)){
                    Interlocked.Decrement(ref link.queued);
                    int n=data.Length;var header=new[]{(byte)(n>>24),(byte)(n>>16),(byte)(n>>8),(byte)n};
                    await stream.WriteAsync(header,0,4).ConfigureAwait(false);
                    await stream.WriteAsync(data,0,n).ConfigureAwait(false);
                }
            }
        }catch(Exception){ }
        finally{Close(link.id);}
    }
    public void Close(int peer) {
        Link link;lock(gate){if(!links.TryGetValue(peer,out link))return;links.Remove(peer);}
        if(Interlocked.Exchange(ref link.closed,1)!=0)return;
        link.socket.Close();link.signal.Release();Post(peer,"disconnected","");
    }
    public void Dispose() {
        if(disposed)return;disposed=true;
        listener?.Stop();listener=null;
        int[] ids;lock(gate){ids=new int[links.Count];links.Keys.CopyTo(ids,0);}
        foreach(int id in ids)Close(id);
    }
}
}
