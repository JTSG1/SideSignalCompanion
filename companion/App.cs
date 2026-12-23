using System;
using System.IO;
using System.Text;
using System.Diagnostics;
using System.Windows.Forms;
using System.Drawing;
using System.Threading;
using System.Web.Script.Serialization;
using System.Reflection;

[assembly:AssemblyTitle("SideSignal Companion")]
[assembly:AssemblyDescription("Local Codex activity for the XENEON EDGE")]
[assembly:AssemblyCompany("tesh.digital")]
[assembly:AssemblyProduct("SideSignal")]
[assembly:AssemblyVersion("0.9.2.0")]
[assembly:AssemblyFileVersion("0.9.2.0")]
[assembly:AssemblyCopyright("tesh.digital")]
[assembly:System.Runtime.InteropServices.DefaultDllImportSearchPaths(System.Runtime.InteropServices.DllImportSearchPath.System32)]

namespace SideSignal {
    sealed class Options {
        public string Source { get; set; }
        public bool Titles { get; set; }
        public bool Links { get; set; }
        public Options(){Source="demo";}
    }
    static class Store {
        // iCUE grants access to one specific path. Keep that contract across the rename.
        internal static readonly string DirectoryPath=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"tesh.digital","AgentWatch");
        internal static readonly string Codex=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),".codex");
        internal static readonly string Preferences=Path.Combine(DirectoryPath,"settings.json");
        internal static readonly string Status=Path.Combine(DirectoryPath,"status.json");
        static readonly string StartupDir=Environment.GetFolderPath(Environment.SpecialFolder.Startup);
        static readonly string Shortcut=Path.Combine(StartupDir,"tesh.digital SideSignal.lnk");
        static readonly string OldShortcut=Path.Combine(StartupDir,"tesh.digital AgentWatch.lnk");
        internal static bool HasOldShortcut {get{return File.Exists(OldShortcut);}}
        internal static bool Startup {
            get{return File.Exists(Shortcut)||HasOldShortcut;}
            set{
                if(!value){File.Delete(Shortcut);File.Delete(OldShortcut);return;}
                dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell",true));
                dynamic link=shell.CreateShortcut(Shortcut);
                link.TargetPath=Application.ExecutablePath;
                link.Arguments="--tray";
                link.WorkingDirectory=AppDomain.CurrentDomain.BaseDirectory;
                link.Description="SideSignal Companion by tesh.digital";
                link.Save();
                if(File.Exists(Shortcut)&&HasOldShortcut)File.Delete(OldShortcut);
            }
        }
        internal static Options Read() {
            try{
                var o=new JavaScriptSerializer().Deserialize<Options>(File.ReadAllText(Preferences));
                if(o.Source=="live"||o.Source=="demo"||o.Source=="paused")return o;
            }catch(Exception){}
            return null;
        }
        internal static void Save(Options options){
            File.WriteAllText(Preferences,new JavaScriptSerializer().Serialize(options),new UTF8Encoding(false));
        }
        internal static void Publish(string file,string json){
            // Retain file identity for the iCUE watcher. A partial read never replaces a valid widget frame.
            byte[] buf=Encoding.UTF8.GetBytes(json);
            using(var stream=new FileStream(file,FileMode.OpenOrCreate,FileAccess.Write,FileShare.ReadWrite|FileShare.Delete)){
                stream.Write(buf,0,buf.Length);stream.SetLength(buf.Length);
            }
        }
    }
    sealed class Setup : Form {
        readonly RadioButton demo=new RadioButton(),live=new RadioButton(),pause=new RadioButton();
        readonly CheckBox titles=new CheckBox(),links=new CheckBox(),startup=new CheckBox();
        readonly Label info=new Label();
        readonly Button save=new Button();
        internal Action<Options,bool> Apply;
        static Color Dark=Color.FromArgb(15,21,27),Ink=Color.FromArgb(235,243,249),Soft=Color.FromArgb(177,192,207),Lime=Color.FromArgb(195,243,108);
        T Add<T>(T c,int x,int y,int w,int h,string text,float size,bool bold=false) where T:Control {
            c.SetBounds(x,y,w,h);c.Text=text;c.ForeColor=Ink;c.Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);
            Controls.Add(c);return c;
        }
        internal Setup(Options o,string health) {
            Text="SideSignal Companion";Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;
            ClientSize=new Size(540,555);FormBorderStyle=FormBorderStyle.FixedDialog;BackColor=Dark;
            MinimizeBox=false;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
            Add(new Label(),25,17,280,39,"SideSignal",29,true).ForeColor=Lime;
            var by=Add(new Label(),322,23,191,26,"tesh.digital  /  0.9.2",14);
            by.TextAlign=ContentAlignment.MiddleRight;by.ForeColor=Soft;
            Add(info,27,64,490,46,health,15).ForeColor=Soft;
            Add(demo,27,114,486,29,"Try sample chats",17,true);
            Add(new Label(),48,145,463,24,"See the widget in action without reading Codex data.",14).ForeColor=Soft;
            Add(live,27,175,486,30,"Use my local Codex activity",17,true);
            Add(new Label(),48,209,462,58,"Read chat states and times from local Codex databases. Share a plain-text summary with iCUE on this PC. No message bodies, cloud uploads or access to credentials.",14).ForeColor=Soft;
            Add(titles,48,269,459,29,"Include titles, which may contain prompt text",15);
            Add(links,48,302,459,29,"Include chat IDs for tap-to-open shortcuts",15);
            var privacyNote=Add(new Label(),48,277,460,47,"When using local activity, you can separately enable chat titles and tap-to-open links. Both are off by default.",14);
            privacyNote.ForeColor=Soft;
            Add(pause,27,346,491,30,"Pause and clear the local summary",17,true);
            Add(startup,27,394,490,30,"Start SideSignal when I sign in to Windows",15);
            var help=Add(new Button(),26,464,194,47,"Open setup guide",15);
            help.FlatStyle=FlatStyle.Flat;help.FlatAppearance.BorderColor=Soft;
            help.Click+=delegate{Program.Guide();};
            Add(save,285,464,228,47,"Save and run in tray",15,true);
            save.BackColor=Lime;save.ForeColor=Dark;save.FlatStyle=FlatStyle.Flat;save.FlatAppearance.BorderSize=0;
            var hint=Add(new Label(),26,522,485,24,"Right-click the tray icon to reopen these settings or exit.",13);
            hint.ForeColor=Soft;
            demo.Checked=o.Source=="demo";live.Checked=o.Source=="live";pause.Checked=o.Source=="paused";
            titles.Checked=o.Titles;links.Checked=o.Links;
            titles.Enabled=links.Enabled=titles.Visible=links.Visible=live.Checked;
            privacyNote.Visible=!live.Checked;
            try{startup.Checked=Store.Startup;}catch{startup.Enabled=false;}
            live.CheckedChanged+=delegate{
                titles.Enabled=links.Enabled=titles.Visible=links.Visible=live.Checked;
                privacyNote.Visible=!live.Checked;
            };
            save.Click+=delegate{
                try{
                    Apply(new Options{Source=live.Checked?"live":pause.Checked?"paused":"demo",
                        Titles=live.Checked&&titles.Checked,Links=live.Checked&&links.Checked},startup.Checked);
                    Close();
                }catch(Exception){MessageBox.Show(this,"Could not save all settings. Check access to the local folder and sign-in options.","SideSignal");}
            };
        }
    }
    sealed class Companion : ApplicationContext {
        readonly NotifyIcon tray=new NotifyIcon();
        readonly System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer();
        readonly EventWaitHandle reopen;
        Setup window;
        Options options;
        string health="Choose what the companion shares with your widget.";
        int ticks;
        bool stopped;
        internal Companion(EventWaitHandle signal,bool background) {
            reopen=signal;
            options=Store.Read();
            var menu=new ContextMenuStrip();
            menu.Items.Add("Settings",null,delegate{ShowSettings();});
            menu.Items.Add("Pause and clear",null,delegate{
                try{Change(new Options{Source="paused"},Store.Startup);if(window!=null)window.Close();}
                catch{tray.Text="SideSignal · Check local folder permissions";}
            });
            menu.Items.Add("Open setup guide",null,delegate{Program.Guide();});
            menu.Items.Add("Exit SideSignal",null,delegate{ExitThread();});
            tray.Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            tray.ContextMenuStrip=menu;tray.Text="SideSignal";tray.Visible=true;
            tray.DoubleClick+=delegate{ShowSettings();};
            timer.Interval=500;timer.Tick+=delegate{
                if(reopen.WaitOne(0))ShowSettings();
                if(++ticks>=8){ticks=0;Refresh();}
            };
            Refresh();timer.Start();
            if(options==null||!background)ShowSettings();
        }
        void ShowSettings(){
            if(window!=null){window.Activate();return;}
            window=new Setup(options??new Options(),health);
            window.Apply=Change;
            window.FormClosed+=delegate{window=null;if(options==null)ExitThread();};
            window.Show();window.Activate();
        }
        void Change(Options next,bool startup){
            Store.Publish(Store.Status,Activity.Empty("paused"));
            Store.Save(next);options=next;
            if(Store.Startup!=startup||Store.HasOldShortcut)Store.Startup=startup;
            Refresh();
        }
        void Refresh(){
            if(stopped)return;
            try{
                string json=options==null?Activity.Empty("setup"):options.Source=="live"?
                    Activity.Read(Store.Codex,options.Titles,options.Links):Activity.Empty(options.Source);
                Store.Publish(Store.Status,json);
                string mode=(string)new JavaScriptSerializer().Deserialize<System.Collections.Generic.Dictionary<string,object>>(json)["mode"];
                switch(mode){
                    case "live":health="Local activity is updating every four seconds.";break;
                    case "demo":health="Sample chats are visible. No Codex data is being read.";break;
                    case "paused":health="Paused. The activity file contains no chats.";break;
                    case "missing":health="No local Codex history found. Open Codex and start a chat.";break;
                    case "schema":health="Codex data format not supported. Check for a companion update.";break;
                    case "setup":health="Choose what the companion shares with your widget.";break;
                    default:health="Local history is unavailable. Retrying automatically.";break;
                }
                tray.Text="SideSignal · "+mode;
            }catch{health="Cannot write the summary. Check folder permissions.";tray.Text="SideSignal · Write failed";}
        }
        protected override void ExitThreadCore(){
            stopped=true;timer.Stop();timer.Dispose();tray.Visible=false;tray.Dispose();
            try{Store.Publish(Store.Status,Activity.Empty("stopped"));}catch{}
            base.ExitThreadCore();
        }
    }
    static class Program {
        internal static string WriteGuides(string folder){
            Directory.CreateDirectory(folder);
            foreach (string name in new[]{"Setup.html","Privacy.html"}){
                using (Stream input=Assembly.GetExecutingAssembly().GetManifestResourceStream(name)){
                    if(input==null)throw new InvalidDataException("Missing embedded guide");
                    using(var output=File.Create(Path.Combine(folder,name)))input.CopyTo(output);
                }
            }
            return Path.Combine(folder,"Setup.html");
        }
        internal static void Guide(){
            try{
                string dir=Path.Combine(Store.DirectoryPath,"app");
                bool installed=String.Equals(Path.Combine(dir,"SideSignal.exe"),Application.ExecutablePath,StringComparison.OrdinalIgnoreCase);
                string guide=installed && File.Exists(Path.Combine(dir,"Setup.html")) && File.Exists(Path.Combine(dir,"Privacy.html"))
                    ? Path.Combine(dir,"Setup.html") : WriteGuides(Path.Combine(Store.DirectoryPath,"Guides"));
                Process.Start(new ProcessStartInfo(guide){UseShellExecute=true});
            }catch{MessageBox.Show("Could not open the offline guide. See SETUP.md in the JTSG1/SideSignalCompanion repository on GitHub.","SideSignal");}
        }
        [STAThread] static int Main(string[] args){
            bool first;
            // Both versions publish to one summary. Never run two writers at once.
            using(var guard=new Mutex(true,@"Local\tesh.digital.AgentWatch.1",out first))
            using(var signal=new EventWaitHandle(false,EventResetMode.AutoReset,@"Local\tesh.digital.AgentWatch.Settings.1")){
                if(!first){signal.Set();return 0;}
                Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
                try{
                    Directory.CreateDirectory(Store.DirectoryPath);
                    Application.Run(new Companion(signal,args.Length==1&&args[0]=="--tray"));
                }catch(Exception){MessageBox.Show("SideSignal could not start. Check access to the local application data folder.","SideSignal");return 1;}
                GC.KeepAlive(guard);
            }
            return 0;
        }
    }
}
