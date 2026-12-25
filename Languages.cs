using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;

class ClearButton:Button {
    protected override void OnPaint(PaintEventArgs e){
        if(Enabled){base.OnPaint(e);return;}
        e.Graphics.Clear(Color.FromArgb(52,70,83));
        TextRenderer.DrawText(e.Graphics,Text,Font,ClientRectangle,Color.FromArgb(203,215,223),
            TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix);
    }
}
partial class App {
    public ComboBox language=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};
    static readonly Dictionary<string,string[]> words=BuildWords();
    static Dictionary<string,string[]> BuildWords(){
        var table=new Dictionary<string,string[]>();
        foreach(string row in translations.Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries)){
            var cells=row.Split('|');
            if(cells.Length!=5)throw new FormatException(row);
            table.Add(cells[0],cells);
        }
        return table;
    }
    const string translations=@"Громкость|Volume|音量|आवाज़|Volumen
Низкий гул|Low hum|低频嗡鸣|गहरी गूँज|Graves
Жужжание|Buzz|嗡嗡声|भनभनाहट|Zumbido
Ширина|Stereo width|声场宽度|स्टीरियो विस्तार|Amplitud
Источники|Sources|声源|ध्वनि स्रोत|Fuentes
Скорость смены|Change rate|切换速度|बदलाव की गति|Ritmo de cambio
Минимум фона|Sound floor|背景音下限|न्यूनतम स्तर|Nivel mínimo
Движение|Movement|移动|गति|Movimiento
Вокруг головы · 5D|Around you · 5D|环绕声 · 5D|चारों ओर · 5D|Envolvente · 5D
Мастерская|Workshop|工作室|कार्यशाला|Taller
Ангар|Hangar|机库|हैंगर|Hangar
Открытое пространство|Outdoors|户外|खुली जगह|Al aire libre
Кокон|Cocoon|环抱空间|कोकून|Envolvente
Собор|Cathedral|大教堂|कैथेड्रल|Catedral
Надень наушники и начни с тихой громкости|Use headphones and start at low volume|请戴上耳机，从低音量开始|हेडफ़ोन लगाएँ और धीमी आवाज़ से शुरू करें|Usa auriculares y empieza con el volumen bajo
Включить|Play|播放|चलाएँ|Iniciar
Продолжить|Resume|继续|जारी रखें|Continuar
Пауза|Pause|暂停|रोकें|Pausa
Показать окно|Show window|显示窗口|विंडो दिखाएँ|Mostrar ventana
Выход|Exit|退出|बाहर निकलें|Salir
Повторить|Retry|重试|फिर कोशिश करें|Reintentar
Сменить|Change|切换|बदलें|Cambiar
Меняю окружение…|Changing one sound…|正在切换声源…|ध्वनि बदल रही है…|Cambiando un sonido…
Любимые сочетания|Favorite mixes|收藏的组合|पसंदीदा मिश्रण|Mezclas favoritas
♥   Запомнить сочетание|♥   Save mix|♥   收藏组合|♥   मिश्रण सहेजें|♥   Guardar mezcla
Послушать|Listen|试听|सुनें|Escuchar
Удалить|Delete|删除|हटाएँ|Eliminar
Удалить сочетание из любимых?|Remove this mix from favorites?|从收藏中删除此组合？|पसंदीदा से यह मिश्रण हटाएँ?|¿Eliminar esta mezcla de favoritos?
Не удалось сохранить любимые сочетания.|Could not save favorites.|无法保存收藏。|पसंदीदा सहेजे नहीं जा सके।|No se pudieron guardar los favoritos.
Автовозврат выключен|Auto return off|自动返回已关闭|अपने आप वापसी बंद|Retorno automático desactivado
Между возвратами|Between visits|返回间隔|वापसी का अंतराल|Entre visitas
Слушать сочетание|Mix duration|播放时长|मिश्रण की अवधि|Duración de la mezcla
мин|min|分钟|मिनट|min
сек|sec|秒|सेकंड|s
Не удалось прочитать файл любимых.|Could not read favorites.|无法读取收藏。|पसंदीदा पढ़े नहीं जा सके।|No se pudieron leer los favoritos.
Настройки не сохранены.|Settings not saved.|设置未保存。|सेटिंग्स नहीं सहेजी गईं।|Ajustes sin guardar.
Жду окончания перехода|Waiting for transition|等待切换完成|बदलाव पूरा होने की प्रतीक्षा|Esperando la transición
Нажми «Включить»|Press Play|请点击播放|चलाएँ दबाएँ|Pulsa Iniciar
Сохранено сочетаний|Saved mixes|已收藏|सहेजे गए मिश्रण|Mezclas guardadas
Возврат по одному звуку|One sound changes at a time|每次切换一个声源|एक बार में एक ध्वनि बदलती है|Un sonido a la vez
Собираю любимое|Building favorite mix|正在载入收藏|पसंदीदा मिश्रण बन रहा है|Preparando la mezcla
Возвращаю фон|Restoring background|正在恢复背景音|पिछली ध्वनि लौट रही है|Recuperando el fondo
Любимое|Favorite mix|收藏组合|पसंदीदा मिश्रण|Mezcla favorita
Проверь устройство вывода|Check the output device|请检查输出设备|आउटपुट उपकरण जाँचें|Revisa la salida de audio
Ошибка подготовки звука|Audio setup failed|音频准备失败|ऑडियो शुरू नहीं हुआ|Error al preparar el audio
Вывод звука прерван|Audio interrupted|音频中断|ऑडियो बाधित|Audio interrumpido
Дизель|Diesel|柴油机|डीज़ल|Diésel
Фен|Dryer|吹风机|हेयर ड्रायर|Secador
Компрессор|Compressor|压缩机|कंप्रेसर|Compresor
Пылесос|Vacuum|吸尘器|वैक्यूम|Aspiradora
Вентилятор|Fan|风扇|पंखा|Ventilador
Турбина|Turbine|涡轮|टरबाइन|Turbina
Трансформатор|Transformer|变压器|ट्रांसफ़ॉर्मर|Transformador
Вытяжка|Extractor|排风扇|निकास पंखा|Extractor
Судовой мотор|Boat engine|船用发动机|नाव का इंजन|Motor marino
Электромотор|Electric motor|电动机|बिजली मोटर|Motor eléctrico
Генератор|Generator|发电机|जनरेटर|Generador
Воздуходувка|Blower|鼓风机|ब्लोअर|Soplador
Фен · тёплый|Warm dryer|暖风机|गर्म ड्रायर|Secador cálido
Пылесос · бас|Deep vacuum|低音吸尘器|गहरा वैक्यूम|Aspiradora grave
Фен · салон|Salon dryer|沙龙吹风机|सैलून ड्रायर|Secador de salón
Пылесос · циклон|Cyclone vacuum|旋风吸尘器|साइक्लोन वैक्यूम|Aspiradora ciclónica
Фен · мини|Mini dryer|迷你吹风机|मिनी ड्रायर|Minisecador
Пылесос · щётка|Brush vacuum|滚刷吸尘器|ब्रश वैक्यूम|Aspiradora con cepillo";
    public string T(string key){
        string[] values;
        return words.TryGetValue(key,out values)?values[Math.Max(0,language.SelectedIndex)]:key;
    }
    string Mix(string text){
        return String.Join(" / ",text.Split('/').Select(x=>T(x.Trim())).ToArray());
    }
    string failure;
    void Translate(){
        foreach(Control c in Controls)if(c.Tag is string)c.Text=T((string)c.Tag);
        int room=spaces.SelectedIndex,sel=list.SelectedIndex;
        string[] rooms={"Мастерская","Ангар","Открытое пространство","Кокон","Собор"};
        for(int i=0;i<rooms.Length;i++)spaces.Items[i]=T(rooms[i]);
        spaces.SelectedIndex=room;
        orbit.Text=T("Вокруг головы · 5D");
        change.Text=">>   "+T("Сменить");
        like.Text=T("♥   Запомнить сочетание");recall.Text=T("Послушать");remove.Text=T("Удалить");
        Populate();if(sel>=0)list.SelectedIndex=sel;
        Schedule();SyncLibrary();Transport();
    }
    void Transport(){
        play.Text=failure!=null?T("Повторить"):e.Playing?"Ⅱ   "+T("Пауза"):"▶   "+T(worker==null?"Включить":"Продолжить");
        info.Text=failure!=null?T(failure):worker==null?T("Надень наушники и начни с тихой громкости"):
            !e.Playing?T("Пауза"):e.Refresh?T("Меняю окружение…"):Mix(e.Description);
        SyncTray();
    }
}
