using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Collections.Generic;

// Restricted reader for the observed Chromium idb_cmp1 schema. Stop on unknown formats.
internal sealed class Slim {
    static void Check(bool ok){Archive.Require(ok,Lang.Get("Unbekannte oder inkonsistente THX-Datenbank. Kein Austausch möglich."));}
    sealed class R {
        internal byte[] B; internal int I;
        internal R(byte[] bytes,int i=0){B=bytes;I=i;}
        internal long U(int n){Check(n>=0 && n<=8 && I+n<=B.Length);long v=0;for(int i=0;i<n;i++)v|=(long)B[I++]<<(8*i);return v;}
        internal long V(){long n=0;for(int j=0;j<=56;j+=7){int x=(int)U(1);n|=(long)(x&127)<<j;if(x<128)return n;}throw new InvalidDataException();}
        internal byte[] Read(int n){Check(n>=0 && n<=16777216 && n<=B.Length-I);byte[] v=new byte[n];Buffer.BlockCopy(B,I,v,0,n);I+=n;return v;}
        internal byte[] Field(){return Read(checked((int)V()));}
    }
    static uint Mask(byte[] b,int at,int len,byte type,bool first){
        uint c=0xffffffff;
        for(int i=first?-1:0;i<(first?len:len+1);i++){
            c^=(i==-1||i==len)?type:b[at+i];
            for(int j=0;j<8;j++)c=(c>>1)^((c&1)==0?0:0x82f63b78u);
        }
        c=~c;return unchecked(((c>>15)|(c<<17))+0xa282ead8u);
    }
    static IEnumerable<byte[]> Frames(byte[] b){
        int i=0; MemoryStream buf=null;
        while(i<b.Length){
            int left=32768-(i%32768);
            if(left<7){while(left-->0)Check(b[i++]==0);continue;}
            Check(i+7<=b.Length);uint crc=BitConverter.ToUInt32(b,i);int n=BitConverter.ToUInt16(b,i+4);byte type=b[i+6];i+=7;
            Check(n<=left-7 && i+n<=b.Length && type>=1 && type<=4 && Mask(b,i,n,type,true)==crc);
            if(type==1||type==2){Check(buf==null);buf=new MemoryStream();}
            Check(buf!=null && buf.Length+n<=33554432);buf.Write(b,i,n);i+=n;
            if(type==1||type==4){yield return buf.ToArray();buf.Dispose();buf=null;}
        }
        Check(buf==null);
    }
    static byte[] Inflate(byte[] b){
        var r=new R(b);int n=checked((int)r.V());Check(n>0&&n<=16777216);
        byte[] d=new byte[n];int pos=0;
        while(pos<n){
            int t=(int)r.U(1),kind=t&3,len=t>>2;
            if(kind==0){
                len=checked((len<60?len:(int)r.U(len-59))+1);
                Check(len<=n-pos && len<=b.Length-r.I);
                Buffer.BlockCopy(b,r.I,d,pos,len);r.I+=len;pos+=len;
            }else{
                int off=checked((int)(kind==1?((t&224)<<3)+r.U(1):r.U(kind==2?2:4)));
                len=kind==1?4+(len&7):len+1;Check(off>0&&off<=pos&&len<=n-pos);
                while(len-->0){d[pos]=d[pos-off];pos++;}
            }
        }
        Check(r.I==b.Length);return d;
    }
    static byte[] Block(byte[] b,R handle){
        int start=checked((int)handle.V()),n=checked((int)handle.V());
        Check(n>0&&start>=0&&start<=b.Length-48-5-n);
        byte typ=b[start+n];Check(typ<=1&&Mask(b,start,n,typ,false)==BitConverter.ToUInt32(b,start+n+1));
        byte[] raw=new R(b,start).Read(n);return typ==0?raw:Inflate(raw);
    }
    static void Rows(byte[] b,Action<byte[],byte[]> visit){
        int n=BitConverter.ToInt32(b,b.Length-4);Check(n>0&&n<=b.Length/4);
        int end=b.Length-4*(n+1);var r=new R(b);var prior=new byte[0];
        while(r.I<end){
            int same=checked((int)r.V()),added=checked((int)r.V()),sz=checked((int)r.V());
            Check(same<=prior.Length&&added<=65536&&same+added<=65536);
            var key=new byte[same+added]; Buffer.BlockCopy(prior,0,key,0,same);
            Buffer.BlockCopy(b,r.I,key,same,added);r.I+=added;var data=r.Read(sz);
            visit(key,data);prior=key;
        }
        Check(r.I==end);
    }
    sealed class Table {internal int Level;internal long Size;internal byte[] Min,Max;}
    sealed class Pair {internal long Seq;internal byte[] Key,Value;}
    readonly Dictionary<string,Pair> data=new Dictionary<string,Pair>();
    readonly Dictionary<long,Table> files=new Dictionary<long,Table>();
    long log=-1,previous=0,sequence=-1;bool cmp=false;
    internal int Skipped;
    internal long LogRows;
    internal int Count{get{return data.Count;}}
    static bool IsLog(byte[] k){return k.Length>=4 && k[0]==0 && k[1]==1 && k[2]==1 && (k[3]==1||k[3]==2);}
    void Accept(byte[] k,byte[] value,long seq,int op){
        Check(k.Length>=4 && k[0]==0 && k[1]<=2 && (op==0||op==1) && seq>=0);
        if(IsLog(k)){LogRows++;return;}
        Check(k[2]==0&&k[3]==0 || k[1]==2 && k[2]==1 && (k[3]==1 || k[3]==2));
        string id=Archive.Hex(k);Pair old;
        if(!data.TryGetValue(id,out old)||old.Seq<seq)data[id]=new Pair{Seq=seq,Key=k,Value=op==1?value:null};
        else if(old.Seq==seq)Check(op==0?old.Value==null:old.Value!=null&&old.Value.SequenceEqual(value));
        Check(data.Count<=4096);
    }
    void Edit(byte[] frame){
        var r=new R(frame);
        while(r.I<frame.Length){
            long tag=r.V();
            switch(tag){
                case 1:Check(Encoding.ASCII.GetString(r.Field())=="idb_cmp1");cmp=true;break;
                case 2:log=r.V();break;
                case 3:r.V();break;
                case 4:sequence=r.V();break;
                case 5:r.V();r.Field();break;
                case 6:{int level=(int)r.V();long num=r.V();Table t;Check(files.TryGetValue(num,out t)&&level==t.Level);files.Remove(num);break;}
                case 7:{int level=(int)r.V();long num=r.V();long sz=r.V();var min=r.Field();var max=r.Field();
                    Check(level>=0&&level<7&&min.Length>=12&&max.Length>=12&&sz>0&&num>0);
                    files.Add(num,new Table{Level=level,Size=sz,Min=min,Max=max});break;}
                case 9:previous=r.V();break;
                default:Check(false);break;
            }
        }
    }
    void TableData(byte[] b,Table t){
        Check(b.Length>=48 && BitConverter.ToUInt64(b,b.Length-8)==0xdb4775248b80fb57UL);
        var foot=new R(b,b.Length-48);foot.V();foot.V();
        byte[] first=null,last=null;
        Rows(Block(b,foot),delegate(byte[] indexKey,byte[] indexValue){
            Rows(Block(b,new R(indexValue)),delegate(byte[] k,byte[] v){
                Check(k.Length>=12);
                if(first==null)first=k;last=k;
                int len=k.Length-8;byte[] key=new byte[len];Buffer.BlockCopy(k,0,key,0,len);
                long seq=(long)(BitConverter.ToUInt64(k,len)>>8);Check(seq<=sequence);
                Accept(key,v,seq,k[len]);
            });
        });
        Check(first!=null&&first.SequenceEqual(t.Min)&&last.SequenceEqual(t.Max));
    }
    void Wal(byte[] frame){
        var r=new R(frame);long seq=r.U(8),n=r.U(4);Check(n<=1000000&&seq>=0);
        for(int i=0;i<n;i++){int op=(int)r.U(1);var k=r.Field();var v=op==0?null:r.Field();Accept(k,v,seq+i,op);}
        Check(r.I==frame.Length);
    }
    void Expect(string key,string value){
        Pair pair;Check(data.TryGetValue(key,out pair)&&pair.Value!=null&&Archive.Hex(pair.Value)==value);
    }
    static string BE(string s){return Archive.Hex(Encoding.BigEndianUnicode.GetBytes(s));}
    void Schema(){
        string prefix="00000000C918"+BE("https_apps.razer.com_0@1");
        Expect(prefix+"07"+BE("rzrLogs"),"01");Expect("00010000320100",BE("logs"));
        Expect(prefix+"03"+BE("rzr"),"02");Expect("00020000320100",BE("auth"));
        foreach(var name in data.Keys.ToArray())if(data[name].Value==null)data.Remove(name);
        Check(data.ContainsKey("0000000000")&&data.ContainsKey("0000000002")&&data.ContainsKey("00010000320107"));
        Check(data.Keys.Count(x=>x.StartsWith("00020101"))==data.Keys.Count(x=>x.StartsWith("00020102")));
    }
    static byte[] Read(string p){Check(new FileInfo(p).Length<=67108864L);return File.ReadAllBytes(p);}
    internal static Slim Load(string dir){
        var db=new Slim();var items=Archive.List(dir).ToDictionary(f=>f.Name);
        string name=Encoding.ASCII.GetString(Read(Path.Combine(dir,"CURRENT"))).TrimEnd('\n');
        Check(name.StartsWith("MANIFEST-",StringComparison.Ordinal)&&items.ContainsKey(name));
        foreach(var b in Frames(Read(items[name].FullName)))db.Edit(b);
        Check(db.cmp&&db.sequence>=0&&db.log>0&&db.previous==0);
        Check(items.Values.Count(f=>f.Extension==".ldb")==db.files.Count && items.Values.Count(f=>f.Extension==".log")==1);
        foreach(var kv in db.files){
            var t=kv.Value;FileInfo f;
            Check(items.TryGetValue(kv.Key.ToString("D6")+".ldb",out f)&&f.Length==t.Size);
            // Within one sorted prefix there can be no keys belonging to a different object store.
            if(IsLog(t.Min)&&IsLog(t.Max)&&t.Min[3]==t.Max[3]){db.Skipped++;continue;}
            db.TableData(Read(f.FullName),t);
        }
        foreach(var b in Frames(Read(items[db.log.ToString("D6")+".log"].FullName)))db.Wal(b);
        db.Schema();return db;
    }
    static void Var(BinaryWriter w,int v){while(v>=128){w.Write((byte)((v&127)|128));v>>=7;}w.Write((byte)v);}
    static void Field(BinaryWriter w,byte[] b){Var(w,b.Length);w.Write(b);}
    static void Frame(string path,byte[] b){
        Check(b.Length>0&&b.Length<32761);
        using(var s=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None))
        using(var w=new BinaryWriter(s)){w.Write(Mask(b,0,b.Length,1,true));w.Write((ushort)b.Length);w.Write((byte)1);w.Write(b);w.Flush();s.Flush(true);}
    }
    internal void Match(Slim other) {
        Check(data.Count==other.data.Count);
        foreach(var kv in data)Check(other.data.ContainsKey(kv.Key)&&kv.Value.Value.SequenceEqual(other.data[kv.Key].Value));
    }
    internal void WriteClean(string dir){
        Check(!Directory.Exists(dir));Directory.CreateDirectory(dir);
        // Fresh IDB LevelDB, the same comparator and opaque surviving key/value bytes, one journal batch.
        using(var ms=new MemoryStream())using(var w=new BinaryWriter(ms)){
            Var(w,1);Field(w,Encoding.ASCII.GetBytes("idb_cmp1"));Var(w,2);Var(w,2);Var(w,3);Var(w,3);Var(w,4);Var(w,0);
            Frame(Path.Combine(dir,"MANIFEST-000001"),ms.ToArray());
        }
        using(var ms=new MemoryStream())using(var w=new BinaryWriter(ms)){
            w.Write((long)1);w.Write(data.Count);
            foreach(var pair in data.Values.OrderBy(x=>x.Seq)){
                Check(!IsLog(pair.Key));w.Write((byte)1);Field(w,pair.Key);Field(w,pair.Value);
            }
            Frame(Path.Combine(dir,"000002.log"),ms.ToArray());
        }
        File.WriteAllText(Path.Combine(dir,"CURRENT"),"MANIFEST-000001\n",Encoding.ASCII);
        var check=Load(dir);Match(check);Check(check.LogRows==0&&check.Skipped==0);
    }
}
