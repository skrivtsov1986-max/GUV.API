using AutoMapper;
using Domain.Entities.Dictionary;
using WebApi.Model.Dictionary;

namespace WebApi.Infrastructure.AutoMapper.Dictionary
{
    public class ChairProfile : Profile
    {
        public ChairProfile()
        {
            CreateMap<IChair, ChairViewModel>();
        }
    }
}
