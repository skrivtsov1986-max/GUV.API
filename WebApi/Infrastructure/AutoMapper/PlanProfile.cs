using AutoMapper;
using Domain.Entities.Plan;
using Domain.Entities.Student;
using WebApi.Model.Plan;
using WebApi.Model.Student;

namespace WebApi.Infrastructure.AutoMapper
{
    public class PlanProfile : Profile
    {
        public PlanProfile()
        {
            CreateMap<ICompetenceOfCoreCurriculum, CompetenceOfCoreCurriculumViewModel>();
            CreateMap<ICoreCurriculum, CoreCurriculumViewModel>();
            CreateMap<IGroupOfCoreCurriculum, GroupOfCoreCurriculumViewModel>();
            CreateMap<ISemesterOfCoreCurriculum, SemesterOfCoreCurriculumViewModel>();
            CreateMap<IWorkingCurriculum, WorkingCurriculumViewModel>();
            CreateMap<IDisciplineOfCoreCurriculum, DisciplineOfCoreCurriculumViewModel>();
        }
    }
}
