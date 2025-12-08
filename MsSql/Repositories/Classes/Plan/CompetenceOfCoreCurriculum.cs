using Domain.Entities.Plan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsSql.Repositories.Classes.Plan
{

    /// <summary>
    /// Компетенция БУПа
    /// </summary>
    public class CompetenceOfCoreCurriculum : ICompetenceOfCoreCurriculum
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        public long bup_competence_id { get; set; }
        /// <summary>
        /// ссылка на БУП
        /// </summary>
        public long bup_competence_bup_id { get; set; }
        /// <summary>
        ///  номер БУПа
        /// </summary>
        public string bup_competence_bup_number { get; set; }
        /// <summary>
        /// ссылка на дисциплину
        /// </summary>
        public long bup_competence_dis_id { get; set; }

        /// <summary>
        ///  код дисциплины в БУПе
        /// </summary>
        public string bup_competence_dis_code { get; set; }

        /// <summary>
        /// наименование дисциплины
        /// </summary>
        public string bup_competence_dis_name { get; set; }

        /// <summary>
        /// ссылка на компетенцию
        /// </summary>
        public long bup_competence_competence_id { get; set; }

        /// <summary>
        /// код компетенции
        /// </summary>
        public string bup_competence_competence_code { get; set; }
        /// <summary>
        /// год компетенции
        /// </summary>
        public int bup_competence_competence_year { get; set; }
        /// <summary>
        /// наименование компетенции
        /// </summary>
        public string bup_competence_competence_description { get; set; }
    }
}
