using System;
using System.IO;
using System.Web.Script.Serialization;
using System.Collections.Generic;
using AgentWatch;
class Probe {
    [STAThread] static int Main(string[] args){
        if(args.Length==1&&args[0]=="--local-check"){
            var root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),".codex");
            string json=Activity.Read(root,false,false);
            var o=new JavaScriptSerializer().Deserialize<Dictionary<string,object>>(json);
            if((string)o["mode"]!="live"){Console.WriteLine(o["mode"]);return 1;}
            foreach(Dictionary<string,object> c in (System.Collections.IEnumerable)o["chats"]){
                if(c["id"]!=null || (string)c["title"]!="")return 2;
            }
            Console.WriteLine("Local read-only status compatible. No titles or IDs in the frame.");return 0;
        }
        if(args.Length!=3)return 3;
        string data=Activity.Read(args[0],args[1].Contains("t"),args[1].Contains("l"));
        Store.Publish(args[2],data);return 0;
    }
}
