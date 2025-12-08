namespace WebApi.Model.Student
{
    /// <summary>
    /// Рейтинг студентов
    /// </summary>
    public class MarkViewModel
    {
        /// <summary>
        /// идентификатор ведомости
        /// </summary>
        public long list_id { get; set; }
        public long marks_id { get; set; }
        /// <summary>
        /// номер ведомости
        /// </summary>
        public string list_doc_num { get; set; } = "";
        /// <summary>
        /// дата ведомости
        /// </summary>
        public DateTime? list_doc_date { get; set; } = null;
        /// <summary>
        /// учебный год ведомости
        /// </summary>
        public int list_edu_year { get; set; }
        /// <summary>
        /// курс
        /// </summary>
        public int list_course { get; set; }
        /// <summary>
        /// семестр
        /// </summary>
        public int list_semestr { get; set; }
        /// <summary>
        /// модуль
        /// </summary>
        public int list_module { get; set; }
        /// <summary>
        /// идентификатор дисциплины
        /// </summary>
        public long list_discipline_id { get; set; }
        /// <summary>
        /// наименование дисциплины
        /// </summary>
        public string list_discipline_name { get; set; } = "";
        /// <summary>
        /// трудоемкость дисциплины в часах
        /// </summary>
        public double list_hours { get; set; }
        /// <summary>
        /// трудоемкость дисциплины в ЗЕ
        /// </summary>
        public decimal list_zet { get; set; }
        /// <summary>
        /// идентификатор типа контроля
        /// </summary>
        public int list_control_type_id { get; set; }
        /// <summary>
        /// тип контроля
        /// </summary>
        public string list_control_type { get; set; } = "";
        /// <summary>
        /// признак пересдачи.Значения ['Основная', 'Пересдача']
        /// </summary>
        public string list_is_retake { get; set; } = "";
        /// <summary>
        /// идентификатор РУПа
        /// </summary>
        public long list_rup_id { get; set; }
        /// <summary>
        /// рег.номер РУПа
        /// </summary>
        public string list_rup_reg_num { get; set; } = "";
        /// <summary>
        /// Идентификатор академической группы
        /// </summary>
        public long list_studgroup_id { get; set; }
        /// <summary>
        /// Академическая группа в БД ГУВ (идентификатор, наименование)
        /// </summary>
        public string list_studgroup_number { get; set; } = "";
        /// <summary>
        /// Академическая группа в ЕИС (идентификатор, наименование)
        /// </summary>
        public string list_studgroup_name { get; set; } = "";
        /// <summary>
        /// идентификатор студента
        /// </summary>
        public long mark_stud_id { get; set; }
        /// <summary>
        /// рег.номер студента
        /// </summary>
        public string mark_stud_uns { get; set; } = "";
        /// <summary>
        /// ФИО преподавателя
        /// </summary>
        public string mark_lec_FIO { get; set; } = "";
        /// <summary>
        /// идентификатор преподавателя
        /// </summary>
        public long mark_lec_person_id { get; set; }
        /// <summary>
        /// UID преподавателя
        /// </summary>
        public string mark_lec_uid { get; set; } = "";
        /// <summary>
        /// оценка студента (ТК) по стобалльной шкале
        /// </summary>
        public int mark_TK_1 { get; set; }
        /// <summary>
        /// оценка студента (РС) по стобалльной шкале
        /// </summary>
        public int mark_TK_2 { get; set; }
        /// <summary>
        /// оценка студента за зачет/экзамен по стобалльной шкале
        /// </summary>
        public int mark_exam_ball { get; set; }
        /// <summary>
        /// итоговая оценка студента по стобалльной шкале
        /// </summary>
        public int mark_total_ball { get; set; }
        /// <summary>
        /// оценка по 5 - балльной шкале
        /// </summary>
        public int mark_5_ball { get; set; }
        /// <summary>
        /// наименование оценки, например: 5 (отлично), зачтено
        /// </summary>
        public string mark_name { get; set; } = "";
        /// <summary>
        /// дата оценки
        /// </summary>
        public DateTime? mark_date { get; set; } = null;
    }
}
