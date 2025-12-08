using AutoMapper;
using Domain.Entities.Dictionary;
using WebApi.Model.Dictionary;

namespace WebApi.Infrastructure.AutoMapper.Dictionary
{
    public class SpecialtyProfile : Profile
    {
        public SpecialtyProfile()
        {
            CreateMap<ISpeciality, SpecialityViewModel>();
        }
    }
}
