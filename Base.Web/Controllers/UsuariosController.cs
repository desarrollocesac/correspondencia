using AutoMapper;
using Base.Web.Contracts;
using Base.Web.Data.Entities;
using Base.Web.Services;
using Base.Web.Utilities;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Base.Web.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly UsuarioService _usuarioService;
        private readonly UserManager<Usuario> _userManager;
        private readonly ILoggerManager _logger;

        public UsuariosController(UserManager<Usuario> userManager, ILoggerManager logger, IMapper mapper)
        {
            _usuarioService = new UsuarioService(userManager, mapper);
            _userManager = userManager;
            _logger = logger;
        }
        
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async  Task<object> VerTodo(DataSourceLoadOptions loadOptions)
        {
            var usuarioActual = await UsuarioAutentificado();

            var lista = await _usuarioService.ListaUsuario(usuarioActual.Id);

            return DataSourceLoader.Load(lista, loadOptions);
        }

        [HttpPost]
        public async Task<IActionResult> Agregar(string values)
        {
            if (values == null)
            {
                _logger.LogError("Los valores para agregar un sistema estan vacio.");
                return BadRequest("Los valores para agregar un sistema estan vacio.");
            }

            var entidad = _usuarioService.DeTextoToEntidad(values);

            if (!TryValidateModel(entidad))
            {
                _logger.LogError("La entidad del sistema no son validos.");
                return BadRequest(MensajesValidacion.ErrorTryValidateModel);
            }

            var resultado = await _usuarioService.AgregarUsuario(entidad);
            if (!resultado.Succeeded)
            {
                foreach (var error in resultado.Errors)
                {
                    ModelState.TryAddModelError(error.Code, error.Description);
                }

                return BadRequest(ModelState);
            }

            return Ok(entidad);
        }

        [HttpPut]
        public async Task<IActionResult> Actualizar(string key, string values)
        {
            if (key == null)
            {
                _logger.LogError("EL Id del usuario se envio sin datos.");
                return BadRequest("El Id del usuario se envio sin datos.");
            }
            
            if (values == null)
            {
                _logger.LogError("Los valores para actualizar un usuario estan vacio.");
                return BadRequest("Los valores para actualizar un usuario estan vacio.");
            }

            var resultado = await _usuarioService.ActualizarUsuario(key, values);
            if (!resultado.Succeeded)
            {
                foreach (var error in resultado.Errors)
                {
                    ModelState.TryAddModelError(error.Code, error.Description);
                }

                return BadRequest(ModelState);
            }

            return NoContent();
        }

        [HttpDelete]
        public async Task<IActionResult> Eliminar(string key)
        {
            var resultado = await _usuarioService.EliminarUsuario(key);
            if (!resultado.Succeeded)
            {
                foreach (var error in resultado.Errors)
                {
                    ModelState.TryAddModelError(error.Code, error.Description);
                }

                return BadRequest(ModelState);
            }

            return NoContent();
        }

        private async Task<Usuario> UsuarioAutentificado()
        {
            var usuario = await _userManager.GetUserAsync(HttpContext.User);

            return usuario;
        }
    }
}
