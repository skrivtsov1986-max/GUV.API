namespace WebApi.Model.Plan
{
    /// <summary>
    /// Группа БУПа
    /// </summary>
    public class GroupOfCoreCurriculumViewModel
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        public long bup_studgroup_id { get; set; }
        /// <summary>
        /// ссылка на БУП
        /// </summary>
        public long bup_studgroup_bup_id { get; set; }
        /// <summary>
        /// номер БУПа
        /// </summary>
        public string bup_studgroup_bup_number { get; set; }
        /// <summary>
        /// ссылка на академическую группу
        /// </summary>
        public long bup_studgroup_group_id { get; set; }
        /// <summary>
        /// номер академической группы
        /// </summary>
        public string bup_studgroup_group_number { get; set; }
        /// <summary>
        /// наименование академической группы
        /// </summary>
        string bup_studgroup_group_name { get; set; }
    }
}
