using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Student
{
    /// <summary>
    /// Рейтинг студентов
    /// </summary>
    public interface IRating
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        long rating_id { get; set; }
        /// <summary>
        /// ссылка на студента
        /// </summary>
        long rating_stud_id { get; set; }
        /// <summary>
        /// тип расчета PGAS или LPR
        /// </summary>
        string rating_type { get; set; }
        /// <summary>
        /// значение рейтинга (среднего балла)
        /// </summary>
        double rating_value { get; set; }
        /// <summary>
        /// дата/время модификации
        /// </summary>
        DateTime? rating_modified_datetime { get; set; }
    }

   
}
