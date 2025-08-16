namespace DogPack.Models
{
    public class DogBreed
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public string? Descripcion { get; set; }
        public string? ImagenUrl { get; set; }
        public string? Categoria { get; set; } // Ej. Pequeño, Mediano, Grande
    }
}
