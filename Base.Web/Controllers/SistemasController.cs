using AutoMapper;
using Base.Web.Contracts;
using Base.Web.Data;
using Base.Web.Services;
using Base.Web.Utilities;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Base.Web.Controllers
{
    public class SistemasController : Controller
    {
        private readonly SistemaService _sistemaService;
        private readonly ILoggerManager _logger;

        public SistemasController(BaseContext context, ILoggerManager  logger, IMapper mapper)
        {
            _sistemaService = new SistemaService(context, mapper);
            _logger = logger;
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
            var entidad = _sistemaService.DeTextoToEntidad(values);

            if (!TryValidateModel(entidad))
                return BadRequest(MensajesValidacion.ErrorTryValidateModel);

            await _sistemaService.Agregar(entidad);

            return Ok(entidad);
        }
    }
}
