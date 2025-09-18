using Microsoft.PowerBI.Api;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace elmon1606301406.Models
{
    public partial class manage_equipment_bunker
    {
        public string Puskatel1 { get;  set;}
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

        public string object_name_s { get; set; }
        public string pusk_state { get; set; }
        public int pusk_id { get; set; }
        public string outputmessage { get; set; }

        /*Хранят сообщение о фактическом и реальном значечии девайса*/
        public string factStartDevice { get; set;}
        public string realyStartDevice { get; set;}
        /*Хранят значение для блокировки кнопок на форме управления нагрузкой*/
        public string puskatel1_form_off { get; set; }  //true - если заблокирована, false - не заблокирована.
        public string puskatel1_form_on { get; set; }
        public IReport Report { get; set; }

        public string AccessToken { get; set; }
        public string Name { get; set; }
    }

    public partial class manage_equipment_bunker_s
    {
        public string object_name { get; set; }
        
   }
    
    public partial class v_device_Model
    {
        public string object_name { get; set; }
        public string DT { get; set; }
        public string description { get; set; }
        public string address { get; set; }
        public string detailed_desc { get; set; }
        public string status_name { get; set; }
        public string mes_text { get; set; }
    }

    public partial class Message
    {
        public string object_name { get; set; }
        public string mes_type { get; set; }
        public string mes_text { get; set; }
        public string DT { get; set; }
        public string status_name { get; set; }
        public string ID { get; set; }
        public string hidden { get; set; }
    }

    public partial class Message_to_edit
    {
        public string object_name { get; set; }
        public string ID { get; set; }
        public string status_name { get; set; }
        public string mes_text { get; set; }
        public string hidden { get; set; }
        public string comment_on_close { get; set; }
        public string DT { get; set; }

        public Message_to_edit(string oname, string id, string sname, string mtext, string datetime, string hide)
        {
            object_name = oname;
            ID = id;
            status_name = sname;
            mes_text = mtext;
            DT = datetime;
            hidden = hide;
        }

        public Message_to_edit()
        {
            object_name = "";
            ID = "0";
            status_name = "";
            mes_text = "";
            DT = "";
            hidden = "";
        }
    }

    public partial class bpower_Model
    {
        public string min_in { get; set; }
        public string max_in { get; set; }
        public string min_out { get; set; }
        public string max_out { get; set; }
        public string min_leak { get; set; }
        public string max_leak { get; set; }
    }

    public partial class belmeter_Model
    {
        public string min_MetU { get; set; }
        public string min_MetI { get; set; }
        public string min_MetPwr { get; set; }
        public string max_MetU { get; set; }
        public string max_MetI { get; set; }
        public string max_MetPwr { get; set; }
    }

    public partial class bverticality_Model
    {
        public string min_Vert { get; set; }
        public string max_Vert { get; set; }
    }

    public partial class Editable_Model
    {
        public string object_name { get; set; }
        public string description { get; set; }
        public string address { get; set; }
        public string detailed_desc { get; set; }
        public string GEO { get; set; }
        public string desc_elmeter1 { get; set; }
        public string desc_elmeter2 { get; set; }
        public string desc_elmeter3 { get; set; }
        public string Tcon { get; set; }          //Интервал выхода на связь в минутах при нормальной работе
        public string TconEmerg { get; set; }     //Интервал выхода на связь в минутах при аварии
        public string MetTcon { get; set; }       //Интервал опроса электрических счетчиков в секундах при нормальной работе
        public string MetTconWarn { get; set; }   //Интервал опроса электрических счетчиков в миллисекундах при предупреждении
        public string VertTcon { get; set; }      //Интервал опроса датчика вертикальности в миллисекундах
        public string AddrBro1 { get; set; }      //Адрес брокера основной   (имя или ip адрес)
        public string AddrBro2 { get; set; }      //Адрес брокера резервный (имя или ip адрес)
        public string KondTDelt { get; set; }     //Разница температуры между входом и выходом на кондиционере для  признания аварии кондиционера.
        public string KondTAnaliz { get; set; }   //Время в течении которого анализируется разница температуры кондиционера после его включения (МИНУТ).
        public string ObogrevTon { get; set; }    //Температура, при которой включается обогреватель.
        public string GazPorog { get; set; }      //Значение датчика газа, при котором включается вентиляция на вытяжку (верхний софт по этому значению пишет в базу ALARM).
        public string TimeDisconnectDevice { get; set; }   //Значение интервала времени, который является эталонным значением в сравнении между последней активностью устройства и текущим временем для того чтобы в случае превышения этого значения создать событие авария.
        public string email_address { get; set; }       //Адрес электронной почты, на которую будут рассылаться 
        public string SNMP_address { get; set; }        //Адрес snmp для отправки пакетов по этому протоколу 
        public bpower_Model alert_boundaries = new bpower_Model();
        public bpower_Model Alert_boundaries
        {
            get
            {
                return alert_boundaries;
            }

            set
            {
                alert_boundaries = value;
            }
        }
        private bpower_Model crash_boundaries = new bpower_Model();
        public bpower_Model Crash_boundaries
        {
            get
            {
                return crash_boundaries;
            }

            set
            {
                crash_boundaries = value;
            }
        }
        private belmeter_Model alert_boundaries_belmeter = new belmeter_Model();
        public belmeter_Model Alert_boundaries_belmeter
        {
            get
            {
                return alert_boundaries_belmeter;
            }

            set
            {
                alert_boundaries_belmeter = value;
            }
        }

        private belmeter_Model crash_boundaries_belmeter = new belmeter_Model();
        public belmeter_Model Crash_boundaries_belmeter
        {
            get
            {
                return crash_boundaries_belmeter;
            }

            set
            {
                crash_boundaries_belmeter = value;
            }
        }

        private bverticality_Model crash_verticality = new bverticality_Model();
        public bverticality_Model Crash_verticality
        {
            get
            {
                return crash_verticality;
            }

            set
            {
                crash_verticality = value;
            }
        }

        private bverticality_Model alert_verticality = new bverticality_Model();
        public bverticality_Model Alert_verticality
        {
            get
            {
                return alert_verticality;
            }

            set
            {
                alert_verticality = value;
            }
        }
        public string flag { get; set; }

    }
}