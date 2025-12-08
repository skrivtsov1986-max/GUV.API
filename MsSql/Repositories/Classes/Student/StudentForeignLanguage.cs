using Domain.Entities.Student;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MsSql.Repositories.Classes.Student
{
    /// <summary>
    /// Иностранные языки студентов
    /// foreign_lang_id - уникальный идентификатор записи
    /// foreign_lang_stud_id - ссылка на студента
    /// foreign_lang_stud_fio - ФИО студента
    /// foreign_lang_language_id - ссылка на иностранный язык
    /// foreign_lang_language_name - наименование иностранного языка
    /// foreign_lang_priority - приоритет иностранного языка
    /// </summary>
    public class StudentForeignLanguage : IStudentForeignLanguage
    {
        public long foreign_lang_id { get; set; }
        public long foreign_lang_stud_id { get; set; }
        public string foreign_lang_stud_fio { get; set; } = "";
        public long foreign_lang_language_id { get; set; } 
        public string foreign_lang_language_name { get; set; } = "";
        public int foreign_lang_priority { get; set; }

    }
}
