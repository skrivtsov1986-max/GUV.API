namespace WebApi.Model.Dictionary
{
    /// <summary>
    /// Академическая группа
    /// </summary>
    public class GroupViewModel
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        public long studgroup_id { get; set; }
        /// <summary>
        /// номер академической группы
        /// </summary>
        public string studgroup_number { get; set; }
        /// <summary>
        /// наименование академической группы группы
        /// </summary>
        public string studgroup_name { get; set; }
        /// <summary>
        /// курс академической группы
        /// </summary>
        public int studgroup_course { get; set; }
        /// <summary>
        /// год поступления академической группы
        /// </summary>
        public int studgroup_year_start { get; set; }
        /// <summary>
        /// плановое число студентов в академической группы
        /// </summary>
        public int studgroup_num_stud { get; set; }
        /// <summary>
        /// фактическое число студентов в академической группы
        /// </summary>
        public int studgroup_num_stud_fact { get; set; }
        /// <summary>
        /// ссылка на форму обучения академической группы 
        /// (0-очное обучение, 
        /// 1-заочное обучение, 
        /// 2-очно-заочное обучение, 
        /// 3-самообразование, 
        /// 4-сетевая форма)
        /// </summary>
        public int studgroup_edu_form_id { get; set; }
        /// <summary>
        /// ссылка на факультет академической группы
        /// </summary>
        public long studgroup_faculty_id { get; set; }
        /// <summary>
        /// ссылка на направление подготовки академической группы
        /// </summary>
        public long studgroup_spetiality_id { get; set; }
        /// <summary>
        /// ссылка на специализацию академической группы
        /// </summary>
        public long studgroup_spetialization_id { get; set; }
        /// <summary>
        /// признак архивной академической группы (1-архивная, 0-действующая)
        /// </summary>
        public int studgroup_is_archived { get; set; }
    }
}
