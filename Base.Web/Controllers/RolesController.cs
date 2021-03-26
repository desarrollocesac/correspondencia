using AutoMapper;
using Base.Web.Contracts;
using Base.Web.Data.Entities;
using Base.Web.Services;
using Base.Web.Utilities;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Base.Web.Controllers
{
    public class RolesController : Controller
    {
        private readonly ILoggerManager _logger;
        private readonly RolService _rolService;

        public RolesController(ILoggerManager logger, RoleManager<IdentityRole> roleManager, IMapper mapper)
        {
            _logger = logger;
            _rolService = new RolService(roleManager, mapper);
        }
        
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<object> VerTodo(DataSourceLoadOptions loadOptions)
        {
            var lista = await _rolService.ListaRoles();

            return DataSourceLoader.Load(lista, loadOptions);
        }

        [HttpPost]
        public async Task<IActionResult> Agregar(string values)
        {
            if (values == null)
            {
                _logger.LogError("Los valores para agregar un rol estan vacio.");
                return BadRequest("Los valores para agregar un rol estan vacio.");
            }

            var entidad = _rolService.DeTextoToEntidad(values);

            if (!TryValidateModel(entidad))
            {
                _logger.LogError("La entidad del rol no es valida.");
                return BadRequest(MensajesValidacion.ErrorTryValidateModel);
            }

            var resultado = await _rolService.AgregarRol(entidad);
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

        [HttpDelete]
        public async Task<IActionResult> Eliminar(string key)
        {
            var resultado = await _rolService.EliminarRol(key);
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

    }
}
