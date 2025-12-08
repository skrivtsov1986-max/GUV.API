namespace WebApi.Model.Dictionary
{
    /// <summary>
    /// Факультет
    /// </summary>
    public class FacultyViewModel
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        public long faculty_id { get; set; }
        /// <summary>
        /// код факультета
        /// </summary>
        public string faculty_code { get; set; }
        /// <summary>
        /// наименование факультета
        /// </summary>
        public string faculty_name { get; set; }
        /// <summary>
        /// аббревиатура факультета
        /// </summary>
        public string faculty_abbr { get; set; }
        /// <summary>
        /// uid факультета
        /// </summary>
        public string faculty_uid { get; set; }
        /// <summary>
        /// признак архивного факультета (1-архивная, 0-действующая)
        /// </summary>
        public int is_archived { get; set; }
        /// <summary>
        /// признак филиала (1-филиал, 0-факультет)
        /// </summary>
        public int is_filial { get; set; }
    }
}
