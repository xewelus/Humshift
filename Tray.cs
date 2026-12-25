using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

partial class App {
    NotifyIcon tray;
    ContextMenuStrip trayMenu;
    ToolStripMenuItem showItem,exitItem;
    Icon playingIcon,pausedIcon;
    Icon playing16,paused16,playing32,paused32;
    bool trayDisposed;
    public bool TrayDisposed {get{return trayDisposed;}}
    bool testHidden;
    string trayText;
    [DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr handle);

    static Icon MakeTrayIcon(Icon source,int size,bool paused){
        using(var image=new Bitmap(size,size)){
            using(var g=Graphics.FromImage(image)){
                g.Clear(Color.Transparent);
                g.DrawIcon(source,new Rectangle(0,0,size,size));
                if(paused){
                    int scale=size/16;
                    g.SmoothingMode=SmoothingMode.AntiAlias;
                    using(var dark=new SolidBrush(Color.FromArgb(10,25,42))){
                        g.FillEllipse(dark,5.25f*scale,5.25f*scale,10.25f*scale,10.25f*scale);
                    }
                    using(var mint=new Pen(Color.FromArgb(125,230,200),scale)){
                        g.DrawEllipse(mint,5.25f*scale,5.25f*scale,10.25f*scale,10.25f*scale);
                    }
                    g.SmoothingMode=SmoothingMode.None;
                    using(var white=new SolidBrush(Color.White)){
                        g.FillRectangle(white,8*scale,8*scale,2*scale,5*scale);
                        g.FillRectangle(white,11*scale,8*scale,2*scale,5*scale);
                    }
                }
            }
            IntPtr handle=image.GetHicon();
            try{using(var icon=Icon.FromHandle(handle))return (Icon)icon.Clone();}
            finally{DestroyIcon(handle);}
        }
    }
    void SetupTray(){
        playing16=MakeTrayIcon(Icon,16,false);paused16=MakeTrayIcon(Icon,16,true);
        playing32=MakeTrayIcon(Icon,32,false);paused32=MakeTrayIcon(Icon,32,true);
        bool large=SystemInformation.SmallIconSize.Width>16;
        playingIcon=large?playing32:playing16;pausedIcon=large?paused32:paused16;
        showItem=new ToolStripMenuItem();exitItem=new ToolStripMenuItem();
        showItem.Click+=delegate{RestoreWindow();};exitItem.Click+=delegate{Close();};
        trayMenu=new ContextMenuStrip();trayMenu.Items.Add(showItem);trayMenu.Items.Add(exitItem);
        if(!testing){
            tray=new NotifyIcon{ContextMenuStrip=trayMenu,Icon=pausedIcon,Visible=true};
            tray.MouseClick+=delegate(object sender,MouseEventArgs args){TrayClick(args.Button);};
            Resize+=delegate{if(WindowState==FormWindowState.Minimized)MinimizeWindow();};
        }
        SyncTray();
    }
    void TrayClick(MouseButtons button){if(button==MouseButtons.Left)ToggleTransport();}
    void MinimizeWindow(){if(testing)testHidden=true;else Hide();}
    void RestoreWindow(){
        if(testing){testHidden=false;return;}
        Show();WindowState=FormWindowState.Normal;ShowInTaskbar=true;Activate();
    }
    void SyncTray(){
        if(showItem==null||trayDisposed)return;
        showItem.Text=T("Показать окно");exitItem.Text=T("Выход");
        trayText="Humshift — "+(failure!=null?T(failure):T(e.Playing?"Пауза":"Продолжить"));
        if(tray!=null){
            tray.Icon=e.Playing?playingIcon:pausedIcon;
            tray.Text=trayText.Length>63?trayText.Substring(0,63):trayText;
        }
    }
    void NotifyFailure(){
        if(tray!=null&&!Visible){
            tray.BalloonTipTitle="Humshift";tray.BalloonTipText=T(failure);
            tray.ShowBalloonTip(5000);
        }
    }
    protected override void Dispose(bool disposing){
        if(disposing&&!trayDisposed){
            trayDisposed=true;
            if(tray!=null){tray.Visible=false;tray.Dispose();}
            if(trayMenu!=null)trayMenu.Dispose();
            if(playing16!=null)playing16.Dispose();if(paused16!=null)paused16.Dispose();
            if(playing32!=null)playing32.Dispose();if(paused32!=null)paused32.Dispose();
        }
        base.Dispose(disposing);
    }
    public void CheckTray(string folder){
        if(!testing)throw new InvalidOperationException();
        if(tray!=null||playingIcon==null||pausedIcon==null)throw new Exception("Tray test setup");
        for(int size=16;size<=32;size*=2){
            using(var playing=(size==16?playing16:playing32).ToBitmap()){
            playing.Save(System.IO.Path.Combine(folder,"playing-"+size+".png"));
            using(var bitmap=(size==16?paused16:paused32).ToBitmap()){
                int scale=size/16;
                for(int y=0;y<size;y++)for(int x=0;x<size;x++){
                    Color pixel=bitmap.GetPixel(x,y);
                    int px=x/scale,py=y/scale;
                    bool bar=py>=8&&py<13&&((px>=8&&px<10)||(px>=11&&px<13));
                    if(bar&&pixel.ToArgb()!=Color.White.ToArgb())throw new Exception("Pause bar pixels");
                    if((px<4||py<4)&&pixel.ToArgb()!=playing.GetPixel(x,y).ToArgb())throw new Exception("Pause background pixels");
                }
                if(bitmap.GetPixel(10*scale,10*scale).ToArgb()!=Color.FromArgb(10,25,42).ToArgb())throw new Exception("Pause badge color");
                bitmap.Save(System.IO.Path.Combine(folder,"paused-"+size+".png"));
            }
            }
        }
        TrayClick(MouseButtons.Right);if(e.Playing)throw new Exception("Right click changed transport");
        TrayClick(MouseButtons.Left);if(!e.Playing||!change.Enabled)throw new Exception("Left click did not play");
        MinimizeWindow();if(!testHidden||!e.Playing)throw new Exception("Minimize changed transport");
        RestoreWindow();if(testHidden||!e.Playing)throw new Exception("Restore changed transport");
        ToggleTransport();if(e.Playing||change.Enabled)throw new Exception("Shared transport did not pause");
        for(int i=0;i<5;i++){
            language.SelectedIndex=i;
            if(showItem.Text!=T("Показать окно")||exitItem.Text!=T("Выход"))throw new Exception("Tray translation");
            failure="Проверь устройство вывода";Transport();
            if(!trayText.Contains(T(failure)))throw new Exception("Tray error translation");
        }
        failure=null;Transport();
    }
}
