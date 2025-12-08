using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Plan
{
    /// <summary>
    /// Дисциплина БУПа
    /// </summary>
    public interface IDisciplineOfCoreCurriculum
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        long bup_dis_id { get; set; }
        /// <summary>
        /// ссылка на БУП
        /// </summary>
        long bup_dis_bup_id { get; set; }

        /// <summary>
        /// номер БУПа
        /// </summary>
        string bup_dis_bup_number { get; set; }
        /// <summary>
        /// ссылка на дисциплину
        /// </summary>
        long bup_dis_dis_id { get; set; }

        /// <summary>
        /// код дисциплины
        /// </summary>
        string bup_dis_code { get; set; }
        /// <summary>
        /// наименование дисциплины
        /// </summary>
        string bup_dis_name { get; set; }
        /// <summary>
        /// признак дисциплины по выбору 
        /// 0-Нет, 
        /// 1-Да(дисциплина по выбору), 
        /// 2-дисциплина, 
        /// Тип компоненты: 3-выборный
        /// Свойства дисциплины: 4-является заголовком группы дисциплин по выбору
        /// </summary>
        int bup_dis_is_elective { get; set; }

        /// <summary>
        /// трудоемкость дисциплины в ЗЕ
        /// </summary>
        double bup_dis_ze { get; set; }
        /// <summary>
        /// объем контактных часов
        /// </summary>
        double bup_dis_kontakt_hour {get; set;}

        /// <summary>
        /// общий объем часов
        /// </summary>
        double bup_dis_total_hour { get; set; }
        /// <summary>
        /// модуль
        /// </summary>
        int bup_dis_module { get; set; }

        /// <summary>
        /// ссылка на вид работ
        /// </summary>
        long bup_dis_work_type_id { get; set; }

        /// <summary>
        /// вид работ
        /// </summary>
        string bup_dis_work_type { get; set; }

        /// <summary>
        /// трудоемкость по виду работ в часах
        /// </summary>
        double bup_dis_work_volume { get; set; }
        

    }
}
