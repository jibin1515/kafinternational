using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Kafgroup.Infrastructure.Persistence
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<KafgroupDbContext>
    {
        public KafgroupDbContext CreateDbContext(string[] args)
        {
            var connectionString = ResolveConnectionString()
                ?? "Server=localhost;Port=3306;Database=kafgroup_db;User=root;Password=;";

            var optionsBuilder = new DbContextOptionsBuilder<KafgroupDbContext>();
            optionsBuilder.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 46)));
            return new KafgroupDbContext(optionsBuilder.Options);
        }

        private static string? ResolveConnectionString()
        {
            var candidates = new[]
            {
                Path.Combine(Directory.GetCurrentDirectory(), "appsettings.Development.json"),
                Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json"),
                Path.Combine(Directory.GetCurrentDirectory(), "Kafgroup.Web", "appsettings.Development.json"),
                Path.Combine(Directory.GetCurrentDirectory(), "Kafgroup.Web", "appsettings.json"),
                Path.Combine(Directory.GetCurrentDirectory(), "..", "Kafgroup.Web", "appsettings.Development.json"),
                Path.Combine(Directory.GetCurrentDirectory(), "..", "Kafgroup.Web", "appsettings.json")
            };

            foreach (var path in candidates)
            {
                if (!File.Exists(path))
                {
                    continue;
                }

                using var doc = JsonDocument.Parse(File.ReadAllText(path));
                if (doc.RootElement.TryGetProperty("ConnectionStrings", out var cs) &&
                    cs.TryGetProperty("DefaultConnection", out var defaultCs))
                {
                    return defaultCs.GetString();
                }
            }

            return null;
        }
    }
}
