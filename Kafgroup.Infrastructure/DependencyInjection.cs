using Kafgroup.Application.Analytics;
using Kafgroup.Application.Common;
using Kafgroup.Application.Interfaces;
using Kafgroup.Application.PageSpeed;
using Kafgroup.Infrastructure.Analytics;
using Kafgroup.Infrastructure.PageSpeed;
using Kafgroup.Infrastructure.Persistence;
using Kafgroup.Infrastructure.Repositories;
using Kafgroup.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Kafgroup.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

            services.AddDbContext<KafgroupDbContext>(options =>
                options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 46))));

            services.AddScoped<ICmsRepository, EfCmsRepository>();
            services.AddScoped<IHomepageRepository, HomepageRepository>();
            services.AddScoped<INavbarRepository, NavbarRepository>();
            services.AddScoped<IServiceRepository, ServiceRepository>();
            services.AddScoped<IProjectRepository, ProjectRepository>();
            services.AddScoped<INewsRepository, NewsRepository>();
            services.AddScoped<IContactRepository, ContactRepository>();
            services.AddScoped<IFileStorageService, LocalFileStorageService>();

            services.Configure<RecaptchaOptions>(configuration.GetSection(RecaptchaOptions.SectionName));
            services.AddHttpClient<IRecaptchaVerifier, GoogleRecaptchaVerifier>();

            services.Configure<EmailSettingsOptions>(configuration.GetSection(EmailSettingsOptions.SectionName));
            services.AddScoped<IEmailNotificationService, MailKitEmailNotificationService>();
            services.AddScoped<Application.Services.IAdminAuthService, AdminAuthService>();

            // SEO & Social Preview Services
            services.AddScoped<ISeoAdminService, SeoAdminService>();
            services.AddScoped<ISocialService, SocialService>();

            // Visitor Analytics & Map Store
            services.Configure<AnalyticsOptions>(configuration.GetSection(AnalyticsOptions.Section));
            services.AddSingleton<IGeoLocator, GeoLocator>();
            services.AddSingleton<IAnalyticsStore, EfAnalyticsStore>();

            // Google PageSpeed Insights Client
            services.Configure<PageSpeedOptions>(configuration.GetSection(PageSpeedOptions.Section));
            services.AddHttpClient<IPageSpeedClient, PageSpeedClient>((sp, client) =>
                client.Timeout = TimeSpan.FromSeconds(Math.Clamp(
                    sp.GetRequiredService<IOptions<PageSpeedOptions>>().Value.TimeoutSeconds, 10, 300)))
                .RemoveAllLoggers();

            return services;
        }
    }
}
