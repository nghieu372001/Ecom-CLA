

using Ecom.Domain.Entities;
using Ecom.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Ecom.Infrastructure.Persistence.Seeder
{
    public class ApplicationDbContextSeeder : IApplicationDbContextSeeder
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        public ApplicationDbContextSeeder(ApplicationDbContext dbContext, UserManager<AppUser> userManager, RoleManager<AppRole> roleManager)
        {
            _dbContext = dbContext;
            _userManager = userManager;
            _roleManager = roleManager;
        }
        public async Task SeedAsync()
        {
            if (await _dbContext.Database.CanConnectAsync())
            {
                if (!_roleManager.Roles.Any())
                {
                    var listRoleBasic = new List<string> { "ADMIN", "CLIENT", "SELLER" };
                    foreach (var role in listRoleBasic)
                    {
                        await _roleManager.CreateAsync(new AppRole { Name = role, Description = $"{role} ROLE" });
                    }
                }

                if (!_userManager.Users.Any(x => x.UserName == "admin@example.com"))
                {
                    var adminRole = await _roleManager.FindByNameAsync("ADMIN");
                    if (adminRole is null || string.IsNullOrWhiteSpace(adminRole.Name))
                    {
                        return;
                    }

                    var user = new AppUser
                    {
                        UserName = "Admin",
                        Email = "admin@example.com",
                        PhoneNumber = "09999999999",
                        Status = UserStatus.Active,
                        EmailConfirmed = true,
                    };
                    var password = "12341234";
                    var result = await _userManager.CreateAsync(user, password);
                    if (result.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(user, adminRole.Name);
                    }
                }
            }
        }
    }
}