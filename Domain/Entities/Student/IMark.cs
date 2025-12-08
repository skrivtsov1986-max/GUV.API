using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Student
{
    /// <summary>
    /// Оценки
    /// </summary>
    public interface IMark
    {
        /// <summary>
        /// идентификатор ведомости
        /// </summary>
        long list_id { get; set; }
        long marks_id { get; set; }
        /// <summary>
        /// номер ведомости
        /// </summary>
        string list_doc_num { get; set; }
        /// <summary>
        /// дата ведомости
        /// </summary>
        DateTime? list_doc_date { get; set; } 
        /// <summary>
        /// учебный год ведомости
        /// </summary>
        int list_edu_year { get; set; }
        /// <summary>
        /// курс
        /// </summary>
        int list_course { get; set; }
        /// <summary>
        /// семестр
        /// </summary>
        int list_semestr { get; set; }
        /// <summary>
        /// модуль
        /// </summary>
        int list_module { get; set; }
        /// <summary>
        /// идентификатор дисциплины
        /// </summary>
        long list_discipline_id { get; set; }
        /// <summary>
        /// наименование дисциплины
        /// </summary>
        string list_discipline_name { get; set; }
        /// <summary>
        /// трудоемкость дисциплины в часах
        /// </summary>
        double list_hours { get; set; }
        /// <summary>
        /// трудоемкость дисциплины в ЗЕ
        /// </summary>
        decimal list_zet { get; set; }
        /// <summary>
        /// идентификатор типа контроля
        /// </summary>
        int list_control_type_id { get; set; }
        /// <summary>
        /// тип контроля
        /// </summary>
        string list_control_type { get; set; }
        /// <summary>
        /// признак пересдачи.Значения ['Основная', 'Пересдача']
        /// </summary>
        string list_is_retake { get; set; } 
        /// <summary>
        /// идентификатор РУПа
        /// </summary>
        long list_rup_id { get; set; }
        /// <summary>
        /// рег.номер РУПа
        /// </summary>
        string list_rup_reg_num { get; set; }
        /// <summary>
        /// Идентификатор академической группы
        /// </summary>
        long list_studgroup_id { get; set; }
        /// <summary>
        /// Академическая группа в БД ГУВ (идентификатор, наименование)
        /// </summary>
        string list_studgroup_number { get; set; }
        /// <summary>
        /// Академическая группа в ЕИС (идентификатор, наименование)
        /// </summary>
        string list_studgroup_name { get; set; } 
        /// <summary>
        /// идентификатор студента
        /// </summary>
        long mark_stud_id { get; set; }
        /// <summary>
        /// рег.номер студента
        /// </summary>
        string mark_stud_uns { get; set; }
        /// <summary>
        /// ФИО преподавателя
        /// </summary>
        string mark_lec_FIO { get; set; }
        /// <summary>
        /// идентификатор преподавателя
        /// </summary>
        long mark_lec_person_id { get; set; }
        /// <summary>
        /// UID преподавателя
        /// </summary>
        string mark_lec_uid { get; set; } 
        /// <summary>
        /// оценка студента (ТК) по стобалльной шкале
        /// </summary>
        int mark_TK_1 { get; set; }
        /// <summary>
        /// оценка студента (РС) по стобалльной шкале
        /// </summary>
        int mark_TK_2 { get; set; }
        /// <summary>
        /// оценка студента за зачет/экзамен по стобалльной шкале
        /// </summary>
        int mark_exam_ball { get; set; }
        /// <summary>
        /// итоговая оценка студента по стобалльной шкале
        /// </summary>
        int mark_total_ball { get; set; }
        /// <summary>
        /// оценка по 5 - балльной шкале
        /// </summary>
        int mark_5_ball { get; set; }
        /// <summary>
        /// наименование оценки, например: 5 (отлично), зачтено
        /// </summary>
        string mark_name { get; set; }
        /// <summary>
        /// дата оценки
        /// </summary>
        DateTime? mark_date { get; set; }

    }
}
