using System;
using System.IO;
using System.Linq;
using System.Xml.Serialization;
using System.Collections.Generic;

public class Scene {
    public class Sound {
        public int Kind,Fan;
        public double Hz,Angle;
    }
    public Sound[] Sounds;
    public int Bass,Air,Width,Room;
    public bool Orbit;
    public override string ToString(){
        return String.Join(" / ",Sounds.Select(s=>s.Fan<0?Engine.Names[s.Kind]:Engine.Fans[s.Fan]).ToArray());
    }
    public bool Valid(){
        return Sounds!=null&&Sounds.Length>=2&&Sounds.Length<=6&&Sounds.All(s=>s!=null&&s.Kind>=0&&s.Kind<12&&s.Fan>=-1&&s.Fan<6&&s.Hz>10&&s.Hz<500&&!Double.IsNaN(Math.Sin(s.Angle)))
            &&Room>=0&&Room<5&&new[]{Bass,Air,Width}.All(x=>x>=0&&x<=100);
    }
}
static class Storage {
    public static void Write(string path,string text){
        string temp=path+"."+Guid.NewGuid().ToString("N")+".new";
        File.WriteAllText(temp,text);
        if(File.Exists(path))File.Replace(temp,path,null);
        else File.Move(temp,path);
    }
    static XmlSerializer codec=new XmlSerializer(typeof(Scene[]));
    public static void Save(string path,Scene[] scenes){
        using(var writer=new StringWriter()){
            codec.Serialize(writer,scenes);
            Write(path,writer.ToString().Replace("utf-16","utf-8"));
        }
    }
    public static Scene[] Load(string path){
        if(!File.Exists(path))return new Scene[0];
        using(var stream=File.OpenRead(path)){
            var list=(Scene[])codec.Deserialize(stream);
            if(!list.All(s=>s!=null&&s.Valid()))throw new InvalidDataException();
            return list;
        }
    }
}

partial class Engine {
    public volatile Scene Current,Request;
    public volatile Scene[] Library=new Scene[0];
    public volatile int Minutes=5,Seconds=30;
    public volatile string Visit="";
    Scene original,destination;
    double idle,holdStart;
    int position,rotation;
    bool restoring;
    Scene Capture(){
        var active=Voices.FindAll(v=>v.Active);
        active.Sort((x,y)=>x.slot.CompareTo(y.slot));
        return new Scene{Bass=Bass,Air=AirLevel,Width=Width,Room=Room,Orbit=Orbit,
            Sounds=active.ConvertAll(v=>new Scene.Sound{Kind=v.kind,Fan=v.fan,Hz=v.baseHz,Angle=(v.azimuth+v.angle)%(2*Math.PI)}).ToArray()};
    }
    double publish;
    void CancelVisit(){
        destination=original=null;Request=null;Visit="";idle=0;position=0;restoring=false;
    }
    void Publish(){
        if(time<publish)return;
        publish=time+.15;
        if(destination==null)Current=Capture();
    }
    void StepScene(){
        int slot=position++;
        var old=Voices.Find(v=>v.Active&&v.slot==slot);
        if(old!=null)Retire(old,6+rng.NextDouble());
        if(slot<destination.Sounds.Length){
            var s=destination.Sounds[slot];
            var voice=new Voice{slot=slot,kind=s.Kind,fan=s.Fan,baseHz=s.Hz,azimuth=s.Angle,
                born=time,fade=5+rng.NextDouble()*2,state=(uint)rng.Next(1,int.MaxValue)};
            PrepareVoice(voice,false);Voices.Add(voice);
        }
        allowed=time+8;
    }
    bool VisitTick(double dt){
        Scene[] list=Library;
        if(destination==null){
            if(list.Length==0||Minutes==0)idle=0;
            else idle+=dt;
            if(time<allowed)return false;
            Scene selected=Request;
            if(selected==null&&list.Length>0&&Minutes>0&&idle>=Minutes*60)
                selected=list[rotation++%list.Length];
            if(selected==null||Voices.FindAll(v=>v.Active).Count!=Count)return false;
            Request=null;
            original=Capture();destination=selected;
            position=0;restoring=false;idle=0;
            Visit="Собираю любимое";Current=null;
        }
        if(time<allowed)return true;
        if(position<Math.Max(original.Sounds.Length,destination.Sounds.Length)||Voices.Exists(v=>v.Active&&v.slot>=destination.Sounds.Length)){
            StepScene();return true;
        }
        if(restoring){
            destination=original=null;Visit="";next=time+8;idle=0;return false;
        }
        if(Visit!="Любимое"){Visit="Любимое";holdStart=time;}
        if(time-holdStart>=Seconds){
            restoring=true;position=0;destination=original;Visit="Возвращаю фон";StepScene();
        }
        return true;
    }
}
