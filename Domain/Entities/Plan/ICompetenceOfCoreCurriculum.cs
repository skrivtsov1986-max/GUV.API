using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Plan
{
    /// <summary>
    /// Компетенция БУПа
    /// </summary>
    public interface ICompetenceOfCoreCurriculum
    {
        /// <summary>
        /// уникальный идентификатор записи
        /// </summary>
        long bup_competence_id { get; set; }
        /// <summary>
        /// ссылка на БУП
        /// </summary>
        long bup_competence_bup_id { get; set; }
        /// <summary>
        ///  номер БУПа
        /// </summary>
        string bup_competence_bup_number { get; set; }
        /// <summary>
        /// ссылка на дисциплину
        /// </summary>
        long bup_competence_dis_id { get; set; }

        /// <summary>
        ///  код дисциплины в БУПе
        /// </summary>
        string bup_competence_dis_code { get; set; }

        /// <summary>
        /// наименование дисциплины
        /// </summary>
        string bup_competence_dis_name { get; set; }

        /// <summary>
        /// ссылка на компетенцию
        /// </summary>
        long bup_competence_competence_id { get; set; }

        /// <summary>
        /// код компетенции
        /// </summary>
        string bup_competence_competence_code { get; set; }
        /// <summary>
        /// год компетенции
        /// </summary>
        int bup_competence_competence_year { get; set; }
        /// <summary>
        /// наименование компетенции
        /// </summary>
        string bup_competence_competence_description { get; set; }

    }
}
