using Base.Web.Data.Dtos;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Base.Web.Utilities
{
    public static class ClaimsHelper
    {
        public static void ConseguirPermisos(this List<RolClaimsDto> todoPermisos, 
            Type policy, string rolId)
        {
            FieldInfo[] fields = policy.GetFields(BindingFlags.Static | BindingFlags.Public);
            foreach (FieldInfo fi in fields)
            {
                todoPermisos.Add(new RolClaimsDto { 
                    Value = fi.GetValue(null).ToString(),
                    Type = "Permisos"
                });
            }
        }

        public static async Task AgregarPermisoClaim(this RoleManager<IdentityRole> roleManager, 
            IdentityRole rol, string permiso)
        {
            var todoClaims = await roleManager.GetClaimsAsync(rol);
            if (!todoClaims.Any(a => a.Type == "Permiso" && a.Value == permiso))
            {
                await roleManager.AddClaimAsync(rol, new Claim("Permiso", permiso));
            }
        }
    }
}
