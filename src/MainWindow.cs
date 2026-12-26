using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Text;
using System.Diagnostics;


internal sealed class ConfirmDialog : Surface {
    internal ConfirmDialog(string title,string body){
        Text=title;StartPosition=FormStartPosition.CenterParent;
        FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=MinimizeBox=false;
        ClientSize=new Size(P(568),P(310));ShowInTaskbar=false;
        var text=new TextBox{ReadOnly=true,Multiline=true,WordWrap=true,ScrollBars=ScrollBars.Vertical,
            BorderStyle=BorderStyle.None,BackColor=Ui.Card,ForeColor=Ui.Ink,TabStop=false,
            Font=Ui.FontAt(15*D,false),Text=body,AccessibleName=title};
        var extent=TextRenderer.MeasureText(body,text.Font,new Size(P(480),Int32.MaxValue),TextFormatFlags.NoPrefix|TextFormatFlags.WordBreak|TextFormatFlags.TextBoxControl);
        if(extent.Height<P(126))text.ScrollBars=ScrollBars.None;
        var cancel=new Btn(Lang.Get("Abbrechen"),delegate{DialogResult=DialogResult.Cancel;});
        var accept=new Btn(Lang.Get("Weiter"),delegate{DialogResult=DialogResult.Yes;}){Fill=Ui.Mint,TextColor=Ui.Bg};
        Controls.AddRange(new Control[]{text,cancel,accept});
        Place(text,36,77,496,144);Place(cancel,228,248,148,42);Place(accept,388,248,160,42);
        CancelButton=cancel;AcceptButton=cancel;ActiveControl=cancel;
    }
    protected override void OnPaint(PaintEventArgs e){
        base.OnPaint(e);I(e.Graphics,"info",Ui.Blue,22,21,23);
        Txt(e.Graphics,Text,57,9,487,44,21,Ui.Ink,true);
        Box(e.Graphics,20,61,528,174,Ui.Card,10);
    }
}
internal sealed class DeleteDialog : Surface {
    Snapshot entry;
    internal DeleteDialog(Snapshot s) {
        entry=s;Text=Lang.Get("Sicherung löschen");StartPosition=FormStartPosition.CenterParent;
        FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=MinimizeBox=false;
        ClientSize=new Size(P(588),P(347));ShowInTaskbar=false;
        var no=new Btn(Lang.Get("Abbrechen"),delegate{DialogResult=DialogResult.Cancel;});
        var yes=new Btn(Lang.Get("Endgültig löschen"),delegate{DialogResult=DialogResult.Yes;}){Fill=Ui.Red,TextColor=Ui.Bg,Glyph="trash"};
        Controls.AddRange(new Control[]{no,yes});Place(no,214,279,138,43);Place(yes,364,279,200,43);
        CancelButton=no;AcceptButton=no;ActiveControl=no;
    }
    protected override void OnPaint(PaintEventArgs e){
        base.OnPaint(e);var g=e.Graphics;
        I(g,"trash",Ui.Red,24,24,26);Txt(g,Lang.Get("Sicherung endgültig löschen?"),62,17,505,40,23,Ui.Ink,true);
        Box(g,24,72,540,105,Ui.Card,10,true);
        Txt(g,entry.Kind+"   ·   "+entry.Stamp,40,80,503,27,15,Ui.Ink,true);
        Txt(g,Database.Human(entry.Bytes)+"   ·   "+entry.Count.ToString("N0")+Lang.Get(" Dateien"),40,108,503,26,15,Ui.Red,true);
        Txt(g,entry.Name,40,137,503,27,14,Ui.Muted);
        Txt(g,Lang.Get("Dieser Stand kann danach nicht mehr wiederhergestellt werden. Die Dateien werden ohne Papierkorb gelöscht."),24,188,540,49,15,Ui.Ink,false,true);
        Txt(g,Lang.Get("Die aktive Datenbank und die Filtersicherung bleiben erhalten."),24,236,540,28,14,Ui.Muted);
    }
}
internal sealed class MainWindow:Surface {
    readonly Fix fix;readonly Database db;readonly Func<bool> running;
    readonly List<Btn> buttons=new List<Btn>();
    readonly ToolTip help=new ToolTip();
    Btn refresh,filter,backup,clean,manual,open,import,restore,export,delete,verify,go;
    Btn[] tabs;
    Btn german,english;
    bool languageSaved;
    ListBox entries;
    int tab=0,total=-1,ignored=0;
    string[] components=new string[5];
    bool live,backupOK,working,dbFound,ready;
    string backupError="";
    Fix.BackupResult recovery=Fix.BackupResult.Existing;
    string problem="",dbIssue="",vaultIssue="",progress="";
    long size,space;
    Snapshot Selected{get{return entries.SelectedItem as Snapshot;}}
    List<Snapshot> items=new List<Snapshot>();
    System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer();
    static string LogFile=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"LogFix.log");
    internal static void Log(string text){
        try{
            if(File.Exists(LogFile)&&(File.GetAttributes(LogFile)&FileAttributes.ReparsePoint)!=0)return;
            File.AppendAllText(LogFile,DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")+"   "+text.Replace("\r\n"," ")+Environment.NewLine,Encoding.UTF8);
        }catch{}
    }
    Btn Add(string title,Action action,Color fg,Color fill,string icon=null){
        var b=new Btn(Lang.Get(title),delegate{if(!working)try{action();}catch(Exception ex){Error(ex);}}){TextColor=fg,Fill=fill,Glyph=icon,Tag=title};
        buttons.Add(b);Controls.Add(b);return b;
    }
    Btn Normal(string title,Action action){return Add(title,action,Ui.Ink,Ui.Button);}
    internal MainWindow(Fix f,Database database,Func<bool> liveCheck){
        fix=f;db=database;running=liveCheck;
        Text="Razer THX Log Fix  ·  "+ReleaseVersion.Label;StartPosition=FormStartPosition.CenterScreen;
        MinimumSize=SizeFromClientSize(new Size(P(792),P(584)));ClientSize=new Size(P(878),P(628));
        refresh=Add("Aktualisieren",delegate{UpdateView();},Ui.Ink,Ui.Button,"refresh");
        tabs=new[]{Add("Log-Filter",delegate{Navigate(0);},Ui.Mint,Ui.Bg,"filter"),
            Add("Datenbank",delegate{Navigate(1);},Ui.Blue,Ui.Bg,"db"),
            Add("Sicherungen",delegate{Navigate(2);},Ui.Lilac,Ui.Bg,"back"),
            Add("Einstellungen",delegate{Navigate(3);},Ui.Gold,Ui.Bg,"settings")};
        german=Normal("Deutsch",delegate{SetLanguage(false);});
        english=Normal("English",delegate{SetLanguage(true);});
        foreach(var b in tabs)b.Nav=true;
        filter=Normal("Fix entfernen",FilterAction);
        backup=Normal("Sicherung prüfen",delegate{Run(Lang.Get("Filtersicherung"),delegate{fix.Save();return Lang.Get("Alle fünf Originalskripte sind geprüft.");});});
        clean=Add("Bereinigen",Clean,Ui.Bg,Ui.Blue);
        manual=Normal("Separat sichern",Save);
        go=Normal("Sicherungen anzeigen",delegate{Navigate(2);});
        open=Normal("Ordner öffnen",delegate{Archive.Safe(db.Vault);Directory.CreateDirectory(db.Vault);Process.Start(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"explorer.exe"),"\""+db.Vault+"\"");});
        import=Normal("Externe Kopie laden",ImportBackup);
        verify=Normal("Prüfen",CheckBackup);
        restore=Normal("Wiederherstellen",delegate{if(Selected!=null)Restore(Selected.Folder);});
        export=Normal("Auslagern",Export);
        delete=Add("Löschen",DeleteSelected,Ui.Red,Ui.Danger,"trash");
        entries=new ListBox{DrawMode=DrawMode.OwnerDrawFixed,ItemHeight=P(53),BorderStyle=BorderStyle.None,IntegralHeight=false,
            BackColor=Ui.Card,ForeColor=Ui.Ink,SelectionMode=SelectionMode.One,AccessibleName=Lang.Get("Lokale Sicherungen")};
        entries.DrawItem+=PaintItem;entries.SelectedIndexChanged+=delegate{if(ready)LayoutPage();};Controls.Add(entries);
        BindLanguage();
        FormClosing+=delegate(object sender,FormClosingEventArgs e){if(working)e.Cancel=true;};
        ready=true;
        Shown+=delegate{UpdateView();timer.Start();};
        timer.Interval=3500;timer.Tick+=delegate{
            if(!working&&Visible&&WindowState!=FormWindowState.Minimized)try{
                if(tab==3){live=running();Invalidate(R(0,0,W,76));}else if(running()!=live){UpdateView();}else if(tab==1&&dbFound){space=Database.Free(db.LivePath);Invalidate();}
            }catch{}
        };
        FormClosed+=delegate{timer.Dispose();help.Dispose();};
        LayoutPage();
    }
    void BindLanguage(){
        foreach(var b in buttons)b.Text=Lang.Get((string)b.Tag);
        help.SetToolTip(delete,Lang.Get("Löscht nur die ausgewählte lokale Datenbanksicherung nach Bestätigung."));
        help.SetToolTip(import,Lang.Get("Eine separat gespeicherte oder ausgelagerte Datenbank wiederherstellen."));
        entries.AccessibleName=Lang.Get("Lokale Sicherungen");
    }
    void SetLanguage(bool englishSelected){
        if(working)return;
        Lang.Select(englishSelected);
        languageSaved=true;
        BindLanguage();
        LayoutPage();
    }
    protected override void OnResize(EventArgs e){base.OnResize(e);if(ready&&WindowState!=FormWindowState.Minimized)LayoutPage();}
    internal void UpdateView(){
        ready=false;string prior=Selected==null?"":Selected.Folder;
        problem=dbIssue=vaultIssue="";live=true;backupOK=false;total=-1;components=new string[5];
        try{live=running();backupOK=fix.HasBackup();int j=0;total=fix.Inspect(delegate(string name,string state){components[j++]=state;});}
        catch(Exception e){problem=e.Message;}
        backupError="";
        if(total>0 && !backupOK && !live){
            try{
                recovery=fix.Save();
                backupOK=fix.HasBackup();
            }catch(Exception e){
                backupError=e.Message;
                backupOK=false;
            }
            try{live=running();}catch{live=true;}
        }
        help.SetToolTip(backup,backupError);
        dbFound=false;size=space=0;
        try{space=Database.Free(db.LivePath);dbFound=Directory.Exists(db.LivePath);if(dbFound)size=Database.Size(db.LivePath);else dbIssue=Lang.Get("Die App-Datenbank fehlt. Bitte eine Sicherung wiederherstellen.");}
        catch(Exception e){dbFound=false;dbIssue=e.Message;}
        ignored=0;items.Clear();
        try{items=Snapshot.List(db,out ignored);}catch(Exception e){vaultIssue=e.Message;}
        entries.BeginUpdate();entries.Items.Clear();foreach(var slot in items)entries.Items.Add(slot);
        if(items.Count!=0)entries.SelectedIndex=Math.Max(0,items.FindIndex(x=>x.Folder==prior));
        entries.EndUpdate();ready=true;LayoutPage();
    }
    internal void Navigate(int index){
        tab=index;
        if(index==3){languageSaved=false;LayoutPage();}
        else UpdateView();
    }
    void LayoutPage(){
        if(!ready)return;
        int w=W,h=H;
        SuspendLayout();
        foreach(var b in buttons){b.Enabled=!working;b.BackColor=Ui.Bg;}
        Place(refresh,w-177,21,149,38);
        int nx=28;
        for(int j=0;j<tabs.Length;j++){
            var b=tabs[j];b.Active=tab==j;
            int width=j==3?176:j==2?152:138;
            Place(b,nx,78,width,48);nx+=width+12;b.Invalidate();
        }
        german.Visible=english.Visible=tab==3;
        if(tab==3){
            int half=(w-112)/2;
            Place(german,48,244,half,56);Place(english,64+half,244,w-112-half,56);
            foreach(var option in new[]{german,english}){
                bool selected=(option==english)==Lang.IsEnglish;
                option.Fill=selected?Ui.Gold:Ui.Button;
                option.TextColor=selected?Ui.Bg:Ui.Ink;
                option.Glyph=selected?"check":null;
                option.BackColor=Ui.Card;
                option.AccessibleName=selected?Lang.Get(option==english?"Englisch ausgewählt":"Deutsch ausgewählt"):option.Text;
            }
        }
        filter.Visible=backup.Visible=tab==0;
        manual.Visible=clean.Visible=go.Visible=tab==1;
        open.Visible=import.Visible=tab==2;
        bool chosen=tab==2&&Selected!=null;
        restore.Visible=export.Visible=delete.Visible=verify.Visible=chosen;
        entries.Visible=tab==2&&items.Count>0;
        int right=RightX;
        if(tab==0){
            filter.Text=total==0?Lang.Get("Fix aktivieren"):Lang.Get("Fix entfernen");filter.BackColor=Ui.Card;
            filter.Enabled=!working&&!live&&total>=0&&(total==0||backupOK);filter.Fill=total==0?Ui.Mint:Ui.Button;filter.TextColor=total==0?Ui.Bg:Ui.Ink;
            Place(filter,w-216,183,165,41);
            backup.Text=backupOK?Lang.Get("Sicherung prüfen"):total>0?Lang.Get("Erneut versuchen"):Lang.Get("Originale sichern");backup.BackColor=Ui.Card;backup.Enabled=!working&&(backupOK||total>=0&&!live);
            Place(backup,right+20,366,w-right-68,37);
        }
        if(tab==1){
            foreach(var b in new[]{clean,manual,go})b.BackColor=Ui.Card;
            manual.Enabled=!working&&!live&&dbFound;clean.Enabled=manual.Enabled&&total>=0;
            Place(clean,w-224,301,172,40);Place(manual,w-224,383,172,40);Place(go,w-255,465,203,40);
        }
        if(tab==2){
            Place(open,w-184,151,156,38);
            Place(import,w-381,151,187,38);
            Place(entries,42,259,w-84,h-259-198);
            entries.Enabled=!working;
            foreach(var b in new[]{restore,verify,export,delete})b.BackColor=Ui.Card;
            import.Enabled=!working&&!live;restore.Enabled=!working&&!live&&chosen;delete.Enabled=!working&&chosen&&dbFound;
            Place(verify,50,h-126,105,39);Place(restore,166,h-126,169,39);
            Place(export,346,h-126,124,39);Place(delete,w-194,h-126,144,39);
        }
        ResumeLayout();Invalidate(true);
    }
    int RightX{get{return 28+(int)((W-56)*0.562)+8;}}
    void PaintItem(object sender,DrawItemEventArgs e){
        if(e.Index<0||e.Index>=entries.Items.Count)return;
        var item=(Snapshot)entries.Items[e.Index];int width=e.Bounds.Width;var g=e.Graphics;
        bool on=(e.State&DrawItemState.Selected)!=0;int y=(int)Math.Round(e.Bounds.Y/D),w=(int)Math.Round(width/D);
        using(var brush=new SolidBrush(Ui.Card))g.FillRectangle(brush,e.Bounds);
        if(on)Box(g,1,y+1,w-3,50,Ui.C(53,47,78),7);
        I(g,on?"check":"back",on?Ui.Lilac:Ui.Dim,13,y+16,20);
        Txt(g,item.Kind,46,y,w*34/100-48,51,14.5f,Ui.Ink,true);
        Txt(g,item.Stamp,w*34/100,y,200,51,14,Ui.Muted);
        Txt(g,item.Count.ToString("N0"),w-245,y,96,51,14,Ui.Muted,false,false,true);
        Txt(g,Database.Human(item.Bytes),w-132,y,115,51,15,Ui.Ink,true,false,true);
    }
    void Header(Graphics g){
        Box(g,28,19,43,43,Ui.Mint,12);I(g,"audio",Ui.Bg,35,26,29);
        Txt(g,"Razer THX Log Fix",85,15,242,48,25,Ui.Ink,true);
        Box(g,305,27,58,25,Ui.Button,7);Txt(g,ReleaseVersion.Label,319,26,44,26,13,Ui.Muted,true);
        int x=W-360;Box(g,x,24,166,32,live?Ui.DarkGreen:Ui.Button,16);
        Box(g,x+14,36,8,8,live?Ui.Mint:Ui.Dim,4);Txt(g,live?Lang.Get("Audio-App läuft"):Lang.Get("App beendet"),x+31,23,133,33,14,live?Ui.Mint:Ui.Muted,true);
        Rule(g,0,126,W);Rule(g,0,H-48,W);
        string hint=tab==0?(live?Lang.Get("Zum Ändern des Filters THX und 7.1 Surround Sound im Infobereich beenden."):Lang.Get("Der Filter bleibt beim Neustart aktiv. Nach Razer-Updates den Status prüfen.")):
            tab==1?(live?Lang.Get("Für Änderungen THX und 7.1 Surround Sound beenden. Synapse kann geöffnet bleiben."):Lang.Get("THX erst wieder starten, wenn der Vorgang abgeschlossen ist.")):
            live?Lang.Get("Prüfen und Löschen sind möglich. Zum Wiederherstellen die Audio-App beenden."):Lang.Get("Wiederherstellen ersetzt die App-Datenbank. Der aktuelle Stand wird vorher gesichert.");
        if(tab==3)hint=Lang.Get("Für den Sprachwechsel kann THX geöffnet bleiben.");
        if(tab==0&&total>0){
            if(!backupOK)hint=live?Lang.Get("Audio-Apps beenden. Fehlende Originale werden dann automatisch gesichert."):
                Lang.Get("Entfernen gesperrt. „Erneut versuchen“ zeigt den Fehler der Filtersicherung an.");
            else if(!live && recovery==Fix.BackupResult.Imported)hint=Lang.Get("Originale aus der alten Filtersicherung übernommen und geprüft. Der Fix bleibt aktiv.");
            else if(!live && recovery==Fix.BackupResult.Recovered)hint=Lang.Get("Fehlende Originale rekonstruiert und geprüft. Der Fix bleibt aktiv.");
        }
        if(working)hint=progress;
        I(g,"info",working?Ui.Mint:Ui.Dim,29,H-33,18);
        Txt(g,hint,57,H-46,W-80,44,13.5f,working?Ui.Mint:Ui.Muted,true);
    }
    void Overview(Graphics g){
        bool active=total==5;
        Color accent=active?Ui.Mint:total<0?Ui.Red:Ui.Gold;
        Box(g,28,149,W-56,108,Ui.Card,14,true);
        Box(g,50,175,56,56,Ui.Blend(Ui.Card,accent,12),16);
        I(g,active?"shield":"info",accent,62,187,32);
        Txt(g,active?Lang.Get("Fix ist aktiv"):total==0?Lang.Get("Fix nicht installiert"):total<0?Lang.Get("Prüfung erforderlich"):Lang.Get("Fix unvollständig"),124,167,W-350,37,23,accent,true);
        Txt(g,active?Lang.Get("Info-Filter aktiv. Warnungen und Fehler bleiben möglich."):total==0?Lang.Get("Die Originaldateien sind aktiv."):total<0?problem:Lang.Get("Zuerst die Originaldateien wiederherstellen."),124,201,W-349,42,14.5f,Ui.Muted,false,true);
        int right=RightX,leftW=right-44;
        Box(g,28,274,leftW,H-339,Ui.Card,12,true);
        Txt(g,Lang.Get("Komponenten"),49,284,190,41,17,Ui.Ink,true);
        Txt(g,(total<0?"–":total.ToString())+" / 5",right-117,284,77,41,15,accent,true,false,true);
        Rule(g,49,330,leftW-42);
        int rh=(H-405)/5;
        for(int i=0;i<5;i++){
            int y=333+rh*i;bool ok=components[i]==Lang.Get("Aktiv");
            Txt(g,Fix.Parts[i].Name,50,y,leftW-146,rh,15,Ui.Ink);
            Txt(g,ok?Lang.Get("Aktiv"):components[i]??Lang.Get("Ungeprüft"),right-142,y,103,rh,14.5f,ok?Ui.Mint:Ui.Muted,true,false,true);
            if(ok)I(g,"check",Ui.Mint,right-103,y+(rh-16)/2,16);
        }
        int rw=W-28-right;
        Box(g,right,274,rw,148,Ui.Card,12,true);I(g,"back",Ui.Lilac,right+20,293,21);
        Txt(g,Lang.Get("Filtersicherung"),right+52,286,rw-70,34,17,Ui.Ink,true);
        Txt(g,backupOK?Lang.Get("5 von 5 Originalskripten geprüft"):total==0?Lang.Get("Automatisch beim Aktivieren"):total>0?(live?Lang.Get("Automatisch nach App-Ende"):Lang.Get("Sicherung konnte nicht geprüft werden")):Lang.Get("Keine geprüfte Sicherung"),right+20,321,rw-40,34,14,backupOK?Ui.Muted:Ui.Gold);
        Box(g,right,438,rw,H-503,Ui.Blend(Ui.Card,Ui.Blue,5),12);
        Txt(g,Lang.Get("Einmal aktivieren genügt"),right+20,447,rw-34,30,16,Ui.Blue,true);
        Txt(g,Lang.Get("Nur nach Updates oder geleertem Cache den Filter erneut prüfen."),right+20,476,rw-38,Math.Min(62,H-541),14,Ui.Muted,false,true);
    }
    void Metric(Graphics g,int x,int width,string title,string val,string icon,Color c) {
        Box(g,x,148,width,104,Ui.Card,12,true);I(g,icon,c,x+18,166,20);
        Txt(g,title,x+48,159,width-58,33,14,Ui.Muted,true);
        Txt(g,val,x+18,191,width-30,47,25,Ui.Ink,true);
    }
    void DataPage(Graphics g){
        int a=(W-84)/3;
        Metric(g,28,a,Lang.Get("Aktive Datenbank"),dbFound?Database.Human(size):"–","db",Ui.Blue);
        Metric(g,42+a,a,Lang.Get("Sicherungen lokal"),Database.Human(items.Sum(it=>it.Bytes)),"back",Ui.Lilac);
        Metric(g,56+a*2,a,Lang.Get("Frei auf ")+Path.GetPathRoot(db.LivePath),Database.Human(space),"disk",Ui.Mint);
        Box(g,28,270,W-56,H-335,Ui.Card,12,true);
        string[] labels={Lang.Get("Alte Protokolle entfernen"),Lang.Get("Zusätzliche Kopie erstellen"),Lang.Get("Lokale Sicherungen")};
        string[] desc={total<0?Lang.Get("Bereinigung gesperrt. Bitte zuerst den Log-Filter prüfen."):Lang.Get("Das Original wird gesichert. Anschließend Ton und Einstellungen testen."),
            Lang.Get("Eine vollständige Kopie im Ordner deiner Wahl speichern und prüfen."),
            Lang.Get("Erst durch Löschen oder Auslagern einer Sicherung wird Platz auf dem Laufwerk frei.")};
        if(dbIssue!="")desc[0]=dbIssue;
        for(int i=0;i<3;i++){int y=284+i*82;
            if(i!=0)Rule(g,50,y-4,W-100);
            Txt(g,labels[i],51,y,W-322,29,17,Ui.Ink,true);
            Txt(g,desc[i],51,y+29,W-334,41,14.5f,Ui.Muted,false,true);
        }
    }
    void BackupPage(Graphics g){
        Txt(g,Lang.Get("Lokale Sicherungen"),28,141,W-430,38,21,Ui.Ink,true);
        Txt(g,items.Count+(items.Count==1?Lang.Get(" Sicherung"):Lang.Get(" Sicherungen"))+"   ·   "+Database.Human(items.Sum(x=>x.Bytes)),29,177,W-429,25,14,Ui.Muted);
        Box(g,28,213,W-56,H-279,Ui.Card,12,true);
        if(items.Count==0){
            I(g,"back",Ui.Lilac,W/2-18,262,36);
            Txt(g,Lang.Get("Keine lokale Sicherung verfügbar"),52,312,W-104,41,19,Ui.Ink,true);
            Txt(g,vaultIssue!=""?vaultIssue:ignored>0?Lang.Get("Unvollständige Ordner werden ausgeblendet. Bitte den Ordner prüfen."):Lang.Get("Vor der nächsten Bereinigung legt das Tool automatisch eine Sicherung an. Eine externe Kopie kannst du oben laden."),52,356,W-110,73,15,Ui.Muted,false,true);return;
        }
        Txt(g,Lang.Get("Anlass"),88,218,180,35,13,Ui.Dim,true);
        int fw=W-84;
        Txt(g,Lang.Get("Datum und Uhrzeit"),42+fw*34/100,218,158,35,13,Ui.Dim,true);
        Txt(g,Lang.Get("Dateien"),42+fw-245,218,96,35,13,Ui.Dim,true,false,true);
        Txt(g,Lang.Get("Größe"),42+fw-132,218,115,35,13,Ui.Dim,true,false,true);
        Rule(g,49,H-188,W-98);
        Txt(g,Selected==null?Lang.Get("Wähle eine Sicherung aus."):Selected.Name,50,H-180,W-104,25,14,Ui.Lilac,true);
        Txt(g,ignored>0?ignored+Lang.Get(" unvollständige Ordner ausgeblendet."):Lang.Get("Die aktive Datenbank und die Filtersicherung sind vom Löschen ausgenommen."),50,H-157,W-100,25,14,Ui.Muted);
    }
    protected override void OnPaint(PaintEventArgs e){
        base.OnPaint(e);if(!ready)return;
        Header(e.Graphics);if(tab==0)Overview(e.Graphics);if(tab==1)DataPage(e.Graphics);if(tab==2)BackupPage(e.Graphics);if(tab==3)SettingsPage(e.Graphics);
    }

    void SettingsPage(Graphics g){
        Box(g,28,149,W-56,214,Ui.Card,14,true);
        I(g,"settings",Ui.Gold,49,171,24);
        Txt(g,Lang.Get("Programmsprache"),85,160,W-140,43,21,Ui.Ink,true);
        Txt(g,Lang.Get("Die Auswahl wird lokal gespeichert. Ein Neustart ist nicht nötig."),49,201,W-98,29,15,Ui.Muted);
        I(g,languageSaved?"check":"info",languageSaved?Ui.Mint:Ui.Dim,50,321,18);
        Txt(g,Lang.Get(languageSaved?"Sprache gespeichert":"Deine Auswahl gilt für dieses Windows-Benutzerkonto."),79,314,W-134,32,14,languageSaved?Ui.Mint:Ui.Muted,languageSaved);
        Box(g,28,379,W-56,H-445,Ui.Card,14,true);
        Box(g,49,401,42,42,Ui.Mint,12);I(g,"audio",Ui.Bg,56,407,29);
        Txt(g,"Razer THX Log Fix",105,393,W-290,36,19,Ui.Ink,true);
        Txt(g,Lang.Get("Inoffizielles Hilfsprogramm für THX Spatial Audio"),105,425,W-230,25,14,Ui.Muted);
        Txt(g,Lang.Get("MIT-Lizenz"),W-180,395,129,30,14,Ui.Lilac,true,false,true);
        Txt(g,ReleaseVersion.Label,W-198,424,147,25,14,Ui.Muted,false,false,true);
        Rule(g,50,459,W-100);
        Txt(g,Lang.Get("Die Auswahl ändert nur die Sprache des Tools. THX und deine Audioprofile bleiben unverändert."),50,467,W-100,Math.Min(62,H-537),14,Ui.Muted,false,true);
    }
    bool Ask(string name,string prompt){
        using(var dialog=new ConfirmDialog(name,prompt))return dialog.ShowDialog(this)==DialogResult.Yes;
    }
    void Error(Exception e){
        string msg=e is AggregateException?e.GetBaseException().Message:e.Message;Log(msg);
        MessageBox.Show(this,msg,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);
    }
    async void Run(string title,Func<string> job){
        if(working)return;
        working=true;progress=title+" …";LayoutPage();UseWaitCursor=true;Log(title+Lang.Get(" gestartet."));
        db.Progress=delegate(string msg){BeginInvoke((Action)delegate{if(working){progress=msg;Invalidate(R(0,H-48,W,48));}});};
        try{
            var result=await Task.Run(job);Log(result);UseWaitCursor=false;
            MessageBox.Show(this,result,title,MessageBoxButtons.OK,MessageBoxIcon.Information);
        }catch(Exception e){Error(e);}
        finally{working=false;UseWaitCursor=false;UpdateView();}
    }
    void FilterAction(){
        bool on=total==0;string title=on?Lang.Get("Fix aktivieren"):Lang.Get("Fix entfernen");
        if(Ask(title,(on?Lang.Get("Die fünf Skripte sichern und den Filter aktivieren?"):Lang.Get("Die fünf Originalskripte aus der geprüften Sicherung wiederherstellen?"))+Lang.Get("\r\nDie Datenbank bleibt erhalten.")))
            Run(title,delegate{fix.ChangeMode(on);return (on?Lang.Get("Fix aktiviert."):Lang.Get("Fix entfernt."))+Lang.Get(" THX kann wieder gestartet werden.");});
    }
    string Pick(string prompt,bool canCreate=true){
        using(var d=new FolderBrowserDialog()){
            d.Description=prompt;d.ShowNewFolderButton=canCreate;if(d.ShowDialog(this)!=DialogResult.OK)return null;
            return d.SelectedPath;
        }
    }
    void Clean(){
        if(Ask(Lang.Get("Datenbank bereinigen"),Lang.Get("Alle bisherigen Protokolle einschließlich alter Warnungen und Fehler entfernen?\r\n\r\nDas Original wird automatisch auf demselben Laufwerk gesichert. THX bis zur Abschlussmeldung geschlossen lassen.")))Run(Lang.Get("Bereinigung"),delegate{fix.Inspect(delegate{});return db.Clean();});
    }
    void Save(){
        string dest=Pick(Lang.Get("Privaten Zielordner für die zusätzliche Datenbanksicherung auswählen"));
        if(dest!=null&&Ask(Lang.Get("Separat sichern"),Lang.Get("Vollständige Kopie (")+Database.Human(size)+Lang.Get(") anlegen und prüfen?\r\n")+dest))
          Run(Lang.Get("Datenbank sichern"),()=>Lang.Get("Separate Sicherung erstellt und geprüft.\r\n")+db.SaveTo(dest));
    }
    void ImportBackup(){
        string dir=Pick(Lang.Get("Ordner THX-Kopie-… mit THX-SHA256.txt zum Wiederherstellen wählen"),false);
        if(dir==null)return;
        if(Path.GetFileName(dir)=="Daten")dir=Path.GetDirectoryName(dir);
        if(!File.Exists(Path.Combine(dir,"THX-SHA256.txt")))throw new IOException(Lang.Get("Keine THX-Sicherung ausgewählt."));
        Restore(dir);
    }
    void Restore(string slot){
        if(Ask(Lang.Get("Datenbank wiederherstellen"),slot+Lang.Get("\r\n\r\nDie gesamte App-Datenbank einschließlich ihrer Anmeldedaten durch den gewählten Stand ersetzen? Der bisherige Stand wird separat gesichert.\r\n\r\n")+
            (db.LocalAuto(slot)?Lang.Get("Die gewählte Sicherung wird wieder zur aktiven Datenbank."):Lang.Get("Die separate Kopie bleibt erhalten."))))
            Run(Lang.Get("Wiederherstellung"),()=>db.Restore(slot));
    }
    void Export(){
        var choice=Selected;if(choice==null)return;
        string folder=Pick(Lang.Get("Privaten Ordner auf einem anderen lokalen Laufwerk wählen"));
        if(folder!=null&&Ask(Lang.Get("Sicherung auslagern"),choice.Title+"\r\n"+choice.Name+Lang.Get("\r\n\r\nNach ")+folder+Lang.Get(" verschieben? Die lokale Sicherung wird nach erfolgreicher Prüfung der Zielkopie entfernt.")))
            Run(Lang.Get("Auslagerung"),()=>db.Export(choice.Folder,folder));
    }
    void CheckBackup(){
        var choice=Selected;if(choice==null)return;
        Run(Lang.Get("Sicherung prüfen"),delegate{Archive.Verify(choice.Folder,db.Progress);return choice.Title+Lang.Get("\r\nAlle ")+choice.Count.ToString("N0")+Lang.Get(" Dateien sind geprüft.");});
    }
    void DeleteSelected(){
        var choice=Selected;if(choice==null||!dbFound)return;
        using(var dialog=new DeleteDialog(choice)){
            if(dialog.ShowDialog(this)==DialogResult.Yes){
                Log(Lang.Get("Löschung bestätigt: ")+choice.Name);
                Run(Lang.Get("Sicherung löschen"),()=>choice.Remove(db));
            }
        }
    }
    [STAThread] static int Main(string[] args){
        using(var mutex=new Mutex(false,@"Local\THX_LogFix_v001")){
            bool locked=false;
            try{
                Lang.Init();
                if(args.Length==1&&args[0]=="/check"){
                    var inspector=Fix.Current();var data=Database.Current();
                    var count=inspector.Inspect(delegate{});string backupStatus=inspector.HasBackup()?"5/5":Lang.Get("fehlt oder ungeprüft");int miss;
                    var snaps=Snapshot.List(data,out miss);
                    Log("Filter "+count+Lang.Get("/5, Originalsicherung ")+backupStatus+Lang.Get(", Datenbank ")+(Directory.Exists(data.LivePath)?Database.Human(Database.Size(data.LivePath)):Lang.Get("fehlt"))+
                        Lang.Get(", lokale Sicherungen ")+snaps.Count+" ("+Database.Human(snaps.Sum(x=>x.Bytes))+Lang.Get("), übersprungen ")+miss+".");return 0;
                }
                if(args.Length>0)return 3;
                try{locked=mutex.WaitOne(0);}catch(AbandonedMutexException){locked=true;}
                if(!locked){MessageBox.Show(Lang.Get("Bitte die bereits geöffnete Version von THX Log Fix zuerst schließen."));return 2;}
                Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainWindow(Fix.Current(),Database.Current(),Fix.Live));return 0;
            }catch(Exception e){Log(e.Message);if(args.Length==0)MessageBox.Show(e.Message);return 1;}
            finally{if(locked)mutex.ReleaseMutex();}
        }
    }
}
