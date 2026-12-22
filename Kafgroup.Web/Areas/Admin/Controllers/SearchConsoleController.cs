using Kafgroup.Web.SearchConsole;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kafgroup.Web.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class SearchConsoleController : Controller
    {
        [HttpGet("/admin/search-console")]
        public IActionResult Index() => View();

        [HttpGet("/admin/search-console/data")]
        public IActionResult Data(string? range, string? country, string? device)
        {
            Response.Headers.CacheControl = "no-store";
            return Json(SearchConsoleDemo.Build(range, country, device, DateOnly.FromDateTime(DateTime.UtcNow)));
        }
    }
}
