using Domain.Entities.Plan;
using Domain.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MsSql.Repositories.Classes.Dictionary;
using MsSql.Repositories.Classes.Plan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebApi.MsSql;

namespace MsSql.Repositories
{
    public class PlanRepository : IPlanRepository
    {

        private readonly GUVDbContext _guvDbContext;


        public PlanRepository(GUVDbContext guvDbContext_)
        {
            _guvDbContext = guvDbContext_;

        }
        /// <summary>
        /// Получить базовые учебные планы(БУП)
        /// </summary>
        /// <returns></returns>
        public IEnumerable<ICoreCurriculum> GetCoreCurriculums()
        {
            var result = _guvDbContext.Database.SqlQuery<CoreCurriculum>(
               $"Select * From dbo.ImpGal_TableBUP() As TblBUP Order By  TblBUP.bup_number").ToList();
            return result;
          
        }
        /// <summary>
        /// Получить базовые учебные планы(БУП)
        /// </summary>
        /// <returns></returns>
        public IAsyncEnumerable<ICoreCurriculum> GetCoreCurriculumsAsync(CancellationToken token_)
        {
            throw new NotImplementedException();
        }



        /// <summary>
        /// Получить рабочие учебные планы(РУП)
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IWorkingCurriculum> GetWorkingCurriculums()
        {
            var result = _guvDbContext.Database.SqlQuery<WorkingCurriculum>(
                $"Select * From  dbo.ImpGal_TableRUP() As TblRUP order by  TblRUP.rup_number;").ToList();
            return result;

        }
        /// <summary>
        /// Получить рабочие учебные планы(РУП)
        /// </summary>
        /// <returns></returns>
        public IAsyncEnumerable<IWorkingCurriculum> GetWorkingCurriculumsAsync(CancellationToken token_)
        {
            throw new NotImplementedException();
        }



        /// <summary>
        /// Получить дисциплины БУПа
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IDisciplineOfCoreCurriculum> GetDisciplineOfCoreCurriculums(
            IDisciplineOfCoreCurriculumParams discOfCoreCurrlmParams_
            )
        {
            
              var result = _guvDbContext.Database.SqlQueryRaw<DisciplineOfCoreCurriculum>(

                $"Select * From  dbo.ImpGal_TableDisciplineBUP(@bupID) As TblDisciplineBUP;"
                ,new SqlParameter("@bupID", System.Data.SqlDbType.BigInt) { Value = discOfCoreCurrlmParams_.CoreCurriculumId }
                ).ToList();
            return result;
            
        }
        /// <summary>
        /// Получить дисциплины БУПа
        /// </summary>
        /// <returns></returns>
        public IAsyncEnumerable<IDisciplineOfCoreCurriculum> GetDisciplineOfCoreCurriculumsAsync(CancellationToken token_)
        {
            throw new NotImplementedException();
        }



        /// <summary>
        /// Получить группы БУПа
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IGroupOfCoreCurriculum> GetGroupsOfCoreCurriculum()
        {
           var result = _guvDbContext.Database.SqlQuery<GroupOfCoreCurriculum>(
               $"Select * From dbo.ImpGal_TableStGrBUP() As TblStGrBUP Order By TblStGrBUP.bup_studgroup_bup_number, TblStGrBUP.bup_studgroup_group_number;").ToList();
           return result;
            
        }
        /// <summary>
        /// Получить группы БУПа
        /// </summary>
        /// <returns></returns>
        public IAsyncEnumerable<IGroupOfCoreCurriculum> GetGroupOfCoreCurriculumsAsync(CancellationToken token_)
        {
            throw new NotImplementedException();
        }


        /// <summary>
        /// Получить семестры БУПа
        /// </summary>
        /// <returns></returns>
        public IEnumerable<ISemesterOfCoreCurriculum> GetSemesterOfCoreCurriculums()
        {
            var result = _guvDbContext.Database.SqlQuery<SemestrOfCoreCurriculum>(
                $"Select * From dbo.ImpGal_TableSemesterBUP() As TblSemesterBUP Order By TblSemesterBUP.bup_semester_bup_number, TblSemesterBUP.bup_semester_course,TblSemesterBUP.bup_semester_number;").ToList();
            return result;
        }
        /// <summary>
        /// Получить семестры БУПа
        /// </summary>
        /// <returns></returns>
        public IAsyncEnumerable<ISemesterOfCoreCurriculum> GetSemesterOfCoreCurriculumsAsync(CancellationToken token_)
        {
            throw new NotImplementedException();
        }



        /// <summary>
        /// Получить компетенции БУПа
        /// </summary>
        /// <returns></returns>
        public IEnumerable<ICompetenceOfCoreCurriculum> GetCompetencesOfCoreCurriculum()
        {
            var result = _guvDbContext.Database.SqlQuery<CompetenceOfCoreCurriculum>(
                $"Select * From dbo.ImpGal_TableCompetenceBUP() As TblCompetenceBUP Order By TblCompetenceBUP.bup_competence_bup_number ,TblCompetenceBUP.bup_competence_dis_code ,TblCompetenceBUP.bup_competence_competence_code;").ToList();
            return result;
        }
        /// <summary>
        /// Получить  компетенции БУПа
        /// </summary>
        /// <returns></returns>
        public IAsyncEnumerable<ICompetenceOfCoreCurriculum> GetCompetenceOfCoreCurriculumsAsync(CancellationToken token_)
        {
            throw new NotImplementedException();
        }


        /// <summary>
        /// Получить преподавателей дисциплин БУПа
        /// </summary>
        /// <returns></returns>
        public IEnumerable<ILecturerOfCoreCurriculum> GetLecturerOfCoreCurriculums()
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// Получить преподавателей дисциплин БУПа
        /// </summary>
        /// <returns></returns>
        public IAsyncEnumerable<ILecturerOfCoreCurriculum> GetLecturerOfCoreCurriculumsAsync(CancellationToken token_)
        {
            throw new NotImplementedException();
        }
    }
}
