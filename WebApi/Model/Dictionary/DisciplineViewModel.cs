namespace WebApi.Model.Dictionary
{
    /// <summary>
    /// Дисциплины
    /// </summary>
    public class DisciplineViewModel
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        public long discipline_id { get; set; }
        /// <summary>
        /// код дисциплины
        /// </summary>
        public string discipline_code { get; set; } = "";
        /// <summary>
        /// наименование дисциплины
        /// </summary>
        public string discipline_name { get; set; } = "";
        /// <summary>
        /// аббревиатура дисциплины
        /// </summary>
        public string discipline_abbr { get; set; } = "";
        /// <summary>
        /// наименование дисциплины на английском
        /// </summary>
        public string discipline_name_eng { get; set; } = "";
        /// <summary>
        /// признак архивной дисциплины (1-архивная, 0-действующая)
        /// </summary>
        public int discipline_is_archived { get; set; }
    }
}
