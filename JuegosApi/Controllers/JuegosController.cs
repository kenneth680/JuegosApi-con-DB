using Microsoft.AspNetCore.Mvc;
using JuegosApi.AppServices;
using JuegosApi.Modelos;

namespace JuegosApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JuegosController : ControllerBase
    {
        private readonly JuegoAppService _appService;

        public JuegosController(JuegoAppService appService)
        {
            _appService = appService;
        }

        // GET
        [HttpGet]
        public IActionResult ObtenerTodos()
        {
            return Ok(_appService.ObtenerTodos());
        }

        // GET 
        [HttpGet("{id}")]
        public IActionResult ObtenerPorId(int id)
        {
            var juego = _appService.ObtenerPorId(id);
            if (juego == null) return NotFound($"No se encontro el juego con ID {id}.");
            return Ok(juego);
        }

        // GET
        [HttpGet("categoria/{categoriaId}")]
        public IActionResult ObtenerPorCategoria(int categoriaId)
        {
            var lista = _appService.ObtenerPorCategoria(categoriaId);
            if (lista.Count == 0) return NotFound($"No hay juegos para la categoria con ID {categoriaId}.");
            return Ok(lista);
        }

        // POST 
        [HttpPost]
        public IActionResult Agregar([FromBody] Juego juego)
        {
            var (exito, mensaje) = _appService.Agregar(juego);
            if (!exito) return BadRequest(mensaje);
            return Ok(mensaje);
        }

        // PUT
        [HttpPut("{id}")]
        public IActionResult Actualizar(int id, [FromBody] Juego juego)
        {
            var (exito, mensaje) = _appService.Actualizar(id, juego);
            if (!exito) return BadRequest(mensaje);
            return Ok(mensaje);
        }

        // DELETE 
        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            var (exito, mensaje) = _appService.Eliminar(id);
            if (!exito) return NotFound(mensaje);
            return Ok(mensaje);
        }
    }
}