using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Threading;
using System.Runtime.InteropServices;
partial class Engine {
    public void AdvanceTest(double dt){time+=dt;Update(dt);}
    public void HallTest(double l,double r,out double a,out double b){Hall(l,r,out a,out b);}
    public double BassTest {get{return mixBass;}}
}
class Check {
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    static void CommandTest(){
        string name="Humshift.Test."+Guid.NewGuid().ToString("N");
        Require(PlaybackCommand.Send(1,name)==1);
        App app=null; Exception error=null;
        var ready=new ManualResetEvent(false);
        var thread=new Thread(delegate(){
            try{
                using(app=new App(true)){
                    IntPtr handle=app.Handle;
                    app.StartHidden();
                    using(var receiver=new PlaybackCommand(app,name)){
                        ready.Set();
                        System.Windows.Forms.Application.Run(app);
                    }
                }
            }catch(Exception ex){error=ex;ready.Set();}
        });
        thread.SetApartmentState(ApartmentState.STA);thread.Start();
        Require(ready.WaitOne(5000)&&error==null);
        try{
            IntPtr foreground=GetForegroundWindow();
            Require(PlaybackCommand.Send(2,name)==4);
            Require(PlaybackCommand.Send(1,name)==0&&PlaybackCommand.Send(2,name)==0);
            Require(PlaybackCommand.Send(99,name)==3);
            Require(PlaybackCommand.Send(1,name)==0&&PlaybackCommand.Send(2,name)==4);
            Require(!app.Visible&&GetForegroundWindow()==foreground);
        }finally{
            app.BeginInvoke((Action)delegate{app.Close();});
            Require(thread.Join(5000));
        }
        Require(error==null&&PlaybackCommand.Send(1,name)==1);
        Console.WriteLine("Isolated message receiver: status, toggle, invalid operation, hidden form and foreground passed");
    }
    static void Require(bool ok){if(!ok)throw new Exception("Check failed");}
    [STAThread] static void Main(string[] args){
        CommandTest();
        if(args.Length==2&&args[0]=="--compare"){Compare(args[1]);return;}
        using(var form=new App(true)){
            var trayFolder=Directory.CreateDirectory("C:/tmp/1d/humshift07").FullName;
            form.CheckTray(trayFolder);
            form.language.SelectedIndex=0;
            Require(form.Snapshot()=="0,24,72,65,80,4,55,1,1,5,30,65,0,25");
            form.Restore("3,18,80,49,94,6,100");
            Require(form.Snapshot()=="3,18,80,49,94,6,100,1,1,5,30,65,0,25");
            form.Restore("3,18,80,49,94,6,100,0,0");
            Require(form.Snapshot()=="3,18,80,49,94,6,100,0,1,5,30,65,0,25");
            form.Restore("3,18,80,49,94,6,100,0,0,7,90");
            Require(form.Snapshot()=="3,18,80,49,94,6,100,0,1,7,90,65,0,25");
            form.Restore("3,18,80,49,94,6,100,0,1,7,90,76");
            Require(form.floor.Value==76);
            form.Restore("3,18,80,49,94,6,100,0,1,7,90,76,2");
            Require(form.language.SelectedIndex==2&&form.movement.Value==25);
            string[] names={"Сменить","Change","切换","बदलें","Cambiar"};
            for(int i=0;i<5;i++){
                form.language.SelectedIndex=i;
                Require(form.change.Text==">>   "+names[i]&&form.spaces.SelectedIndex==3&&form.T("Движение")!="");
                if(i>0)Require(Engine.Names.Concat(Engine.Fans).All(x=>form.T(x)!=x));
            }
            form.Restore("9,777,80,49,94,6,100");Require(form.sliders[0].Value==18);
            form.Restore("4,18,80,49,94,6,100");Require(form.spaces.SelectedIndex==4);
            string[] cathedral={"Собор","Cathedral","大教堂","कैथेड्रल","Catedral"};
            for(int i=0;i<5;i++){form.language.SelectedIndex=i;Require((string)form.spaces.Items[4]==cathedral[i]&&form.spaces.SelectedIndex==4);}
            for(int i=0;i<5;i++){form.spaces.SelectedIndex=i;Require(form.Snapshot().StartsWith(i+","));}
        }
        Cathedral();
        var trayCleanup=new App(true);trayCleanup.Dispose();trayCleanup.Dispose();Require(trayCleanup.TrayDisposed);
        Levels();
        Motion();
        Transitions();
        Visits();
        var e=new Engine(185){Rate=100,Movement=100};
        short[] block=new short[882];
        e.Render(block);Require(block.All(x=>x==0));
        e.Playing=true;
        const int seconds=60;
        using(var w=new BinaryWriter(args.Length==0?Stream.Null:(Stream)new FileStream(args[0],FileMode.CreateNew))){
            int bytes=seconds*Engine.Hz*4;
            w.Write(Encoding.ASCII.GetBytes("RIFF"));w.Write(bytes+36);
            w.Write(Encoding.ASCII.GetBytes("WAVEfmt "));w.Write(16);w.Write((short)1);w.Write((short)2);
            w.Write(Engine.Hz);w.Write(Engine.Hz*4);w.Write((short)4);w.Write((short)16);
            w.Write(Encoding.ASCII.GetBytes("data"));w.Write(bytes);
            int peak=0,max=0,last=-800;long diff=0;
            var profiles=new System.Collections.Generic.HashSet<int>();
            bool clockwise=false,counter=false;
            for(int i=0;i<seconds*100;i++){
                e.Room=i/1500;
                var old=e.Voices.Where(v=>v.Active).ToArray();
                if(i==600)e.Refresh=true;
                if(i==5950)e.Playing=false;
                e.Render(block);
                int lost=old.Count(v=>!v.Active);
                if(lost==1){
                    var remaining=old.Where(v=>v.Active).ToArray();
                    var arrival=e.Voices.First(v=>v.Active&&!old.Contains(v));
                    if(remaining.All(v=>v.pan>.01))Require(arrival.pan<0);
                    if(remaining.All(v=>v.pan<-.01))Require(arrival.pan>0);
                }
                if(i==600)Require(lost==4);
                if(i==0)Require(e.Voices.Any(v=>v.fan>=0&&v.fan%2==0)&&e.Voices.Any(v=>v.fan>=0&&v.fan%2==1));
                Require(lost<=1||i==600&&lost==4);
                if(lost>0){if(i!=600)Require(i-last>=799);last=i;}
                foreach(var v in e.Voices){
                    if(v.fan>=0)profiles.Add(v.fan);
                    clockwise|=v.angle>2;counter|=v.angle< -2;
                }
                var active=e.Voices.Where(v=>v.Active).ToArray();
                Require(active.Length==4&&active.Select(v=>v.kind).Distinct().Count()==4);
                Require(active.Count(v=>v.kind%2==0)==2);
                max=Math.Max(max,e.Voices.Count);
                for(int j=0;j<block.Length;j++){
                    peak=Math.Max(peak,Math.Abs((int)block[j]));
                    if(j%2==0)diff+=Math.Abs(block[j]-block[j+1]);
                    w.Write(block[j]);
                }
            }
            Console.WriteLine("60s peak={0} meanStereoDelta={1} changes={2} maxVoices={3}",peak,diff/(seconds*Engine.Hz),e.Changes,max);
            Console.WriteLine("profiles={0}, orbit={1}, last={2}",profiles.Count,clockwise&&counter,last);
            Require(peak>1000&&peak<29000&&diff>100000&&e.Changes>=5&&profiles.Count>=3&&clockwise&&counter&&max<=12&&block.All(x=>x==0));
        }
        e.Playing=true;e.Count=6;
        for(int i=0;i<1500;i++){
            var old=e.Voices.Where(v=>v.Active).ToArray();
            e.Refresh=true;e.Render(block);Require(e.Voices.Count<=13&&old.Count(v=>!v.Active)<=6);
            if(i==1499)Require(e.Voices.Count(v=>v.Active)==6);
        }
        Require(block.Any(x=>x!=0));
        Console.WriteLine("Form, settings, silence, resume and rapid replacement checks passed");
    }
    static void Cathedral(){
        var source=new Engine(9){Playing=true,Room=4};source.Render(new short[882]);
        var scene=source.Current;Require(scene.Room==4&&scene.Valid());
        string folder=Directory.CreateDirectory("C:/tmp/1d/humshift08").FullName;
        string file=Path.Combine(folder,"mixed-"+Guid.NewGuid()+".xml");
        var old=new Engine(10){Playing=true,Room=1};old.Render(new short[882]);
        Storage.Save(file,new[]{old.Current,scene});var library=Storage.Load(file);
        Require(library.Length==2&&library[0].Room==1&&library[1].Room==4);
        var visit=new Engine(11){Playing=true,Minutes=0,Room=0};visit.Render(new short[882]);visit.Library=library;visit.Request=library[1];
        bool held=false;for(int i=0;i<1000;i++){visit.AdvanceTest(.1);if(visit.Visit=="Любимое")held=true;}
        Require(held&&visit.Visit==""&&visit.Room==0);
        using(var app=new App(true,folder)){app.spaces.SelectedIndex=4;app.language.SelectedIndex=1;}
        using(var app=new App(true,folder))Require(app.spaces.SelectedIndex==4&&app.language.SelectedIndex==1);
        var impulse=new Engine(1);double[] energy=new double[8],hangar=new double[8],dl=new double[8192],dr=new double[8192];
        for(int i=0;i<8*Engine.Hz;i++){
            double l,r;impulse.HallTest(i==0?1:0,0,out l,out r);energy[i/Engine.Hz]+=l*l+r*r;
            int p=i&8191;double el=dr[(p-4481)&8191],er=dl[(p-5501)&8191];
            dl[p]=(i==0?1:0)+.53*el;dr[p]=.53*er;hangar[i/Engine.Hz]+=.36*.36*(el*el+er*er);
        }
        for(int i=0;i<8;i++)Console.WriteLine("Impulse second {0}: cathedral={1:E4} hangar={2:E4}",i,energy[i],hangar[i]);
        double db=10*Math.Log10(energy[5]/energy[0]);
        Require(db< -45&&db> -80&&energy[7]<energy[5]&&energy[4]/energy[0]>hangar[4]/hangar[0]);
        var mix=new Engine(185){Playing=true,Room=1,Floor=0,Rate=0};short[] block=new short[882];
        for(int i=0;i<1200;i++)mix.Render(block);
        for(int sec=0;sec<8;sec++){
            if(sec==2)mix.Room=4;if(sec==5)mix.Room=1;
            double sum=0;int peak=0;
            for(int i=0;i<100;i++){mix.Render(block);foreach(int x in block){sum+=(double)x*x;peak=Math.Max(peak,Math.Abs(x));}}
            Console.WriteLine("Transition second {0}: RMS={1:F1} peak={2}",sec,Math.Sqrt(sum/88200),peak);Require(peak<29000&&sum>0);
        }
        Console.WriteLine("Cathedral settings, translations, mixed favorites and visit passed; impulse 5s={0:F1} dB",db);
    }
    static void Compare(string path){
        var e=new Engine(185){Playing=true,Room=1,Rate=0,Movement=0,Floor=0};short[] block=new short[882];
        for(int i=0;i<1200;i++)e.Render(block);
        using(var w=new BinaryWriter(new FileStream(path,FileMode.CreateNew))){
            int bytes=24*Engine.Hz*4;w.Write(Encoding.ASCII.GetBytes("RIFF"));w.Write(bytes+36);w.Write(Encoding.ASCII.GetBytes("WAVEfmt "));w.Write(16);w.Write((short)1);w.Write((short)2);w.Write(Engine.Hz);w.Write(Engine.Hz*4);w.Write((short)4);w.Write((short)16);w.Write(Encoding.ASCII.GetBytes("data"));w.Write(bytes);
            for(int i=0;i<2400;i++){
                if(i==1200)e.Room=4;e.Render(block);
                for(int j=0;j<block.Length;j++){double t=(i*441+j/2)/(double)Engine.Hz;double fade=Math.Min(1,Math.Min(t,24-t));w.Write((short)(block[j]*fade));}
            }
        }
    }
    static double Quiet(Engine mix){
        short[] frame=new short[882];
        double min=Double.MaxValue,max=0;
        for(int sec=0;sec<45;sec++){
            double energy=0;
            for(int j=0;j<100;j++){
                mix.Render(frame);
                foreach(int x in frame)energy+=x*x;
            }
            if(sec<5)continue;
            double rms=Math.Sqrt(energy/88200);
            min=Math.Min(min,rms);max=Math.Max(max,rms);
        }
        Console.WriteLine("One-second RMS min={0:F1} max={1:F1}",min,max);
        return min;
    }
    static void Levels(){
        double off=Quiet(new Engine(185){Playing=true,Count=2,Rate=100,Floor=0});
        double normal=Quiet(new Engine(185){Playing=true,Count=2,Rate=100});
        double strong=Quiet(new Engine(185){Playing=true,Count=2,Rate=100,Floor=90});
        Require(normal>off*1.1&&strong>normal*1.1);
        var silent=new Engine(185){Playing=true,Floor=100,Volume=0};
        short[] frame=new short[882];
        for(int i=0;i<600;i++){silent.Render(frame);Require(frame.All(x=>x==0));}
    }
    static void Visits(){
        var source=new Engine(17){Count=6,Playing=true};
        source.Render(new short[882]);
        var folder=Directory.CreateDirectory("C:/tmp/1d/humshift03/"+Guid.NewGuid()).FullName;
        using(var app=new App(true,folder)){
            app.sliders[0].Value=19;app.interval.Value=1;app.duration.Value=12;app.floor.Value=82;app.movement.Value=37;
            RenderForm(app,folder+"/empty.png");
            app.Remember(source.Current);app.Remember(source.Current);
            app.language.SelectedIndex=4;
        }
        using(var app=new App(true,folder)){
            Require(app.Snapshot()=="0,19,72,65,80,4,55,1,1,1,12,82,4,37"&&app.SavedCount==2);
            for(int i=0;i<5;i++){app.language.SelectedIndex=i;RenderForm(app,folder+"/"+i+".png");}
        }
        var e=new Engine(77){Count=2,Volume=19,Minutes=1,Seconds=12,Playing=true,Movement=37};
        e.Library=Storage.Load(Path.Combine(folder,"Humshift.likes.xml"));
        e.Render(new short[882]);
        var saved=e.Library[0];
        var tones=new Engine(30){Count=2,Playing=true,Minutes=0};tones.Render(new short[882]);
        var quiet=new Scene{Sounds=saved.Sounds,Bass=0,Air=0,Width=saved.Width,Room=saved.Room,Orbit=saved.Orbit};
        double beforeTone=tones.BassTest;tones.Request=quiet;tones.AdvanceTest(.1);
        Require(tones.Visit!=""&&tones.BassTest>beforeTone*.9&&tones.BassTest<beforeTone);
        Engine.Voice[] baseline=null;
        int held=0;
        for(int i=1;i<=1700;i++){
            var old=e.Voices.Where(v=>v.Active).ToArray();
            e.AdvanceTest(.1);
            if(baseline==null&&e.Visit!="")baseline=old;
            if(i%100==0&&e.Visit!=""){
                short[] samples=new short[882];e.Render(samples);
                Require(samples.Any(x=>x!=0));
            }
            Require(old.Count(v=>!v.Active)<=1&&e.Volume==19&&e.Movement==(i<=700?37:12));
            if(e.Visit!=""&&i==700)e.Movement=12;
            if(i>=700)Require(e.Movement==12);
            if(i<599)Require(e.Visit=="");
            if(e.Visit=="Любимое"){
                held++;
                Require(saved.Sounds.All(s=>e.Voices.Any(v=>v.Active&&v.baseHz==s.Hz&&v.fan==s.Fan)));
            }
        }
        Console.WriteLine("After return: ticks="+held+" state="+e.Visit+" changes="+e.Changes);
        Require(held>=118&&held<=122&&e.Visit==""&&e.Voices.Count(v=>v.Active)==2);
        Require(baseline.All(b=>e.Voices.Any(v=>v.Active&&v.slot==b.slot&&v.kind==b.kind&&v.baseHz==b.baseHz&&v.fan==b.fan)));
        e.Minutes=0;e.Request=saved;
        for(int i=0;i<100;i++)e.AdvanceTest(.1);
        Require(e.Visit!="");var visiting=e.Voices.Where(v=>v.Active).ToArray();e.Refresh=true;e.AdvanceTest(.01);
        Require(e.Visit==""&&visiting.All(v=>!v.Active)&&e.Voices.Count(v=>v.Active)==e.Count);
        for(int i=0;i<1500;i++)e.AdvanceTest(.1);
        Require(e.Visit=="");
        Console.WriteLine("Restart, automatic 2-6-2, manual, skip and disabled schedule passed. Hold ticks="+held+" "+folder);
    }
    static void RenderForm(App app,string file){
        using(var image=new System.Drawing.Bitmap(app.Width,app.Height)){
            using(var g=System.Drawing.Graphics.FromImage(image))g.Clear(app.BackColor);
            foreach(System.Windows.Forms.Control c in app.Controls)c.DrawToBitmap(image,c.Bounds);
            image.Save(file,System.Drawing.Imaging.ImageFormat.Png);
        }
    }
    static void Motion(){
        double[] angles=new double[3],travel=new double[3];
        int[] speeds={0,25,100};
        for(int k=0;k<speeds.Length;k++){
            var e=new Engine(123){Movement=speeds[k],Rate=0};
            e.AdvanceTest(0);var v=e.Voices[0];
            for(int i=0;i<500;i++)e.AdvanceTest(.01);
            double start=v.angle,prior=v.pan;
            for(int i=0;i<500;i++){e.AdvanceTest(.01);travel[k]+=Math.Abs(v.pan-prior);prior=v.pan;}
            angles[k]=v.angle-start;
            if(k==0){
                Require(v.angle==start&&v.motionAge==0&&Math.Abs(v.pan)>.01);
                double wide=Math.Abs(v.pan);e.Width=0;
                for(int i=0;i<500;i++)e.AdvanceTest(.01);
                Require(Math.Abs(v.pan)<wide*.01);
            }
            Console.WriteLine("Movement {0}% angle={1:F6} panTravel={2:F6}",speeds[k],angles[k],travel[k]);
        }
        Require(Math.Abs(angles[1]*4-angles[2])<1e-9);
        var stereo=new Engine(123){Movement=0,Playing=true};
        short[] frame=new short[882];long difference=0;
        for(int i=0;i<500;i++)stereo.Render(frame);
        for(int i=0;i<frame.Length;i+=2)difference+=Math.Abs(frame[i]-frame[i+1]);
        Require(difference>0);
        Console.WriteLine("Zero movement stereo difference={0}; width response passed",difference);
        var a=new Engine(123){Movement=25,Rate=0};a.AdvanceTest(0);
        for(int i=0;i<100;i++)a.AdvanceTest(.01);
        var voice=a.Voices[0];double before=voice.angle,age=voice.motionAge;
        a.Movement=0;a.AdvanceTest(.01);Require(voice.angle==before&&voice.motionAge==age);
        a.Movement=100;a.AdvanceTest(.01);Require(Math.Abs(voice.angle-before)<.01&&voice.motionAge>age);
        var b=new Engine(123){Movement=25,Rate=0};b.AdvanceTest(0);
        for(int i=0;i<10;i++)b.AdvanceTest(.1);
        Require(Math.Abs(before-b.Voices[0].angle)<1e-9);
        Console.WriteLine("Movement freeze, quarter, full, continuity and rate independence passed");
    }
    static void Transitions(){
        for(int count=2;count<=6;count++)for(int seed=1;seed<=20;seed++){
            var distributed=new Engine(seed){Movement=0,Playing=true,Count=count};
            distributed.Render(new short[256]);
            Require(distributed.Voices.Any(v=>v.pan>.1)&&distributed.Voices.Any(v=>v.pan<-.1));
            var previous=distributed.Voices.ToArray();distributed.Refresh=true;distributed.Render(new short[256]);
            Require(previous.All(v=>!v.Active)&&distributed.Voices.Count(v=>v.Active)==count);
            Require(distributed.Voices.Any(v=>v.Active&&v.pan>.1)&&distributed.Voices.Any(v=>v.Active&&v.pan<-.1));
        }
        var e=new Engine(123){Movement=0,Playing=true,Rate=0};
        short[] frame=new short[882];e.Render(frame);
        Require(e.Voices.Any(v=>v.pan>.1)&&e.Voices.Any(v=>v.pan<-.1));
        var mono=new Engine(123){Movement=0,Playing=true,Width=0};mono.Render(frame);
        Require(mono.Voices.All(v=>v.pan==0));
        var old=e.Voices.Where(v=>v.Active).ToArray();double initial=old[0].depth;
        e.Refresh=true;e.Render(frame);
        Require(old.All(v=>!v.Active)&&e.Voices.Count(v=>v.Active)==4);
        Require(e.Voices.Where(v=>v.Active).All(v=>v.level>.001&&old.All(o=>o.slot!=v.slot||o.kind!=v.kind)));
        double start=old[0].depth;Require(Math.Abs(start-initial)<.02);
        for(int i=0;i<20;i++)e.Render(frame);
        Require(old[0].depth>start&&old[0].envelope<1&&e.Voices.Any(v=>v.Active&&v.depth<1.6));
        e.Playing=false;for(int i=0;i<300;i++)e.Render(frame);
        double frozen=old[0].depth;var identities=e.Voices.Where(v=>v.Active).ToArray();
        for(int i=0;i<100;i++)e.Render(frame);
        Require(old[0].depth==frozen&&identities.All(v=>v.Active&&e.Voices.Contains(v)));
        e.Playing=true;e.Render(frame);Require(identities.All(v=>v.Active&&e.Voices.Contains(v)));
        var automatic=new Engine(22){Movement=0,Playing=true,Rate=100,Count=6};automatic.AdvanceTest(0);
        for(int i=0;i<300&&!automatic.Voices.Any(v=>!v.Active);i++)automatic.AdvanceTest(.1);
        Require(automatic.Voices.Any(v=>!v.Active));
        var retiring=automatic.Voices.First(v=>!v.Active);double departure=retiring.depth;
        automatic.AdvanceTest(3);Require(retiring.depth>departure&&retiring.depth<1.6);
        var active=automatic.Voices.Where(v=>v.Active).ToArray();automatic.Refresh=true;automatic.AdvanceTest(.01);
        Require(active.All(v=>!v.Active)&&automatic.Voices.Count(v=>v.Active)==6&&automatic.Voices.Count<=13);
        for(int i=0;i<5;i++)automatic.AdvanceTest(.1);
        Require(automatic.Voices.Count==6);
        Console.WriteLine("First-block stereo, mono, travel, full change and pause passed");
    }
}
