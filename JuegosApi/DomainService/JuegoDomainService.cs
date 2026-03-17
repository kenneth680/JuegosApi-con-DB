using JuegosApi.Modelos;

namespace JuegosApi.DomainServices
{
    public class JuegoDomainService
    {
        public (bool esValido, string mensaje) Validar(Juego juego)
        {
            if (string.IsNullOrWhiteSpace(juego.Titulo))
                return (false, "El titulo no puede estar vacio.");

            if (string.IsNullOrWhiteSpace(juego.Genero))
                return (false, "El genero no puede estar vacio.");

            if (juego.Anio < 1970 || juego.Anio > DateTime.Now.Year)
                return (false, $"El anio debe estar entre 1970 y {DateTime.Now.Year}.");

            return (true, "OK");
        }
    }
}