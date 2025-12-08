using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Dictionary
{
    /// <summary>
    /// Кафедра
    /// </summary>
    public interface IChair
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        long dep_id { get; set; }
        /// <summary>
        /// ссылка на факультет кафедры
        /// </summary>
        long faculty_id { get; set; }
        /// <summary>
        /// код кафедры
        /// </summary>
        string dep_code {  get; set; }
        /// <summary>
        /// наименование кафедры
        /// </summary>
        string dep_name { get; set; }
        /// <summary>
        /// аббревиатура кафедры
        /// </summary>
        string dep_abbr { get; set; }
        /// <summary>
        /// uid кафедры
        /// </summary>
        string dep_uid { get; set; }
        /// <summary>
        /// признак архивной кафедры(1-архивная, 0-действующая)
        /// </summary>
        int is_archived { get; set; }
    }
   
}
