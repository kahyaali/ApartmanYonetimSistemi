namespace AparmentProject.Models
{
    public class Asset
    {
        // Demirbaş tablosu
        public int Id { get; set; }
        public string ItemName { get; set; }
        public string ImageUrl { get; set; } // Bina/Demirbaş resmi
        public string Description { get; set; }
    }
}
