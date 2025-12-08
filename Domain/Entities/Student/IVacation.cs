using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Student
{
    /// <summary>
    /// Отпуск
    /// </summary>
    public interface IVacation
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        long vacation_id {get; set;}
        /// <summary>
        /// ссылка на студента
        /// </summary>
        long vacation_stud_id { get; set; }
        /// <summary>
        /// ФИО студента
        /// </summary>
        string vacation_stud_fio { get; set; }
        /// <summary>
        /// вид отпуска
        /// </summary>
        string vacation_type { get; set; }
        /// <summary>
        /// дата начала отпуска
        /// </summary>
        DateTime? vacation_date_from { get; set; }
        /// <summary>
        /// плановая дата окончания отпуска
        /// </summary>
        DateTime? vacation_date_to_plan { get; set; }
        /// <summary>
        /// фактическая дата окончания отпуска
        /// </summary>
        DateTime? vacation_date_to_fact { get; set; }
        /// <summary>
        /// номер приказа о предоставлении отпуска
        /// </summary>
        string vacation_doc_number  { get; set; }
        /// <summary>
        /// дата приказа о предоставлении отпуска
        /// </summary>
        DateTime? vacation_doc_date { get; set; }
        /// <summary>
        /// признак не закрытого отпуска (фактическая дата окончания пустая, или еще не наступила)
        /// </summary>
        int vacation_is_active { get; set; }

    }

    /*
     vacation_id - уникальный идентификатор записи
vacation_stud_id - ссылка на студента
vacation_stud_fio - ФИО студента
vacation_type - вид отпуска
vacation_date_from - дата начала отпуска
vacation_date_to_plan - плановая дата окончания отпуска
vacation_date_to_fact - фактическая дата окончания отпуска
vacation_doc_number - номер приказа о предоставлении отпуска
vacation_doc_date - дата приказа о предоставлении отпуска
vacation_is_active - признак не закрытого отпуска (фактическая дата окончания пустая, или еще не наступила)
     
     */
}
