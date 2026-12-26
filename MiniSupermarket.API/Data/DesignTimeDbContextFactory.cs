using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CleanHouse.API.Data
{
    // Cho EF Core Tools (Add-Migration / Update-Database) tạo DbContext
    // trực tiếp, không phụ thuộc startup project hay thư mục chạy,
    // tránh lỗi "The ConnectionString property has not been initialized".
    public class DesignTimeDbContextFactory
        : IDesignTimeDbContextFactory<CleanHouseDbContext>
    {
        public CleanHouseDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .AddJsonFile(
                    Path.Combine("MiniSupermarket.API", "appsettings.json"),
                    optional: true)
                .Build();

            var provider = configuration["DatabaseProvider"] ?? "SqlServer";
            var optionsBuilder = new DbContextOptionsBuilder<CleanHouseDbContext>();

            if (string.Equals(provider, "MySql", StringComparison.OrdinalIgnoreCase))
            {
                var mySqlConnectionString =
                    configuration.GetConnectionString("MySqlConnection")
                    ?? "Server=localhost;Port=3306;Database=CleanHouseDb;User=root;Password=123456;";
                optionsBuilder.UseMySql(mySqlConnectionString,
                    ServerVersion.AutoDetect(mySqlConnectionString));
            }
            else
            {
                var connectionString =
                    configuration.GetConnectionString("DefaultConnection")
                    ?? "Server=localhost;Database=CleanHouseDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;";
                optionsBuilder.UseSqlServer(connectionString);
            }

            return new CleanHouseDbContext(optionsBuilder.Options);
        }
    }
}
