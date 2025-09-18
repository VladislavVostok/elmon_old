using System;

namespace elmon1606301406.Models
{

    public class SettingsToDevice
    {
        public string object_name { get; set; }
        public DateTime LastConnStateUpdatedTime { get; set; }
        public DateTime LastSendSettingsTime { get; set; }
        public int Puskatel1 { get; set; }
    }
    public class Tset_up
    {
        public string object_name { get; set; }
        public DateTime DT { get; set; }
        public DateTime EventProcessedUtcTime { get; set; }
        public string Tcon { get; set; }
        public string TconEmerg { get; set; }
        public string MetTcon { get; set; }
        public string MetTconWarn { get; set; }
        public string UEmergMin { get; set; }
        public string UEmergMax { get; set; }
        public string UWarnMin { get; set; }
        public string UWarnMax { get; set; }
        public string VertTcon { get; set; }
        public string VertEmergMin { get; set; }
        public string VertEmergMax { get; set; }
        public string VertWarnMin { get; set; }
        public string VertWarnMax { get; set; }
        public string AddrBro1 { get; set; }
        public string AddrBro2 { get; set; }
        public string PwrEmergMin { get; set; }
        public string PwrEmergMax { get; set; }
        public string PwrWarnMin { get; set; }
        public string PwrWarnMax { get; set; }
        public string IEmergMin { get; set; }
        public string IEmergMax { get; set; }
        public string IWarnMin { get; set; }
        public string IWarnMax { get; set; }
        public string LeakEmergMax { get; set; }
        public string LeakWarnMax { get; set; }
        public string UInEmergMin { get; set; }
        public string UInEmergMax { get; set; }
        public string UOutEmergMin { get; set; }
        public string UOutEmergMax { get; set; }
        public string UOutWarnMin { get; set; }
        public string UOutWarnMax { get; set; }
        public string UInWarnMin { get; set; }
        public string UInWarnMax { get; set; }
        public string KondTDelt { get; set; }
        public string KondTAnaliz { get; set; }
        public string ObogrevTon { get; set; }
        public string GazPorog { get; set; }
        public int id { get; set; }
        public int isProcessed { get; set; }
        public int isSettings { get; set; }
    }
    public class Tbunker
    {
        public string object_name { get; set; }
        public DateTime DT { get; set; }
        public DateTime EventProcessedUtcTime { get; set; }
        public string tnar1 { get; set; }
        public string HUMnar1 { get; set; }
        public string Tin1 { get; set; }
        public string HUMin1 { get; set; }
        public string Gas { get; set; }
        public string Luk { get; set; }
        public string Fire { get; set; }
        public string Water1 { get; set; }
        public string Water2 { get; set; }
        public string AkkBunker { get; set; }
        public int id { get; set; }
        public int isProcessed { get; set; }
    }
    public class Tbunker_kond
    {
        public string object_name { get; set; }
        public DateTime DT { get; set; }
        public DateTime EventProcessedUtcTime { get; set; }
        public string TKondin1 { get; set; }
        public string HUMkondin1 { get; set; }
        public string TKondout1 { get; set; }
        public string HUMkondout1 { get; set; }
        public string TKondin2 { get; set; }
        public string HUMkondin2 { get; set; }
        public string TKondout2 { get; set; }
        public string HUMkondout2 { get; set; }
        public string KondStat1 { get; set; }
        public string KondStat2 { get; set; }
        public string Obogrev1 { get; set; }
        public string Obogrev2 { get; set; }
        public int id { get; set; }
        public int isProcessed { get; set; }
    }
    public class Tcontroller
    {
        public string object_name { get; set; }
        public DateTime DT { get; set; }
        public DateTime EventProcessedUtcTime { get; set; }
        public int GSM { get; set; }
        public int Akk { get; set; }
        public int Temp1 { get; set; }
        public int id { get; set; }
        public string DCIN { get; set; }
        public string isProcessed { get; set; }
    }
    public class Tverticality
    {
        public string object_name { get; set; }
        public DateTime DT { get; set; }
        public DateTime EventProcessedUtcTime { get; set; }
        public string SensTyp { get; set; }
        public int Vert { get; set; }
        public int Vertmin { get; set; }
        public int Vertmax { get; set; }
        public int id { get; set; }
        public int isProcessed { get; set; }
    }
    public class Bverticality
    {
        public int mes_type { get; set; }
        public int min_Vert_0 { get; set; }
        public int max_Vert_0 { get; set; }
        public int min_Vert_1 { get; set; }
        public int max_Vert_1 { get; set; }
        public string object_name { get; set; }
        public int id { get; set; }
    }
    public class Tsecurity
    {
        public string object_name { get; set; }
        public DateTime DT { get; set; }
        public DateTime EventProcessedUtcTime { get; set; }
        public int Door { get; set; }
        public int id { get; set; }
        public int isProcessed { get; set; }
    }
    public class Tpower
    {
        public int max_leak_b { get; set; }
        public string object_name { get; set; }
        public DateTime DT { get; set; }
        public DateTime EventProcessedUtcTime { get; set; }
        public string in0a { get; set; }
        public string in0b { get; set; }
        public string in0c { get; set; }
        public string in1a { get; set; }
        public string in1b { get; set; }
        public string in1c { get; set; }
        public string out1a { get; set; }
        public string out1b { get; set; }
        public string out1c { get; set; }
        public string out2a { get; set; }
        public string out2b { get; set; }
        public string out2c { get; set; }
        public string out3a { get; set; }
        public string out3b { get; set; }
        public string out3c { get; set; }
        public string leak { get; set; }
        public string leakmin { get; set; }
        public string leakmax { get; set; }
        public string Puskatel1 { get; set; }
        public int id { get; set; }
        public int isProcessed { get; set; }
    }
    public class Telmeter
    {
        public string object_name { get; set; }
        public DateTime DT { get; set; }
        public DateTime EventProcessedUtcTime { get; set; }
        public int MetID { get; set; }
        public float MetUa { get; set; }
        public float MetUb { get; set; }
        public float MetUc { get; set; }
        public float MetUmaxa { get; set; }
        public float MetUmaxb { get; set; }
        public float MetUmaxc { get; set; }
        public float MetUmina { get; set; }
        public float MetUminb { get; set; }
        public float MetUminc { get; set; }
        public float MetIa { get; set; }
        public float MetIb { get; set; }
        public float MetIc { get; set; }
        public float MetImaxa { get; set; }
        public float MetImaxb { get; set; }
        public float MetImaxc { get; set; }
        public float MetImina { get; set; }
        public float MetIminb { get; set; }
        public float MetIminc { get; set; }
        public float MetPwra { get; set; }
        public float MetPwrb { get; set; }
        public float MetPwrc { get; set; }
        public int MetStatea { get; set; }
        public int MetStateb { get; set; }
        public int MetStatec { get; set; }
        public int id { get; set; }
        public int isProcessed { get; set; }
    }

