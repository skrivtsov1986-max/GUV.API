using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Student
{
    /// <summary>
    /// Иностранные языки студентов
    /// </summary>
    public interface IStudentForeignLanguage
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        long foreign_lang_id { get; set; }
        /// <summary>
        /// ссылка на студента
        /// </summary>
        long foreign_lang_stud_id { get; set; }
        /// <summary>
        /// ФИО студента
        /// </summary>
        string foreign_lang_stud_fio { get; set; }
        /// <summary>
        /// ссылка на иностранный язык
        /// </summary>
        long foreign_lang_language_id { get; set; }
        /// <summary>
        /// наименование иностранного языка
        /// </summary>
        string foreign_lang_language_name { get; set; }
        /// <summary>
        /// приоритет иностранного языка
        /// </summary>
        int foreign_lang_priority { get; set; }

    }

}
