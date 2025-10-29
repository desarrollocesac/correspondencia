using Base.Web.Data.Dtos;
using Base.Web.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Base.Web.Controllers
{
    public class AutentificacionController : Controller
    {
        private UserManager<Usuario> _userManager;
        private SignInManager<Usuario> _signInManager;

        public AutentificacionController(UserManager<Usuario> userManager, SignInManager<Usuario> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }
        
        public IActionResult Index()
        {
            return View();
        }

        [AllowAnonymous]
        public IActionResult Login(string returnUrl)
        {
            LoginDto login = new LoginDto();
            login.ReturnUrl = returnUrl;
            return View(login);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            if (ModelState.IsValid)
            {
                Usuario usuario = await _userManager.FindByNameAsync(loginDto.NombreUsuario);
                if (usuario != null)
                {
                    await _signInManager.SignOutAsync();
                    Microsoft.AspNetCore.Identity.SignInResult resultado = await _signInManager
                        .PasswordSignInAsync(usuario, loginDto.Contrasenia, false, false);

                    if (resultado.Succeeded)
                        return RedirectToAction("Index", "Documentos");
                }

                ModelState.AddModelError(nameof(loginDto.NombreUsuario), "El nombre de usuario o la contraseña es incorrecto.");
            }

            return View(loginDto);
        }

        public IActionResult Logout()
        {
            //await _signInManager.SignOutAsync();
            //return RedirectToAction("Login");

            return SignOut("Cookies", "oidc");
        }

    }
}
