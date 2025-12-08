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
    /// КР / ВКР
    /// КР - Курсовая работа 
    /// ВКР - Выпускная квалификационная работа
    /// diploma_id -- уникальный идентификатор работы
    /// diploma_stud_id -- ссылка на студента
    /// diploma_stud_fio -- ФИО студента
    /// diploma_work_year -- учебный год работы
    /// diploma_work_theme -- тема работы
    /// diploma_head_fio -- ФИО руководителя работы
    /// diploma_head_uid -- UID руководителя работы
    /// diploma_work_mark -- оценка за работу
    /// diploma_work_type -- вид работы(KR - курсовые работы и курсовые проекты; VKR - выпускные квалификационные работы)
    /// diploma_is_archiv -- признак архивности работы, если была замена темы(1-архивная, 0-действующая)
    /// </summary>
    public class QualificationWork : IQualificationWork
    {
        public long diploma_id { get; set; }
        public long diploma_stud_id { get; set; }
        public string diploma_stud_fio { get; set; } = "";
        public int diploma_work_year { get; set; }
        public string diploma_work_theme { get; set; } = "";
        public string diploma_head_fio { get; set; } = "";
        public string diploma_head_uid { get; set; } = "";
        public string diploma_work_mark { get; set; } = "";
        public string diploma_work_type { get; set; } = "";
        public int diploma_is_archiv { get; set; }

    }
}
