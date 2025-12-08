using AutoMapper;
using Domain.Entities.Dictionary;
using WebApi.Model.Dictionary;

namespace WebApi.Infrastructure.AutoMapper.Dictionary
{
    public class SpecializationProfile : Profile
    {
        public SpecializationProfile()
        {
            CreateMap<ISpecialization, SpecializationViewModel>();
        }
    }
}
