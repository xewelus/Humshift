using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

sealed class PlaybackCommand:NativeWindow,IDisposable {
    const string Name="Humshift.Playback.Command.0.13";
    static readonly IntPtr MessageOnly=new IntPtr(-3);
    static readonly int Message=RegisterWindowMessage(Name);
    readonly App app;
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int RegisterWindowMessage(string name);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern IntPtr FindWindowEx(IntPtr parent,IntPtr after,string className,string title);
    [DllImport("user32.dll",SetLastError=true)] static extern IntPtr SendMessageTimeout(IntPtr window,int msg,IntPtr wparam,IntPtr lparam,uint flags,uint timeout,out IntPtr result);
    internal PlaybackCommand(App app):this(app,Name){}
    internal PlaybackCommand(App app,string name){
        this.app=app;
        CreateHandle(new CreateParams{Caption=name,Parent=MessageOnly});
    }
    protected override void WndProc(ref Message m){
        if(m.Msg==Message){m.Result=(IntPtr)app.Command(m.WParam.ToInt32());return;}
        base.WndProc(ref m);
    }
    internal static int Send(int operation){return Send(operation,Name);}
    internal static int Send(int operation,string name){
        IntPtr window=FindWindowEx(MessageOnly,IntPtr.Zero,null,name);
        if(window==IntPtr.Zero)return 1;
        IntPtr result;
        if(SendMessageTimeout(window,Message,(IntPtr)operation,IntPtr.Zero,2,2000,out result)==IntPtr.Zero)return 3;
        int answer=result.ToInt32();
        if(operation==1 && answer==10)return 0;
        if(operation==2 && answer==11)return 0;
        if(operation==2 && answer==12)return 4;
        return 3;
    }
    public void Dispose(){DestroyHandle();}
}
