using Domain.Entities.Plan;
using System;

namespace WebApi.Model.Plan
{
    /// <summary>
    /// Дисциплины БУП'а
    /// </summary>
    public class DisciplineOfCoreCurriculumParamsViewModel : IDisciplineOfCoreCurriculumParams
    {
        /// <summary>
        /// Код базового учебного плана
        /// </summary>
        public long CoreCurriculumId { get; set; }
    }
}
