using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading;
using System.Reflection;

[assembly: AssemblyVersion("0.13.0.0")]
[assembly: AssemblyFileVersion("0.13.0.0")]

class Output {
    [StructLayout(LayoutKind.Sequential, Pack=2)]
    struct Format {public ushort tag,channels; public int rate,bytes; public ushort align,bits,extra;}
    [StructLayout(LayoutKind.Sequential)]
    struct Header {public IntPtr data; public int size,recorded; public IntPtr user; public int flags,loops; public IntPtr next,reserved;}
    [DllImport("winmm.dll")] static extern int waveOutOpen(out IntPtr h,int device,ref Format f,IntPtr cb,IntPtr user,int flags);
    [DllImport("winmm.dll")] static extern int waveOutPrepareHeader(IntPtr h,IntPtr p,int size);
    [DllImport("winmm.dll")] static extern int waveOutWrite(IntPtr h,IntPtr p,int size);
    [DllImport("winmm.dll")] static extern int waveOutReset(IntPtr h);
    [DllImport("winmm.dll")] static extern int waveOutUnprepareHeader(IntPtr h,IntPtr p,int size);
    [DllImport("winmm.dll")] static extern int waveOutClose(IntPtr h);
    public volatile bool Stop;
    public volatile string Error;
    public void Run(Engine engine){
        IntPtr h;
        var fmt=new Format{tag=1,channels=2,rate=Engine.Hz,bytes=Engine.Hz*4,align=4,bits=16};
        if(waveOutOpen(out h,-1,ref fmt,IntPtr.Zero,IntPtr.Zero,0)!=0){Error="Проверь устройство вывода";return;}
        var data=new short[2048];
        int size=Marshal.SizeOf(typeof(Header)), offset=(int)Marshal.OffsetOf(typeof(Header),"flags");
        var blocks=new IntPtr[6];
        int prepared=0;
        try{
            for(int i=0;i<blocks.Length;i++){
                var p=blocks[i]=Marshal.AllocHGlobal(size+data.Length*2);
                Marshal.StructureToPtr(new Header{data=p+size,size=data.Length*2},p,false);
                if(waveOutPrepareHeader(h,p,size)!=0){Error="Ошибка подготовки звука";return;}
                prepared++;
            }
            int current=0;
            while(!Stop){
                var p=blocks[current];
                if((Marshal.ReadInt32(p,offset)&16)!=0){Thread.Sleep(4);continue;}
                engine.Render(data);
                Marshal.Copy(data,0,p+size,data.Length);
                if(waveOutWrite(h,p,size)!=0){Error="Вывод звука прерван";return;}
                current=(current+1)%blocks.Length;
            }
        }finally{
            waveOutReset(h);
            for(int i=0;i<blocks.Length;i++)
                if(blocks[i]!=IntPtr.Zero&&(i>=prepared||waveOutUnprepareHeader(h,blocks[i],size)==0))Marshal.FreeHGlobal(blocks[i]);
            waveOutClose(h);
        }
    }
}

