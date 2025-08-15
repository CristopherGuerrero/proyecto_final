namespace AnalyticsService.Models
{
    public class Post
    {
        public int Id { get; set; }
        public string Image { get; set; } = string.Empty;
        public string Caption { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public int Likes { get; set; }
        public string? Location { get; set; }
    }
}
