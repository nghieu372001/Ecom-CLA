

namespace Ecom.Infrastructure.Persistence.Seeder
{
    public interface IApplicationDbContextSeeder
    {
        Task SeedAsync();
    }
}