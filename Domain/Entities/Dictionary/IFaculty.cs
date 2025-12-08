using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Dictionary
{
    /// <summary>
    /// Факультет
    /// </summary>
    public interface IFaculty
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        long faculty_id { get; set; }
        /// <summary>
        /// код факультета
        /// </summary>
        string faculty_code { get; set; }
        /// <summary>
        /// наименование факультета
        /// </summary>
        string faculty_name { get; set; }
        /// <summary>
        /// аббревиатура факультета
        /// </summary>
        string faculty_abbr { get; set; }
        /// <summary>
        /// uid факультета
        /// </summary>
        string faculty_uid { get; set; }
        /// <summary>
        /// признак архивного факультета (1-архивная, 0-действующая)
        /// </summary>
        int is_archived { get; set; }
        /// <summary>
        /// признак филиала (1-филиал, 0-факультет)
        /// </summary>
        int is_filial {  get; set; }

    }
   
}
