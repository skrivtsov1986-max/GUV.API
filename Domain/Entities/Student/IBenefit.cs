using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Student
{
    /// <summary>
    /// Льготы
    /// </summary>
    public interface IBenefit
    {
        /// <summary>
        /// ссылка на студента
        /// </summary>
        long student_benefit_stud_id { get; set; }
        /// <summary>
        /// рег.номер студента
        /// </summary>
        string student_benefit_stud_uns { get; set; }
        /// <summary>
        ///  ФИО студента
        /// </summary>
        string student_benefit_stud_fio { get; set; }

        /// <summary>
        /// ссылка на группу инвалидности
        /// </summary>
        long student_benefit_inv_group_id { get; set; }
        /// <summary>
        /// группа инвалидности
        /// </summary>
        string student_benefit_inv_group { get; set; }
        /// <summary>
        /// серия подтверждающего документа
        /// </summary>
        string student_benefit_doc_series { get; set; }

        /// <summary>
        /// номер подтверждающего документа
        /// </summary>
        string student_benefit_doc_number { get; set; }
        /// <summary>
        /// дата начала действия подтверждающего документа
        /// </summary>
        DateTime? student_benefit_date_beg { get; set; }
        /// <summary>
        /// дата окончания действия подтверждающего документа
        /// </summary>
        DateTime? student_benefit_date_end { get; set; }
        /// <summary>
        /// является сиротой
        /// </summary>
        int student_benefit_is_orphan { get; set; }
        /// <summary>
        /// признак архивной льготы
        /// </summary>
        int student_benefit_is_archive { get; set; }
    }
}
