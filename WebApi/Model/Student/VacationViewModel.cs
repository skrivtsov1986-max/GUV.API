namespace WebApi.Model.Student
{
    /// <summary>
    /// Отпуск
    /// </summary>
    public class VacationViewModel
    {


        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        public long vacation_id { get; set; }
        /// <summary>
        /// ссылка на студента
        /// </summary>
        public long vacation_stud_id { get; set; }
        /// <summary>
        /// ФИО студента
        /// </summary>
        public string vacation_stud_fio { get; set; }
        /// <summary>
        /// вид отпуска
        /// </summary>
        public string vacation_type { get; set; }
        /// <summary>
        /// дата начала отпуска
        /// </summary>
        public DateTime? vacation_date_from { get; set; }
        /// <summary>
        /// плановая дата окончания отпуска
        /// </summary>
        public DateTime? vacation_date_to_plan { get; set; }
        /// <summary>
        /// фактическая дата окончания отпуска
        /// </summary>
        public DateTime? vacation_date_to_fact { get; set; }
        /// <summary>
        /// номер приказа о предоставлении отпуска
        /// </summary>
        public string vacation_doc_number { get; set; }
        /// <summary>
        /// дата приказа о предоставлении отпуска
        /// </summary>
        public DateTime? vacation_doc_date { get; set; }
        /// <summary>
        /// признак не закрытого отпуска (фактическая дата окончания пустая, или еще не наступила)
        /// </summary>
        public int vacation_is_active { get; set; }
    }
}
