
using System.ComponentModel.DataAnnotations;
namespace AparmentProject.Models
{
    public class Ticket
    {
        public int Id { get; set; }

        [Required]
        public string ResidentEmail { get; set; } 

        [Required]
        public string ResidentFullName { get; set; } 

        [Required(ErrorMessage = "Lütfen bir başlık giriniz (Örn: Asansör Bozuk)")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Lütfen sorunu detaylıca açıklayınız")]
        public string Description { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Durum: 0: Beklemede, 1: İşlemde, 2: Tamamlandı
        public int Status { get; set; } = 0;

        public string? AdminNote { get; set; }

        // İlişki için eklenen alan
        [Required]
        public int ResidentId { get; set; }
        public virtual Resident Resident { get; set; }
    }
}
