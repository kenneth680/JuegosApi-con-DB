using JuegosApi.Data;
using JuegosApi.Modelos;

namespace JuegosApi.AppServices
{
    public class CategoriaAppService
    {
        private readonly AppDbContext _context;

        public CategoriaAppService(AppDbContext context)
        {
            _context = context;
        }

        public List<Categoria> ObtenerTodas()
        {
            return _context.Categorias.ToList();
        }

        public (bool exito, string mensaje) Agregar(Categoria categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria.Nombre))
                return (false, "El nombre de la categoria no puede estar vacio.");

            _context.Categorias.Add(categoria);
            _context.SaveChanges();
            return (true, "Categoria agregada correctamente.");
        }
    }
}