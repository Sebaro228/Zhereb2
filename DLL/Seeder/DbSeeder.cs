using AspNetCore.Identity.MongoDbCore.Models;
using Domain.Roles;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zhereb2.Models;

namespace DLL.Seeder
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAsync(IServiceProvider provider)
        {
            var roleManager = provider.GetRequiredService<RoleManager<MongoDbIdentityRole>>();
            if (!await roleManager.RoleExistsAsync(Roles.Admin)) await roleManager.CreateAsync(new MongoDbIdentityRole(Roles.Admin));
            if (!await roleManager.RoleExistsAsync(Roles.User)) await roleManager.CreateAsync(new MongoDbIdentityRole(Roles.User));
        }
        public static async Task SeedAdminUserAsync(IServiceProvider provider, IConfiguration configuration)
        {
            var userManager = provider.GetRequiredService<UserManager<User>>();
            var email = "admin@gmail.com";
            var name = "superAdmin";
            var password = configuration["AdminPassword"];
            var admin = await userManager.FindByEmailAsync(email);
            if (admin == null)
            {
                admin = new User
                {
                    Email = email,
                    UserName = name,
                };
                var res = await userManager.CreateAsync(admin, password);
                if (res.Succeeded) await userManager.AddToRoleAsync(admin, Roles.Admin);
            }
        }
    }
}
