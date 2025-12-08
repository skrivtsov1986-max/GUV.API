using Domain;
using Domain.Entities.Student;
using Domain.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MsSql.Repositories.Classes.Student;
using WebApi.MsSql;


namespace MsSql.Repositories
{
    public class StudentRepository : IStudentRepository
    {

        private readonly GUVDbContext _guvDbContext;
        
        public StudentRepository(GUVDbContext guvDbContext_) {
            _guvDbContext = guvDbContext_;
            _guvDbContext.Database.SetCommandTimeout(3600);
        }

        /// <summary>
        /// Получить приказы
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IOrder> GetOrders(IOrderParams orders_)
        {
            var result = _guvDbContext.Database.SqlQueryRaw<Order>(

            $"Select * from dbo.ImpGal_TableOrder(@orderID, @orderDocNumber, @orderStudId, @orderStudUns) As TblOrder;",
            new SqlParameter("@orderID", System.Data.SqlDbType.BigInt) { Value = orders_.OrderID },
            new SqlParameter("@orderDocNumber", System.Data.SqlDbType.VarChar) { Value = orders_.OrderDocNumber },
            new SqlParameter("@orderStudId", System.Data.SqlDbType.BigInt) { Value = orders_.OrderStudId },
            new SqlParameter("@orderStudUns", System.Data.SqlDbType.VarChar) { Value = orders_.OrderStudUns }
            ).ToList();
            return result;
        }

        /// <summary>
        /// Получить приказы
        /// </summary>
        /// <returns></returns>
        public IAsyncEnumerable<IOrder> GetOrdersAsync(IOrderParams orders_, CancellationToken token_)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Получить оценки
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IMark> GetMarks(IMarksParams marksParams_)
        {
            var result = _guvDbContext.Database.SqlQueryRaw<Marks>(

            $"Select * from dbo.ImpGal_TableListMark(@listyear) As TblListMark;",
            new SqlParameter("@listyear", System.Data.SqlDbType.Int) { Value = marksParams_.ListYear }
            ).ToList();
            return result;

        }

        /// <summary>
        /// Получить оценки
        /// </summary>
        /// <returns></returns>
        public IAsyncEnumerable<IMark> GetMarksAsync(IMarksParams marksParams_, CancellationToken token_)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// КР / ВКР
        /// КР - Курсовая работа 
        /// ВКР - Выпускная квалификационная работа
        /// </summary>
        public IEnumerable<IQualificationWork> GetQualificationWorks()
        {
            var result = _guvDbContext.Database.SqlQueryRaw<QualificationWork>(
        $"Select * from dbo.ImpGal_TableDiploma() As TblDiploma;"
        ).ToList();
            return result;
        }

        /// <summary>
        /// КР / ВКР
        /// КР - Курсовая работа 
        /// ВКР - Выпускная квалификационная работа
        /// </summary>
        public IAsyncEnumerable<IQualificationWork> GetQualificationWorksAsync(CancellationToken token_)
        {
            throw new NotImplementedException();
        }


        /// <summary>
        /// Отпуск
        /// </summary>
        public IEnumerable<IVacation> GetVacations()
        {
            var result = _guvDbContext.Database.SqlQueryRaw<Vacation>(
            "select * from dbo.ImpGal_TableVacation() as TblVacation"
            ).ToList();
            return result;
            
        }

        /// <summary>
        /// Отпуск
        /// </summary>
        public IAsyncEnumerable<IVacation> GetVacationsAsync(CancellationToken token_)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Льготы
        /// </summary>
        public IEnumerable<IBenefit> GetBenefits()
        {
            var result = _guvDbContext.Database.SqlQueryRaw<Benefit>(
            $"Select * From dbo.ImpGal_TableLgota()"
            ).ToList();
            return result;
        }

        /// <summary>
        /// Группы инвалидности
        /// </summary>
        public IEnumerable<IDisabilityGroup> GetDisabilityGroups()
        {
            var result = _guvDbContext.Database.SqlQueryRaw<DisabilityGroup>(
            $"Select  * From  dbo.ImpGal_TableInvGroup() As TblInvGroup"
            ).ToList();
            return result;
        }

