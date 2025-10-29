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
using System.Threading.Tasks;

namespace Base.Web.Controllers
{
    public class TipoDocumentosController : Controller
    {
        private readonly BaseContext _context;
        private readonly ILoggerManager _logger;

        private readonly INotyfService _notyf;

        public TipoDocumentosController(BaseContext context, ILoggerManager logger,
            INotyfService notyf)
        {
            _context = context;
            _logger = logger;
            _notyf = notyf;
        }

        [Authorize(Policy = "Ver_Tipo_Documento")]
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Policy = "Ver_Tipo_Documento")]
        [HttpGet]
        public async Task<object> VerTodo(DataSourceLoadOptions loadOptions)
        {
            var lista = await _context.TipoDocumentoSet
                            .AsNoTracking()    
                            .ToListAsync();

            return DataSourceLoader.Load(lista, loadOptions);
        }

        [Authorize(Policy = "Ver_Asiento")]
        [HttpGet]
        public async Task<object> VerTodoParaDocumentos(DataSourceLoadOptions loadOptions)
        {
            var lista = await _context.TipoDocumentoSet
                            .AsNoTracking()
                            .ToListAsync();

            return DataSourceLoader.Load(lista, loadOptions);
        }

        [Authorize(Policy = "Crear_Tipo_Documento")]
        [HttpPost]
        public async Task<IActionResult> Agregar(string values)
        {
            if (values == null)
            {
                _logger.LogError("Los valores para agregar estan vacio.");
                return BadRequest("Los valores para agregar estan vacio.");
            }

            var entidad = new TipoDocumento();
            JsonConvert.PopulateObject(values, entidad);

            if (!TryValidateModel(entidad))
            {
                _logger.LogError("La entidad no es valida.");
                return BadRequest("La entidad no es valida.");
            }

            await _context.TipoDocumentoSet.AddAsync(entidad);
            await _context.SaveChangesAsync();

            _notyf.Success("Tipo fue agregado.");

            return Ok(entidad);
        }

        [Authorize(Policy = "Editar_Tipo_Documento")]
        [HttpPut]
        public async Task<IActionResult> Actualizar(Guid key, string values)
        {
            var entidad = await _context.TipoDocumentoSet.FindAsync(key);
            JsonConvert.PopulateObject(values, entidad);

            if (entidad == null)
            {
                _logger.LogError("La actualizacion tuvo un error.");
                return BadRequest("La actualizacion tuvo un error.");
            }
            else
            {
                await _context.SaveChangesAsync();
                _notyf.Success("El tipo fue actualizado");
            }

            return Ok();
        }

        [Authorize(Policy = "Eliminar_Tipo_Documento")]
        [HttpDelete]
        public async Task<IActionResult> Eliminar(Guid key)
        {
            var entidad = await _context.TipoDocumentoSet.FindAsync(key);

            if (entidad == null)
            {
                _logger.LogError("Al eliminar el elemento se producjo un error.");
                return BadRequest("Al eliminar el elemento se producjo un error.");
            }

            _context.TipoDocumentoSet.Remove(entidad);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