partial class App:Form {
    bool startHidden;
    internal void StartHidden(){startHidden=true;}
    protected override void SetVisibleCore(bool value){
        if(startHidden && value){startHidden=false; value=false;}
        base.SetVisibleCore(value);
    }
    internal int Command(int operation){
        if(operation==1){ToggleTransport();return 10;}
        if(operation==2)return e.Playing?11:12;
        return 0;
    }
    Engine e=new Engine(Environment.TickCount);
    Output output;
    Thread worker;
    bool testing;
    string path,likesPath;
    public TrackBar[] sliders=new TrackBar[6];
    public ComboBox spaces=new ComboBox();
    public Button play,change;
    CheckBox orbit=new CheckBox();
    public TrackBar floor=new TrackBar{Maximum=100,TickStyle=TickStyle.None},movement=new TrackBar{Maximum=100,TickStyle=TickStyle.None};
    Label info;
    Color mint=Color.FromArgb(141,236,202);
    Label Caption(string text,int x,int y,int w,int h,float font){
        var label=new Label{Text=text,Left=x,Top=y,Width=w,Height=h,Font=new Font("Segoe UI",font),ForeColor=ForeColor};
        if(words.ContainsKey(text))label.Tag=text;
        Controls.Add(label);return label;
    }
    Button ActionButton(string text,int x,Color color){
        var b=new ClearButton{Text=text,Left=x,Top=560,Width=235,Height=50,BackColor=color,ForeColor=Color.FromArgb(16,30,37),FlatStyle=FlatStyle.Flat};
        b.FlatAppearance.BorderSize=0;Controls.Add(b);return b;
    }
    public App(bool test,string folder=null){
        testing=test;
        Text="Humshift";Font=new Font("Segoe UI",11);BackColor=Color.FromArgb(19,30,39);
        ForeColor=Color.WhiteSmoke;ClientSize=new Size(910,630);FormBorderStyle=FormBorderStyle.FixedSingle;
        Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
        Caption("Humshift",28,16,260,52,25).ForeColor=mint;
        language.SetBounds(341,30,177,32);
        language.Items.AddRange(new object[]{"Русский","English","简体中文","हिन्दी","Español"});
        language.SelectedIndex=0;Controls.Add(language);
        orbit.Text="Вокруг головы · 5D";
        orbit.SetBounds(32,515,235,32);
        orbit.Checked=true;
        orbit.CheckedChanged+=delegate{e.Orbit=orbit.Checked;};
        Controls.Add(orbit);
        Caption("Минимум фона",30,434,160,29,11);
        var amount=Caption("",470,434,60,30,11);amount.ForeColor=mint;
        floor.SetBounds(190,434,270,38);Controls.Add(floor);
        floor.ValueChanged+=delegate{e.Floor=floor.Value;amount.Text=floor.Value+"%";};
        floor.Value=e.Floor;
        Caption("Движение",30,475,160,29,11);
        var motionAmount=Caption("",470,475,60,30,11);motionAmount.ForeColor=mint;
        movement.SetBounds(190,475,270,38);Controls.Add(movement);
        movement.ValueChanged+=delegate{e.Movement=movement.Value;motionAmount.Text=movement.Value+"%";};
        movement.Value=e.Movement;
        info=Caption("Надень наушники и начни с тихой громкости",31,76,490,49,10);
        spaces.SetBounds(32,126,486,34);spaces.DropDownStyle=ComboBoxStyle.DropDownList;
        spaces.Items.AddRange(new object[]{"Мастерская","Ангар","Открытое пространство","Кокон","Собор"});
        spaces.SelectedIndex=0;spaces.SelectedIndexChanged+=delegate{e.Room=spaces.SelectedIndex;};Controls.Add(spaces);
        string[] labels={"Громкость","Низкий гул","Жужжание","Ширина","Источники","Скорость смены"};
        int[] defaults={e.Volume,e.Bass,e.AirLevel,e.Width,e.Count,e.Rate};
        for(int i=0;i<6;i++){
            int k=i,y=176+i*43;
            Caption(labels[i],30,y,160,29,11);
            var number=Caption("",470,y,54,30,11);number.ForeColor=mint;
            var bar=sliders[i]=new TrackBar{Minimum=i==4?2:0,Maximum=i==4?6:100,TickStyle=TickStyle.None};
            bar.SetBounds(190,y,270,38);Controls.Add(bar);
            bar.ValueChanged+=delegate{
                int v=bar.Value;number.Text=v.ToString()+(k==4?"":"%");
                switch(k){case 0:e.Volume=v;break;case 1:e.Bass=v;break;case 2:e.AirLevel=v;break;
                    case 3:e.Width=v;break;case 4:e.Count=v;break;case 5:e.Rate=v;break;}
            };
            bar.Value=defaults[i];
        }
        play=ActionButton("▶   Включить",32,mint);change=ActionButton(">>   Сменить",283,Color.LightSteelBlue);
        change.Enabled=false;
        change.Click+=delegate{e.Refresh=true;};
        play.Click+=delegate{ToggleTransport();};
        SetupLibrary(folder??(test?null:AppDomain.CurrentDomain.BaseDirectory));
        Translate();
        language.SelectedIndexChanged+=delegate{Translate();SaveControls();};
        SetupTray();
        var timer=new System.Windows.Forms.Timer{Interval=300};
        timer.Tick+=delegate{
            SyncLibrary();
            if(output!=null&&output.Error!=null){
                failure=output.Error;worker.Join();worker=null;output=null;e.Playing=false;change.Enabled=false;
                NotifyFailure();
            }
            Transport();
        };
        if(test)return;
        timer.Start();
        FormClosing+=delegate{
            timer.Stop();e.Playing=false;
            if(worker!=null){Thread.Sleep(290);output.Stop=true;worker.Join(1000);}
            SaveControls();
        };
    }
    void ToggleTransport(){
        e.Playing=!e.Playing;
        if(worker==null&&!testing){
            output=new Output();
            worker=new Thread(()=>output.Run(e)){IsBackground=true};worker.Start();
        }
        failure=null;Transport();change.Enabled=e.Playing;
    }
    public string Snapshot(){
        string s=spaces.SelectedIndex.ToString();foreach(var b in sliders)s+=","+b.Value;
        return s+(orbit.Checked?",1":",0")+",1,"+interval.Value+","+duration.Value+","+floor.Value+","+language.SelectedIndex+","+movement.Value;
    }
    public void Restore(string text){
        var a=text.Split(',');if(a.Length!=7&&a.Length!=9&&a.Length!=11&&a.Length!=12&&a.Length!=13&&a.Length!=14)return;
        int lang;
        if(a.Length>=13&&int.TryParse(a[12],out lang)&&lang>=0&&lang<5)language.SelectedIndex=lang;
        int motion;
        if(a.Length>=14&&int.TryParse(a[13],out motion)&&motion>=0&&motion<=100)movement.Value=motion;
        if(a.Length>=9)orbit.Checked=a[7]=="1";
        int minimum;
        if(a.Length>=12&&int.TryParse(a[11],out minimum)&&minimum>=0&&minimum<=100)floor.Value=minimum;
        if(a.Length>=11){
            int m,d;
            if(int.TryParse(a[9],out m)&&m>=0&&m<=30)interval.Value=m;
            if(int.TryParse(a[10],out d)&&d>=10&&d<=180)duration.Value=d;
        }
        for(int i=0;i<7;i++){
            int v;if(!int.TryParse(a[i],out v))continue;
            if(i==0){if(v>=0&&v<5)spaces.SelectedIndex=v;}
            else if(v>=sliders[i-1].Minimum&&v<=sliders[i-1].Maximum)sliders[i-1].Value=v;
        }
    }
    [STAThread] static int Main(string[] args){
        if(args.Length>1)return 2;
        if(args.Length==1 && args[0]=="--toggle")return PlaybackCommand.Send(1);
        if(args.Length==1 && args[0]=="--status")return PlaybackCommand.Send(2);
        if(args.Length==1 && args[0]!="--start-in-tray")return 2;
        bool created;
        using(var mutex=new Mutex(true,"Local\\Humshift.Playback.0.13",out created)){
            if(!created)return 0;
            Application.EnableVisualStyles();
            using(var app=new App(false)){
                if(args.Length==1)app.StartHidden();
                using(var receiver=new PlaybackCommand(app))Application.Run(app);
            }
        }
        return 0;
    }
}
