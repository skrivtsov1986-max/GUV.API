using Domain.Entities.Plan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsSql.Repositories.Classes.Plan
{
    /// <summary>
    /// Рабочий учебный план(РУП)
    /// </summary>
    /// <returns></returns>
    public class WorkingCurriculum : IWorkingCurriculum
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        public long rup_id { get; set; }
        /// <summary>
        /// номер РУПа
        /// </summary>
        public string rup_number { get; set; }
        /// <summary>
        /// наименование РУПа
        /// </summary>
        public string rup_title { get; set; }
        /// <summary>
        /// стандарт РУПа(3+, 3++, ОС ВО ФУ)
        /// </summary>
        public string rup_standart { get; set; }
        /// <summary>
        /// статус РУПа(оформляемый, исполняемый, архивный)
        /// </summary>
        public string rup_status { get; set; }
        /// <summary>
        /// курс РУПа(оформляемый, исполняемый, архивный)
        /// </summary>
        public int rup_course { get; set; }
        /// <summary>
        /// ссылка на родительский РУП
        /// </summary>
        public long rup_bup_id { get; set; }
        /// <summary>
        ///  ссылка на уровень образования
        /// </summary>
        public int rup_edu_level_id { get; set; }

        /// <summary>
        /// ссылка на форму обучения
        /// </summary>
        public int rup_edu_form_id { get; set; }
        /// <summary>
        /// ссылка на факультет
        /// </summary>
        public long rup_faculty_id { get; set; }
        /// <summary>
        ///  ссылка на кафедру
        /// </summary>
        public long rup_dep_id { get; set; }

        /// <summary>
        /// ссылка на направление подготовки
        /// </summary>
        public long rup_spetiality_id { get; set; }

        /// <summary>
        /// ссылка на специализацию
        /// </summary>
        public long rup_spetialization_id { get; set; }

        /// <summary>
        /// ссылка на программу обучения
        /// </summary>
        public long rup_edu_programm_id { get; set; }

        /// <summary>
        /// Год начала обучения
        /// </summary>
        public int rup_year { get; set; }
        /// <summary>
        /// Дата начала обучения
        /// </summary>
        public DateTime? rup_start_date { get; set; }
        /// <summary>
        /// Дата окончания обучения
        /// </summary>
        public DateTime? rup_finish_date { get; set; }

        /// <summary>
        /// признак сокращенного плана
        /// </summary>
        public int rup_is_short { get; set; }
        /// <summary>
        /// признак программы второго высшего образования
        /// </summary>
        public int rup_is_second_hi_edu { get; set; }
        /// <summary>
        /// признак дистанционного обучения
        /// </summary>
        public int rup_is_dist_education { get; set; }
        /// <summary>
        ///  признак обучения на иностранном языке
        /// </summary>
        public int rup_is_teach_forlang { get; set; }
    }
}
