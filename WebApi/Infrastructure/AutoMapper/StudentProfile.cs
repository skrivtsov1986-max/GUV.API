using AutoMapper;
using Domain.Entities.Student;
using WebApi.Model.Student;

namespace WebApi.Infrastructure.AutoMapper
{
    public class StudentProfile : Profile
    {

        public StudentProfile()
        {
            CreateMap<IStudent, StudentViewModel>();
            CreateMap<IBenefit, BenefitViewModel>();
            CreateMap<IVacation, VacationViewModel>();
            CreateMap<IStudentForeignLanguage, StudentForeignLanguageViewModel>();
            CreateMap<IRating, RaitingViewModel>();
            CreateMap<IQualificationWork, QualificationWorkViewModel>();
            CreateMap<IOrder, OrderViewModel>();
            CreateMap<IMark, MarkViewModel>();
            CreateMap<IDisabilityGroup, DisabilityGroupViewModel>();
            CreateMap<IEducationDocument, EducationDocumentViewModel>();
        }
    }
}
