using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using SideSignal;
class FormPreview {
    [STAThread] static int Main(){
        string folder=System.IO.Path.GetFullPath("build/test-guides");
        SideSignal.Program.WriteGuides(folder);
        foreach(string file in new[]{"Setup.html","Privacy.html"}){
            if(!System.IO.File.ReadAllBytes("docs/"+file).SequenceEqual(System.IO.File.ReadAllBytes(System.IO.Path.Combine(folder,file))))
                throw new Exception("Guide mismatch");
        }
        Console.WriteLine("PASS · both standalone guides match their source files");
        Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
        using(var f=new Setup(new Options(),"Choose what the companion shares with your widget.")){
            if(f.Text!="SideSignal Companion")throw new Exception("App title mismatch");
            if(!Store.Status.EndsWith(@"tesh.digital\AgentWatch\status.json"))throw new Exception("iCUE path changed");
            var choices=f.Controls.OfType<RadioButton>().ToList();
            if(choices.Count!=3||!choices[0].Checked||choices[1].Checked)throw new Exception("Consent default");
            var flags=f.Controls.OfType<CheckBox>().ToList();
            if(flags[0].Checked||flags[1].Checked||flags[0].Enabled||flags[1].Enabled)throw new Exception("Privacy default");
            foreach(Control c in f.Controls){var h=c.Handle;} f.PerformLayout(); using(var bmp=new Bitmap(f.ClientSize.Width,f.ClientSize.Height)){using(var g=Graphics.FromImage(bmp)){g.Clear(f.BackColor);foreach(Control control in f.Controls){if(control==flags[0]||control==flags[1])continue;using(var img=new Bitmap(control.Width,control.Height)){control.DrawToBitmap(img,new Rectangle(Point.Empty,control.Size));g.DrawImageUnscaled(img,control.Left,control.Top);}}}bmp.Save("build/setup.png");}
            choices[1].Checked=true;
            if(!flags[0].Enabled||!flags[1].Enabled||flags[0].Checked||flags[1].Checked)throw new Exception("Consent choice");
            choices[2].Checked=true;
            if(flags[0].Enabled||flags[1].Enabled)throw new Exception("Pause");
            Console.WriteLine("PASS · first launch defaults to demo, live data and shortcuts require opt-in");
        }
        return 0;
    }
}



