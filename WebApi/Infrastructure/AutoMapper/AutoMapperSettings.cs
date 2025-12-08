using WebApi.Infrastructure.AutoMapper.Dictionary;

namespace WebApi.Infrastructure.AutoMapper
{
    public static class AutoMapperSettings
    {

        public static void ConfigureMappingProfiles(this IServiceCollection serviceScope_)
        {
            //Dictionary
            serviceScope_.AddAutoMapper(cfg => cfg.AddProfile<FacultyProfile>());
            serviceScope_.AddAutoMapper(cfg => cfg.AddProfile<ChairProfile>());
            serviceScope_.AddAutoMapper(cfg => cfg.AddProfile<SpecialtyProfile>());
            serviceScope_.AddAutoMapper(cfg => cfg.AddProfile<SpecializationProfile>());
            serviceScope_.AddAutoMapper(cfg => cfg.AddProfile<ForeignLanguageProfile>());
            serviceScope_.AddAutoMapper(cfg => cfg.AddProfile<GroupProfile>());
            serviceScope_.AddAutoMapper(cfg => cfg.AddProfile<DisciplineProfile>());
            serviceScope_.AddAutoMapper(cfg => cfg.AddProfile<KindOfWorkProfile>());

            //Student
            serviceScope_.AddAutoMapper(cfg => cfg.AddProfile<StudentProfile>());

            //Plan
            serviceScope_.AddAutoMapper(cfg => cfg.AddProfile<PlanProfile>());
            


        }

    }
}
