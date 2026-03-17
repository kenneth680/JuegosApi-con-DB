using Microsoft.EntityFrameworkCore;
using JuegosApi.Data;
using JuegosApi.DomainServices;
using JuegosApi.Modelos;

namespace JuegosApi.AppServices
{
    public class JuegoAppService
    {
        private readonly AppDbContext _context;
        private readonly JuegoDomainService _domainService;

        public JuegoAppService(AppDbContext context, JuegoDomainService domainService)
        {
            _context = context;
            _domainService = domainService;
        }

        public List<Juego> ObtenerTodos()
        {
            return _context.Juegos.Include(j => j.Categoria).ToList();
        }

        public Juego ObtenerPorId(int id)
        {
            return _context.Juegos.Include(j => j.Categoria)
                                  .FirstOrDefault(j => j.Id == id);
        }

        public List<Juego> ObtenerPorCategoria(int categoriaId)
        {
            return _context.Juegos.Include(j => j.Categoria)
                                  .Where(j => j.CategoriaId == categoriaId)
                                  .ToList();
        }

        public (bool exito, string mensaje) Agregar(Juego juego)
        {
            var (esValido, mensaje) = _domainService.Validar(juego);
            if (!esValido) return (false, mensaje);

            var categoria = _context.Categorias.FirstOrDefault(c => c.Id == juego.CategoriaId);
            if (categoria == null) return (false, $"No existe la categoria con ID {juego.CategoriaId}.");

            _context.Juegos.Add(juego);
            _context.SaveChanges();
            return (true, "Juego agregado correctamente.");
        }

        public (bool exito, string mensaje) Actualizar(int id, Juego juego)
        {
            var existente = _context.Juegos.FirstOrDefault(j => j.Id == id);
            if (existente == null) return (false, "Juego no encontrado.");

            var (esValido, mensaje) = _domainService.Validar(juego);
            if (!esValido) return (false, mensaje);

            var categoria = _context.Categorias.FirstOrDefault(c => c.Id == juego.CategoriaId);
            if (categoria == null) return (false, $"No existe la categoria con ID {juego.CategoriaId}.");

            existente.Titulo = juego.Titulo;
            existente.Genero = juego.Genero;
            existente.Anio = juego.Anio;
            existente.CategoriaId = juego.CategoriaId;
            _context.SaveChanges();
            return (true, "Juego actualizado correctamente.");
        }

        public (bool exito, string mensaje) Eliminar(int id)
        {
            var existente = _context.Juegos.FirstOrDefault(j => j.Id == id);
            if (existente == null) return (false, "Juego no encontrado.");

            _context.Juegos.Remove(existente);
            _context.SaveChanges();
            return (true, "Juego eliminado correctamente.");
        }
    }
}