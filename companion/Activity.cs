using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

namespace SideSignal {
    // Reads metadata only. Never guess a schema when the installed Codex build changes.
    sealed class Entry {
        public string id, title, state;
        public long updated, started;
        public bool unread, queued, done, working;
        public int Priority {get{return working?0:queued?1:unread?2:3;}}
    }
    static class Activity {
        internal const int Maximum=24;
        internal static long Now {get{return DateTimeOffset.UtcNow.ToUnixTimeSeconds();}}
        static long Seconds(string s) { long value;return long.TryParse(s,out value)?value:0; }
        internal static string Empty(string reason) {
            return new JavaScriptSerializer().Serialize(new {v=1,at=Now,mode=reason});
        }
        static string SafeTitle(string title) {
            return Regex.Replace(title,@"[\p{Cc}\p{Cf}\s]+"," ").Trim();
        }
        internal static string Capture(string root, bool titles, bool links) {
            if(!File.Exists(Path.Combine(root,"state_5.sqlite")) || !File.Exists(Path.Combine(root,"thread_history_1.sqlite"))){
                if(Directory.Exists(root)&&Directory.EnumerateFiles(root,"state_*.sqlite").Any())return Empty("schema");
                return Empty("missing");
            }
            var map=new Dictionary<string,Entry>(StringComparer.OrdinalIgnoreCase);
            long now=Now;
            using(var db=new Reader(root,"state_5")){
                // When the user disables titles, don't select them at all.
                string name=titles?"substr(coalesce(nullif(name,''),title,''),1,72)":"''";
                string sql="SELECT id,"+name+@",updated_at,first_unread_turn IS NOT NULL
                    FROM threads LEFT JOIN thread_read_receipts ON thread_id=id
                    WHERE archived=0 AND thread_source='user' ORDER BY updated_at DESC";
                foreach(var r in db.Rows(sql)){
                    Guid id;
                    if(!Guid.TryParseExact(r[0],"D",out id))continue;
                    map[r[0]]=new Entry{id=links?id.ToString("D"):null,title=SafeTitle(r[1]),updated=Seconds(r[2]),unread=r[3]=="1",state="recent"};
                }
            }
            long midnight=new DateTimeOffset(DateTime.Today).ToUnixTimeSeconds();
            using(var db=new Reader(root,"thread_history_1")){
                const string query=@"SELECT t.thread_id,t.status,t.started_at,t.completed_at FROM thread_turns t
                    JOIN (SELECT thread_id,max(rollout_ordinal) AS last FROM thread_turns GROUP BY thread_id) m
                    ON t.thread_id=m.thread_id AND t.rollout_ordinal=m.last";
                foreach(var r in db.Rows(query)){
                    Entry c;
                    if(!map.TryGetValue(r[0],out c))continue;
                    c.started=Seconds(r[2]);
                    c.working=r[1]=="inProgress";
                    c.done=r[1]=="completed"&&Seconds(r[3])>=midnight&&Seconds(r[3])<=now+60;
                    c.state=c.working?"working":r[1]=="completed"?"done":r[1]=="failed"?"failed":r[1]=="interrupted"?"stopped":"recent";
                }
            }
            bool queueAvailable=true;
            try {
                using(var db=new Reader(root,"queue_1")){
                    foreach(var r in db.Rows("SELECT DISTINCT thread_id FROM queued_items")){
                        Entry c;if(map.TryGetValue(r[0],out c))c.queued=true;
                    }
                }
            }catch(IOException){queueAvailable=false;foreach(var c in map.Values)c.queued=false;}
            var all=map.Values.OrderBy(c=>c.Priority).ThenByDescending(c=>c.updated).ToList();
            var keep=all.Take(Maximum).Concat(all.Where(c=>c.working).Take(Maximum))
                .Concat(all.Where(c=>c.queued).Take(Maximum)).Concat(all.Where(c=>c.unread).Take(Maximum))
                .Concat(all.Where(c=>c.done).Take(Maximum)).Distinct().Select(c=>new {
                    c.id,c.title,c.state,c.updated,c.started,c.working,c.unread,c.queued,c.done
                }).ToArray();
            var stats=new {working=all.Count(c=>c.working),queued=queueAvailable?all.Count(c=>c.queued):-1,
                unread=all.Count(c=>c.unread),done=all.Count(c=>c.done)};
            return new JavaScriptSerializer().Serialize(new {v=1,mode="live",at=now,titles=titles,links=links,counts=stats,chats=keep});
        }
        internal static string Read(string root,bool titles,bool links) {
            try{return Capture(root,titles,links);}
            catch(IOException ex){return Empty(ex.Message=="Status fields unavailable"?"schema":"busy");}
            catch(UnauthorizedAccessException){return Empty("denied");}
            catch(Exception){return Empty("error");}
        }
    }
}
