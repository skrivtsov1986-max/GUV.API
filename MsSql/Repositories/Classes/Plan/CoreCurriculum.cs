using Domain.Entities.Plan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsSql.Repositories.Classes.Plan
{
    public class CoreCurriculum : ICoreCurriculum
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        public long bup_id { get; set; }
        /// <summary>
        /// номер БУПа
        /// </summary>
        public string bup_number { get; set; }


        /// <summary>
        /// наименование БУПа
        /// </summary>
        public string bup_title { get; set; }

        /// <summary>
        /// стандарт БУПа(3, 3+, 3++, ОС ВО ФУ, ФГТ, 4, 4+, 5, 5+)
        /// </summary>
        public string bup_standart { get; set; }

        /// <summary>
        /// статус БУПа(оформляемый, исполняемый, архивный)
        /// </summary>
        public string bup_status { get; set; }

        /// <summary>
        /// ссылка на уровень образования(0-специалитет, 1-бакалавриат, 2-магистратура, 3-СПО, 5-аспирантура)
        /// </summary>
        public int bup_edu_level_id { get; set; }

        /// <summary>
        /// ссылка на форму обучения(0-очная, 1-заочная, 2-очно-заочная)
        /// </summary>
        public int bup_edu_form_id { get; set; }

        /// <summary>
        /// ссылка на факультет
        /// </summary>
        public long bup_faculty_id { get; set; }

        /// <summary>
        /// ссылка на кафедру
        /// </summary>
        public long bup_dep_id { get; set; }

        /// <summary>
        /// ссылка на направление подготовки
        /// </summary>
        public long bup_spetiality_id { get; set; }

        /// <summary>
        /// ссылка на специализацию
        /// </summary>
        public long bup_spetialization_id { get; set; }

        /// <summary>
        /// ссылка на программу обучения
        /// </summary>
        public long bup_edu_programm_id { get; set; }

        /// <summary>
        /// год начала обучения
        /// </summary>
        public int bup_year { get; set; }

        /// <summary>
        /// дата начала обучения
        /// </summary>
        public DateTime? bup_start_date { get; set; }
        /// <summary>
        /// дата окончания обучения
        /// </summary>
        public DateTime? bup_finish_date { get; set; }

        /// <summary>
        /// признак сокращенного плана: 0-Обычный, 1-Сокращенный
        /// </summary>
        public int bup_is_short { get; set; }

        /// <summary>
        /// признак программы второго высшего образования: 0-Нет, 1-Да(УП для второго высшего образования)
        /// </summary>
        public int bup_is_second_hi_edu { get; set; }
        /// <summary>
        /// признак дистанционного обучения: 0-Нает, 1-Да(используется дистанционная технология обучения)
        /// </summary>
        public int bup_is_dist_education { get; set; }
        /// <summary>
        /// признак обучения на иностранном языке: 0-Нет, 1-Да
        /// </summary>
        public int bup_is_teach_forlang { get; set; }
    }
}
