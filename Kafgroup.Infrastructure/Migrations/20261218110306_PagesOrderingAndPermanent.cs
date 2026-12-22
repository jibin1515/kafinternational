using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kafgroup.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PagesOrderingAndPermanent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DisplayOrder",
                table: "Pages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsPermanent",
                table: "Pages",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.Sql(@"
UPDATE `Pages`
SET `IsPermanent` = 1, `IsActive` = 1
WHERE LOWER(`PageSlug`) = 'index';

UPDATE `Pages` p
JOIN (
    SELECT p1.`Id`,
           (SELECT COUNT(*) FROM `Pages` p2
            WHERE (p2.`IsPermanent` > p1.`IsPermanent`)
               OR (p2.`IsPermanent` = p1.`IsPermanent` AND p2.`Id` <= p1.`Id`)) AS `NewOrder`
    FROM `Pages` p1
) r ON p.`Id` = r.`Id`
SET p.`DisplayOrder` = r.`NewOrder`
WHERE p.`DisplayOrder` = 0;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DisplayOrder",
                table: "Pages");

            migrationBuilder.DropColumn(
                name: "IsPermanent",
                table: "Pages");
        }
    }
}
