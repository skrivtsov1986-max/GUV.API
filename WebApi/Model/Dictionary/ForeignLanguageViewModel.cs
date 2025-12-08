namespace WebApi.Model.Dictionary
{
    /// <summary>
    /// Иностранные языки студентов
    /// </summary>
    public class ForeignLanguageViewModel
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        public long foreign_language_id { get; set; }
        /// <summary>
        /// код иностранного языка
        /// </summary>
        public string foreign_language_code { get; set; }
        /// <summary>
        /// наименование иностранного языка
        /// </summary>
        public string foreign_language_name { get; set; }
    }
}
