using Kafgroup.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Kafgroup.Web.Filters
{
    /// <summary>
    /// Returns HTTP 404 when the target page record exists in Pages &amp; Banners and is marked Inactive.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public sealed class RequireActivePageAttribute : Attribute, IAsyncActionFilter
    {
        private readonly string _pageSlug;

        public RequireActivePageAttribute(string pageSlug)
        {
            _pageSlug = pageSlug;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var pageService = context.HttpContext.RequestServices.GetRequiredService<IPageSettingService>();
            if (!await pageService.IsPagePubliclyActiveAsync(_pageSlug, context.HttpContext.RequestAborted))
            {
                context.Result = new NotFoundResult();
                return;
            }

            await next();
        }
    }
}
