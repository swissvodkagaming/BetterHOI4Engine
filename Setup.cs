using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Reflection;

[assembly: AssemblyTitle("BetterHOI4Engine")]
[assembly: AssemblyProduct("BetterHOI4Engine")]
[assembly: AssemblyVersion("1.1.0.0")]
[assembly: AssemblyDescription("Unofficial single-player performance patch installer for HOI4")]
internal class Setup : Form {
    static readonly Color Ink=Color.FromArgb(19,38,51), Teal=Color.FromArgb(0,104,95);
    TextBox path;
    CheckBox ai,link,updates;
    Label status;
    Label TextAt(string s,int x,int y,int w,int h,float pt,bool bold,Color color) {
        var l=new Label {Text=s,Bounds=new Rectangle(x,y,w,h),ForeColor=color,
            Font=new Font("Segoe UI",pt,bold?FontStyle.Bold:FontStyle.Regular),AutoEllipsis=true};
        Controls.Add(l);return l;
    }
    Button Action(string s,int x,int y,int w,bool primary,EventHandler e) {
        var b=new Button {Text=s,Bounds=new Rectangle(x,y,w,38),FlatStyle=FlatStyle.Flat,
            BackColor=primary?Teal:Color.White,ForeColor=primary?Color.White:Ink,Cursor=Cursors.Hand};
        b.FlatAppearance.BorderColor=primary?Teal:Color.FromArgb(175,192,198);
        b.Click+=e;Controls.Add(b);return b;
    }
    CheckBox Choice(string s,int y,bool check) {
        var c=new CheckBox{Text=s,Bounds=new Rectangle(32,y,590,28),Checked=check};
        Controls.Add(c);return c;
    }
    internal Setup() {
        Text="BetterHOI4Engine  /  Setup";
        Font=new Font("Segoe UI",10);BackColor=Color.White;ForeColor=Ink;
        StartPosition=FormStartPosition.CenterScreen;FormBorderStyle=FormBorderStyle.FixedDialog;
        MaximizeBox=false;ClientSize=new Size(656,556);
        AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;
        TextAt("  BETTERHOI4ENGINE    /    WINDOWS  x64                                         v1.1.0",0,0,656,42,10,true,Color.White)
            .BackColor=Ink;
        ((Label)Controls[0]).TextAlign=ContentAlignment.MiddleCenter;
        TextAt("Speed 5 performance patch",30,59,580,44,19,true,Ink);
        TextAt("Steam 1.20.2.1 (0f3f)   /   AVX2 required   /   Experimental single player",32,106,590,29,10,false,Teal);
        TextAt("Hearts of Iron IV folder",32,149,590,24,10,true,Ink);
        path=new TextBox{Bounds=new Rectangle(34,182,468,30),Font=new Font("Segoe UI",10)};
        Controls.Add(path);
        try{path.Text=Engine.Locate();}catch(Exception){path.Text="";}
        Action("Browse...",511,176,109,false,delegate {
            using(var dlg=new OpenFileDialog{Title="Choose your Steam copy of hoi4.exe",Filter="Hearts of Iron IV|hoi4.exe"}) {
                if(dlg.ShowDialog(this)==DialogResult.OK)path.Text=Path.GetDirectoryName(dlg.FileName);
            }
        });
        link=Choice("Create a separate BetterHOI4Engine desktop shortcut",233,true);
        ai=Choice("Add optional AI grouping and map updates to the launcher",263,false);
        TextAt("The AI option affects gameplay. Enable it in a playset separately.",51,293,580,27,9,false,Teal);
        updates=Choice("Install verified GitHub updates automatically at setup and launch",324,true);
        EventHandler readPreference=delegate {if(Directory.Exists(path.Text))updates.Checked=global::Update.Enabled(path.Text);};
        path.TextChanged+=readPreference;
        readPreference(null,EventArgs.Empty);
        TextAt("This creates an unsigned game copy and a launcher beside hoi4.exe. The original stays intact. Use a duplicate save. If Windows blocks it, keep protections on and use Steam Play.",32,363,592,73,10,false,Ink);
        status=TextAt("Close HOI4 and the Paradox Launcher before installing or removing.",32,446,598,32,9,false,Teal);
        Action("Remove...",32,492,118,false,delegate {Run(2);});
        Action("Check build",316,492,138,false,delegate {Run(0);});
        Action("Install",466,492,154,true,delegate {Run(1);});
    }
    void Run(int action) {
        try {
            string game=Engine.Folder(path.Text);
            UseWaitCursor=true;
            if(action==2) {
                if(MessageBox.Show(this,"Remove the matching BetterHOI4Engine copy, launcher, shortcut and optional AI files? Modified files will be kept. Disable the optional mod in your playset first.","Remove BetterHOI4Engine",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
                Engine.CheckClosed();
                int kept=Engine.Remove(game,Engine.ModDir,Engine.Link);
                status.Text="Removal complete. Changed files kept: "+kept+".";
            }else {
                Engine.CheckEnvironment();
                if(action==0) {
                    Engine.Prepare(game); if(ai.Checked)Fleet.Generate(game);
                    status.Text="Compatible. Verified the selected components in memory. No files written.";
                }else {
                    Engine.Install(game,ai.Checked?Engine.ModDir:null,link.Checked?Engine.Link:null);
                    global::Update.Preference(game,updates.Checked);
                    if(updates.Checked){
                        status.Text="Installed. Checking for verified GitHub updates...";
                        status.Refresh();
                        if(global::Update.Start(game,false)){Close();return;}
                    }
                    status.Text="Installed. Start Steam and open BetterHOI4Engine.";
                    MessageBox.Show(this,(ai.Checked?"Enable BetterHOI4Engine | Optional AI in your chosen playset first. Close the Paradox Launcher.\n\n":"")+
                        "Start Steam, then open "+(link.Checked?"the BetterHOI4Engine desktop shortcut.":"BetterHOI4Engine.exe in your game folder.")+
                        "\nUse Single Player > Load Game and choose a duplicate save. Keep setup.exe for removal.",Engine.Name);
                }
            }
        } catch(Exception ex){status.Text="Could not complete the request. See details.";Error(ex);}
        finally{UseWaitCursor=false;}
    }
    static void Error(Exception ex){MessageBox.Show(ex.Message,Engine.Name,MessageBoxButtons.OK,MessageBoxIcon.Warning);}
    [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    [STAThread] static void Main(string[] args) {
        SetProcessDPIAware();
        Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
        try {
            if(String.Equals(Path.GetFileName(Engine.Self),Engine.Launcher,StringComparison.OrdinalIgnoreCase)){
                Engine.CheckEnvironment();
                string game=Engine.Folder(Path.GetDirectoryName(Engine.Self));
                if(args.Length==0&&global::Update.Start(game,true))return;
                Engine.Play();
            }else if(args.Length==3&&(args[0]=="--update-play"||args[0]=="--update-install")){
                global::Update.Apply(args);
                if(args[0]=="--update-install")MessageBox.Show("Update installed. Start Steam and open BetterHOI4Engine.",Engine.Name);
            }else Application.Run(new Setup());
        } catch(Exception ex){Error(ex);}
    }
}
