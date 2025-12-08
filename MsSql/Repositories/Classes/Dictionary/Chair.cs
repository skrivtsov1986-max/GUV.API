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
    /// Кафедры
    /// </summary>
    public class Chair : IChair
    {
        public long dep_id { get; set; }
        public long faculty_id { get; set; }
        public string dep_code { get; set; } = "";
        public string dep_name { get; set; } = "";
        public string dep_abbr { get; set; } = "";
        public string dep_uid { get; set; } = "";
        public int is_archived { get; set; }
        
    }
}
