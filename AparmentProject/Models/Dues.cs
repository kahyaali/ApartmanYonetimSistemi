
using System.ComponentModel.DataAnnotations.Schema; // Bunu en üste ekle
namespace AparmentProject.Models
{
    public class Dues
    {

        // Aidat Tablosu
        public int Id { get; set; }
        public int ResidentId { get; set; } // Hangi sakine ait?
        public string ResidentFullName { get; set; } // Listeleme için kolaylık
        public decimal TotalAmount { get; set; } // Ödenecek Toplam Tutar
        public decimal PaidAmount { get; set; } // Ödenen
        [NotMapped] // Veritabanına kaydetme, sadece kodda hesapla
        public decimal RemainingDebt => TotalAmount - PaidAmount;

        [NotMapped] // Veritabanına kaydetme, sadece kodda hesapla
        public string Status => RemainingDebt <= 0 ? "Ödendi" : "Ödenmedi";
        public DateTime? PaymentDate { get; set; }

        public int DuesMonth { get; set; } 
        public int DuesYear { get; set; }  
        public DateTime DueDate { get; set; } // Son Ödeme Tarihi
        public string Description { get; set; }

        public virtual Resident Resident { get; set; }
    }
}
