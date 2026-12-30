using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Linq;

// Generate optional AI templates from the player's own data, then check every output.
internal static class Fleet {
    const string Caption = "name=\"BetterHOI4Engine | Optional AI\"\nversion=\"1.0.0\"\n" +
        "supported_version=\"1.20.2.*\"\ntags={\n    \"Gameplay\"\n    \"Utilities\"\n}\n";
    internal const string Folder = "betterhoi4engine";
    static readonly string[] Tags = "ENG FRA SOV GER ITA JAP USA".Split(' ');
    static readonly string[] All = Tags.Concat(new[]{"generic"}).ToArray();
    static readonly string[] Paths = All.SelectMany(t=>new[]{
        "fleet/"+t+"_fleet_templates.txt", "taskforce/"+t+"_taskforce_templates.txt"
    }).OrderBy(s=>Path.GetFileName(s),StringComparer.Ordinal).ToArray();

    static Dictionary<string,string> FixedFiles() {
        return new Dictionary<string,string> {
            { Folder+".mod", Caption+"path=\"mod/"+Folder+"\"\n" },
            { Folder+"/descriptor.mod", Caption },
            { Folder+"/common/defines/zz_betterhoi4engine.lua", Data.Defines.Replace("\r","") }
        };
    }
    internal static Dictionary<string,string> Expected() {
        var files = FixedFiles().ToDictionary(f=>f.Key,f=>Engine.Hash(Encoding.UTF8.GetBytes(f.Value)));
        for(int i=0;i<Paths.Length;i++)
            files.Add(Folder+"/common/ai_navy/"+Paths[i],Data.Templates[i]);
        return files;
    }
    internal static Dictionary<string,string> Generate(string game) {
        var files=FixedFiles();
        var expected=Expected();
        foreach(string path in Paths) {
            string src=Path.Combine(game,"common/ai_navy",path);
            if(!File.Exists(src)||new FileInfo(src).Length>524288)
                throw new IOException("Missing or unexpected naval data. Uncheck the optional AI component.");
            string tag=Path.GetFileName(path).Split('_')[0];
            string s=Regex.Replace(File.ReadAllText(src).Replace("\r",""),"#.*","");
            bool task=path.StartsWith("taskforce/");
            string text=task ? "# BetterHOI4Engine | AI mission groups. Size targets are per task force.\n" :
                "# BetterHOI4Engine | AI fleet organization. Allow up to ten groups per admiral.\n";
            foreach(Match m in Regex.Matches(s,@"(?ms)^(\w+)\s*=\s*\{(.*?)^\}")) {
                string name=m.Groups[1].Value, body=m.Groups[2].Value;
                text+="\n"+name+" = {\n"+(task?TaskForce(tag,name,body):Group(tag,name,body))+"}\n";
            }
            string key=Folder+"/common/ai_navy/"+path;
            if(Engine.Hash(Encoding.UTF8.GetBytes(text))!=expected[key])
                throw new IOException("Unexpected template format in "+path+". No changes made. Try without optional AI.");
            files.Add(key,text);
        }
        return files;
    }
    static string Group(string tag,string name,string s) {
        var required=new HashSet<string>();
        var text="";
        foreach(var block in new[]{"required_taskforces","optional_taskforces"}) {
            bool need=block=="required_taskforces";
            var values=new List<string>();
            var body=Regex.Match(s,block+@"\s*=\s*\{([^}]*)\}").Groups[1].Value;
            foreach(Match pair in Regex.Matches(body,@"(\w+)\s*=\s*(\d+)")) {
                string k=pair.Groups[1].Value;
                int n=int.Parse(pair.Groups[2].Value);
                if(need) required.Add(k);
                if(k.Contains("PatrolRecon")||k.Contains("PatrolDominance")) n=need?Math.Min(2,n):1;
                if(k.Contains("Convoy")) n=Math.Min(n,!need&&required.Contains(k)?1:2);
                if(!need&&tag=="generic"&&name.Contains("dominance")&&k=="PatrolReconForce_1")continue;
                values.Add(k+" = "+n);
            }
            if(values.Count>0)text+="    "+block+" = { "+string.Join(" ",values)+" }\n";
        }
        return text;
    }
    static string TaskForce(string tag,string name,string s) {
        bool major=tag!="generic";
        var allowed=major?"original_tag = "+tag:"NOT = { "+string.Join(" ",Tags.Select(t=>"original_tag = "+t))+" }";
        string mission=Regex.Match(s,@"mission\s*=\s*\{\s*(\w+)").Groups[1].Value;
        string weight=Regex.Match(s,@"factor\s*=\s*(\d+)").Groups[1].Value;
        var chunks=Regex.Split(s,"min_composition|optimal_composition");
        if(chunks.Length!=3)throw new InvalidDataException("Unexpected AI task force data.");
        string text="    allowed = { "+allowed+" }\n    ai_will_do = { factor = "+weight+" }\n";
        if(Regex.IsMatch(s,@"keep_updated\s*=\s*yes"))text+="    keep_updated = yes\n";
        text+="    mission = { "+mission+" }\n";
        for(int i=1;i<=2;i++) {
            bool min=i==1;
            var keys=new List<string>();
            var sizes=new Dictionary<string,int>();
            var roles=new Dictionary<string,string>();
            foreach(Match m in Regex.Matches(chunks[i],@"(\w+)\s*=\s*\{\s*amount\s*=\s*(\d+)\s*(?:role\s*=\s*(\d+))?\s*\}")) {
                string k=m.Groups[1].Value;
                keys.Add(k); sizes[k]=int.Parse(m.Groups[2].Value);roles[k]=m.Groups[3].Value;
            }
            bool raiding=name.Contains("ConvoyRaiding_");
            bool recon=major&&name.Contains("PatrolReconForce");
            string ship=raiding?"submarine":"destroyer";
            int d=sizes.ContainsKey(ship)?sizes[ship]:0;
            int change=0;
            if(raiding)change=min?(major?8:4):(tag=="GER"?18:major?16:12);
            else if(mission=="convoy_escort")change=min?(major?6:4):(major?16:12);
            else if(recon)change=min?3:Math.Max(6,d);
            else if(min&&mission=="naval_strike"&&major)change=Math.Max(d,6);
            else if(min&&mission=="naval_invasion_support")change=4;
            else if(min&&name.Contains("PatrolDominance")&&major)change=5;
            if(change>0) {
                if(raiding||(recon&&min))keys.Clear();
                if(!keys.Contains(ship))keys.Add(ship);
                sizes[ship]=change; roles[ship]="";
            }
            text+="    "+(min?"min":"optimal")+"_composition = { "+string.Join(" ",keys.Select(
                k=>k+" = { amount = "+sizes[k]+(roles[k]==""?"":" role = "+roles[k])+" }"))+" }\n";
        }
        return text;
    }
}
