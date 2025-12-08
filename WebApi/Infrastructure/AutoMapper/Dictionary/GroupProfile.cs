using AutoMapper;
using Domain.Entities.Dictionary;
using WebApi.Model.Dictionary;

namespace WebApi.Infrastructure.AutoMapper.Dictionary
{
    public class GroupProfile : Profile
    {
        public GroupProfile()
        {
            CreateMap<IGroup, GroupViewModel>();
        }
    }
}
