using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kafgroup.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddServiceDetailsBanner : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BannerImageAltText",
                table: "Services",
                type: "varchar(300)",
                maxLength: 300,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "BannerImagePath",
                table: "Services",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BannerImageAltText",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "BannerImagePath",
                table: "Services");
        }
    }
}
