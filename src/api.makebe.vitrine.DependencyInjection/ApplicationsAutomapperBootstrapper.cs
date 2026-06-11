using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using lib.makebe.Applications.Mappers;

namespace api.makebe.vitrine.DependencyInjection
{
    public static class ApplicationsAutomapperBootstrapper
    {
        public static void InitializeApplicationsAutomapperBootstrapper(this IServiceCollection services)
        {
            var mapperConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new SessaoMapper());
            });

            IMapper mapper = mapperConfig.CreateMapper();
            services.AddSingleton(mapper);
        }
    }
}
