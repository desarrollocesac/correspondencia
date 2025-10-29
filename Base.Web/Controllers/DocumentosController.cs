using AspNetCoreHero.ToastNotification.Abstractions;
using Base.Web.Contracts;
using Base.Web.Data;
using Base.Web.Data.Entities;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Base.Web.Controllers
{
    public class DocumentosController : Controller
    {
        private readonly BaseContext _context;
        private readonly ILoggerManager _logger;

        private readonly INotyfService _notyf;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public DocumentosController(BaseContext context, ILoggerManager logger,
            INotyfService notyf, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _logger = logger;
            _notyf = notyf;
            _webHostEnvironment = webHostEnvironment;
        }

        [Authorize(Policy = "Ver_Asiento")]
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Policy = "Ver_Asiento")]
        public IActionResult Inde()
        {
            return View();
        }

        [Authorize(Policy = "Ver_Asiento")]
        public IActionResult ListaRecursosHumanos() => View();

        [Authorize(Policy = "Ver_Asiento")]
        public IActionResult Historial(Guid id)
        {
            ViewBag.IdDocumento = id;
            return View();
        }

        [Authorize(Policy = "Crear_Asiento")]
        public async Task<IActionResult> NuevoEditar(Guid id) 
        {
            Documento documento;

            if (id == Guid.Empty)
                documento = new Documento();
            else
                documento = await _context.DocumentoSet.FirstOrDefaultAsync(x => x.Id == id);

            return View(documento);
        }

        [Authorize(Policy = "Crear_Asiento")]
        public async Task<IActionResult> NuevoEditarRrHh(Guid id)
        {
            Documento documento;

            if (id == Guid.Empty)
                documento = new Documento();
            else
                documento = await _context.DocumentoSet.FirstOrDefaultAsync(x => x.Id == id);

            return View(documento);
        }

        [Authorize(Policy = "Crear_Asiento")]
        [HttpPost]
        public async Task<IActionResult> Guardar(Documento documento, IFormFile documentoEscanedo)
        {
            if (documentoEscanedo != null)
                documento.DocumentoEscanedo = SubirDocumento(documentoEscanedo, "documentos");

            documento.Estado = true;
            
            if (documento.Id == Guid.Empty)
            {
                await _context.DocumentoSet.AddAsync(documento);
                if (documento.DocumentoReferenciaId == null)
                    documento.DocumentoReferenciaId = documento.Id;
            }
            else
                _context.DocumentoSet.Update(documento);

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }


        [Authorize(Policy = "Ver_Asiento")]
        [HttpGet]
        public async Task<object> VerTodo(DataSourceLoadOptions loadOptions)
        {
            var lista = await _context.DocumentoSet
                            .AsNoTracking()
                            .Where(x => x.EsRrHh == false)
                            .OrderBy(x => x.Numero)
                            .ToListAsync();

            return DataSourceLoader.Load(lista, loadOptions);
        }

        [Authorize(Policy = "Ver_Asiento")]
        [HttpGet]
        public async Task<object> VerTodoRrHh(DataSourceLoadOptions loadOptions)
        {
            var lista = await _context.DocumentoSet
                            .AsNoTracking()
                            .Where(x => x.EsRrHh)
                            .OrderBy(x => x.Numero)
                            .ToListAsync();

            return DataSourceLoader.Load(lista, loadOptions);
        }

        [Authorize(Policy = "Ver_Asiento")]
        [HttpGet]
        public async Task<object> VerHistorial(Guid id, DataSourceLoadOptions loadOptions)
        {
            var lista = new List<Documento>();
            
            if (id != Guid.Empty || id != null)
            {
                lista = await _context.DocumentoSet
                    .Where(x => x.DocumentoReferenciaId == id).OrderBy(x => x.FechaDocumento)
                    .ToListAsync();

                //if (lista.Any())
                //{
                //    var ultimo = await _context.DocumentoSet
                //    .FirstOrDefaultAsync(x => x.Id == id);

                //    lista.Add(ultimo);
                //}
            }

            return DataSourceLoader.Load(lista, loadOptions);
        }

        [Authorize(Policy = "Crear_Asiento")]
        [HttpPost]
        public async Task<IActionResult> Agregar(string values)
        {
            if (values == null)
            {
                _logger.LogError("Los valores para agregar estan vacio.");
                return BadRequest("Los valores para agregar estan vacio.");
            }

            var entidad = new Documento();
            JsonConvert.PopulateObject(values, entidad);

            if (!TryValidateModel(entidad))
            {
                _logger.LogError("La entidad no es valida.");
                return BadRequest("La entidad no es valida.");
            }

            await _context.DocumentoSet.AddAsync(entidad);
            await _context.SaveChangesAsync();

            _notyf.Success("Fue agregado.");

            return Ok(entidad);
        }

        [Authorize(Policy = "Editar_Asiento")]
        [HttpPut]
        public async Task<IActionResult> Actualizar(Guid key, string values)
        {
            var entidad = await _context.DocumentoSet.FindAsync(key);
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

        [Authorize(Policy = "Eliminar_Asiento")]
        [HttpDelete]
        public async Task<IActionResult> Eliminar(Guid key)
        {
            var entidad = await _context.DocumentoSet.FindAsync(key);

            if (entidad == null)
            {
                _logger.LogError("Al eliminar el elemento se producjo un error.");
                return BadRequest("Al eliminar el elemento se producjo un error.");
            }

            _context.DocumentoSet.Remove(entidad);
            await _context.SaveChangesAsync();

            _notyf.Warning("Fue eliminado.");

            return NoContent();
        }

        public string SubirDocumento(IFormFile documento, string ruta)
        {
            string nombreUnico = null;

            if (documento != null)
            {
                string folder = Path.Combine(_webHostEnvironment.WebRootPath, ruta);
                var extension = Path.GetExtension(documento.FileName);
                nombreUnico = Guid.NewGuid().ToString() + extension;
                string rutaArchivo = Path.Combine(folder, nombreUnico);

                using (var fileStrem = new FileStream(rutaArchivo, FileMode.Create))
                {
                    documento.CopyTo(fileStrem);
                }
            }

            string resultado = null;

            if (nombreUnico != null)
            {
                resultado = ruta + "/" + nombreUnico;
            }

            return resultado;
        }

        public async Task<IActionResult> DescargarDocumento(Guid id)
        {
            var documento = await _context.DocumentoSet.FirstOrDefaultAsync(x => x.Id == id);

            if (documento == null)
                return RedirectToAction("ErrorDescarga");

            if (documento.DocumentoEscanedo == null)
                return RedirectToAction("ErrorDescarga");

            var ruta = $"~/{documento.DocumentoEscanedo}";

            Response.Headers.Add("Content-Disposition", "inline; filename=Curriculum");

            return File(ruta, "application/pdf");
        }

        public IActionResult ErrorDescarga() => View();
    }
}
