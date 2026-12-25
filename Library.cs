using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;

partial class App {
    public TrackBar interval=new TrackBar{Maximum=30,Value=5},duration=new TrackBar{Minimum=10,Maximum=180,Value=30};
    ListBox list=new ListBox();
    Button like,recall,remove;
    Label frequency,length,status;
    bool broken,saveFailed;
    Button Small(string text,int x,int y,int width){
        var b=new ClearButton{Text=text,Left=x,Top=y,Width=width,Height=42,FlatStyle=FlatStyle.Flat,ForeColor=BackColor,BackColor=mint,UseVisualStyleBackColor=false};
        b.FlatAppearance.BorderSize=0;
        Controls.Add(b);return b;
    }
    void SetupLibrary(string folder){
        Caption("Любимые сочетания",554,24,334,40,17).ForeColor=mint;
        like=Small("♥   Запомнить сочетание",558,76,320);
        list.SetBounds(558,132,320,156);list.IntegralHeight=false;list.HorizontalScrollbar=true;
        list.BackColor=BackColor;list.ForeColor=ForeColor;list.BorderStyle=BorderStyle.FixedSingle;
        Controls.Add(list);
        recall=Small("Послушать",558,300,155);remove=Small("Удалить",723,300,155);
        remove.BackColor=Color.LightSteelBlue;
        frequency=Caption("",556,365,330,30,11);length=Caption("",556,442,330,30,11);
        interval.SetBounds(553,396,330,40);duration.SetBounds(553,474,330,40);
        interval.TickFrequency=5;duration.TickFrequency=10;
        Controls.Add(interval);Controls.Add(duration);
        status=Caption("",556,526,335,66,10);status.ForeColor=mint;
        if(folder!=null){
            path=Path.Combine(folder,"Humshift.ini");likesPath=Path.Combine(folder,"Humshift.likes.xml");
            try{if(File.Exists(path))Restore(File.ReadAllText(path));}
            catch(IOException){path=null;saveFailed=true;}
            catch(UnauthorizedAccessException){path=null;saveFailed=true;}
            try{e.Library=Storage.Load(likesPath);}catch(Exception){broken=true;}
        }
        Populate();
        foreach(var b in sliders)b.ValueChanged+=delegate{SaveControls();};
        spaces.SelectedIndexChanged+=delegate{SaveControls();};
        orbit.CheckedChanged+=delegate{SaveControls();};floor.ValueChanged+=delegate{SaveControls();};movement.ValueChanged+=delegate{SaveControls();};
        interval.ValueChanged+=delegate{Schedule();SaveControls();};
        duration.ValueChanged+=delegate{Schedule();SaveControls();};
        like.Click+=delegate{var s=e.Current;if(s!=null)Remember(s);};
        recall.Click+=delegate{if(list.SelectedIndex>=0)e.Request=e.Library[list.SelectedIndex];};
        remove.Click+=delegate{
            int i=list.SelectedIndex;
            if(i>=0&&MessageBox.Show(T("Удалить сочетание из любимых?"),"Humshift",MessageBoxButtons.YesNo)==DialogResult.Yes)
                Store(e.Library.Where((v,k)=>k!=i).ToArray());
        };
        Schedule();SyncLibrary();
    }
    public void Remember(Scene scene){Store(e.Library.Concat(new[]{scene}).ToArray());}
    public int SavedCount {get{return e.Library.Length;}}
    void Store(Scene[] next){
        if(broken)return;
        try{Storage.Save(likesPath,next);e.Library=next;Populate();SyncLibrary();}
        catch(Exception){MessageBox.Show(T("Не удалось сохранить любимые сочетания."));}
    }
    void Populate(){
        list.Items.Clear();
        for(int i=0;i<e.Library.Length;i++)list.Items.Add((i+1)+"   "+Mix(e.Library[i].ToString()));
        if(list.Items.Count>0)list.SelectedIndex=list.Items.Count-1;
    }
    void SaveControls(){
        if(path==null)return;
        try{Storage.Write(path,Snapshot());saveFailed=false;}catch(Exception){saveFailed=true;}
    }
    void Schedule(){
        e.Minutes=interval.Value;e.Seconds=duration.Value;
        frequency.Text=e.Minutes==0?T("Автовозврат выключен"):T("Между возвратами")+"   ·   "+e.Minutes+" "+T("мин");
        length.Text=T("Слушать сочетание")+"   ·   "+e.Seconds+" "+T("сек");
    }
    void SyncLibrary(){
        like.Enabled=!broken&&e.Current!=null&&e.Visit=="";
        recall.Enabled=list.SelectedIndex>=0&&e.Visit==""&&e.Request==null;
        remove.Enabled=list.SelectedIndex>=0&&e.Request==null;
        status.Text=broken?T("Не удалось прочитать файл любимых."):saveFailed?T("Настройки не сохранены."):e.Visit!=""?T(e.Visit):
            e.Request!=null?T(e.Playing?"Жду окончания перехода":"Нажми «Включить»"):T("Сохранено сочетаний")+" · "+SavedCount+"\n"+T("Возврат по одному звуку");
    }
}
