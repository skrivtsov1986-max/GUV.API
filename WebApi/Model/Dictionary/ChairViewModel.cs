namespace WebApi.Model.Dictionary
{
    /// <summary>
    /// Кафедра
    /// </summary>
    public class ChairViewModel
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        public long dep_id { get; set; }
        /// <summary>
        /// ссылка на факультет кафедры
        /// </summary>
        public long faculty_id { get; set; }
        /// <summary>
        /// код кафедры
        /// </summary>
        public string dep_code { get; set; }
        /// <summary>
        /// наименование кафедры
        /// </summary>
        public string dep_name { get; set; }
        /// <summary>
        /// аббревиатура кафедры
        /// </summary>
        public string dep_abbr { get; set; }
        /// <summary>
        /// uid кафедры
        /// </summary>
        public string dep_uid { get; set; }
        /// <summary>
        /// признак архивной кафедры(1-архивная, 0-действующая)
        /// </summary>
        int is_archived { get; set; }
    }
}
