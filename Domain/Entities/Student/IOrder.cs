using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Student
{
    /// <summary>
    /// Приказ
    /// </summary>
    public interface IOrder
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        long order_id { get; set; }
        /// <summary>
        /// номер приказа
        /// </summary>
        string order_doc_number { get; set; }
        /// <summary>
        /// дата приказа
        /// </summary>
        DateTime? order_doc_date { get; set; }
        /// <summary>
        /// заголовок приказа
        /// </summary>
        string order_doc_title { get; set; }
        /// <summary>
        /// код распорядительного действия(РПД например 30008.5)
        /// </summary>
        int order_action_code { get; set; }
        /// <summary>
        /// наименование распорядительного действия
        /// </summary>
        string order_action_name { get; set; }
        /// <summary>
        /// дата действия(поле DATE_RAS не совсем понятно назначение)
        /// </summary>
        DateTime? order_action_date_rpd { get; set; }
        /// <summary>
        /// "с даты" начало действия действия по РПД для периодических действий
        /// </summary>
        DateTime? order_action_from_date { get; set; }
        /// <summary>
        /// "по дату" начало действия действия по РПД для периодических действий
        /// </summary>
        DateTime? order_action_to_date { get; set; }
        /// <summary>
        /// ссылка на студента
        /// </summary>
        long order_stud_id { get; set; }
        /// <summary>
        /// рег.номер студента
        /// </summary>
        string order_stud_uns {  get; set; }
        /// <summary>
        /// БУП студента перед утверждения приказа
        /// </summary>
        long order_from_bup { get; set; }
        /// <summary>
        /// БУП студента после утверждения приказа
        /// </summary>
        long order_to_bup { get; set; }
        /// <summary>
        /// признак условного перевода(0 -- да, 1 -- нет)
        /// </summary>
        int order_is_uslper { get; set; }
        /// <summary>
        /// основание приказа
        /// </summary>
        string order_reson {  get; set; }

    }

   
}
