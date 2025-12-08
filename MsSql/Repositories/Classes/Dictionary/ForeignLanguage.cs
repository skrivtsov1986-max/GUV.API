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
    /// foreign_language_id  - уникальный идентификатор записи
    /// foreign_language_code - код иностранного языка
    /// foreign_language_name - наименование иностранного языка
    /// </summary>
    public class ForeignLanguage : IForeignLanguage
    {
        public long foreign_language_id { get; set; }
        public string foreign_language_code { get; set; } = "";
        public string foreign_language_name { get; set; } ="";

    }
}
