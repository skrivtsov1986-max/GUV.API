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
    /// Рейтинг студентов
    /// stud_id - уникальный идентификатор записи
    /// stud_person_id - ссылка на персону
    /// stud_uns - рег. номер студента
    /// stud_fio - полное имя студента (ФИО)
    /// stud_lastname - фамилия студента
    /// stud_firstname - имя студента
    /// stud_status_id - ссылка на статус студента
    /// stud_status - статус студента
    /// stud_faculty_id - код факультета студента
    /// stud_faculty_name - наименование факультета студента
    /// stud_specialty_id - код направления/специальности студента
    /// stud_specialty_code - код направления/специальности студента
    /// stud_specialty_name - наименование направления/специальности студента
    /// stud_specialzation_id - код профиля/специализации студента
    /// stud_specialzation_code - код профиля/специализации студента
    /// stud_specialzation_name - наименование профиля/специализации студента
    /// stud_edu_level_id - ссылка на уровень образования студента
    /// stud_edu_level_name - наименование уровня образования студента
    /// stud_qualification_id - ссылка на квалификацию студента
    /// stud_qualification_name - наименование квалификации студента
    /// stud_form_edu_id - ссылка на форму обучения студента
    /// stud_form_edu_name - наименование формы обучения студента
    /// stud_course - курс студента
    /// stud_app_date - дата зачисления студента
    /// stud_dis_date - дата отчисления студента
    /// stud_group_id - ссылка на группу студента
    /// stud_group_number - номер группы студента
    /// stud_group_name - наименование группы студента
    /// stud_bup_id - ссылка на БУП студента
    /// stud_rup_id - ссылка на текущий РУП студента
    /// stud_born_date - дата рождения студента
    /// stud_sex - пол студента
    /// stud_gr_id - ссылка на гражданство студента
    /// stud_gr_name - гражданство студента
    /// stud_fin_id - ссылка на источник финансирования студента
    /// stud_fin_name - источник финансирования студента
    /// stud_email - email студента
    /// stud_phone - телефон студента
    /// stud_snils - СНИЛС студента
    /// stud_external_id - идентификатор студента во внешней системе
    /// stud_vkr_manager_uid - руководитель ВКР
    /// stud_is_archived- признак архивного студента
    /// </summary>
    public class Student : IStudent
    {
        public long stud_id { get; set; }
        public long stud_person_id { get; set; }
        public string stud_uns { get; set; } = "";
        public string stud_fio { get; set; } = "";
        public string stud_lastname { get; set; } = "";
        public string stud_firstname { get; set; } = "";
        public string stud_midname { get; set; } = "";
        public long stud_status_id { get; set; }
        public string stud_status { get; set; } = "";
        public long stud_faculty_id { get; set; }
        public string stud_faculty_name { get; set; } = "";
        public long stud_specialty_id { get; set; }
        public string stud_specialty_code { get; set; } = "";
        public string stud_specialty_name { get; set; } = "";
        public long stud_specialzation_id { get; set; }
        public string stud_specialzation_code { get; set; } = "";
        public string stud_specialzation_name { get; set; } = "";
        public string stud_edu_level_id { get; set; } = "";
        public string stud_edu_level_name { get; set; } = "";
        public long stud_qualification_id { get; set; }
        public string stud_qualification_name { get; set; } = "";
        public string stud_form_edu_id { get; set; } = "";
        public string stud_form_edu_name { get; set; } = "";
        public int stud_course { get; set; }
        public DateTime? stud_app_date { get; set; } = null;
        public DateTime? stud_dis_date { get; set; } = null;
        public long stud_group_id { get; set; }
        public string stud_group_number { get; set; } = "";
        public string stud_group_name { get; set; } = "";
        public long stud_bup_id { get; set; }
        public long stud_rup_id { get; set; }
        public DateTime? stud_born_date { get; set; } = null;
        public string stud_sex { get; set; } = "";
        public long stud_gr_id { get; set; }
        public string stud_gr_name { get; set; } = "";
        public long stud_fin_id { get; set; }
        public string stud_fin_name { get; set; } = "";
        public string stud_email { get; set; } = "";
        public string stud_phone { get; set; } = "";
        public string stud_snils { get; set; } = "";
        public string stud_external_id { get; set; } = "";
        public string stud_vkr_manager_uid { get; set; } = "";
        public int stud_is_archived { get; set; }

    }
}
