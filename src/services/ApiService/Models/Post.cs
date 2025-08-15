namespace ApiService.Models
{
    // Clase abstracta base para extender a otros tipos de contenido en el futuro
    public abstract class ContentItem
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
    }

    public class Post : ContentItem
    {
        public string Image { get; set; } = string.Empty; // Data URL (Base64)
        public string Caption { get; set; } = string.Empty;
        public int Likes { get; set; }
        public string? Location { get; set; }

        // Constructor por defecto
        public Post() { }

        // Constructor con parámetros (sobrecarga)
        public Post(string image, string caption, DateTime date, string? location = null, int likes = 0)
        {
            Image = image;
            Caption = caption;
            Date = date;
            Location = location;
            Likes = likes;
        }
    }

    public record PostCreateDto(string Image, string Caption, DateTime Date, string? Location, int? Likes);
}
