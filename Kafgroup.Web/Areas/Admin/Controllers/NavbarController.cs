using Kafgroup.Application.Services;
using Kafgroup.Web.Areas.Admin.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kafgroup.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class NavbarController : Controller
    {
        private readonly INavbarService _navbarService;

        public NavbarController(INavbarService navbarService)
        {
            _navbarService = navbarService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var model = await _navbarService.GetAdminDashboardAsync(cancellationToken);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleSection([FromBody] ToggleSectionRequest request, CancellationToken cancellationToken)
        {
            if (request is null || string.IsNullOrWhiteSpace(request.SectionKey))
            {
                return BadRequest("SectionKey is required.");
            }

            var result = await _navbarService.SetMenuVisibilityAsync(request.SectionKey, request.IsActive, cancellationToken);
            if (!result.Found)
            {
                return NotFound("Unknown navbar menu key.");
            }

            return Ok(new
            {
                success = true,
                menuKey = result.MenuKey,
                isActive = result.IsVisible,
                homepageSectionKey = result.HomepageSectionKey,
                homepageSectionActive = result.HomepageSectionActive
            });
        }
    }
}
