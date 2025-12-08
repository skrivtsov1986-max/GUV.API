namespace WebApi.Model.Student
{
    /// <summary>
    /// Студент
    /// </summary>
    public class StudentViewModel
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        public long stud_id { get; set; }
        /// <summary>
        /// ссылка на персону
        /// </summary>
        public long stud_person_id { get; set; }
        /// <summary>
        /// рег. номер студента
        /// </summary>
        public string stud_uns { get; set; }
        /// <summary>
        /// полное имя студента (ФИО)
        /// </summary>
        public string stud_fio { get; set; }
        /// <summary>
        /// фамилия студента
        /// </summary>
        public string stud_lastname { get; set; }
        /// <summary>
        /// имя студента
        /// </summary>
        public string stud_firstname { get; set; }
        public string stud_midname { get; set; }
        /// <summary>
        /// ссылка на статус студента
        /// </summary>
        public long stud_status_id { get; set; }
        /// <summary>
        /// статус студента
        /// </summary>
        public string stud_status { get; set; }
        /// <summary>
        /// код факультета студента
        /// </summary>
        public long stud_faculty_id { get; set; }
        /// <summary>
        /// наименование факультета студента
        /// </summary>
        public string stud_faculty_name { get; set; }
        /// <summary>
        /// код направления/специальности студента
        /// </summary>
        public long stud_specialty_id { get; set; }
        /// <summary>
        /// код направления/специальности студента
        /// </summary>
        public string stud_specialty_code { get; set; }
        /// <summary>
        /// наименование направления/специальности студента
        /// </summary>
        public string stud_specialty_name { get; set; }
        /// <summary>
        /// код профиля/специализации студента
        /// </summary>
        public long stud_specialzation_id { get; set; }
        /// <summary>
        /// код профиля/специализации студента
        /// </summary>
        public string stud_specialzation_code { get; set; }
        /// <summary>
        /// наименование профиля/специализации студента
        /// </summary>
        public string stud_specialzation_name { get; set; }
        /// <summary>
        /// ссылка на уровень образования студента
        /// </summary>
        public string stud_edu_level_id { get; set; }
        /// <summary>
        /// наименование уровня образования студента
        /// </summary>
        public string stud_edu_level_name { get; set; }
        /// <summary>
        /// ссылка на квалификацию студента
        /// </summary>
        public long stud_qualification_id { get; set; }
        /// <summary>
        /// наименование квалификации студента
        /// </summary>
        public string stud_qualification_name { get; set; }
        /// <summary>
        /// ссылка на форму обучения студента
        /// </summary>
        public string stud_form_edu_id { get; set; }
        /// <summary>
        /// наименование формы обучения студента
        /// </summary>
        public string stud_form_edu_name { get; set; }
        /// <summary>
        /// курс студента
        /// </summary>
        public int stud_course { get; set; }
        /// <summary>
        /// дата зачисления студента
        /// </summary>
        public DateTime? stud_app_date { get; set; }
        /// <summary>
        /// дата отчисления студента
        /// </summary>
        public DateTime? stud_dis_date { get; set; }
        /// <summary>
        /// ссылка на группу студента
        /// </summary>
        public long stud_group_id { get; set; }
        /// <summary>
        /// номер группы студента
        /// </summary>
        public string stud_group_number { get; set; }
        /// <summary>
        /// наименование группы студента
        /// </summary>
        public string stud_group_name { get; set; }
        /// <summary>
        /// ссылка на БУП студента
        /// </summary>
        public long stud_bup_id { get; set; }
        /// <summary>
        /// ссылка на текущий РУП студента
        /// </summary>
        public long stud_rup_id { get; set; }
        /// <summary>
        /// дата рождения студента
        /// </summary>
        public DateTime? stud_born_date { get; set; }
        /// <summary>
        /// пол студента
        /// </summary>
        public string stud_sex { get; set; }
        /// <summary>
        /// ссылка на гражданство студента
        /// </summary>
        public long stud_gr_id { get; set; }
        /// <summary>
        /// гражданство студента
        /// </summary>
        public string stud_gr_name { get; set; }
        /// <summary>
        /// ссылка на источник финансирования студента
        /// </summary>
        public long stud_fin_id { get; set; }
        /// <summary>
        /// источник финансирования студента
        /// </summary>
        public string stud_fin_name { get; set; }
        /// <summary>
        /// email студента
        /// </summary>
        public string stud_email { get; set; }
        /// <summary>
        /// телефон студента
        /// </summary>
        public string stud_phone { get; set; }
        /// <summary>
        /// СНИЛС студента
        /// </summary>
        public string stud_snils { get; set; }
        /// <summary>
        /// идентификатор студента во внешней системе
        /// </summary>
        public string stud_external_id { get; set; }
        /// <summary>
        /// руководитель ВКР
        /// </summary>
        public string stud_vkr_manager_uid { get; set; }
        /// <summary>
        /// признак архивного студента
        /// </summary>
        public int stud_is_archived { get; set; }
    }
}
