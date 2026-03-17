using Microsoft.AspNetCore.Mvc;
using JuegosApi.AppServices;
using JuegosApi.Modelos;

namespace JuegosApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly CategoriaAppService _appService;

        public CategoriasController(CategoriaAppService appService)
        {
            _appService = appService;
        }

        // GET
        [HttpGet]
        public IActionResult ObtenerTodas()
        {
            return Ok(_appService.ObtenerTodas());
        }

        // POST
        [HttpPost]
        public IActionResult Agregar([FromBody] Categoria categoria)
        {
            var (exito, mensaje) = _appService.Agregar(categoria);
            if (!exito) return BadRequest(mensaje);
            return Ok(mensaje);
        }
    }
}