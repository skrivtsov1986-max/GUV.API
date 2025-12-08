using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Domain.Entities.Dictionary;

namespace Domain.Entities.Dictionary
{
    /// <summary>
    /// Специализации/профили
    /// specialzation_id - уникальный идентификатор записи
    /// specialzation_code - код
    /// specialzation_name - наименование профиля/специализации
    /// specialzation_abbr - аббревиатура профиля/специализации
    /// specialzation_name_eng - наименование профиля/специализации на английском
    /// specialty_id - ссылка на направление/специальность
    /// </summary>
    public class Specialization : ISpecialization
    {
        public long specialzation_id { get; set; }
        public string specialzation_code { get; set; } = "";
        public string specialzation_name { get; set; } ="";
        public string specialzation_abbr { get; set; } = "";
        public string specialzation_name_eng { get; set; } = "";
        public long specialty_id { get; set; }

    }
}
