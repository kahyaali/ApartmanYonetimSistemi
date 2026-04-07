namespace AparmentProject.Models
{
    public class Announcement
    {
        // Duyuru Tablosu
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; } // İçerik
        public DateTime Date { get; set; } = DateTime.Now;
        public string Description { get; set; } // Ekstra açıklama
    }
}
