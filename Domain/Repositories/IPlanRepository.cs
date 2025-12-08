using Domain.Entities.Plan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    /// <summary>
    /// Репозиторий "Планы"
    /// </summary>
    public interface IPlanRepository
    {
        /// <summary>
        /// Получить базовые учебные планы(БУП)
        /// </summary>
        /// <returns></returns>
        IEnumerable<ICoreCurriculum> GetCoreCurriculums();
        /// <summary>
        /// Получить базовые учебные планы(БУП)
        /// </summary>
        /// <returns></returns>
        IAsyncEnumerable<ICoreCurriculum> GetCoreCurriculumsAsync(CancellationToken token_);



        /// <summary>
        /// Получить рабочие учебные планы(РУП)
        /// </summary>
        /// <returns></returns>
        IEnumerable<IWorkingCurriculum> GetWorkingCurriculums();
        /// <summary>
        /// Получить рабочие учебные планы(РУП)
        /// </summary>
        /// <returns></returns>
        IAsyncEnumerable<IWorkingCurriculum> GetWorkingCurriculumsAsync(CancellationToken token_);



        /// <summary>
        /// Получить дисциплины БУПа
        /// </summary>
        /// <param name="coreOfCurParams_">ссылка на БУП</param>
        /// <returns></returns>
        IEnumerable<IDisciplineOfCoreCurriculum> GetDisciplineOfCoreCurriculums(IDisciplineOfCoreCurriculumParams coreOfCurParams_);
        /// <summary>
        /// Получить дисциплины БУПа
        /// </summary>
        /// <returns></returns>
        IAsyncEnumerable<IDisciplineOfCoreCurriculum> GetDisciplineOfCoreCurriculumsAsync(CancellationToken token_);



        /// <summary>
        /// Получить группы БУПа
        /// </summary>
        /// <returns></returns>
        IEnumerable<IGroupOfCoreCurriculum> GetGroupsOfCoreCurriculum();
        /// <summary>
        /// Получить группы БУПа
        /// </summary>
        /// <returns></returns>
        IAsyncEnumerable<IGroupOfCoreCurriculum> GetGroupOfCoreCurriculumsAsync(CancellationToken token_);


        /// <summary>
        /// Получить семестры БУПа
        /// </summary>
        /// <returns></returns>
        IEnumerable<ISemesterOfCoreCurriculum> GetSemesterOfCoreCurriculums();
        /// <summary>
        /// Получить семестры БУПа
        /// </summary>
        /// <returns></returns>
        IAsyncEnumerable<ISemesterOfCoreCurriculum> GetSemesterOfCoreCurriculumsAsync(CancellationToken token_);



        /// <summary>
        /// Получить компетенции БУПа
        /// </summary>
        /// <returns></returns>
        IEnumerable<ICompetenceOfCoreCurriculum> GetCompetencesOfCoreCurriculum();
        /// <summary>
        /// Получить  компетенции БУПа
        /// </summary>
        /// <returns></returns>
        IAsyncEnumerable<ICompetenceOfCoreCurriculum> GetCompetenceOfCoreCurriculumsAsync(CancellationToken token_);


        /// <summary>
        /// Получить преподавателей дисциплин БУПа
        /// </summary>
        /// <returns></returns>
        IEnumerable<ILecturerOfCoreCurriculum> GetLecturerOfCoreCurriculums();
        /// <summary>
        /// Получить преподавателей дисциплин БУПа
        /// </summary>
        /// <returns></returns>
        IAsyncEnumerable<ILecturerOfCoreCurriculum> GetLecturerOfCoreCurriculumsAsync(CancellationToken token_);

        
        

    }
}
