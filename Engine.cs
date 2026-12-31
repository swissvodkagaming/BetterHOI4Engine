using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Win32;

internal static class Engine {
    internal const string Name="BetterHOI4Engine";
    internal const string Copy="hoi4_BetterHOI4Engine.exe";
    internal const string Launcher=Name+".exe";
    internal static string Self {get {return typeof(Engine).Assembly.Location;}}
    internal static string ModDir {get {return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        "Paradox Interactive","Hearts of Iron IV","mod");}}
    internal static string Link {get {return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),Name+".lnk");}}
    internal static string Hash(byte[] b) {
        using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(b)).Replace("-","").ToLowerInvariant();
    }
    static string Digest(string f) {
        using(var h=SHA256.Create())
        using(var stream=File.OpenRead(f))return BitConverter.ToString(h.ComputeHash(stream)).Replace("-","").ToLowerInvariant();
    }
    internal static void Regular(string f) {
        if((File.GetAttributes(f)&FileAttributes.ReparsePoint)!=0)
            throw new IOException("Linked file or directory. Left unchanged: "+f);
    }
    internal static string Locate() {
        string steam=Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam","SteamPath",null) as string;
        if(string.IsNullOrEmpty(steam))steam=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),"Steam");
        var libs=new List<string>{steam};
        string vdf=Path.Combine(steam,"steamapps","libraryfolders.vdf");
        if(File.Exists(vdf))
            foreach(Match m in Regex.Matches(File.ReadAllText(vdf),"\"path\"\\s+\"([^\"]+)\""))
                libs.Add(m.Groups[1].Value.Replace(@"\\",@"\"));
        foreach(var lib in libs) {
            string folder=Path.Combine(lib,"steamapps","common","Hearts of Iron IV");
            if(File.Exists(Path.Combine(folder,"hoi4.exe")))return folder;
        }
        return "";
    }
    [DllImport("kernel32.dll")] static extern bool IsProcessorFeaturePresent(uint feature);
    internal static void CheckEnvironment() {
        if(!Environment.Is64BitProcess || !IsProcessorFeaturePresent(40))
            throw new PlatformNotSupportedException("Requires 64-bit Windows with AVX2 support.");
        CheckClosed();
    }
    internal static void CheckClosed() {
        foreach(var p in Process.GetProcesses())using(p) {
            string n;
            try{n=p.ProcessName.ToLowerInvariant();}catch(InvalidOperationException){continue;}
            if(n=="hoi4"||n.StartsWith("hoi4_")||n=="dowser"||n=="paradox launcher")
                throw new InvalidOperationException("Close HOI4 and the Paradox Launcher first.");
        }
    }
    internal static string Folder(string path) {
        path=path.Trim().Trim('"');
        if(!Regex.IsMatch(path,@"^[A-Za-z]:[\\/]"))throw new IOException("Choose a local Steam game folder.");
        string d=Path.GetFullPath(path);
        if(!Directory.Exists(d))throw new DirectoryNotFoundException("Choose your Hearts of Iron IV game folder.");
        Regular(d);
        return d;
    }
    internal static byte[] Prepare(string folder) {
        string original=Path.Combine(Folder(folder),"hoi4.exe");
        if(!File.Exists(original))throw new FileNotFoundException("Select the folder containing hoi4.exe.");
        Regular(original);
        const string error="Unsupported build. Requires the exact Windows Steam release 1.20.2.1 (0f3f). Use Steam Play instead.";
        if(new FileInfo(original).Length!=Data.Length)throw new InvalidDataException(error);
        byte[] bytes=File.ReadAllBytes(original);
        if(Hash(bytes)!=Data.Original)throw new InvalidDataException(error);
        Array.Resize(ref bytes,Data.ResultLength);
        Data.Apply(bytes);
        if(Hash(bytes)!=Data.Result)throw new InvalidDataException("Engine verification failed. No files written.");
        return bytes;
    }
    static void SafeParents(string root,string path) {
        if(string.IsNullOrEmpty(root)||!Path.IsPathRooted(root))throw new IOException("Missing installation path.");
        if(Directory.Exists(root))Regular(root);
        string part=root;
        foreach(var s in path.Split('/').Take(path.Split('/').Length-1)) {
            part=Path.Combine(part,s);
            if(Directory.Exists(part))Regular(part);
        }
    }
    internal static bool Matches(string f,string hash) {
        if(!File.Exists(f))return false;
        Regular(f);
        return Digest(f)==hash;
    }
    static void Put(string f,byte[] bytes,List<string> made) {
        if(File.Exists(f)) {
            if(Matches(f,Hash(bytes)))return;
            throw new IOException("An existing file differs. Left unchanged: "+f);
        }
        Directory.CreateDirectory(Path.GetDirectoryName(f));
        using(var dest=new FileStream(f,FileMode.CreateNew,FileAccess.Write,FileShare.None)) {
            made.Add(f); dest.Write(bytes,0,bytes.Length);
        }
        if(!Matches(f,Hash(bytes)))throw new IOException("Could not verify "+f);
    }
    static bool Shortcut(string path,string launcher,bool create) {
        if(File.Exists(path))Regular(path);
        else if(!create)return false;
        dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
        dynamic link=shell.CreateShortcut(path);
        if(File.Exists(path)) {
            bool ok=String.Equals((string)link.TargetPath,launcher,StringComparison.OrdinalIgnoreCase)
                && (string)link.Arguments=="" && (string)link.Description==Name+" | Single player";
            if(create&&!ok)throw new IOException("A different desktop shortcut already exists. Uncheck the shortcut option.");
            return ok;
        }
        link.TargetPath=launcher;
        link.WorkingDirectory=Path.GetDirectoryName(launcher);
        link.Description=Name+" | Single player";
        link.Save();
        return true;
    }
    // Public setup and engine digests from previously tested releases.
    internal static bool KnownPair(string game) {
        string app=Path.Combine(game,Launcher),copy=Path.Combine(game,Copy);
        if(!File.Exists(app)||!File.Exists(copy))return false;
        Regular(app);Regular(copy);
        switch(Digest(app)){
            case "27ac89d6003bbb39ff6c09c670ea8451386ca901524308649c4b90e027401348":
                return Matches(copy,"e0d756003571bf51474f2e3edf47ec14c1c47b86160f0fd15ef70acc61968301");
            case "f116454681833d3fc636a3a1f985ce7a320c1b5b78f21d928b7f41bccf2988a1":
                return Matches(copy,"c466463e00a50e94040670f5be7b2316b6f9f588136217edefb2774654073812");
            case "95e13e4539241946fa93fde40f213d800f0ac4cd04107cd60458435cc7234567":
                return Matches(copy,"e51f52398eeaa93ca47aeed8cb8b919c46866b762f4aec5b2e315cc18e8b4254");
            case "2699ea90b57897411fca9e7b6d30f43cbc650169ca79c4d5bb5e852613ab0516":
                return Matches(copy,"67171369b5bff720ea2a63e48744337b96891a757606690fc451364febe596c2");
            case "fee1dc2980d400eef66d1dd473c79863bf1fb6861b46901a8471e61a500e598a":
                return Matches(copy,"6f335683160ac0cb299cc42069741acb4c5bdd9d3c691627c08373caff6a2f04");
            default:return false;
        }
    }
    internal static void Install(string game,string mod,string shortcut) {
        byte[] bytes=Prepare(game);
        var files=mod==null?null:Fleet.Generate(game);
        var created=new List<string>();
        string launcher=Path.Combine(game,Launcher);
        string copy=Path.Combine(game,Copy);
        bool upgrade=KnownPair(game);
        string suffix=".backup-"+Guid.NewGuid().ToString("N");
        var saved=new List<string>();
        try {
            if(upgrade){
                foreach(var path in new[]{copy,launcher}){
                    File.Move(path,path+suffix);
                    saved.Add(path);
                }
            }
            Put(copy,bytes,created);
            Put(launcher,File.ReadAllBytes(Self),created);
            if(files!=null)foreach(var f in files) {
                SafeParents(mod,f.Key);
                Put(Path.Combine(mod,f.Key),Encoding.UTF8.GetBytes(f.Value),created);
            }
            if(shortcut!=null)Shortcut(shortcut,launcher,true);
        } catch {
            foreach(var f in created.AsEnumerable().Reverse())try{File.Delete(f);}catch(IOException){}catch(UnauthorizedAccessException){}
            foreach(var f in saved.AsEnumerable().Reverse())if(!File.Exists(f))File.Move(f+suffix,f);
            throw;
        }
        foreach(var f in saved)try{File.Delete(f+suffix);}catch(IOException){}catch(UnauthorizedAccessException){}
    }
    internal static int Remove(string game,string mod,string shortcut) {
        Folder(game);
        var own=new Dictionary<string,string>();
        var launcher=Path.Combine(game,Launcher);
        own[launcher]=Digest(Self); own[Path.Combine(game,Copy)]=Data.Result;
        own[Path.Combine(game,Update.Marker)]=Hash(Update.Disabled);
        if(mod!=null)foreach(var f in Fleet.Expected()) {
            SafeParents(mod,f.Key); own[Path.Combine(mod,f.Key)]=f.Value;
        }
        int kept=0;
        if(shortcut!=null&&File.Exists(shortcut)&&Shortcut(shortcut,launcher,false))File.Delete(shortcut);
        foreach(var item in own) {
            if(!File.Exists(item.Key))continue;
            if(Matches(item.Key,item.Value))File.Delete(item.Key);else kept++;
        }
        if(mod!=null) {
            foreach(string dir in new[]{"common/ai_navy/taskforce","common/ai_navy/fleet","common/ai_navy","common/defines","common",""}) {
                string path=Path.Combine(mod,Fleet.Folder,dir);
                if(Directory.Exists(path)&&!Directory.EnumerateFileSystemEntries(path).Any())Directory.Delete(path,false);
            }
        }
        return kept;
    }
    internal static void Play() {
        CheckEnvironment();
        string game=Folder(Path.GetDirectoryName(Self));
        string full=Path.Combine(game,Copy);
        if(!Matches(Path.Combine(game,"hoi4.exe"),Data.Original)||!Matches(full,Data.Result))
            throw new IOException("Game or copy has changed. Use Steam Play and check for a compatible release.");
        if(!Process.GetProcessesByName("steam").Any())throw new InvalidOperationException("Start Steam first.");
        var start=new ProcessStartInfo(full,"-gdpr-compliant"){UseShellExecute=false,WorkingDirectory=game};
        start.EnvironmentVariables["__COMPAT_LAYER"]="DISABLEDXMAXIMIZEDWINDOWEDMODE HIGHDPIAWARE";
        using(var p=Process.Start(start)) {
            try {Cores.Apply(p);}catch(Exception) { /* Keep normal Windows scheduling. */ }
        }
    }
}
