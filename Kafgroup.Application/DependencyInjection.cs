using Kafgroup.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Kafgroup.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IHomepageService, HomepageService>();
            services.AddScoped<INavbarService, NavbarService>();
            services.AddScoped<IAboutService, AboutService>();
            services.AddScoped<IPageSettingService, PageSettingService>();
            services.AddScoped<IServiceCatalogService, ServiceCatalogService>();
            services.AddScoped<IProjectCatalogService, ProjectCatalogService>();
            services.AddScoped<ISubsidiaryCatalogService, SubsidiaryCatalogService>();
            services.AddScoped<IClientCatalogService, ClientCatalogService>();
            services.AddScoped<INewsCatalogService, NewsCatalogService>();
            services.AddScoped<IContactService, ContactService>();
            services.AddScoped<ISmtpSettingService, SmtpSettingService>();
            return services;
        }
    }
}
