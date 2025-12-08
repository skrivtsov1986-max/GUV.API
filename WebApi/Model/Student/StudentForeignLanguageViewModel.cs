namespace WebApi.Model.Student
{
    /// <summary>
    /// Иностранные языки студентов
    /// </summary>
    public class StudentForeignLanguageViewModel
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        public long foreign_lang_id { get; set; }
        /// <summary>
        /// ссылка на студента
        /// </summary>
        public long foreign_lang_stud_id { get; set; }
        /// <summary>
        /// ФИО студента
        /// </summary>
        public string foreign_lang_stud_fio { get; set; }
        /// <summary>
        /// ссылка на иностранный язык
        /// </summary>
        public long foreign_lang_language_id { get; set; }
        /// <summary>
        /// наименование иностранного языка
        /// </summary>
        public string foreign_lang_language_name { get; set; }
        /// <summary>
        /// приоритет иностранного языка
        /// </summary>
        public int foreign_lang_priority { get; set; }

    }
}
