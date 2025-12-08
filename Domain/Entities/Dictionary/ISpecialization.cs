using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Dictionary
{
    /// <summary>
    ///  Профили/Специализации
    /// </summary>
    public interface ISpecialization
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        long specialzation_id { get; set; }
        /// <summary>
        /// код
        /// </summary>
        string specialzation_code { get; set; }
        /// <summary>
        /// наименование профиля/специализации
        /// </summary>
        string specialzation_name { get; set; }
        /// <summary>
        /// аббревиатура профиля/специализации
        /// </summary>
        string specialzation_abbr { get; set; }
        /// <summary>
        /// наименование профиля/специализации на английском
        /// </summary>
        string specialzation_name_eng { get; set; }
        /// <summary>
        /// ссылка на направление/специальность
        /// </summary>
        long specialty_id { get; set; }
    }

    
}
