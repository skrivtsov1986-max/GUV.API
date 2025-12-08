namespace WebApi.Model.Dictionary
{
    /// <summary>
    /// Направления подготовки/специальности
    /// </summary>
    public class SpecialityViewModel
    {
        /// <summary>
        ///  уникальный идентификатор записи
        /// </summary>
        public long specialty_id { get; set; }
        /// <summary>
        /// код
        /// </summary>
        public string specialty_code { get; set; }
        /// <summary>
        /// наименование направления/специальности
        /// </summary>
        public string specialty_name { get; set; }
        /// <summary>
        /// аббревиатура направления/специальности
        /// </summary>
        public string specialty_abbr { get; set; }
        /// <summary>
        /// наименование направления/специальности на английском
        /// </summary>
        public string specialty_name_eng { get; set; }
        /// <summary>
        /// тип элемента(0-нет, 1-специальность, 2-направление, 3-УГС, 4-группа научных специальностей)
        /// </summary>
        public string specialty_type { get; set; }
        /// <summary>
        /// код уровня образования 0-Высшее образование - специалитет, 1-Высшее образование - бакалавриат, 2-Высшее образование - магистратура, 3-Среднее профессиональное образование, 5-Высшее образование - аспирантура, 9-Высшее образование - ординатура
        /// </summary>
        public short specialty_edu_level_id { get; set; }
        /// <summary>
        /// родительский элемент
        /// </summary>
        public long specialty_parent_id { get; set; }
        /// <summary>
        ///  признак архивного направления/специальности (1-архивная, 0-действующая)
        /// </summary>
        long specialty_is_archived { get; set; }
    }
}
