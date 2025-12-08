using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Claims
{
    public  enum PlanClaims
    {
        /// <summary>
        /// Базовый учебный план(БУП)
        /// </summary>
        CoreCurriculum,
        /// <summary>
        /// рабочий учебный план(РУП)
        /// </summary>
        WorkingCurriculum,

        /// <summary>
        /// Дисциплины БУПа
        /// </summary>
        DisciplineOfCoreCurriculum,
        
        /// <summary>
        /// Группы БУПа
        /// </summary>
        GroupOfCoreCurriculum,

        /// <summary>
        /// Семестры БУПа
        /// </summary>
        SemesterOfCoreCurriculum,

        /// <summary>
        /// Компетенции БУПа
        /// </summary>
        CompetenceOfCoreCurriculum,

        /// <summary>
        /// Преподаватели дисциплин БУПа
        /// </summary>
        LecturerOfCoreCurriculum

    }
}
