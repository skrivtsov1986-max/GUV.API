namespace WebApi.Model.Student
{
    /// <summary>
    /// Группы инвалидности
    /// </summary>
    public class DisabilityGroupViewModel
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        public long inv_group_id   { get; set; }
        /// <summary>
        /// код группы инвалидности
        /// </summary>
        public string inv_group_code { get; set; }
        /// <summary>
        /// наименование
        /// </summary>
        public string inv_group_name { get; set; } 

    }
}
