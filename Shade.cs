using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;

class Shade : Form {
 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h,int id,uint mods,uint key);
 [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h,int id);
 Point origin;
 Rectangle initial;
 int drag=-1;
 bool hot;
 NotifyIcon tray;
 ToolStripMenuItem toggle;
 [STAThread] static void Main(string[] args){
  SetProcessDPIAware();
  Application.EnableVisualStyles();
  using(var s=new Shade()){
   if(args.Length>0 && args[0]=="--test"){
    s.Bounds=new Rectangle(100,100,320,180);
    for(int i=0;i<9;i++){
     int x=i%3,y=i/3;
     int mode=s.Hit(new Point(x*159,y*89));
     var b=ResizeBox(s.Bounds,mode,10,15);
     if(b.Width!=320+(x-1)*10 || b.Height!=180+(y-1)*15 || b.Left!=(x==0||i==4?110:100)) throw new Exception();
    }
    return;
   }
   Application.Run(s);
  }
 }
 Shade(){
  Text="屏遮";
  FormBorderStyle=FormBorderStyle.None;
  StartPosition=FormStartPosition.Manual;
  MinimumSize=new Size(24,24);
  TopMost=true;
  BackColor=Color.Black;
  DoubleBuffered=true;
  CenterMask();
  var menu=new ContextMenuStrip();
  menu.Font=new Font("Microsoft YaHei UI",10);
  toggle=new ToolStripMenuItem("隐藏遮挡");
  toggle.Click+=delegate{Toggle();};
  menu.Items.Add(toggle);
  menu.Items.Add("恢复默认大小并居中",null,delegate{CenterMask();Show();Activate();});
  menu.Items.Add("选择颜色…",null,delegate{
   using(var d=new ColorDialog{Color=BackColor,FullOpen=true})
    if(d.ShowDialog(this)==DialogResult.OK)BackColor=d.Color;
  });
  var alpha=new ToolStripMenuItem("不透明度");
  foreach(int n in new int[]{100,90,75,50,25}){
   int value=n;
   alpha.DropDownItems.Add(n+"%",null,delegate{Opacity=value/100.0;});
  }
  menu.Items.Add(alpha);
  menu.Items.Add(new ToolStripSeparator());
  menu.Items.Add("退出屏遮    Alt+F4",null,delegate{Close();});
  menu.Opening+=delegate{toggle.Text=Visible?"隐藏遮挡":"显示遮挡";};
  ContextMenuStrip=menu;
  tray=new NotifyIcon{Icon=SystemIcons.Application,Text="屏遮 · 双击显示或隐藏",ContextMenuStrip=menu};
  tray.DoubleClick+=delegate{Toggle();};
 }
 void CenterMask(){
  var a=Screen.FromPoint(Cursor.Position).WorkingArea;
  int w=Math.Min(480,a.Width/2),h=Math.Min(220,a.Height/3);
  Bounds=new Rectangle(a.Left+(a.Width-w)/2,a.Top+(a.Height-h)/2,w,h);
 }
 protected override void OnShown(EventArgs e){
  base.OnShown(e);
  tray.Visible=true;
  hot=RegisterHotKey(Handle,1,0x4003,(uint)Keys.H);
  if(hot)toggle.ShortcutKeyDisplayString="Ctrl+Alt+H";
  tray.ShowBalloonTip(3500,"屏遮","拖动中间移动，拖动边角缩放，右键打开菜单。"+(hot?"Ctrl+Alt+H 显示或隐藏。":"快捷键不可用，双击托盘图标显示或隐藏。"),ToolTipIcon.Info);
 }
 protected override void Dispose(bool disposing){
  if(disposing){
   if(hot && IsHandleCreated)UnregisterHotKey(Handle,1);
   if(tray!=null)tray.Dispose();
  }
  base.Dispose(disposing);
 }
 void Toggle(){if(Visible)Hide();else{Show();Activate();}}
 protected override void WndProc(ref Message m){
  if(m.Msg==0x312 && m.WParam.ToInt32()==1){Toggle();return;}
  base.WndProc(ref m);
 }
 int Hit(Point p){
  return (p.X<7?1:p.X>=Width-7?2:0)|(p.Y<7?4:p.Y>=Height-7?8:0);
 }
 protected override void OnMouseDown(MouseEventArgs e){
  base.OnMouseDown(e);
  if(e.Button!=MouseButtons.Left)return;
  initial=Bounds;origin=Cursor.Position;drag=Hit(e.Location);Capture=true;
 }
 protected override void OnMouseUp(MouseEventArgs e){
  base.OnMouseUp(e);drag=-1;Capture=false;
 }
 protected override void OnMouseCaptureChanged(EventArgs e){
  base.OnMouseCaptureChanged(e);if(!Capture)drag=-1;
 }
 static Rectangle ResizeBox(Rectangle a,int m,int x,int y){
  if(m==0){a.Offset(x,y);return a;}
  return Rectangle.FromLTRB((m&1)!=0?Math.Min(a.Right-24,a.Left+x):a.Left,
   (m&4)!=0?Math.Min(a.Bottom-24,a.Top+y):a.Top,
   (m&2)!=0?Math.Max(a.Left+24,a.Right+x):a.Right,
   (m&8)!=0?Math.Max(a.Top+24,a.Bottom+y):a.Bottom);
 }
 protected override void OnMouseMove(MouseEventArgs e){
  base.OnMouseMove(e);
  if(drag>=0){
   var p=Cursor.Position;
   Bounds=ResizeBox(initial,drag,p.X-origin.X,p.Y-origin.Y);return;
  }
  int m=Hit(e.Location);
  Cursor=m==0?Cursors.SizeAll:m<=2?Cursors.SizeWE:m==4||m==8?Cursors.SizeNS:m==5||m==10?Cursors.SizeNWSE:Cursors.SizeNESW;
 }
}

