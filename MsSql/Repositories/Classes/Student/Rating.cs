using Domain.Entities.Student;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MsSql.Repositories.Classes.Student
{
    /// <summary>
    /// Рейтинг студентов
    /// rating_id - уникальный идентификатор записи
    /// rating_stud_id - ссылка на студента
    /// rating_type - тип расчета PGAS или LPR
    /// rating_value - значение рейтинга (среднего балла)
    /// rating_modified_datetime - дата/время модификации
    /// </summary>
    public class Rating : IRating
    {
        public long rating_id { get; set; }
        public long rating_stud_id { get; set; }
        public string rating_type { get; set; } ="";
        public double rating_value { get; set; }
        public DateTime? rating_modified_datetime { get; set; } =null;

    }
}
