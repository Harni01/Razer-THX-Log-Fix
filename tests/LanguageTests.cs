using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

internal static class LanguageTests {
    static void Check(bool ok,string name){if(!ok)throw new Exception(name);}
    static Btn Button(Form form,string text){
        return form.Controls.OfType<Btn>().Single(b=>b.Visible&&b.Text==text);
    }
    static void Render(Form form,string output,string label){
        form.PerformLayout();
        using(var b=new Bitmap(form.Width,form.Height)){
            form.DrawToBitmap(b,new Rectangle(0,0,b.Width,b.Height));
            if(output!=null)b.Save(Path.Combine(output,label+".png"),System.Drawing.Imaging.ImageFormat.Png);
        }
        foreach(var b in form.Controls.OfType<Btn>().Where(x=>x.Visible)){
            Check(form.ClientRectangle.Contains(b.Bounds),"Control outside form: "+b.Text);
            int size=TextRenderer.MeasureText(b.Text,Ui.FontAt((b.Nav?15:14)*b.ScalePx,true),Size.Empty,TextFormatFlags.NoPadding).Width;
            Check(size+(b.Glyph==null?0:28*b.ScalePx)<b.Width,"Button too narrow: "+b.Text);
        }
    }
    static void ShowIn(Form f,Panel panel){
        f.TopLevel=false;panel.Controls.Add(f);f.Visible=true;var h=f.Handle;
    }
    internal static void TestRecovery(string tmp,string cache,string legacy,string good,string output){
        bool running=true;
        var db=new Database(Path.Combine(tmp,"no-db"),Path.Combine(tmp,"no-vault"),()=>running);
        string first=Path.Combine(tmp,"auto");
        var f=new Fix(cache,first,()=>running);
        using(var host=new Panel{Size=new Size(2200,1600)})
        using(var w=new MainWindow(f,db,()=>running)){
            ShowIn(w,host);w.Navigate(0);
            Check(!Directory.Exists(first)&&!Button(w,"Fix entfernen").Enabled,"wait for audio exit");
            running=false;
            Button(w,"Aktualisieren").PerformClick();
            Check(f.HasBackup()&&Button(w,"Fix entfernen").Enabled,"automatic reconstruction enables removal");
            Render(w,output,"recovery-de");
            var mtimes=Directory.GetFiles(first).OrderBy(x=>x).Select(File.GetLastWriteTimeUtc).ToArray();
            w.UpdateView();
            Check(mtimes.SequenceEqual(Directory.GetFiles(first).OrderBy(x=>x).Select(File.GetLastWriteTimeUtc)),"idempotent refresh");
        }
        string partial=Path.Combine(tmp,"partial");Directory.CreateDirectory(partial);
        string original=Directory.GetFiles(good)[0],copy=Path.Combine(partial,Path.GetFileName(original));
        File.Copy(original,copy);
        var earlier=File.GetLastWriteTimeUtc(copy);
        var p=new Fix(cache,partial,()=>false,legacy);
        Lang.Load(Path.Combine(tmp,"en-test.txt"),"en");
        using(var host=new Panel{Size=new Size(2200,1600)})
        using(var w=new MainWindow(p,db,()=>false)){
            ShowIn(w,host);w.Navigate(0);
            Check(Button(w,"Remove fix").Enabled&&p.HasBackup()&&File.GetLastWriteTimeUtc(copy)==earlier,"fill gaps, preserve good file");
            Render(w,output,"recovery-en");
            File.AppendAllText(copy,"bad");var changed=File.ReadAllBytes(copy);
            w.UpdateView();
            Check(!Button(w,"Remove fix").Enabled && Button(w,"Retry").Enabled,"block corrupt destination");
            Check(File.ReadAllBytes(copy).SequenceEqual(changed),"never replace invalid destination");
            Render(w,output,"blocked-en");
        }
        Console.WriteLine("OK automatic UI recovery after exit, partial backup, repeated refresh, damaged destination.");
    }
    [STAThread] internal static int Main(string[] args){
        try{
            Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
            string tmp=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"demo-"+Guid.NewGuid().ToString("N").Substring(0,10));
            Directory.CreateDirectory(tmp);
            string pref=Path.Combine(tmp,"language.txt");
            Lang.Load(pref,"de");Check(!Lang.IsEnglish&&!File.Exists(pref),"first-run German");
            Lang.Load(pref,"fr");Check(Lang.IsEnglish,"fallback English");
            File.WriteAllText(pref,"?");
            Lang.Load(pref,"de");Check(!Lang.IsEnglish,"invalid preference");
            var live=Path.Combine(tmp,"db");
            Directory.CreateDirectory(live);
            File.WriteAllText(Path.Combine(live,"CURRENT"),"MANIFEST-000001\n");
            File.WriteAllBytes(Path.Combine(live,"MANIFEST-000001"),new byte[62]);
            File.WriteAllBytes(Path.Combine(live,"000002.log"),new byte[2000]);
            var db=new Database(live,Path.Combine(tmp,"vault"),()=>true);
            string slot=Archive.Slot(db.Vault,"VorBereinigung");
            Archive.CopySet(live,Archive.Data(slot),delegate{});
            Archive.Seal(slot,Archive.Digest(Archive.Data(slot),delegate{}));
            string screenshots=args.Length==3?args[2]:null;
            if(screenshots!=null)Directory.CreateDirectory(screenshots);
            var fix=new Fix(screenshots==null?Path.Combine(tmp,"missing"):args[0],
                screenshots==null?Path.Combine(tmp,"filter"):args[1],()=>true);
            using(var panel=new Panel{Size=new Size(2200,1600)})
            using(var w=new MainWindow(fix,db,()=>true)){
                ShowIn(w,panel);w.Navigate(0);
                foreach(bool en in new[]{true,false}){
                    string code=en?"en":"de";
                    Button(w,en?"Einstellungen":"Settings").PerformClick();
                    Button(w,en?"English":"Deutsch").PerformClick();
                    Check(Lang.IsEnglish==en && File.ReadAllText(pref)==code,"choice persisted");
                    Check(Fix.Parts[3].Name==(en?"System tray (left)":"Infobereich links"),"component");
                    Check(Database.Human(2048)==(en?"2,048 bytes":"2.048 Byte"),"number formatting");
                    Check(Button(w,en?"Settings":"Einstellungen").Active,"active tab");
                    Render(w,screenshots,"settings-"+code);
                    Lang.Load(pref,en?"de":"en");Check(Lang.IsEnglish==en,"preference takes priority");
                    string[] tabs=en?new[]{"Log filter","Database","Backups","Settings"}:new[]{"Log-Filter","Datenbank","Sicherungen","Einstellungen"};
                    for(int i=0;i<4;i++){
                        Button(w,tabs[i]).PerformClick();
                        if(i==0){
                            bool original=screenshots!=null&&fix.Inspect(delegate{})==0;
                            string action=original?(en?"Apply fix":"Fix aktivieren"):(en?"Remove fix":"Fix entfernen");
                            Check(!Button(w,action).Enabled,"filter blocked");
                        }
                        if(i==1)Check(!Button(w,en?"Clean up":"Bereinigen").Enabled,"cleanup blocked");
                        if(i==2)Check(!Button(w,en?"Restore":"Wiederherstellen").Enabled,"restore blocked");
                        Render(w,screenshots,"tab"+i+"-"+code);
                        var old=w.Size;w.Size=w.MinimumSize;Render(w,screenshots,"small"+i+"-"+code);w.Size=old;
                    }
                    var snap=Snapshot.Read(db,slot);
                    Check(snap.Kind==(en?"Before cleanup":"Vor Bereinigung"),"backup reason");
                    using(var d=new DeleteDialog(snap)){
                        ShowIn(d,panel);Check(Button(d,en?"Cancel":"Abbrechen")==d.AcceptButton,"safe default");Render(d,screenshots,"delete-"+code);
                    }
                    using(var d=new ConfirmDialog(Lang.Get("Fix aktivieren"),Lang.Get("Die fünf Skripte sichern und den Filter aktivieren?"))){
                        ShowIn(d,panel);Check(Button(d,en?"Cancel":"Abbrechen")==d.AcceptButton,"safe default");Render(d,screenshots,"confirm-"+code);
                    }
                }
            }
            Lang.Load(pref,"en");
            using(var fresh=new MainWindow(fix,db,()=>false))
            using(var host=new Panel{Size=new Size(2200,1600)}){
                ShowIn(fresh,host);
                Button(fresh,"Einstellungen").PerformClick();
                Check(Button(fresh,"Deutsch").Glyph=="check","saved selection in new window");
            }
            Archive.Verify(slot,delegate{});
            Check(Archive.Digest(live,delegate{}).SequenceEqual(Archive.Digest(Archive.Data(slot),delegate{})),"unchanged data");
            Console.WriteLine("OK language selection, persistence, both layouts, dialogs, locks, backup compatibility.");
            return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
}
