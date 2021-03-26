using Base.Web.Data.Dtos;
using Base.Web.Data.Entities;
using Base.Web.Data.Seeds;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Base.Web.Controllers
{
    public class UsuarioRolesController : Controller
    {
        private readonly SignInManager<Usuario> _signInManager;
        private readonly UserManager<Usuario> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsuarioRolesController(SignInManager<Usuario> signInManager, UserManager<Usuario> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _roleManager = roleManager;
        }
        
        public async Task<IActionResult> Index(string id)
        {
            var listaUsuarioRoles = new List<UsuarioRolesDto>();
            var usuario = await _userManager.FindByIdAsync(id);

            foreach (var rol in _roleManager.Roles.ToList())
            {
                var usuarioRoles = new UsuarioRolesDto
                {
                    NombreRol = rol.Name
                };
                
                if (await _userManager.IsInRoleAsync(usuario, rol.Name))
                {
                    usuarioRoles.Selecionado = true;
                }
                else
                {
                    usuarioRoles.Selecionado = false;
                }

                listaUsuarioRoles.Add(usuarioRoles);
            }

            var resultado = new ManagerUsuarioRolesDto()
            {
                UsuarioId = id,
                UsuarioRoles = listaUsuarioRoles
            };
            
            return View(resultado);
        }

        public async Task<IActionResult> Actualizar(string id, ManagerUsuarioRolesDto managerDto)
        {
            var usuario = await _userManager.FindByIdAsync(id);
            var roles = await _userManager.GetRolesAsync(usuario);
            
            var resultado = await _userManager.RemoveFromRolesAsync(usuario, roles);
            
            resultado = await _userManager.AddToRolesAsync(usuario,
                managerDto.UsuarioRoles.Where(x => x.Selecionado)
                    .Select(a => a.NombreRol));

            var usuarioActual = await _userManager.GetUserAsync(User);

            await _signInManager.RefreshSignInAsync(usuarioActual);
            await UsuariosDefault.SeedSuperAdminAsync(_userManager, _roleManager);

            return RedirectToAction("Index", new { id = id});
        }
    }
}
