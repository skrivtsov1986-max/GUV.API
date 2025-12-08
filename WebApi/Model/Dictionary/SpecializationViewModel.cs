namespace WebApi.Model.Dictionary
{
    /// <summary>
    ///  Профили/Специализации
    /// </summary>
    public class SpecializationViewModel
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        public long specialzation_id { get; set; }
        /// <summary>
        /// код
        /// </summary>
        public string specialzation_code { get; set; }
        /// <summary>
        /// наименование профиля/специализации
        /// </summary>
        public string specialzation_name { get; set; }
        /// <summary>
        /// аббревиатура профиля/специализации
        /// </summary>
        public string specialzation_abbr { get; set; }
        /// <summary>
        /// наименование профиля/специализации на английском
        /// </summary>
        public string specialzation_name_eng { get; set; }
        /// <summary>
        /// ссылка на направление/специальность
        /// </summary>
        long specialty_id { get; set; }
    }
}
