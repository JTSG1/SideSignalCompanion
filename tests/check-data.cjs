const {DatabaseSync}=require('node:sqlite');
const {mkdtempSync,readFileSync,existsSync}=require('node:fs');
const path=require('node:path'),assert=require('node:assert/strict'),cp=require('node:child_process');
const base=mkdtempSync(path.join(__dirname,'../build/data-test-'));
const file=path.join(base,'frame.json'),exe=path.join(__dirname,'../build/Probe.exe');
function probe(flags=''){
  cp.execFileSync(exe,[base,flags,file],{windowsHide:true});
  return JSON.parse(readFileSync(file,'utf8'));
}
function create(name,sql){
 const db=new DatabaseSync(path.join(base,name+'.sqlite'));db.exec('PRAGMA journal_mode=WAL;'+sql);return db;
}
assert.equal(probe().mode,'missing');
assert.equal(existsSync(path.join(base,'state_5.sqlite')),false);
const state=create('state_5','CREATE TABLE threads(id TEXT, name TEXT, title TEXT, updated_at INTEGER, archived INTEGER, thread_source TEXT); CREATE TABLE thread_read_receipts(thread_id TEXT,first_unread_turn TEXT);');
const turns=create('thread_history_1','CREATE TABLE thread_turns(thread_id TEXT, status TEXT, started_at INTEGER, completed_at INTEGER, rollout_ordinal INTEGER);');
const t=Math.floor(Date.now()/1000);
assert.equal(probe().counts.queued,-1);
const queue=create('queue_1','CREATE TABLE queued_items(thread_id TEXT);');
const id=i=>'00000000-0000-0000-0000-'+String(i).padStart(12,'0');
for(let i=0;i<41;i++){
 state.prepare('INSERT INTO threads VALUES (?,?,?,?,?,?)').run(id(i),i?'':'Billing',i?'Draft '+i:'secret',t-i,+(i===6),i===7?'subagent':'user');
 turns.prepare('INSERT INTO thread_turns VALUES (?,?,?,?,?)').run(id(i),'inProgress',t-i*20,null,0);
 if(i>=2)turns.prepare('INSERT INTO thread_turns VALUES (?,?,?,?,?)').run(id(i),'completed',t-i*20,i===5?t:t-86401,1);
}
state.prepare('INSERT INTO thread_read_receipts VALUES (?,?)').run(id(35),'new');
queue.prepare('INSERT INTO queued_items VALUES (?), (?)').run(id(3),id(3));
const f=probe();
assert.equal(f.mode,'live');
assert.deepEqual(f.counts,{working:2,queued:1,unread:1,done:1});
assert(f.chats.every(c=>!c.title&&c.id===null));
assert(!JSON.stringify(f).includes('Billing'));
assert.equal(probe('t').chats[0].title,'Billing');
assert(probe('t').chats.every(c=>!c.id));
assert(probe('l').chats.every(c=>!c.title&&c.id));
const full=probe('tl');
assert.equal(full.chats[0].id,id(0));assert(full.chats.some(c=>c.id===id(35)&&c.unread));
assert(!full.chats.some(c=>[id(6),id(7)].includes(c.id)));
assert(!JSON.stringify(full).includes('secret'));
assert(full.chats.length<=120);
state.exec('DROP TABLE thread_read_receipts');
assert.equal(probe('tl').mode,'schema');
assert(!readFileSync(file,'utf8').includes('Billing'));
for(const db of [state,turns,queue])db.close();
console.log('PASS · missing files, schema mismatch, read-only WAL, 4 privacy combinations, priority, limits, counters, duplicate queue and excluded chats');
