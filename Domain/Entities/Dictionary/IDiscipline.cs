using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Dictionary
{
    /// <summary>
    /// Дисциплины
    /// </summary>
    public interface IDiscipline
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        long discipline_id { get; set; }
        /// <summary>
        /// код дисциплины
        /// </summary>
        string discipline_code { get; set; }
        /// <summary>
        /// наименование дисциплины
        /// </summary>
        string discipline_name { get; set; }
        /// <summary>
        /// аббревиатура дисциплины
        /// </summary>
        string discipline_abbr { get; set; }
        /// <summary>
        /// наименование дисциплины на английском
        /// </summary>
        string discipline_name_eng { get; set; }
        /// <summary>
        /// признак архивной дисциплины (1-архивная, 0-действующая)
        /// </summary>
        int discipline_is_archived { get; set; }

    }
   
}
