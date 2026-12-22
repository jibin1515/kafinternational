using Kafgroup.Application;
using Kafgroup.Infrastructure;
using Kafgroup.Web.Analytics;
using Kafgroup.Web.Areas.Admin.Services;
using Kafgroup.Web.Helpers;
using Kafgroup.Web.Middleware;
using Kafgroup.Web.PageSpeed;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMemoryCache();
builder.Services.AddControllersWithViews();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddSingleton<AnalyticsIngestService>();
builder.Services.AddSingleton<AnalyticsReportService>();
builder.Services.AddHostedService<AnalyticsWriterService>();
builder.Services.AddScoped<PageSpeedService>();
builder.Services.AddSingleton<SeoSettingsService>();
builder.Services.AddScoped<PublicPageCatalog>();
builder.Services.AddScoped<LlmsBuilder>();
builder.Services.AddScoped<SeoToolsService>();
builder.Services.AddScoped<SeoChecklistService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Admin/Account/Login";
        options.LogoutPath = "/Admin/Account/Logout";
        options.AccessDeniedPath = "/Admin/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseMiddleware<SeoRedirectMiddleware>();
app.UseMiddleware<CrawlerHitMiddleware>();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Analytics}/{action=Visits}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
