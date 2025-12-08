using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities.Dictionary;

namespace Domain.Entities.Dictionary
{
    /// <summary>
    /// Факультеты
    /// </summary>
    public class Faculty : IFaculty
    {
        public long faculty_id { get; set; }
        public string faculty_code { get; set; } = "";
        public string faculty_name { get; set; } = "";
        public string faculty_abbr { get; set; } = "";
        public string faculty_uid { get; set; } = "";
        public int is_archived { get; set; }
        public int is_filial { get; set; }
    }
}
