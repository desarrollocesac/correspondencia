using Base.Web.Data.Entities;
using Base.Web.Data.Enums;
using Base.Web.Utilities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Base.Web.Data.Seeds
{
    public static class UsuariosDefault
    {
        public static async Task SeedUsuarioNormalAsync(UserManager<Usuario> userManager, 
            RoleManager<IdentityRole> roleManager)
        {
            var usuarioDefault = new Usuario
            {
                UserName = "usuario",
                Email = "usuario@lolo.com",
                EmailConfirmed = true,
                PhoneNumberConfirmed = true,
            };

            if (userManager.Users.All(u => u.Id != usuarioDefault.Id))
            {
                var usuario = await userManager.FindByEmailAsync(usuarioDefault.Email);
                if (usuario == null)
                {
                    await userManager.CreateAsync(usuarioDefault, "usuario");
                    await userManager.AddToRoleAsync(usuarioDefault, Roles.Usuario.ToString());
                }
            }
        }

        public static async Task SeedSuperAdminAsync(UserManager<Usuario> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            var usuarioDefault = new Usuario
            {
                UserName = "superadmin",
                Email = "superadmin@lolo.com",
                EmailConfirmed = true,
                PhoneNumberConfirmed = true,
            };

            if (userManager.Users.All(u => u.Id != usuarioDefault.Id))
            {
                var usuario = await userManager.FindByEmailAsync(usuarioDefault.Email);
                if (usuario == null)
                {
                    await userManager.CreateAsync(usuarioDefault, "superadmin");
                    await userManager.AddToRoleAsync(usuarioDefault, Roles.Usuario.ToString());
                    await userManager.AddToRoleAsync(usuarioDefault, Roles.Admin.ToString());
                    await userManager.AddToRoleAsync(usuarioDefault, Roles.SuperAdmin.ToString());
                }

                await roleManager.SeedClaimsPorSuperAdmin();
            }
        }

        private static async Task SeedClaimsPorSuperAdmin(this RoleManager<IdentityRole> roleManager)
        {
            var adminRole = await roleManager.FindByNameAsync(Roles.SuperAdmin.ToString());
            await roleManager.AgregarPermisoClaim(adminRole, "Sistemas");
        }

        private static async Task AgregarPermisoClaim(this RoleManager<IdentityRole> roleManager, 
            IdentityRole role, string modulo)
        {
            var todoClaims = await roleManager.GetClaimsAsync(role);
            var todoPermisos = Permisos.GenerarPermisoPorModulo(modulo);
            foreach (var permiso in todoPermisos)
            {
                if (!todoClaims.Any(a => a.Type == "Permiso" && a.Value == permiso))
                {
                    await roleManager.AddClaimAsync(role, new Claim("Permiso", permiso));
                }
            }
        }
    }
}
