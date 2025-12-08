using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Student
{
    /// <summary>
    /// Студент
    /// </summary>
    public interface IStudent
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        long stud_id { get; set; }
        /// <summary>
        /// ссылка на персону
        /// </summary>
        long stud_person_id { get; set; }
        /// <summary>
        /// рег. номер студента
        /// </summary>
        string stud_uns { get; set; }
        /// <summary>
        /// полное имя студента (ФИО)
        /// </summary>
        string stud_fio { get; set; }
        /// <summary>
        /// фамилия студента
        /// </summary>
        string stud_lastname { get; set; }
        /// <summary>
        /// имя студента
        /// </summary>
        string stud_firstname { get; set; }
        string stud_midname { get; set; }
        /// <summary>
        /// ссылка на статус студента
        /// </summary>
        long stud_status_id { get; set; }
        /// <summary>
        /// статус студента
        /// </summary>
        string stud_status { get; set;}
        /// <summary>
        /// код факультета студента
        /// </summary>
        long stud_faculty_id { get; set; }
        /// <summary>
        /// наименование факультета студента
        /// </summary>
        string stud_faculty_name { get; set; }
        /// <summary>
        /// код направления/специальности студента
        /// </summary>
        long stud_specialty_id { get; set; }
        /// <summary>
        /// код направления/специальности студента
        /// </summary>
        string stud_specialty_code { get; set; }
        /// <summary>
        /// наименование направления/специальности студента
        /// </summary>
        string stud_specialty_name { get; set; }
        /// <summary>
        /// код профиля/специализации студента
        /// </summary>
        long stud_specialzation_id { get; set; }
        /// <summary>
        /// код профиля/специализации студента
        /// </summary>
        string stud_specialzation_code { get; set; }
        /// <summary>
        /// наименование профиля/специализации студента
        /// </summary>
        string stud_specialzation_name { get; set; }
        /// <summary>
        /// ссылка на уровень образования студента
        /// </summary>
        string stud_edu_level_id { get; set; }
        /// <summary>
        /// наименование уровня образования студента
        /// </summary>
        string stud_edu_level_name { get; set; }
        /// <summary>
        /// ссылка на квалификацию студента
        /// </summary>
        long stud_qualification_id { get; set; }
        /// <summary>
        /// наименование квалификации студента
        /// </summary>
        string stud_qualification_name { get; set; }
        /// <summary>
        /// ссылка на форму обучения студента
        /// </summary>
        string stud_form_edu_id { get; set; }
        /// <summary>
        /// наименование формы обучения студента
        /// </summary>
        string stud_form_edu_name { get; set; }
        /// <summary>
        /// курс студента
        /// </summary>
        int stud_course { get; set; }
        /// <summary>
        /// дата зачисления студента
        /// </summary>
        DateTime? stud_app_date { get; set; }
        /// <summary>
        /// дата отчисления студента
        /// </summary>
        DateTime? stud_dis_date { get; set; }
        /// <summary>
        /// ссылка на группу студента
        /// </summary>
        long stud_group_id { get; set; }
        /// <summary>
        /// номер группы студента
        /// </summary>
        string stud_group_number { get; set; }
        /// <summary>
        /// наименование группы студента
        /// </summary>
        string stud_group_name { get; set; }
        /// <summary>
        /// ссылка на БУП студента
        /// </summary>
        long stud_bup_id { get; set; }
        /// <summary>
        /// ссылка на текущий РУП студента
        /// </summary>
        long stud_rup_id { get; set; }
        /// <summary>
        /// дата рождения студента
        /// </summary>
        DateTime? stud_born_date { get; set; }
        /// <summary>
        /// пол студента
        /// </summary>
        string stud_sex { get; set; }
        /// <summary>
        /// ссылка на гражданство студента
        /// </summary>
        long stud_gr_id { get; set; }
        /// <summary>
        /// гражданство студента
        /// </summary>
        string stud_gr_name { get;set; }
        /// <summary>
        /// ссылка на источник финансирования студента
        /// </summary>
        long stud_fin_id { get; set; }
        /// <summary>
        /// источник финансирования студента
        /// </summary>
        string stud_fin_name { get; set; }
        /// <summary>
        /// email студента
        /// </summary>
        string stud_email { get; set; }
        /// <summary>
        /// телефон студента
        /// </summary>
        string stud_phone { get; set; }
        /// <summary>
        /// СНИЛС студента
        /// </summary>
        string stud_snils { get; set; }
        /// <summary>
        /// идентификатор студента во внешней системе
        /// </summary>
        string stud_external_id { get; set; }
        /// <summary>
        /// руководитель ВКР
        /// </summary>
        string stud_vkr_manager_uid { get; set; }
        /// <summary>
        /// признак архивного студента
        /// </summary>
        int stud_is_archived { get; set; }

    }
}