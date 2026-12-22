using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kafgroup.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPageFooterFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PageNameAr",
                table: "Pages",
                type: "varchar(200)",
                maxLength: 200,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<bool>(
                name: "ShowOnFooter",
                table: "Pages",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.Sql(@"
UPDATE `Pages`
SET `PageNameAr` = CASE
    WHEN LOWER(`PageSlug`) = 'index' THEN 'الرئيسية'
    WHEN NULLIF(TRIM(`BannerTitleAr`), '') IS NOT NULL THEN TRIM(`BannerTitleAr`)
    WHEN NULLIF(TRIM(`BreadcrumbLabelAr`), '') IS NOT NULL THEN TRIM(`BreadcrumbLabelAr`)
    ELSE `PageNameAr`
END
WHERE NULLIF(TRIM(`PageNameAr`), '') IS NULL;

UPDATE `Pages`
SET `ShowOnFooter` = 1
WHERE `IsActive` = 1
  AND LOWER(`PageSlug`) IN ('index', 'about', 'services', 'projects', 'subsidiaries', 'clients-partners', 'news', 'contact');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PageNameAr",
                table: "Pages");

            migrationBuilder.DropColumn(
                name: "ShowOnFooter",
                table: "Pages");
        }
    }
}
