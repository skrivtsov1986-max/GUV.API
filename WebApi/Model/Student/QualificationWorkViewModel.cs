namespace WebApi.Model.Student
{
    /// <summary>
    /// КР / ВКР
    /// КР - Курсовая работа 
    /// ВКР - Выпускная квалификационная работа
    /// </summary>
    public class QualificationWorkViewModel
    {
        /// <summary>
        /// уникальный идентификатор работы
        /// </summary>
        public long diploma_id { get; set; }
        /// <summary>
        /// ссылка на студента
        /// </summary>
        public long diploma_stud_id { get; set; }
        /// <summary>
        /// ФИО студента
        /// </summary>
        public string diploma_stud_fio { get; set; }
        /// <summary>
        /// учебный год работы
        /// </summary>
        public int diploma_work_year { get; set; }
        /// <summary>
        /// тема работы
        /// </summary>
        public string diploma_work_theme { get; set; }
        /// <summary>
        ///  ФИО руководителя работы
        /// </summary>
        public string diploma_head_fio { get; set; }
        /// <summary>
        /// UID руководителя работы
        /// </summary>
        public string diploma_head_uid { get; set; }
        /// <summary>
        /// оценка за работу
        /// </summary>
        public string diploma_work_mark { get; set; }
        /// <summary>
        /// вид работы(KR - курсовые работы и курсовые проекты; VKR - выпускные квалификационные работы)
        /// </summary>
        public string diploma_work_type { get; set; }
        /// <summary>
        /// признак архивности работы, если была замена темы(1-архивная, 0-действующая)
        /// </summary>
        public int diploma_is_archiv { get; set; }
    }
}
