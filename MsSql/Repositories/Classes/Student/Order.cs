using Domain.Entities.Student;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MsSql.Repositories.Classes.Student
{
    /// <summary>
    /// Приказы
    /// order_id -- уникальный идентификатор записи
    /// order_doc_number -- номер приказа
    /// order_doc_date -- дата приказа
    /// order_doc_title -- заголовок приказа
    /// order_action_code -- код распорядительного действия(РПД например 30008.5)
    /// order_action_name -- наименование распорядительного действия
    /// order_action_date_rpd  -- дата действия(поле DATE_RAS не совсем понятно назначение)
    /// order_action_from_date -- "с даты" начало действия действия по РПД для периодических действий
    /// order_action_to_date -- "по дату" начало действия действия по РПД для периодических действий
    /// order_stud_id -- ссылка на студента
    /// order_stud_uns -- рег.номер студента
    /// order_from_bup -- БУП студента перед утверждения приказа
    /// order_to_bup -- БУП студента после утверждения приказа
    /// order_is_uslper -- признак условного перевода(0 -- да, 1 -- нет)
    /// order_reson -- основание приказа
    /// </summary>
    public class Order : IOrder
    {
        public long order_id { get; set; }
        public string order_doc_number { get; set; } = "";
        public DateTime? order_doc_date { get; set; } = null;
        public string order_doc_title { get; set; } = "";
        public int order_action_code { get; set; }
        public string order_action_name { get; set; } = "";
        public DateTime? order_action_date_rpd { get; set; } = null;
        public DateTime? order_action_from_date { get; set; } = null;
        public DateTime? order_action_to_date { get; set; } = null;
        public long order_stud_id { get; set; }
        public string order_stud_uns { get; set; } = "";
        public long order_from_bup { get; set; }
        public long order_to_bup { get; set; }
        public int order_is_uslper { get; set; }
        public string order_reson { get; set; } = "";

    }
}
