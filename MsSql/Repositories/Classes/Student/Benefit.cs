using Domain.Entities.Student;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsSql.Repositories.Classes.Student
{
    public class Benefit : IBenefit
    {

        /// <summary>
        /// ссылка на студента
        /// </summary>
        public long student_benefit_stud_id { get; set; }
        /// <summary>
        /// рег.номер студента
        /// </summary>
        public string student_benefit_stud_uns { get; set; }
        /// <summary>
        ///  ФИО студента
        /// </summary>
        public string student_benefit_stud_fio { get; set; }
        
        /// <summary>
        /// ссылка на группу инвалидности
        /// </summary>
        public long student_benefit_inv_group_id { get; set; }
        /// <summary>
        /// группа инвалидности
        /// </summary>
        public string student_benefit_inv_group { get; set; }
        /// <summary>
        /// серия подтверждающего документа
        /// </summary>
        public string student_benefit_doc_series { get; set; }

        /// <summary>
        /// номер подтверждающего документа
        /// </summary>
        public string student_benefit_doc_number { get; set; }
        /// <summary>
        /// дата начала действия подтверждающего документа
        /// </summary>
        public DateTime? student_benefit_date_beg { get; set; }
        /// <summary>
        /// дата окончания действия подтверждающего документа
        /// </summary>
        public DateTime? student_benefit_date_end { get; set; }
        /// <summary>
        /// является сиротой
        /// </summary>
        public int student_benefit_is_orphan { get; set; }
        /// <summary>
        /// признак архивной льготы
        /// </summary>
        public int student_benefit_is_archive { get; set; }
         

    }
}
