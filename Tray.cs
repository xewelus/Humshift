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
                    g.SmoothingMode=SmoothingMode.AntiAlias;
                    float d=size*.48f,x=size-d,y=size-d;
                    using(var dark=new SolidBrush(Color.FromArgb(245,10,20,28)))g.FillEllipse(dark,x,y,d,d);
                    using(var white=new SolidBrush(Color.White)){
                        g.FillRectangle(white,x+d*.27f,y+d*.23f,Math.Max(1f,d*.14f),d*.54f);
                        g.FillRectangle(white,x+d*.59f,y+d*.23f,Math.Max(1f,d*.14f),d*.54f);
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
            using(var bitmap=(size==16?playing16:playing32).ToBitmap())bitmap.Save(System.IO.Path.Combine(folder,"playing-"+size+".png"));
            using(var bitmap=(size==16?paused16:paused32).ToBitmap())bitmap.Save(System.IO.Path.Combine(folder,"paused-"+size+".png"));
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
