namespace Kafgroup.Application.DTOs
{
    public class NavbarMenuAdminItemDto
    {
        public string MenuKey { get; set; } = string.Empty;
        public string MenuName { get; set; } = string.Empty;
        public string MenuNameAr { get; set; } = string.Empty;
        public string RoutePath { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        public bool IsVisible { get; set; } = true;
        public string? HomepageSectionKey { get; set; }
        public string? HomepageSectionName { get; set; }
        public bool? IsHomepageSectionActive { get; set; }
    }

    public class NavbarAdminDashboardDto
    {
        public List<NavbarMenuAdminItemDto> Menus { get; set; } = [];
        public int VisibleCount { get; set; }
        public int HiddenCount { get; set; }
    }

    public class NavbarToggleResultDto
    {
        public bool Found { get; set; }
        public string MenuKey { get; set; } = string.Empty;
        public bool IsVisible { get; set; }
        public string? HomepageSectionKey { get; set; }
        public bool? HomepageSectionActive { get; set; }
    }
}
