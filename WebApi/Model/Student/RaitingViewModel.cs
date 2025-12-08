namespace WebApi.Model.Student
{
    /// <summary>
    /// Рейтинг студентов
    /// </summary>
    public class RaitingViewModel
    {

        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        public long rating_id { get; set; }
        /// <summary>
        /// ссылка на студента
        /// </summary>
        public long rating_stud_id { get; set; }
        /// <summary>
        /// тип расчета PGAS или LPR
        /// </summary>
        public string rating_type { get; set; }
        /// <summary>
        /// значение рейтинга (среднего балла)
        /// </summary>
        public double rating_value { get; set; }
        /// <summary>
        /// дата/время модификации
        /// </summary>
        public DateTime? rating_modified_datetime { get; set; }
    }
}
