using System.Text.Json.Serialization;

namespace JuegosApi.Modelos
{
    public class Juego
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Genero { get; set; }
        public int Anio { get; set; }
        public int CategoriaId { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Categoria? Categoria { get; set; }
    }
}