using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Dictionary
{
    /// <summary>
    /// Иностранные языки студентов
    /// </summary>
    public interface IForeignLanguage
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        long foreign_language_id { get; set; }
        /// <summary>
        /// код иностранного языка
        /// </summary>
        string foreign_language_code { get; set; }
        /// <summary>
        /// наименование иностранного языка
        /// </summary>
        string foreign_language_name { get; set; } 
    }
}
