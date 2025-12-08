using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Dictionary
{
    public interface IGroup
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        long studgroup_id { get; set; }
        /// <summary>
        /// номер академической группы
        /// </summary>
        string studgroup_number { get; set; }
        /// <summary>
        /// наименование академической группы группы
        /// </summary>
        string studgroup_name { get; set; }
        /// <summary>
        /// курс академической группы
        /// </summary>
        int studgroup_course { get; set; }
        /// <summary>
        /// год поступления академической группы
        /// </summary>
        int studgroup_year_start { get; set; }
        /// <summary>
        /// плановое число студентов в академической группы
        /// </summary>
        int studgroup_num_stud { get; set; }
        /// <summary>
        /// фактическое число студентов в академической группы
        /// </summary>
        int studgroup_num_stud_fact { get; set; }
        /// <summary>
        /// ссылка на форму обучения академической группы 
        /// (0-очное обучение, 
        /// 1-заочное обучение, 
        /// 2-очно-заочное обучение, 
        /// 3-самообразование, 
        /// 4-сетевая форма)
        /// </summary>
        int studgroup_edu_form_id { get; set; }
        /// <summary>
        /// ссылка на факультет академической группы
        /// </summary>
        long studgroup_faculty_id { get; set; }
        /// <summary>
        /// ссылка на направление подготовки академической группы
        /// </summary>
        long studgroup_spetiality_id { get; set; }
        /// <summary>
        /// ссылка на специализацию академической группы
        /// </summary>
        long studgroup_spetialization_id { get; set; }
        /// <summary>
        /// признак архивной академической группы (1-архивная, 0-действующая)
        /// </summary>
        int studgroup_is_archived { get; set; }
    }
}
