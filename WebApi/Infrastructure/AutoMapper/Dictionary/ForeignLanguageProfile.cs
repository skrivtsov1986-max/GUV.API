using AutoMapper;
using Domain.Entities.Dictionary;
using WebApi.Model.Dictionary;

namespace WebApi.Infrastructure.AutoMapper.Dictionary
{
    public class ForeignLanguageProfile : Profile
    {
        public ForeignLanguageProfile()
        {
            CreateMap<IForeignLanguage, ForeignLanguageViewModel>();
        }
    }
}
