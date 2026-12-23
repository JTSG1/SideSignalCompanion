// Windows .NET Framework 4.8. No NuGet packages, network service or admin rights.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace SideSignal {
    // Bind only the read operations used here. Each database is opened read-only.
    sealed class Reader : IDisposable {
        IntPtr db;
        [DllImport("winsqlite3.dll",CallingConvention=CallingConvention.Cdecl)]
        static extern int sqlite3_open_v2(byte[] file,out IntPtr db,int flags,IntPtr vfs);
        [DllImport("winsqlite3.dll",CallingConvention=CallingConvention.Cdecl)]
        static extern int sqlite3_busy_timeout(IntPtr db,int ms);
        [DllImport("winsqlite3.dll",CallingConvention=CallingConvention.Cdecl,CharSet=CharSet.Unicode,ExactSpelling=true)]
        static extern int sqlite3_prepare16_v2(IntPtr db,string sql,int length,out IntPtr stmt,IntPtr tail);
        [DllImport("winsqlite3.dll",CallingConvention=CallingConvention.Cdecl)]
        static extern int sqlite3_step(IntPtr stmt);
        [DllImport("winsqlite3.dll",CallingConvention=CallingConvention.Cdecl)]
        static extern int sqlite3_column_count(IntPtr stmt);
        [DllImport("winsqlite3.dll",CallingConvention=CallingConvention.Cdecl)]
        static extern IntPtr sqlite3_column_text16(IntPtr stmt,int i);
        [DllImport("winsqlite3.dll",CallingConvention=CallingConvention.Cdecl)]
        static extern int sqlite3_finalize(IntPtr stmt);
        [DllImport("winsqlite3.dll",CallingConvention=CallingConvention.Cdecl)]
        static extern int sqlite3_close(IntPtr db);

        public Reader(string root, string name) {
            string file=Path.Combine(root,name+".sqlite");
            if(sqlite3_open_v2(Encoding.UTF8.GetBytes(file+"\0"),out db,1,IntPtr.Zero)!=0){
                Dispose(); throw new IOException("Database unavailable: "+name);
            }
            sqlite3_busy_timeout(db,200);
        }
        public IEnumerable<string[]> Rows(string sql) {
            IntPtr s;
            if(sqlite3_prepare16_v2(db,sql,-1,out s,IntPtr.Zero)!=0) throw new IOException("Status fields unavailable");
            try {
                int code;
                while((code=sqlite3_step(s))==100){
                    var r=new string[sqlite3_column_count(s)];
                    for(int i=0;i<r.Length;i++) r[i]=Marshal.PtrToStringUni(sqlite3_column_text16(s,i))??"";
                    yield return r;
                }
                if(code!=101)throw new IOException("Database busy");
            } finally {sqlite3_finalize(s);}
        }
        public void Dispose(){if(db!=IntPtr.Zero){sqlite3_close(db);db=IntPtr.Zero;}}
    }
}
