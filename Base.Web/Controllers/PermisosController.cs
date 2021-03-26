using Base.Web.Data.Dtos;
using Base.Web.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Base.Web.Controllers
{
    
    public class PermisosController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;

        public PermisosController(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }
        
        public async Task<IActionResult> Index(string id)
        {
            var permisosDto = new PermisosDto();
            var todoPermisos = new List<RolClaimsDto>();

            todoPermisos.ConseguirPermisos(typeof(Permisos.Sistema), id);
            var rol = await _roleManager.FindByIdAsync(id);

            permisosDto.RolId = id;

            var claims = await _roleManager.GetClaimsAsync(rol);

            var todoValoresClaims = todoPermisos.Select(x => x.Value).ToList();
            var rolClaimValores = claims.Select(x => x.Value).ToList();

            var authorizedClaims = todoValoresClaims.Intersect(rolClaimValores).ToList();
            foreach (var permiso in todoPermisos)
            {
                if (authorizedClaims.Any(x => x == permiso.Value))
                {
                    permiso.Selecionado = true;
                }
            }

            permisosDto.RolClaims = todoPermisos;
            
            return View(permisosDto);
        }

        public async Task<IActionResult> Actualizar(PermisosDto permisosDto)
        {
            var rol = await _roleManager.FindByIdAsync(permisosDto.RolId);
            var claims = await _roleManager.GetClaimsAsync(rol);

            foreach (var claim in claims)
            {
                await _roleManager.RemoveClaimAsync(rol, claim);
            }

            var claimsSelecionado = permisosDto.RolClaims.Where(x => x.Selecionado).ToList();

            foreach (var claim in claimsSelecionado)
            {
                await _roleManager.AgregarPermisoClaim(rol, claim.Value);
            }

            return RedirectToAction("Index", new { id = permisosDto.RolId});
        }
    }
}
