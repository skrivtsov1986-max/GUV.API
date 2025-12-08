using Domain;
using Domain.Entities.Dictionary;
using Domain.Entities.Student;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using WebApi.MsSql;
using MsSql.Repositories.Classes.Dictionary;

namespace MsSql.Repositories
{
    public class DictionaryRepository : IDictionaryRepository
    {

        private readonly GUVDbContext _guvDbContext;
        
        public DictionaryRepository(GUVDbContext guvDbContext_) {
            _guvDbContext = guvDbContext_;
        }

        /// <summary>
        /// Получить формы обучения. В ГУВ нет справочника с формами обучения.
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IFormOfEducation> GetFormOfEducations()
        {
            var result = _guvDbContext.Database.SqlQuery<FormOfEducation>($"Select * from dbo.ImpGal_TableFormEd() As TblFormEd;").ToList();
            return result;

        }
        /// <summary>
        /// Получить формы обучения
        /// </summary>
        /// <returns></returns>
        public IAsyncEnumerable<IFormOfEducation> GetFormOfEducationsAsync(CancellationToken token_)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Получить факультеты
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IFaculty> GetFaculties()
        {
            var result = _guvDbContext.Database.SqlQuery<Faculty>($"Select * from dbo.ImpGal_TableFaculty() As TblFaculty;").ToList();
            return result;
        }

        

        /// <summary>
        /// Получить факультеты
        /// </summary>
        /// <returns></returns>
        public IAsyncEnumerable<IFaculty> GetFacultiesAsync(CancellationToken token_)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Получить кафедры
        /// </summary>
        /// <returns></returns>
        public IAsyncEnumerable<IChair> GetChairsAsync(CancellationToken token_)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Получить кафедры
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IChair> GetChairs()
        {
            var result = _guvDbContext.Database.SqlQuery<Chair>($"Select * from dbo.ImpGal_TableChair() As TblChair;").ToList();
            return result;
        }

        /// <summary>
        /// Получить направления подготовки
        /// </summary>
        /// <returns></returns>
        public IEnumerable<ISpeciality> GetSpecialities()
        {
            var result = _guvDbContext.Database.SqlQuery<Speciality>($"Select * from dbo.ImpGal_TableSpec() As TblSpec;").ToList();
            return result;
        }

        /// <summary>
        /// Получить направления подготовки
        /// </summary>
        /// <returns></returns>
        public IAsyncEnumerable<ISpeciality> GetSpecialitiesAsync(CancellationToken token_)
        {
            throw new NotImplementedException();
        }


        /// <summary>
        /// Получить профили/Специализации
        /// </summary>
        /// <returns></returns>
        public IEnumerable<ISpecialization> GetSpecializations()
        {
            var result = _guvDbContext.Database.SqlQuery<Specialization>($"Select * from dbo.ImpGal_TableSpez() As TblSpez;").ToList();
            return result;
        }

        /// <summary>
        /// Получить профили/Специализации
        /// </summary>
        /// <returns></returns>
        public IAsyncEnumerable<ISpecialization> GetSpecializationsAsync(CancellationToken token_)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Получить иностранные языки
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IForeignLanguage> GetForeignLanguages()
        {
            var result = _guvDbContext.Database.SqlQuery<ForeignLanguage>($"Select * from dbo.ImpGal_TableCatLang() As TblCatLang;").ToList();
            return result;
        }

        /// <summary>
        /// Получить иностранные языки
        /// </summary>
        /// <returns></returns>
        public IAsyncEnumerable<IForeignLanguage> GetForeignLanguagesAsync(CancellationToken token_)
        {
            throw new NotImplementedException();
        }


        /// <summary>
        /// Получить академические группы
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IGroup> GetGroups()
        {
            var result = _guvDbContext.Database.SqlQuery<Group>($"Select * from dbo.ImpGal_TableStudGroup() As TblStudGroup;").ToList();
            return result;
        }

        /// <summary>
        /// Получить академические группы
        /// </summary>
        /// <returns></returns>
        public IAsyncEnumerable<IGroup> GetGroupsAsync(CancellationToken token_)
        {
            throw new NotImplementedException();
        }




        /// <summary>
        /// Получить дисциплины
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IDiscipline> GetDisciplines()
        {
            var result = _guvDbContext.Database.SqlQuery<Discipline>($"Select * from dbo.ImpGal_TableDiscipl() As TblDiscipl;").ToList();
            return result;
        }

        /// <summary>
        /// Получить дисциплины
        /// </summary>
        /// <returns></returns>
        public IAsyncEnumerable<IDiscipline> GetDisciplinesAsync(CancellationToken token_)
        {
            throw new NotImplementedException();
        }


        /// <summary>
        /// Получить виды работ
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IKindOfWork> GetKindOfWorks()
        {
            var result = _guvDbContext.Database.SqlQuery<KindOfWork>($"Select * from dbo.ImpGal_TableTypeWork() As TblTypeWork;").ToList();
            return result;
        }

        /// <summary>
        /// Получить виды работ
        /// </summary>
        /// <returns></returns>
        public IAsyncEnumerable<IKindOfWork> GetKindOfWorksAsync(CancellationToken token_)
        {
            throw new NotImplementedException();
        }


        /// <summary>
        /// Шкала оценок
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IGradingScale> GetGradingScales()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Шкала оценок
        /// </summary>
        /// <returns></returns>
        public IAsyncEnumerable<IGradingScale> GetGradingScalesAsync(CancellationToken token_)
        { 
            throw new NotImplementedException();
        }
    }
}
