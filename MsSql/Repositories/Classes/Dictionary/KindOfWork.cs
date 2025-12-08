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
    /// kind_of_work_id - уникальный идентификатор записи
    /// kind_of_work_code - код вида работ
    /// kind_of_work_name - наименование вида работ
    /// kind_of_work_abbr -- аббревиатура вида работ
    /// </summary>
    public class KindOfWork : IKindOfWork
    {
        public long kind_of_work_id { get; set; }
        public string kind_of_work_code { get; set; } = "";
        public string kind_of_work_name { get; set; } ="";
        public string kind_of_work_abbr { get; set; } = "";

    }
}