        /// <summary>
        /// Группы инвалидности
        /// </summary>
        public IAsyncEnumerable<IDisabilityGroup> GetDisabilityGroupsAsync(CancellationToken token_)
        {
            throw new NotImplementedException();
        }
        /// <summary>
        ///Льготы
        /// </summary>
        public IAsyncEnumerable<IBenefit> GetBenefitsAsync(CancellationToken token_)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        ///Иностранные языки студентов
        /// </summary>
        public IEnumerable<IStudentForeignLanguage> GetForeignLanguages()
        {
            var result = _guvDbContext.Database.SqlQueryRaw<StudentForeignLanguage>(
            $"Select * from dbo.ImpGal_TableStudLang() As TblStudLang;"
            ).ToList();
            return result;
        }

        /// <summary>
        ///Иностранные языки студентов
        /// </summary>
        public IAsyncEnumerable<IStudentForeignLanguage> GetForeignLanguagesAsync(CancellationToken token_)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Документы об образовании студентов
        /// </summary>
        public IEnumerable<IEducationDocument> GetEducationDocuments()
        {
            var result = _guvDbContext.Database.SqlQueryRaw<EducationDocument>(
            $"Select * from  dbo.ImpGal_TablePrevEduDoc() As TblPrevEduDoc"
            ).ToList();
            return result;
        }

        /// <summary>
        ///Документы об образовании студентов
        /// </summary>
        public IAsyncEnumerable<IEducationDocument> GetEducationDocumentsAsync(CancellationToken token_)
        {
            throw new NotImplementedException();
        }


        /// <summary>
        /// Рейтинг студентов
        /// </summary>
        public IEnumerable<IRating> GetRating(IRatingParams ratingParams_)
        {
            var result = _guvDbContext.Database.SqlQueryRaw<Rating>(

                $"Select * from dbo.ImpGal_TableAvgBall(@studentId, @ratingFrom, @ratingTo) As TblAvgBall;",
                new SqlParameter("@studentId", System.Data.SqlDbType.BigInt) { Value = ratingParams_.StudentId },
                new SqlParameter("@ratingFrom", System.Data.SqlDbType.Float) { Value = ratingParams_.RatingFrom },
                new SqlParameter("@ratingTo", System.Data.SqlDbType.Float) { Value = ratingParams_.RatingTo }
                ).ToList();
            return result;
        }

        /// <summary>
        /// Рейтинг студентов
        /// </summary>
        public IAsyncEnumerable<IRating> GetRatingAsync(IRatingParams ratingParams_, CancellationToken token_)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Список студентов
        /// </summary>
        public IEnumerable<IStudent> GetStudent(IStudentParams studentParams_)
        {
            //var student = fromInt64(ratingParams_.StudentId);
            
            var result = _guvDbContext.Database.SqlQueryRaw<Student>(
                $"Select * from dbo.ImpGal_TableStudent(@studentId, @studentPersonId, @studentUNS, @studentGroupNumber) As TblStudent;",
                new SqlParameter("@studentId", System.Data.SqlDbType.BigInt) { Value = studentParams_.StudentId },
                new SqlParameter("@studentPersonId", System.Data.SqlDbType.BigInt) { Value = studentParams_.StudentPersonId },
                new SqlParameter("@studentUNS", System.Data.SqlDbType.VarChar) { Value = studentParams_.StudentUNS },
                new SqlParameter("@studentGroupNumber", System.Data.SqlDbType.VarChar) { Value = studentParams_.StudentGroupNumber }
                ).ToList();
            return result;
        }

        /// <summary>
        /// Список студентов
        /// </summary>
        public IAsyncEnumerable<IStudent> GetStudentAsync(IStudentParams studentParams_, CancellationToken token_)
        {
            throw new NotImplementedException();
        }

        private static byte[] fromInt64(long value)
        {
            const long SIGN_MASK = unchecked((long)0x8000000000000000UL);

            long xorValue = value ^ SIGN_MASK;

            var bytes = BitConverter.GetBytes(xorValue);

            return bytes.Reverse().ToArray(); // возвращаем Big-Endian
        }


    }
}
