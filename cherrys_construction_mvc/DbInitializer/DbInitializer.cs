using cherrys_construction_mvc.Data;
using cherrys_construction_mvc.DbInitializer.Interface;
using cherrys_construction_mvc.Models;
using cherrys_construction_mvc.Utility;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace cherrys_construction_mvc.DbInitializer
{

    // This is used to seed our database in Cloud once we upload project
    // Creation of admin accounts is blocked off, so we will seed the admin account into new database

    public class DbInitializer : IDbInitializer
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DbInitializer> _logger;

        public DbInitializer(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext context,
            ILogger<DbInitializer> logger)
        {
            _context = context;
            _roleManager = roleManager;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task InitializeAsync()
        {
            if ((await _context.Database.GetPendingMigrationsAsync()).Any())
            {
                await _context.Database.MigrateAsync();
            }

            if (!await _roleManager.RoleExistsAsync(StaticDetails.Role_Admin))
            {
                EnsureSucceeded(await _roleManager.CreateAsync(new IdentityRole(StaticDetails.Role_Admin)), "create admin role");
                EnsureSucceeded(await _roleManager.CreateAsync(new IdentityRole(StaticDetails.Role_Employee)), "create employee role");

                EnsureSucceeded(await _userManager.CreateAsync(new ApplicationUser
                {
                    UserName = "admin@site.com",
                    Email = "admin@site.com",
                    Name = "Admin Account",
                    PhoneNumber = "1234567891",
                    StreetAddress = "321 Admin St",
                    PostalCode = "12345",
                    City = "City",
                    State = "TS",
                    EmailConfirmed = true,
                }, "Admin789*"), "create initial admin user");

                var user = await _context.ApplicationUsers.FirstOrDefaultAsync(u => u.Email == "admin@site.com");

                if (user is not null)
                {
                    EnsureSucceeded(await _userManager.AddToRoleAsync(user, StaticDetails.Role_Admin), "assign admin role");
                }
                else
                {
                    _logger.LogInformation("Could not find initialize user to give role privileges");
                }
            }
        }

        private static void EnsureSucceeded(IdentityResult result, string operation)
        {
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Failed to {operation}: {errors}");
            }
        }
    }
}
