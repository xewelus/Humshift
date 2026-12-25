using System;
using System.Collections.Generic;

partial class Engine {
    public const int Hz=44100;
    public static readonly string[] Names={"Дизель","Фен","Компрессор","Пылесос","Вентилятор","Турбина","Трансформатор","Вытяжка","Судовой мотор","Электромотор","Генератор","Воздуходувка"};
    static readonly double[] Pitch={31,185,51,260,67,133,50,97,37,156,58,208};
    static readonly double[] Air={.14,1.3,.32,.94,.71,.65,.08,1.1,.19,.32,.26,1.2};
    static readonly double[] Cut={500,3300,820,2150,690,1550,400,1050,350,2400,820,1800};
    static readonly double[] Pulse={.49,.02,.28,.05,.11,.015,.01,.14,.42,.07,.22,.04};
    public volatile int Volume=24, Bass=72, AirLevel=65, Width=80, Count=4, Rate=55, Room=0;
    public volatile bool Refresh, Playing, Orbit=true;
    public volatile int Floor=65, Movement=25;
    double power,boost=1,goal=1;
    public static readonly string[] Fans={"Фен · тёплый","Пылесос · бас","Фен · салон","Пылесос · циклон","Фен · мини","Пылесос · щётка"};
    static readonly double[] RpmHz={122,171,211,327,268,138};
    static readonly double[] Resonance={680,410,1350,1880,2220,870};
    static readonly int[] Blades={6,5,7,6,5,8};
    static readonly double[] Buzz={.18,.34,.23,.27,.25,.31};
    public volatile string Description="";
    public int Changes,Tails;
    public readonly List<Voice> Voices=new List<Voice>();
    readonly Random rng;
    readonly Queue<int> recent=new Queue<int>();
    double time,next,master,wet,spread,delayMix,allowed,cathedralMix;
    readonly double[] left=new double[8192],right=new double[8192];
    readonly double[][] hall={new double[1493],new double[1601],new double[1747],new double[1867]};
    readonly int[] hallPos=new int[4];
    readonly double[] hallFilter=new double[4],hallRead=new double[4];
    int cursor,turn;
    public Engine(int seed){rng=new Random(seed);}
    public class Voice {
        public int kind,slot,index;
        public double phase,baseHz,azimuth,speed,born,fade,level,pan,filter,noise,slow,shadow,depth;
        public int fan=-1;
        public double angle,rear,motionAge;
        double low,mid,back;
        public double end=double.PositiveInfinity;
        public double[] history=new double[64];
        public uint state;
        public bool Active {get{return double.IsPositiveInfinity(end);}}
        public double Sample(){
            state^=state<<13;state^=state>>17;state^=state<<5;
            noise+=filter*(state/2147483648.0-1-noise);
            slow+=.017*(noise-slow);
            phase+=speed;
            if(phase>Math.PI*2)phase-=Math.PI*2;
            double s=Math.Sin(phase),c=Math.Cos(phase),s2=2*s*c;
            double motor=.36*s+.26*s2+.12*s*(3-4*s*s)+.06*Math.Sin((5+kind%5)*phase);
            double throb=1+Pulse[kind]*Math.Sin(phase*2);
            double result=(motor*(1-.53*Air[kind])+Air[kind]*(noise+slow*1.6))*throb;
            if(fan>=0){
                double f=2*Math.PI*Resonance[fan]/Hz;
                low+=f*mid;
                mid+=f*(noise-low-(fan%2==0?.58:.32)*mid);
                double blade=Math.Sin(phase*Blades[fan]);
                double whirr=(s+.63*s2+.39*Math.Sin(phase*3)+.27*blade)*(1+.13*c);
                double rush=(fan%2==0?.85:.46)*(noise-slow)+.48*mid+.7*slow;
                result=Buzz[fan]*whirr+rush*(1+.19*blade+.08*s2);
            }
            back+=.20*(result-back);
            return result+rear*.72*(back-result);
        }
    }
    void Add(int slot){
        var choices=new List<int>();
        for(int i=slot%2;i<12;i+=2)
            if(!Voices.Exists(v=>v.kind==i)&&!recent.Contains(i))choices.Add(i);
        if(choices.Count==0)
            for(int i=slot%2;i<12;i+=2)
                if(!Voices.Exists(v=>v.kind==i))choices.Add(i);
        if(choices.Count==0)return;
        if(Count>=4&&slot%2==1){
            int preferred=(slot/2)%2;
            var family=choices.FindAll(i=>(i/2)%2==preferred);
            if(family.Count>0)choices=family;
        }
        int k=choices[rng.Next(choices.Count)];
        recent.Enqueue(k);if(recent.Count>3)recent.Dequeue();
        int fan=slot%2==1?k/2:-1;
        if(time>0&&k>=5&&k%2==1&&Changes%5==0)fan=-1;
        Voices.Add(new Voice{slot=slot,kind=k,fan=fan,baseHz=(fan>=0?RpmHz[fan]:Pitch[k])*(.91+.18*rng.NextDouble()),
            born=time,azimuth=slot*2.4+rng.NextDouble(),state=(uint)rng.Next(1,int.MaxValue),
            fade=time<.01?2+slot*.6:5});
    }
    void Update(double dt){
        Voices.RemoveAll(v=>time>=v.end);
        bool visiting=VisitTick(dt);
        if(!visiting){
        bool manual=Refresh&&time>=allowed;
        if(manual)Refresh=false;
        int n=Count;
        bool due=time>=allowed&&(manual||time>=next);
        int target=turn%n;
        if(due){
            if(time>0)turn++;
            else turn=1;
            allowed=time==0?0:time+8;
            next=time+8+(.65+rng.NextDouble()*.7)*(2+Math.Pow(1-Rate*.01,2)*160);
        }
        foreach(var v in Voices){
            if(!v.Active)continue;
            if(v.slot>=n||(due&&v.slot==target)){
                bool tail=!manual&&v.slot<n&&rng.NextDouble()<.45;
                v.end=time+(tail?17+rng.NextDouble()*6:7);
                if(tail)Tails++;
                Changes++;
            }
        }
        for(int i=0;i<n;i++)if(!Voices.Exists(v=>v.Active&&v.slot==i))Add(i);
        }
        Publish();
        int total=0;
        foreach(var voice in Voices)if(voice.Active)total++;
        int room=destination==null?Room:destination.Room;
        bool moving=destination==null?Orbit:destination.Orbit;
        int width=destination==null?Width:destination.Width;
        double smooth=1-Math.Exp(-dt*3);
        wet+=((room==0?.21:room==1?.36:room==2?.025:room==3?.29:0)-wet)*smooth;
        cathedralMix+=((room==4?1:0)-cathedralMix)*smooth;
        delayMix+=((room==1?1:room==3?.48:0)-delayMix)*smooth;
        spread+=((room==3?.44:1)*width*.01-spread)*smooth;
        foreach(var v in Voices){
            double motionDt=dt*Movement*.01;
            v.angle+=motionDt*(moving?(v.slot%2==0?-.12:.19)*(1+.14*(v.kind%4)):.018);
            v.motionAge+=motionDt;
            double age=time-v.born,a=v.azimuth+v.angle;
            double far=.45+.34*Math.Sin(a*1.8)+.19*Math.Cos(v.motionAge*.098+v.kind);
            if(!v.Active)far=1.6;
            v.rear+=((moving?.5-.5*Math.Cos(a):0)*spread-v.rear)*smooth;
            v.depth+=(far-v.depth)*smooth*.45;
            v.pan+=(Math.Sin(a)*spread-v.pan)*smooth;
            double freq=v.baseHz*(1+.019*Math.Sin(age*.37+v.kind)+.03*Math.Sin(age*.126)+.002*Math.Sin(age*5));
            v.speed=freq*2*Math.PI/Hz;
            double cutoff=v.fan<0?Cut[v.kind]:1800+Resonance[v.fan]*1.3;
            v.filter=1-Math.Exp(-6.28*cutoff/Hz/(1+v.depth*v.depth*3));
            double env=Math.Min(1,Math.Min(age/v.fade,(v.end-time)/5));
            int bass=destination==null?Bass:destination.Bass,air=destination==null?AirLevel:destination.Air;
            double band=(v.kind%2==0?bass:air)*.01;
            v.level+=(band*env/(1+2.7*v.depth*v.depth)/Math.Sqrt(Math.Max(1,total))-v.level)*smooth;
        }
    }
    void Hall(double l,double r,out double outL,out double outR){
        for(int i=0;i<4;i++){
            double x=hall[i][hallPos[i]];
            hallFilter[i]+=.22*(x-hallFilter[i]);
            hallRead[i]=hallFilter[i];
        }
        double a=hallRead[0],b=hallRead[1],c=hallRead[2],d=hallRead[3];
        outL=(a+b-c-d)*.5;outR=(a-b+c-d)*.5;
        // Orthogonal feedback preserves energy before damping and per-line decay.
        hall[0][hallPos[0]]=.18*l+.5*(a+b+c+d)*.9543;
        hall[1][hallPos[1]]=.18*r+.5*(a-b+c-d)*.9511;
        hall[2][hallPos[2]]=.18*l+.5*(a+b-c-d)*.9467;
        hall[3][hallPos[3]]=.18*r+.5*(a-b-c+d)*.9431;
        for(int i=0;i<4;i++)if(++hallPos[i]==hall[i].Length)hallPos[i]=0;
    }
    public void Render(short[] data){
        if(!Playing&&master<.00001){Array.Clear(data,0,data.Length);return;}
        for(int j=0;j<data.Length;j+=2){
            if(j%256==0)Update(Math.Min(128,(data.Length-j)/2)/(double)Hz);
            double l=0,r=0;
            foreach(var v in Voices){
                double x=v.Sample()*v.level;
                v.history[v.index]=x;
                double lag=Math.Abs(v.pan)*28;
                int index=v.index-(int)lag;
                double frac=lag-(int)lag;
                double delayed=v.history[index&63]*(1-frac)+v.history[(index-1)&63]*frac;
                v.index=(v.index+1)&63;
                v.shadow+=.23*(delayed-v.shadow);
                double other=delayed+Math.Abs(v.pan)*(.68*v.shadow-delayed);
                l+=v.pan>0?other:x;r+=v.pan<0?other:x;
            }
            double el=right[(cursor-1217)&8191]*(1-delayMix)+right[(cursor-4481)&8191]*delayMix;
            double er=left[(cursor-1601)&8191]*(1-delayMix)+left[(cursor-5501)&8191]*delayMix;
            left[cursor]=l+.53*el;right[cursor]=r+.53*er;cursor=(cursor+1)&8191;
            master+=((Playing?Volume*.01:0)-master)*.00042;
            l+=wet*el;r+=wet*er;
            double hallL,hallR;Hall(l,r,out hallL,out hallR);
            l=l*(1-.18*cathedralMix)+cathedralMix*hallL;
            r=r*(1-.18*cathedralMix)+cathedralMix*hallR;
            // Track both ears together before volume, so turning down stays effective.
            power+=(.5*(l*l+r*r)-power)*.000125;
            if(j%256==0){
                double target=Floor*.00225;
                goal=time<4||power<.000025?1:Math.Max(1,Math.Min(3,target/Math.Sqrt(power)));
            }
            boost+=(goal-boost)*(goal>boost?.000055:.00022);
            data[j]=(short)(29000*Math.Tanh(master*boost*l));
            data[j+1]=(short)(29000*Math.Tanh(master*boost*r));
            time+=1.0/Hz;
        }
        Description=String.Join("   /   ",Voices.FindAll(v=>v.Active).ConvertAll(v=>v.fan<0?Names[v.kind]:Fans[v.fan]).ToArray());
    }
}
