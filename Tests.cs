using System;
using System.IO;
using System.Linq;

internal class Tests {
    static void Assert(bool pass,string name) {
        if(!pass)throw new Exception(name);
        Console.WriteLine("PASS "+name);
    }
    static void Reject(Action action,string name) {
        try {action();} catch(IOException) {Console.WriteLine("PASS "+name);return;}
        catch(InvalidDataException){Console.WriteLine("PASS "+name);return;}
        throw new Exception(name);
    }
    [STAThread] static int Main(string[] args) {
        if(args.Length!=1) {Console.WriteLine("Tests.exe <Steam HOI4 folder>");return 2;}
        string src=Engine.Folder(args[0]);
        string temp=Path.Combine(Path.GetTempPath(),"BHE-"+Guid.NewGuid().ToString("N"));
        string test=Path.Combine(temp,"Test folder"),mod=Path.Combine(temp,"mod"),link=Path.Combine(temp,"Game.lnk");
        string orig=Path.Combine(test,"hoi4.exe"),copy=Path.Combine(test,Engine.Copy),app=Path.Combine(test,Engine.Launcher);
        Directory.CreateDirectory(test);
        try {
            File.WriteAllText(orig,"bad");
            Reject(()=>Engine.Prepare(test),"unsupported length");
            File.Copy(Path.Combine(src,"hoi4.exe"),orig,true);
            using(var f=File.OpenWrite(orig))f.WriteByte(0);
            Reject(()=>Engine.Prepare(test),"different bytes at same length");
            File.Copy(Path.Combine(src,"hoi4.exe"),orig,true);
            foreach(string sub in new[]{"fleet","taskforce"}) {
                string rel="common/ai_navy/"+sub;
                Directory.CreateDirectory(Path.Combine(test,rel));
                foreach(var f in Directory.GetFiles(Path.Combine(src,rel),"*_templates.txt"))
                    File.Copy(f,Path.Combine(test,rel,Path.GetFileName(f)));
            }
            var ai=Fleet.Generate(test);
            Assert(ai.Count==19,"all optional mod files");
            var patched=Engine.Prepare(test);
            Assert(patched.Length==Data.ResultLength && Engine.Hash(patched)==Data.Result,"tested build reconstructed");
            Assert(Engine.Hash(patched)=="e51f52398eeaa93ca47aeed8cb8b919c46866b762f4aec5b2e315cc18e8b4254","matches the benchmarked 1.0.2 build");
            var other=Engine.Prepare(test);
            Assert(other.SequenceEqual(patched),"repeated setup produces identical output");
            File.WriteAllText(copy,"previous version");
            Reject(()=>Engine.Install(test,null,null),"other engine version protected");
            Assert(File.ReadAllText(copy)=="previous version"&&!File.Exists(app),"upgrade leaves existing files alone");
            File.Delete(copy);
            File.WriteAllText(app,"mine");
            Reject(()=>Engine.Install(test,null,null),"existing launcher protected");
            Assert(!File.Exists(copy)&&File.ReadAllText(app)=="mine","partial install rolled back");
            File.Delete(app);
            Engine.Install(test,mod,link);
            Assert(Engine.Hash(File.ReadAllBytes(copy))==Data.Result&&File.Exists(link),"installed executable and shortcut");
            Assert(Fleet.Expected().All(f=>Engine.Hash(File.ReadAllBytes(Path.Combine(mod,f.Key)))==f.Value),"all mod digests");
            Engine.Install(test,mod,link);
            File.WriteAllText(Path.Combine(mod,Fleet.Folder,"descriptor.mod"),"mine");
            Assert(Engine.Remove(test,mod,link)==1,"changed file preserved on removal");
            Assert(!File.Exists(copy)&&!File.Exists(app)&&!File.Exists(link),"matching files removed");
            Assert(File.ReadAllText(Path.Combine(mod,Fleet.Folder,"descriptor.mod"))=="mine","user edit intact");
            Engine.Install(test,null,null);
            Assert(Engine.Remove(test,null,null)==0,"engine-only round trip");
            Assert(Engine.Hash(File.ReadAllBytes(orig))==Data.Original,"original unchanged");
            return 0;
        }catch(Exception e){Console.WriteLine("FAILED "+e.Message);return 1;}
        finally {
            // Test-only directory, generated here and never supplied by the user.
            if(Path.GetFullPath(Path.GetDirectoryName(temp)).TrimEnd('\\')==Path.GetFullPath(Path.GetTempPath()).TrimEnd('\\')
                && Path.GetFileName(temp).StartsWith("BHE-"))Directory.Delete(temp,true);
        }
    }
}
