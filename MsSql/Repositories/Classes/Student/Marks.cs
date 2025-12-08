using Domain.Entities.Student;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;


namespace MsSql.Repositories.Classes.Student
{
    /// <summary>
    /// Рейтинг студентов
    /// </summary>
    public class Marks : IMark
    {
        public long list_id { get; set; }
        public long marks_id { get; set; }
        public string list_doc_num { get; set; } = "";
        public DateTime? list_doc_date { get; set; } = null;
        public int list_edu_year { get; set; }
        public int list_course { get; set; }
        public int list_semestr { get; set; }
        public int list_module { get; set; }
        public long list_discipline_id { get; set; }
        public string list_discipline_name { get; set; } = "";
        public double list_hours { get; set; }
        public decimal list_zet { get; set; }
        public int list_control_type_id { get; set; }
        public string list_control_type { get; set; } = "";
        public string list_is_retake { get; set; } = "";
        public long list_rup_id { get; set; }
        public string list_rup_reg_num { get; set; } = "";   
        public long list_studgroup_id { get; set; }
        public string list_studgroup_number { get; set; } = "";
        public string list_studgroup_name { get; set; } = "";
        public long mark_stud_id { get; set; }
        public string mark_stud_uns { get; set; } = "";
        public string mark_lec_FIO { get; set; } = "";
        public long mark_lec_person_id { get; set; }
        public string mark_lec_uid { get; set; } = "";
        public int mark_TK_1 { get; set; }
        public int mark_TK_2 { get; set; }
        public int mark_exam_ball { get; set; }
        public int mark_total_ball { get; set; }
        public int mark_5_ball { get; set; }
        public string mark_name { get; set; } = "";
        public DateTime? mark_date { get; set; } = null;

    }
}
