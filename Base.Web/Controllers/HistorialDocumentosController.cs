using AspNetCoreHero.ToastNotification.Abstractions;
using Base.Web.Contracts;
using Base.Web.Data;
using Base.Web.Data.Entities;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Base.Web.Controllers
{
    public class HistorialDocumentosController : Controller
    {
        private readonly BaseContext _context;
        private readonly ILoggerManager _logger;

        private readonly INotyfService _notyf;

        public HistorialDocumentosController(BaseContext context, ILoggerManager logger,
            INotyfService notyf)
        {
            _context = context;
            _logger = logger;
            _notyf = notyf;
        }

        public IActionResult Index(Guid id)
        {
            ViewBag.DocumentoId = id;

            var documento = _context.DocumentoSet.AsNoTracking()
                                .FirstOrDefault(x => x.Id == id);
            
            return View(documento);
        }

        [HttpGet]
        public async Task<object> VerTodo(Guid idDocumento, DataSourceLoadOptions loadOptions)
        {
            var lista = await _context.HistorialDocumentoSet
                            .AsNoTracking()
                            .Where(x => x.DocumentoId == idDocumento)
                            .OrderBy(x => x.Numero)
                            .ToListAsync();

            return DataSourceLoader.Load(lista, loadOptions);
        }

        [HttpPost]
        public async Task<IActionResult> Agregar(string values)
        {
            if (values == null)
            {
                _logger.LogError("Los valores para agregar estan vacio.");
                return BadRequest("Los valores para agregar estan vacio.");
            }

            var entidad = new HistorialDocumento();
            JsonConvert.PopulateObject(values, entidad);

            if (!TryValidateModel(entidad))
            {
                _logger.LogError("La entidad no es valida.");
                return BadRequest("La entidad no es valida.");
            }

            await _context.HistorialDocumentoSet.AddAsync(entidad);
            await _context.SaveChangesAsync();

            _notyf.Success("Fue agregado.");

            return Ok(entidad);
        }

        [HttpPut]
        public async Task<IActionResult> Actualizar(Guid key, string values)
        {
            var entidad = await _context.HistorialDocumentoSet.FindAsync(key);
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

        [HttpDelete]
        public async Task<IActionResult> Eliminar(Guid key)
        {
            var entidad = await _context.HistorialDocumentoSet.FindAsync(key);

            if (entidad == null)
            {
                _logger.LogError("Al eliminar el elemento se producjo un error.");
                return BadRequest("Al eliminar el elemento se producjo un error.");
            }

            _context.HistorialDocumentoSet.Remove(entidad);
            await _context.SaveChangesAsync();

            _notyf.Warning("Fue eliminado.");

            return NoContent();
        }
    }
}
