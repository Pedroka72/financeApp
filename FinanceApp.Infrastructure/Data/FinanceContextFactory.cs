using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FinanceApp.Infrastructure.Data
{
    public class FinanceContextFactory : IDesignTimeDbContextFactory<FinanceContext>
    {
        public FinanceContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<FinanceContext>();
            optionsBuilder.UseSqlServer("Server=localhost;Database=FinanceAppDB;Trusted_Connection=True;TrustServerCertificate=True;");

            return new FinanceContext(optionsBuilder.Options);
        }
    }
}
