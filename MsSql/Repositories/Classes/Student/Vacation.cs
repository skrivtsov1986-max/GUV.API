using Domain.Entities.Student;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsSql.Repositories.Classes.Student
{
    public class Vacation :IVacation
    {

        public long vacation_id { get; set; }
        public long vacation_stud_id { get; set; }
        public string vacation_stud_fio { get; set; } = string.Empty;

        public string vacation_type { get; set; } = string.Empty;

        public DateTime? vacation_date_from { get; set; }

        public DateTime? vacation_date_to_plan { get; set; }
        public DateTime? vacation_date_to_fact { get; set; }

        public string vacation_doc_number { get; set; } = string.Empty;

        public DateTime? vacation_doc_date { get; set; }
        public int vacation_is_active { get; set; }

    }
}
