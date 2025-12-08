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
    /// discipline_id - уникальный идентификатор записи
    /// discipline_code - код дисциплины
    /// discipline_name - наименование дисциплины
    /// discipline_abbr - аббревиатура дисциплины
    /// discipline_name_eng - наименование дисциплины на английском
    /// discipline_is_archived - признак архивной дисциплины(1-архивная, 0-действующая)
    /// </summary>
    public class Discipline : IDiscipline
    {
        public long discipline_id { get; set; }
        public string discipline_code { get; set; } = "";
        public string discipline_name { get; set; } ="";
        public string discipline_abbr { get; set; } = "";
        public string discipline_name_eng { get; set; } = "";
        public int discipline_is_archived { get; set; }

    }
}
