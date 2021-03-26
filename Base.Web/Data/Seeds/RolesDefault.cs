using Base.Web.Data.Enums;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace Base.Web.Data.Seeds
{
    public static class RolesDefault
    {
        public static async Task SeedAsync(RoleManager<IdentityRole> roleManager)
        {
            await roleManager.CreateAsync(new IdentityRole(Roles.SuperAdmin.ToString()));
            await roleManager.CreateAsync(new IdentityRole(Roles.Admin.ToString()));
            await roleManager.CreateAsync(new IdentityRole(Roles.Usuario.ToString()));
        }
    }
}
