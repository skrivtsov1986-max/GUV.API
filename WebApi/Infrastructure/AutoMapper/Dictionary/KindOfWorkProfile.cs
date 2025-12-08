using AutoMapper;
using Domain.Entities.Dictionary;
using WebApi.Model.Dictionary;

namespace WebApi.Infrastructure.AutoMapper.Dictionary
{
    public class KindOfWorkProfile : Profile
    {
        public KindOfWorkProfile()
        {
            CreateMap<IKindOfWork, KindOfWorkViewModel>();
        }
    }
}
