using AutoMapper;
using Domain.Entities.Dictionary;
using Domain.Entities.Plan;
using WebApi.Model.Dictionary;
using WebApi.Model.Plan;

namespace WebApi.Infrastructure.AutoMapper.Dictionary
{
    public class FacultyProfile : Profile
    {
        public FacultyProfile()
        {
            CreateMap<IFaculty, FacultyViewModel>();
        }
    }
}
