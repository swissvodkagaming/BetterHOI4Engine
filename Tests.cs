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
    // Check relative branches independently of the whole-file digest.
    static bool Branch(byte[] data,int address,int target,bool tail=false){
        int offset=address<0x4000000?address-0xc00:address-0x40b5000+56600576;
        return data[offset]==(tail?0xe9:0xe8)&&address+5+BitConverter.ToInt32(data,offset+1)==target;
    }
    static void TestTransfers(byte[] data){
        Assert(Branch(data,0xa2c46d,0xf71b00)&&Branch(data,0xa2c489,0xf771b0)
            &&Branch(data,0xa2c477,0xef6970),"state bundle still calls the province update");
        Assert(Branch(data,0x30d68f,0x40b5374)&&Branch(data,0x30d6ca,0x40b53db)
            &&Branch(data,0x40b53d4,0xf71b00,true)&&Branch(data,0x40b53e2,0xf771b0,true)
            &&Branch(data,0x40b53ee,0x57dc90,true),"outer bundle and scope cleanup");
        Assert(Branch(data,0x71de92,0x40b546a)&&Branch(data,0x71df92,0x40b5483)
            &&Branch(data,0x40b548b,0xa2dbd0,true)&&Branch(data,0x40b5490,0x40b531a,true)
            &&Branch(data,0xa2c484,0x40b531a)&&Branch(data,0x40b535f,0xa2dbd0,true),
            "both loops flush and annexation continues");
        Assert(Branch(data,0xef72ef,0x40b5400)&&Branch(data,0x40b531e,0x40b5437)
            &&Branch(data,0x40b542e,0xd5ec90,true)&&Branch(data,0x40b5447,0xd5ec90,true),
            "immediate and grouped area updates both reach the native routine");
        Assert(Branch(data,0xdd8820,0x40b544d)
            &&BitConverter.ToInt64(data,0xc953cc-0xc00)==0x2000400000L,"read ahead and combined equipment mask");
        Assert(BitConverter.ToUInt16(data,0x2561db3-0xc00)==0x0874
            &&BitConverter.ToUInt16(data,0x2561db7-0xc00)==0xf475,"wait loop returns to native status check");
        Assert(Branch(data,0xef6ede,0x40b52cd)&&Branch(data,0x40b5311,0x754680,true)
            &&Branch(data,0x40b533d,0x754680),"synchronous fallback and delayed border refresh");
        int entry=56133772;
        Assert(BitConverter.ToInt32(data,entry)==0x40b531a&&BitConverter.ToInt32(data,entry+4)==0x40b5369
            &&BitConverter.ToInt32(data,entry+8)==0x40b536c
            &&BitConverter.ToInt64(data,56600576+0x36c)==0x620400010401L,"x64 unwind metadata");
    }
    static void TestUpdate(string test){
        var folder=Path.GetDirectoryName(Engine.Self);
        var signed=File.ReadAllBytes(Path.Combine(folder,"update.txt"));
        var installer=File.ReadAllBytes(Path.Combine(folder,"setup.exe"));
        var version=System.Reflection.AssemblyName.GetAssemblyName(Path.Combine(folder,"setup.exe")).Version;
        Version release;
        int count=0;
        Func<string,int,byte[]> read=(p,n)=>{
            count++;
            if(p=="latest/download/update.txt")return signed;
            if(p=="download/v"+version.ToString(3)+"/setup.exe")return installer;
            throw new Exception("Unexpected URL");
        };
        Assert(Update.Download(version,read,out release)==null&&count==1,"current version skips executable download");
        Assert(Update.Download(new Version(9,0),read,out release)==null,"downgrade rejected");
        Assert(Update.Download(new Version(1,0),read,out release)==installer&&version==release,"signed update verified");
        installer[0]^=1;
        Reject(()=>Update.Download(new Version(1,0),read,out release),"altered installer rejected");
        signed[Array.IndexOf(signed,(byte)' ')+2]^=1;
        Reject(()=>Update.Download(new Version(1,0),read,out release),"forged update rejected");
        Assert(!Update.Allowed(new Uri("http://github.com/"))&&!Update.Allowed(new Uri("https://github.com.example.org/")),"unsafe redirects rejected");
        Update.Preference(test,false);
        Assert(!Update.Enabled(test)&&!Update.Start(test,false),"offline setting");
        Update.Preference(test,true);
        Assert(Update.Enabled(test),"updates reenabled");
    }
    [STAThread] static int Main(string[] args) {
        if(args.Length==1&&args[0]=="--verify-latest"){
            Version v;
            byte[] latest=Update.Online(new Version(1,0),out v);
            Assert(latest!=null && latest.SequenceEqual(File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(Engine.Self),"setup.exe"))),"live update "+v);
            return 0;
        }
        if(args.Length!=1&&args.Length!=3) {Console.WriteLine("Tests.exe <Steam HOI4 folder> [previous setup.exe and game copy]");return 2;}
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
            TestTransfers(patched);
            TestUpdate(test);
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
            if(args.Length==3){
                File.Copy(args[1],app);File.Copy(args[2],copy);
                Assert(Engine.KnownPair(test),"previous public install recognized");
                Reject(()=>Engine.Install(test,mod,null),"conflicting optional file triggers rollback");
                Assert(Engine.KnownPair(test),"previous pair restored after failed upgrade");
                var updateArgs=new[]{"--update-install","1",test};
                Update.Preference(test,false);
                Reject(()=>Update.Apply(updateArgs),"disabled update refused before replacement");
                Update.Preference(test,true);
                Update.Apply(updateArgs);
                Assert(Engine.Hash(File.ReadAllBytes(copy))==Data.Result&&File.ReadAllBytes(app).SequenceEqual(File.ReadAllBytes(Engine.Self)),"in-place upgrade");
            }
            Assert(Engine.Hash(File.ReadAllBytes(orig))==Data.Original,"original unchanged");
            return 0;
        }catch(Exception e){Console.WriteLine("FAILED "+e);return 1;}
        finally {
            // Test-only directory, generated here and never supplied by the user.
            if(Path.GetFullPath(Path.GetDirectoryName(temp)).TrimEnd('\\')==Path.GetFullPath(Path.GetTempPath()).TrimEnd('\\')
                && Path.GetFileName(temp).StartsWith("BHE-"))Directory.Delete(temp,true);
        }
    }
}
