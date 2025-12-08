using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Domain.Entities.Dictionary;

namespace Domain.Entities.Dictionary
{
    /// <summary>
    /// Академические группы
    /// studgroup_id - уникальный идентификатор записи
    /// studgroup_number - номер академической группы
    /// studgroup_name - наименование академической группы группы
    /// studgroup_course - курс академической группы
    /// studgroup_year_start - год поступления академической группы
    /// studgroup_num_stud - плановое число студентов в академической группы
    /// studgroup_num_stud_fact - фактическое число студентов в академической группы
    /// studgroup_edu_form_id - ссылка на форму обучения академической группы(0-очное обучение, 1-заочное обучение, 2-очно-заочное обучение, 3-самообразование, 4-сетевая форма)
    /// studgroup_faculty_id - ссылка на факультет академической группы
    /// studgroup_spetiality_id - ссылка на направление подготовки академической группы
    /// studgroup_spetialization_id - ссылка на специализацию академической группы
    /// studgroup_is_archived - признак архивной академической группы(1-архивная, 0-действующая)
    /// </summary>
    public class Group : IGroup
    {
        public long studgroup_id { get; set; }
        public string studgroup_number { get; set; } = "";
        public string studgroup_name { get; set; } ="";
        public int studgroup_course { get; set; }
        public int studgroup_year_start { get; set; }
        public int studgroup_num_stud { get; set; }
        public int studgroup_num_stud_fact { get; set; }
        public int studgroup_edu_form_id { get; set; }
        public long studgroup_faculty_id { get; set; }
        public long studgroup_spetiality_id { get; set; }
        public long studgroup_spetialization_id { get; set; }
        public int studgroup_is_archived { get; set; }

    }
}
