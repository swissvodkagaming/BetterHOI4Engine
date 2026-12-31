using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

// Only a newer full release signed by this project's offline key can be installed.
internal static class Update {
    internal const string Modulus="se9bJqKdDIUMRVH+SGQgu8lmAv0EznbLwFpDkGV9XeTqxzhHtaCUj1lS8cwJJ53uyLFr3UPpX6tgWCELnUcPXjIaA8FE93xAV1AXuhTVxeVPZqIj6cbTES+5Mj4RTHV/09kA5EVcUQ1/89+B7z2HorPZ3f0W5UyhYimTK6TkIxbhOhCiuDLYpK0ZQ/8DywWL8qB4TiWXmr37aDxJMVfY1M7Kmo3oWH/r0jJpa8XW3x7c8CA3DsSOJOtjZ0/5kHq9khhSQupq6Y2kVujicyc7Ym7POp//ikYrtiwuK0Yuf4yhcBFMLKBsQCLv0OOQdzYgn+9qYV1c9OuYJ4+/pXtmGURMynKmob/7TlYyJNzVpYHC1ldQ0V5SHlL9o48GMNjTbJfUQ70rGAVFIOFVHUvzfJLAwUVrxyobiYVO+DcSQASzCpXl0KfyXqXDjVDbKWFw8qHgC6PcrL/q9bUJhv+3TGK7a+iVljdAM/HfqS0awJ2D3BQBYJTf7BGeTKQtQoSB";
    const string Base="https://github.com/swissvodkagaming/BetterHOI4Engine/releases/";
    internal const string Marker="BetterHOI4Engine.offline";
    internal static readonly byte[] Disabled=Encoding.ASCII.GetBytes("BetterHOI4Engine automatic updates disabled\n");
    internal static Version Current { get {return typeof(Update).Assembly.GetName().Version;} }
    internal static bool Enabled(string game) {
        string p=Path.Combine(game,Marker);
        return !File.Exists(p)&&!Directory.Exists(p);
    }
    internal static void Preference(string game,bool enabled) {
        string file=Path.Combine(game,Marker);
        if(!Enabled(game)){
            if(!Engine.Matches(file,Engine.Hash(Disabled)))throw new IOException("Existing offline preference file changed. Left unchanged.");
            if(enabled)File.Delete(file);
        }else if(!enabled){
            using(var s=File.Open(file,FileMode.CreateNew,FileAccess.Write,FileShare.None))s.Write(Disabled,0,Disabled.Length);
        }
    }
    internal static bool Allowed(Uri u) {
        return u.IsAbsoluteUri&&u.Scheme=="https"&&u.IsDefaultPort&&u.UserInfo==""&&
            (u.Host=="github.com"||u.Host=="release-assets.githubusercontent.com"||u.Host=="objects.githubusercontent.com");
    }
    static byte[] Fetch(string path,int limit) {
        Uri u=new Uri(Base+path);
        for(int hop=0;hop<5;hop++){
            if(!Allowed(u))throw new InvalidDataException("Untrusted update location.");
            var req=(HttpWebRequest)WebRequest.Create(u);
            req.AllowAutoRedirect=false;req.Timeout=4000;req.ReadWriteTimeout=4000;
            req.UserAgent="BetterHOI4Engine";req.UseDefaultCredentials=false;
            using(var resp=(HttpWebResponse)req.GetResponse()){
                if((int)resp.StatusCode>=300&&(int)resp.StatusCode<400){
                    u=new Uri(u,resp.Headers["Location"]);continue;
                }
                if(resp.StatusCode!=HttpStatusCode.OK||resp.ContentLength>limit)throw new InvalidDataException("Invalid update response.");
                using(var s=resp.GetResponseStream())
                using(var m=new MemoryStream()){
                    byte[] b=new byte[8192];int n;
                    while((n=s.Read(b,0,b.Length))>0){
                        if(m.Length+n>limit)throw new InvalidDataException("Update too large.");
                        m.Write(b,0,n);
                    }
                    return m.ToArray();
                }
            }
        }
        throw new InvalidDataException("Too many redirects.");
    }
    internal static Version Verify(byte[] manifest,string publicKey,out string digest) {
        if(manifest.Length>2048)throw new InvalidDataException("Invalid update length.");
        string[] lines=Encoding.ASCII.GetString(manifest).Replace("\r\n","\n").TrimEnd('\n').Split('\n');
        if(lines.Length!=2)throw new InvalidDataException("Invalid update.");
        var match=Regex.Match(lines[0],@"\ABetterHOI4Engine v([0-9]{1,5}\.[0-9]{1,5}\.[0-9]{1,5}) ([0-9a-f]{64})\z");
        if(!match.Success)throw new InvalidDataException("Invalid release header.");
        using(var rsa=new RSACng()) {
            rsa.ImportParameters(new RSAParameters{Modulus=Convert.FromBase64String(publicKey),Exponent=new byte[]{1,0,1}});
            if(!rsa.VerifyData(Encoding.ASCII.GetBytes(lines[0]),Convert.FromBase64String(lines[1]),
                    HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1))throw new InvalidDataException("Release signature mismatch.");
        }
        digest=match.Groups[2].Value;
        return new Version(match.Groups[1].Value+".0");
    }
    internal static byte[] Download(Version current,Func<string,int,byte[]> read,out Version version) {
        string hash;
        version=Verify(read("latest/download/update.txt",2048),Modulus,out hash);
        if(version<=current)return null;
        var bytes=read("download/v"+version.ToString(3)+"/setup.exe",4*1024*1024);
        if(bytes.Length>4*1024*1024||Engine.Hash(bytes)!=hash)throw new InvalidDataException("Release checksum mismatch.");
        return bytes;
    }
    internal static byte[] Online(Version current,out Version version){
        ServicePointManager.SecurityProtocol|=SecurityProtocolType.Tls12;
        return Download(current,Fetch,out version);
    }
    // No writes by the network task. A timeout always leaves the installed pair in place.
    internal static bool Start(string game,bool play) {
        if(!Enabled(game))return false;
        try {
            Version version=null;
            var task=Task.Run(()=>Online(Current,out version));
            if(!task.Wait(5500)||task.Result==null)return false;
            Engine.CheckClosed();
            string cache=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                Engine.Name,"updates",version.ToString(3));
            Directory.CreateDirectory(cache);
            Engine.Regular(cache);
            string target=Path.Combine(cache,"setup.exe");
            if(!File.Exists(target)){
                string staging=Path.Combine(cache,Guid.NewGuid().ToString("N")+".tmp");
                using(var f=File.Open(staging,FileMode.CreateNew,FileAccess.Write,FileShare.None))
                    f.Write(task.Result,0,task.Result.Length);
                try{File.Move(staging,target);}finally{if(File.Exists(staging))File.Delete(staging);}
            }
            Engine.Regular(target);
            using(var lockFile=File.Open(target,FileMode.Open,FileAccess.Read,FileShare.Read)){
                if(!Engine.Matches(target,Engine.Hash(task.Result))||AssemblyName.GetAssemblyName(target).Version!=version)return false;
                var cmd=new ProcessStartInfo(target, (play?"--update-play ":"--update-install ")+
                    Process.GetCurrentProcess().Id+" \""+game.TrimEnd('\\')+"\""){UseShellExecute=false,WorkingDirectory=cache};
                using(var child=Process.Start(cmd))return child!=null;
            }
        }catch(Exception){return false;}
    }
    internal static void Apply(string[] args) {
        string game=Engine.Folder(args[2]);
        bool play=args[0]=="--update-play";
        int pid=int.Parse(args[1]);
        if(pid<=0||pid==Process.GetCurrentProcess().Id)throw new IOException("Invalid update session.");
        if(play){
            try{using(var p=Process.GetProcessById(pid))if(!p.WaitForExit(15000))throw new IOException("Close the previous launcher.");}
            catch(ArgumentException){} // The old launcher has already exited.
        }
        Engine.CheckEnvironment();
        if(!Enabled(game)||!Engine.KnownPair(game))throw new IOException("Installation changed. Run setup manually.");
        Engine.Install(game,null,null);
        if(play){
            using(var p=Process.Start(new ProcessStartInfo(Path.Combine(game,Engine.Launcher),"--offline-once"){
                UseShellExecute=false,WorkingDirectory=game})){}
        }
    }
}
