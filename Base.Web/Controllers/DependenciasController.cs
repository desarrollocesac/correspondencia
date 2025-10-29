using AspNetCoreHero.ToastNotification.Abstractions;
using Base.Web.Contracts;
using Base.Web.Data;
using Base.Web.Data.Entities;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Base.Web.Controllers
{
    public class DependenciasController : Controller
    {
        private readonly BaseContext _context;
        private readonly ILoggerManager _logger;

        private readonly INotyfService _notyf;

        public DependenciasController(BaseContext context, ILoggerManager logger,
            INotyfService notyf)
        {
            _context = context;
            _logger = logger;
            _notyf = notyf;
        }

        [Authorize(Policy = "Ver_Remitente")]
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Policy = "Ver_Remitente")]
        [HttpGet]
        public async Task<object> VerTodo(DataSourceLoadOptions loadOptions)
        {
            var lista = await _context.DependenciaSet
                            .AsNoTracking()
                            .OrderByDescending(x => x.Nombre)
                            .ToListAsync();

            return DataSourceLoader.Load(lista, loadOptions);
        }

        [Authorize(Policy = "Ver_Asiento")]
        [HttpGet]
        public async Task<object> VerTodoParaDocumentos(DataSourceLoadOptions loadOptions)
        {
            var lista = await _context.DependenciaSet
                            .AsNoTracking()
                            .OrderByDescending(x => x.Nombre)
                            .ToListAsync();

            return DataSourceLoader.Load(lista, loadOptions);
        }

        [Authorize(Policy = "Crear_Remitente")]
        [HttpPost]
        public async Task<IActionResult> Agregar(string values)
        {
            if (values == null)
            {
                _logger.LogError("Los valores para agregar estan vacio.");
                return BadRequest("Los valores para agregar estan vacio.");
            }

            var entidad = new Dependencia();
            JsonConvert.PopulateObject(values, entidad);

            if (!TryValidateModel(entidad))
            {
                _logger.LogError("La entidad no es valida.");
                return BadRequest("La entidad no es valida.");
            }

            await _context.DependenciaSet.AddAsync(entidad);
            await _context.SaveChangesAsync();

            _notyf.Success("Fue agregado.");

            return Ok(entidad);
        }

        [Authorize(Policy = "Editar_Remitente")]
        [HttpPut]
        public async Task<IActionResult> Actualizar(Guid key, string values)
        {
            var entidad = await _context.DependenciaSet.FindAsync(key);
            JsonConvert.PopulateObject(values, entidad);

            if (entidad == null)
            {
                _logger.LogError("La actualizacion tuvo un error.");
                return BadRequest("La actualizacion tuvo un error.");
            }
            else
            {
                await _context.SaveChangesAsync();
                _notyf.Success("Fue actualizada");
            }

            return Ok();
        }

        [Authorize(Policy = "Eliminar_Remitente")]
        [HttpDelete]
        public async Task<IActionResult> Eliminar(Guid key)
        {
            var entidad = await _context.DependenciaSet.FindAsync(key);

            if (entidad == null)
            {
                _logger.LogError("Al eliminar el elemento se producjo un error.");
                return BadRequest("Al eliminar el elemento se producjo un error.");
            }

            _context.DependenciaSet.Remove(entidad);
            await _context.SaveChangesAsync();

            _notyf.Warning("Fue eliminado.");

            return NoContent();
        }
    }
}
