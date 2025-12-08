using Domain.Entities.Dictionary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    /// <summary>
    /// Репозиторий "Справочники"
    /// </summary>
    public  interface IDictionaryRepository
    {
        /// <summary>
        /// Получить формы обучения
        /// </summary>
        /// <returns></returns>
        IEnumerable<IFormOfEducation> GetFormOfEducations();
        /// <summary>
        /// Получить формы обучения
        /// </summary>
        /// <returns></returns>
        IAsyncEnumerable<IFormOfEducation> GetFormOfEducationsAsync(CancellationToken token_);

        /// <summary>
        /// Получить факультеты
        /// </summary>
        /// <returns></returns>
        IEnumerable<IFaculty> GetFaculties();

        /// <summary>
        /// Получить факультеты
        /// </summary>
        /// <returns></returns>
        IAsyncEnumerable<IFaculty> GetFacultiesAsync(CancellationToken token_);

        /// <summary>
        /// Получить кафедры
        /// </summary>
        /// <returns></returns>
        IEnumerable<IChair> GetChairs();

        /// <summary>
        /// Получить кафедры
        /// </summary>
        /// <returns></returns>
        IAsyncEnumerable<IChair> GetChairsAsync(CancellationToken token_);

        /// <summary>
        /// Получить направления подготовки
        /// </summary>
        /// <returns></returns>
        IEnumerable<ISpeciality> GetSpecialities();

        /// <summary>
        /// Получить направления подготовки
        /// </summary>
        /// <returns></returns>
        IAsyncEnumerable<ISpeciality> GetSpecialitiesAsync(CancellationToken token_);


        /// <summary>
        /// Получить профили/Специализации
        /// </summary>
        /// <returns></returns>
        IEnumerable<ISpecialization> GetSpecializations();

        /// <summary>
        /// Получить профили/Специализации
        /// </summary>
        /// <returns></returns>
        IAsyncEnumerable<ISpecialization> GetSpecializationsAsync(CancellationToken token_);

        /// <summary>
        /// Получить иностранные языки
        /// </summary>
        /// <returns></returns>
        IEnumerable<IForeignLanguage> GetForeignLanguages();

        /// <summary>
        /// Получить иностранные языки
        /// </summary>
        /// <returns></returns>
        IAsyncEnumerable<IForeignLanguage> GetForeignLanguagesAsync(CancellationToken token_);


        /// <summary>
        /// Получить академические группы
        /// </summary>
        /// <returns></returns>
        IEnumerable<IGroup> GetGroups();

        /// <summary>
        /// Получить академические группы
        /// </summary>
        /// <returns></returns>
        IAsyncEnumerable<IGroup> GetGroupsAsync(CancellationToken token_);



        /// <summary>
        /// Получить дисциплины
        /// </summary>
        /// <returns></returns>
        IEnumerable<IDiscipline> GetDisciplines();

        /// <summary>
        /// Получить дисциплины
        /// </summary>
        /// <returns></returns>
        IAsyncEnumerable<IDiscipline> GetDisciplinesAsync(CancellationToken token_);


        /// <summary>
        /// Получить виды работ
        /// </summary>
        /// <returns></returns>
        IEnumerable<IKindOfWork> GetKindOfWorks();

        /// <summary>
        /// Получить виды работ
        /// </summary>
        /// <returns></returns>
        IAsyncEnumerable<IKindOfWork> GetKindOfWorksAsync(CancellationToken token_);


        /// <summary>
        /// Шкала оценок
        /// </summary>
        /// <returns></returns>
        IEnumerable<IGradingScale> GetGradingScales();

        /// <summary>
        /// Шкала оценок
        /// </summary>
        /// <returns></returns>
        IAsyncEnumerable<IGradingScale> GetGradingScalesAsync(CancellationToken token_);


    }
}