    public class MetricsMessages
    {
        public string object_name { get; set; }
        public string message_class { get; set; }
        public int mess_type { get; set; }
        public int status_id { get; set; }
        public DateTime DT { get; set; }
        public DateTime DT_LastEvent { get; set; }
        public int id { get; set; }
        public int class_id { get; set; }
    }

    public class Belmeter
    {
        public string object_name { get; set; }
        public int min_MetU_0 { get; set; }
        public int min_MetI_0 { get; set; }
        public int min_MetPwr_0 { get; set; }
        public int max_MetU_0 { get; set; }
        public int max_MetI_0 { get; set; }
        public int max_MetPwr_0 { get; set; }
        public int min_MetU_1 { get; set; }
        public int min_MetI_1 { get; set; }
        public int min_MetPwr_1 { get; set; }
        public int max_MetU_1 { get; set; }
        public int max_MetI_1 { get; set; }
        public int max_MetPwr_1 { get; set; }
        public int isProcessed { get; set; }
    }
    public class Tcontrol
    {
        public string object_name { get; set; }
        public DateTime DT { get; set; }
        public DateTime EventProcessedUtcTime { get; set; }
        public string PozharAvto { get; set; }
        public string Mayak1 { get; set; }
        public string Mayak2 { get; set; }
        public string Svet { get; set; }
        public string KlimatAvto { get; set; }
        public string Nasos1 { get; set; }
        public string Nasos2 { get; set; }
        public string Vent1 { get; set; }
        public string Vent2 { get; set; }
        public string Zasl1 { get; set; }
        public string Zasl2 { get; set; }
        public string Nagrev1 { get; set; }
        public string Nagrev2 { get; set; }
        public string Kond1 { get; set; }
        public string Kond2 { get; set; }
        public int id { get; set; }
        public int isProcessed { get; set; }
        public int isSettings { get; set; }
    }

    public class DeviceDisconnect
    { 
        public string object_name { get; set; }
        public int PerionTimeDesconDev { get; set; }
        public DateTime LastTimeController { get; set; }
    }

    public class DeviceUpdateFromDB {
        public string object_name;
    }

    public class PuskatelInfo {
        public string object_name { get; set; }
        public string Puskatel1 { get; set; }
    }

    public class CountAlarm {
        public string object_name { get; set; }
        public int CountError { get; set; }
        public int CountProcess { get; set; }
    }

}