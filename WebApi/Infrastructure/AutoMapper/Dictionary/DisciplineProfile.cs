using AutoMapper;
using Domain.Entities.Dictionary;
using WebApi.Model.Dictionary;

namespace WebApi.Infrastructure.AutoMapper.Dictionary
{
    public class DisciplineProfile : Profile
    {
        public DisciplineProfile()
        {
            CreateMap<IDiscipline, DisciplineViewModel>();
        }
    }
}
