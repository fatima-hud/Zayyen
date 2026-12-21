
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Zayyen.Core.Entity;
using Zayyen.Core.Entity.Identity;
using Zayyen.Core.Enums;
using Zayyen.Database;

namespace Zayyen.Infrastructure.Identity
{
    public static class IdentitySeeder
    {
        public static async Task SeedDataAsync(
            RoleManager<IdentityRole> roleManager,
            UserManager<User> userManager,
            ApplicationDbContext dbContext,
            IConfiguration configuration)
        {
            // 1. Roles
            string[] roles =
            {
                "Admin",
                "User",
                "SuperAdmin",
                "Driver",
                "EmployeeOfPayment",
                "Dispatcher",
                "SocialMediaManager"
            };

            foreach (var roleName in roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(
                        new IdentityRole(roleName));
                }
            }

            // 2. Categories (Only if the table is empty)
            if (!await dbContext.Set<Category>().AnyAsync())
            {
                var categoryList = new List<Category>
                {
                    new Category
                    {
                        Name = "أحذية نسائية"
                    },

                    new Category
                    {
                        Name = "ملابس كاجوال نسائية"
                    },

                    new Category
                    {
                        Name = "ملابس كاجوال رجالية"
                    },

                    new Category
                    {
                        Name = "فساتين نسائية"
                    },

                    new Category
                    {
                        Name = "ملابس رياضية رجالية"
                    },

                    new Category
                    {
                        Name = "أحذية رجالية"
                    }
                };

                await dbContext.Set<Category>()
                    .AddRangeAsync(categoryList);

                await dbContext.SaveChangesAsync();
            }

            // 3. SuperAdmin (From Configuration)
            var email = configuration["SeedSuperAdmin:Email"];
            var password = configuration["SeedSuperAdmin:Password"];
            var userName = configuration["SeedSuperAdmin:UserName"];

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                return;
            }

            // Check if SuperAdmin already exists
            var superAdmin = await userManager.FindByEmailAsync(email);

            if (superAdmin == null)
            {
                superAdmin = new User
                {
                    FirstName = "Aya",
                    LastName = "Asaad",
                    Email = email,
                    EmailConfirmed = true,
                    BirthDate = new DateTime(2000, 1, 1),
                    Gender = enGender.Female,
                    UserName = userName
                };

                var result = await userManager.CreateAsync(
                    superAdmin,
                    password);

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        "فشل إنشاء السوبر أدمن: " +
                        string.Join(
                            ", ",
                            result.Errors.Select(e => e.Description)));
                }
            }

            // Assign SuperAdmin Role
            if (!await userManager.IsInRoleAsync(
                superAdmin, "SuperAdmin"))
            {
                await userManager.AddToRoleAsync(
                    superAdmin, "SuperAdmin");
            }
        }
    }
}
