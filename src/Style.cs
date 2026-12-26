using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Collections.Generic;

internal static class Ui {
    internal static Color C(int r,int g,int b){return Color.FromArgb(r,g,b);}
    internal static readonly Color Bg=C(18,21,27), Card=C(28,33,42), Edge=C(46,54,67), Ink=C(237,242,250), Muted=C(173,187,207),
        Dim=C(144,160,182),Mint=C(106,230,189), Blue=C(121,188,255), Lilac=C(191,169,255), Red=C(255,144,151),Gold=C(242,198,122),
        Button=C(44,53,67),DarkGreen=C(24,56,52),Danger=C(70,37,48);
    internal static Color Blend(Color a,Color b,int pct){
        return C((a.R*(100-pct)+b.R*pct)/100,(a.G*(100-pct)+b.G*pct)/100,(a.B*(100-pct)+b.B*pct)/100);
    }
    static Dictionary<string,Font> fonts=new Dictionary<string,Font>();
    internal static Font FontAt(float px,bool bold=false){
        string k=px.ToString()+bold.ToString();Font f;
        if(!fonts.TryGetValue(k,out f))fonts[k]=f=new Font(bold?"Segoe UI Semibold":"Segoe UI",px,FontStyle.Regular,GraphicsUnit.Pixel);
        return f;
    }
    internal static GraphicsPath Round(RectangleF r,float rad){
        float d=Math.Min(Math.Min(r.Width,r.Height),rad*2);
        var p=new GraphicsPath();
        p.AddArc(r.Left,r.Top,d,d,180,90);p.AddArc(r.Right-d,r.Top,d,d,270,90);p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);p.AddArc(r.Left,r.Bottom-d,d,d,90,90);p.CloseFigure();return p;
    }
    internal static void Box(Graphics g,RectangleF r,Color fill,float radius,Color stroke){
        g.SmoothingMode=SmoothingMode.AntiAlias;
        using(var path=Round(r,radius))using(var b=new SolidBrush(fill)){
            g.FillPath(b,path);if(stroke!=Color.Empty)using(var pen=new Pen(stroke))g.DrawPath(pen,path);
        }
    }
    internal static void IconAt(Graphics g,string icon,Color color,float x,float y,float size){
        var state=g.Save();
        g.SmoothingMode=SmoothingMode.AntiAlias;g.TranslateTransform(x,y);g.ScaleTransform(size/24f,size/24f);
        using(var p=new Pen(color,1.8f)){
            p.StartCap=p.EndCap=LineCap.Round;p.LineJoin=LineJoin.Round;
            if(icon=="settings"){
                g.DrawEllipse(p,8.5f,8.5f,7,7);
                var pts=new PointF[32];
                for(int i=0;i<32;i++){
                    double a=(i-.5)*Math.PI/16;float r=(i%4<2)?10.5f:8f;
                    pts[i]=new PointF(12+r*(float)Math.Cos(a),12+r*(float)Math.Sin(a));
                }
                g.DrawPolygon(p,pts);
            }
            if(icon=="audio"){p.Width=2.3f;int[] bars={4,10,16,7,12};for(int i=0;i<5;i++)g.DrawLine(p,4+i*4,12-bars[i]/2f,4+i*4,12+bars[i]/2f);}
            if(icon=="refresh"){g.DrawArc(p,4,4,16,16,-47,292);g.DrawLines(p,new[]{new Point(19,3),new Point(19,8),new Point(14,8)});}
            if(icon=="filter"){for(int i=0;i<3;i++){int a=6+i*6,b=i==1?15:9;g.DrawLine(p,3,a,b-2,a);g.DrawEllipse(p,b-2,a-2,4,4);g.DrawLine(p,b+2,a,21,a);}}
            if(icon=="db"){g.DrawEllipse(p,4,3,16,6);g.DrawLine(p,4,6,4,18);g.DrawLine(p,20,6,20,18);g.DrawArc(p,4,9,16,6,0,180);g.DrawArc(p,4,15,16,6,0,180);}
            if(icon=="back"){g.DrawRectangle(p,3,4,18,4);g.DrawLines(p,new[]{new Point(5,8),new Point(5,20),new Point(19,20),new Point(19,8)});g.DrawLine(p,10,12,14,12);}
            if(icon=="check"||icon=="shield"){
                if(icon=="shield")g.DrawLines(p,new[]{new Point(12,2),new Point(20,5),new Point(20,12),new Point(18,17),new Point(12,22),new Point(6,17),new Point(4,12),new Point(4,5),new Point(12,2)});
                else g.DrawEllipse(p,2,2,20,20);
                g.DrawLines(p,new[]{new Point(8,12),new Point(11,15),new Point(16,9)});
            }
            if(icon=="info"){g.DrawEllipse(p,2,2,20,20);g.DrawLine(p,12,11,12,16);g.DrawLine(p,12,7,12,7.3f);}
            if(icon=="disk"){g.DrawLines(p,new[]{new Point(3,13),new Point(6,5),new Point(18,5),new Point(21,13)});g.DrawRectangle(p,3,13,18,6);g.DrawLine(p,16,16,17,16);}
            if(icon=="trash"){g.DrawLine(p,3,6,21,6);g.DrawLine(p,9,3,15,3);g.DrawLines(p,new[]{new Point(5,6),new Point(6,21),new Point(18,21),new Point(19,6)});g.DrawLine(p,10,10,10,17);g.DrawLine(p,14,10,14,17);}
        }g.Restore(state);
    }
    [DllImport("user32.dll")]static extern bool DestroyIcon(IntPtr h);
    internal static Icon Logo(){
        using(var b=new Bitmap(48,48)){
            using(var g=Graphics.FromImage(b)){Box(g,new RectangleF(0,0,47,47),Mint,12,Color.Empty);IconAt(g,"audio",Bg,4,4,40);}
            var h=b.GetHicon();try{using(var a=Icon.FromHandle(h))return (Icon)a.Clone();}finally{DestroyIcon(h);}
        }
    }
    [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr hwnd,int attr,ref int val,int len);
    internal static void Dark(Form f){try{int one=1;DwmSetWindowAttribute(f.Handle,20,ref one,4);}catch{}}
}
internal sealed class Btn : Button {
    internal Color Fill=Ui.Button,TextColor=Ui.Ink;
    internal string Glyph;
    internal float ScalePx=1;
    internal bool Nav,Active;
    bool hover,pressed;
    internal Btn(string label,Action action){
        Text=label;FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;UseVisualStyleBackColor=false;
        BackColor=Ui.Bg;Cursor=Cursors.Hand;DoubleBuffered=true;TabStop=true;Click+=delegate{action();};
    }
    protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hover=true;Invalidate();}
    protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=pressed=false;Invalidate();}
    protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);pressed=true;Invalidate();}
    protected override void OnMouseUp(MouseEventArgs e){base.OnMouseUp(e);pressed=false;Invalidate();}
    protected override void OnPaint(PaintEventArgs e){
        var g=e.Graphics;var d=ScalePx;g.Clear(BackColor);
        Color fg=Enabled?TextColor:Ui.Dim,fill=Enabled?Fill:Ui.Blend(Ui.Button,BackColor,48);
        if(Enabled&&hover)fill=Ui.Blend(fill,pressed?Color.Black:Color.White,pressed?12:7);
        if(Nav){
            fg=Active?TextColor:hover?Ui.Ink:Ui.Muted;
            if(Active)using(var br=new SolidBrush(fg))g.FillRectangle(br,0,Height-3*d,Width,3*d);
        } else Ui.Box(g,new RectangleF(1,1,Width-2,Height-2),fill,8*d,Focused&&ShowFocusCues?Ui.Ink:Color.Empty);
        var font=Ui.FontAt((Nav?15:14)*d,true);
        int delta=0;
        if(!String.IsNullOrEmpty(Glyph)){
            int tw=TextRenderer.MeasureText(g,Text,font,Size.Empty,TextFormatFlags.NoPadding).Width;
            delta=(int)(14*d);
            Ui.IconAt(g,Glyph,fg,(Width-tw)/2f-delta,(Height-19*d)/2,19*d);
        }
        TextRenderer.DrawText(g,Text,font,new Rectangle(delta*2,0,Width-delta*2,Height),fg,TextFormatFlags.VerticalCenter|TextFormatFlags.HorizontalCenter|TextFormatFlags.NoPadding|TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis);
        if(Nav&&Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(g,new Rectangle(2,2,Width-4,Height-6),fg,BackColor);
    }
}
internal class Surface : Form {
    internal float D=1;
    internal int P(float x){return (int)Math.Round(x*D);}
    internal int W{get{return (int)Math.Round(ClientSize.Width/D);}}
    internal int H{get{return (int)Math.Round(ClientSize.Height/D);}}
    internal Rectangle R(float x,float y,float w,float h){return new Rectangle(P(x),P(y),P(w),P(h));}
    internal void Txt(Graphics g,string t,float x,float y,float w,float h,float px,Color c,bool bold=false,bool wrap=false,bool right=false){
        TextFormatFlags flags=TextFormatFlags.NoPadding|TextFormatFlags.NoPrefix|TextFormatFlags.EndEllipsis|TextFormatFlags.VerticalCenter;
        flags|=wrap?TextFormatFlags.WordBreak:TextFormatFlags.SingleLine;
        if(right)flags|=TextFormatFlags.Right;
        TextRenderer.DrawText(g,t,Ui.FontAt(px*D,bold),R(x,y,w,h),c,flags);
    }
    internal void I(Graphics g,string icon,Color c,int x,int y,int size){Ui.IconAt(g,icon,c,P(x),P(y),P(size));}
    internal void Box(Graphics g,int x,int y,int w,int h,Color c,int rad=12,bool border=false){
        Ui.Box(g,R(x,y,w,h),c,P(rad),border?Ui.Edge:Color.Empty);
    }
    internal void Rule(Graphics g,int x,int y,int w){using(var p=new Pen(Ui.Edge))g.DrawLine(p,P(x),P(y),P(x+w),P(y));}
    internal void Place(Control b,int x,int y,int w,int h){
        b.Bounds=R(x,y,w,h);if(b is Btn)((Btn)b).ScalePx=D;
    }
    internal Surface(){
        AutoScaleMode=AutoScaleMode.None;DoubleBuffered=true;ResizeRedraw=true;BackColor=Ui.Bg;ForeColor=Ui.Ink;Icon=Ui.Logo();
        using(var g=CreateGraphics())D=g.DpiX/96f;
        Ui.Dark(this);
    }
}
