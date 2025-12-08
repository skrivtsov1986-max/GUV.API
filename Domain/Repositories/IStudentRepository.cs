using Domain.Entities.Student;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    /// <summary>
    /// Репозиторий "Студенты"
    /// </summary>
    public interface IStudentRepository
    {
        /// <summary>
        /// Получить приказы
        /// </summary>
        /// <returns></returns>
        IEnumerable<IOrder> GetOrders(IOrderParams orders_);
        /// <summary>
        /// Получить приказы
        /// </summary>
        /// <returns></returns>
        IAsyncEnumerable<IOrder> GetOrdersAsync(IOrderParams orders_, CancellationToken token_);



        /// <summary>
        /// Получить оценки
        /// </summary>
        /// <returns></returns>
        IEnumerable<IMark> GetMarks(IMarksParams marksParams_);
        /// <summary>
        /// Получить оценки
        /// </summary>
        /// <returns></returns>
        IAsyncEnumerable<IMark> GetMarksAsync(IMarksParams marksParams_, CancellationToken token_);

        /// <summary>
        /// КР / ВКР
        /// КР - Курсовая работа 
        /// ВКР - Выпускная квалификационная работа
        /// </summary>
        IEnumerable<IQualificationWork> GetQualificationWorks();
        /// <summary>
        /// КР / ВКР
        /// КР - Курсовая работа 
        /// ВКР - Выпускная квалификационная работа
        /// </summary>
        IAsyncEnumerable<IQualificationWork> GetQualificationWorksAsync(CancellationToken token_);


        /// <summary>
        /// Отпуск
        /// </summary>
        IEnumerable<IVacation> GetVacations();
        /// <summary>
        /// Отпуск
        /// </summary>
        IAsyncEnumerable<IVacation> GetVacationsAsync(CancellationToken token_);


         /// <summary>
         /// Льготы
         /// </summary>
         IEnumerable<IBenefit> GetBenefits();
        /// <summary>
        ///Льготы
        /// </summary>
        IAsyncEnumerable<IBenefit> GetBenefitsAsync(CancellationToken token_);


        /// <summary>
        ///Иностранные языки студентов
        /// </summary>
        IEnumerable<IStudentForeignLanguage> GetForeignLanguages();
        /// <summary>
        ///Иностранные языки студентов
        /// </summary>
        IAsyncEnumerable<IStudentForeignLanguage> GetForeignLanguagesAsync(CancellationToken token_);


        /// <summary>
        /// Документы об образовании студентов
        /// </summary>
        IEnumerable<IEducationDocument> GetEducationDocuments();
        /// <summary>
        ///Документы об образовании студентов
        /// </summary>
        IAsyncEnumerable<IEducationDocument> GetEducationDocumentsAsync(CancellationToken token_);

        /// <summary>
        /// Рейтинг студентов
        /// </summary>
        IEnumerable<IRating> GetRating(IRatingParams ratingParams_);

        /// <summary>
        /// Рейтинг студентов
        /// </summary>
        IAsyncEnumerable<IRating> GetRatingAsync(IRatingParams ratingParams_, CancellationToken token_);

        /// <summary>
        /// Рейтинг студентов
        /// </summary>
        IEnumerable<IStudent> GetStudent(IStudentParams studentParams_);

        /// <summary>
        /// Рейтинг студентов
        /// </summary>
        IAsyncEnumerable<IStudent> GetStudentAsync(IStudentParams studentParams_, CancellationToken token_);

        /// <summary>
        /// Группы инвалидности
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IDisabilityGroup> GetDisabilityGroups();

        /// <summary>
        /// Группы инвалидности
        /// </summary>
        IAsyncEnumerable<IDisabilityGroup> GetDisabilityGroupsAsync(CancellationToken token_);
    }
}
