namespace WebApi.Model.Dictionary
{
    /// <summary>
    /// Вид работ
    /// </summary>
    public class KindOfWorkViewModel
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        public long kind_of_work_id { get; set; }
        /// <summary>
        /// код вида работ
        /// </summary>
        public string kind_of_work_code { get; set; }
        /// <summary>
        /// наименование вида работ
        /// </summary>
        public string kind_of_work_name { get; set; }
        /// <summary>
        /// аббревиатура вида работ
        /// </summary>
        public string kind_of_work_abbr { get; set; }
    }
}
