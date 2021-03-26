using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Base.Web.Contracts;
using Base.Web.Data;
using Base.Web.Services;
using Base.Web.Utilities;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Base.Web.Controllers
{
    public class SistemasController : Controller
    {
        private readonly SistemaService _sistemaService;
        private readonly ILoggerManager _logger;

        private readonly INotyfService _notyf;

        public SistemasController(BaseContext context, ILoggerManager  logger, IMapper mapper,
            INotyfService notyf)
        {
            _sistemaService = new SistemaService(context, mapper);
            _logger = logger;
            _notyf = notyf;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<object> VerTodo(DataSourceLoadOptions loadOptions)
        {
            var lista = await _sistemaService.Lista(false);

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
            
            var entidad = _sistemaService.DeTextoToEntidad(values);

            if (!TryValidateModel(entidad))
            {
                _logger.LogError("La entidad del sistema no son validos.");
                return BadRequest(MensajesValidacion.ErrorTryValidateModel);
            }
                
            await _sistemaService.Agregar(entidad);

            return Ok(entidad);
        }

        [HttpPut]
        public async Task<IActionResult> Actualizar(Guid key, string values)
        {
            var resultado = await _sistemaService.Actualizar(key, values);

            if (!resultado)
            {
                _logger.LogError("La actualizacion del sistema tuvo un error.");
                return BadRequest(MensajesValidacion.ErrorActualizar);
            }
            else
            {
                _notyf.Success("El sistema fue actualizado");
            }

            return Ok();    
        }

        [HttpDelete]
        public async Task<IActionResult> Eliminar(Guid key)
        {
            var resultado = await _sistemaService.Eliminar(key);

            if (!resultado)
            {
                _logger.LogError("Al eliminar el elemento sistema se producjo un error.");
                return BadRequest(MensajesValidacion.ErrorEliminar);
            }

            return NoContent();
        }
    }
}
