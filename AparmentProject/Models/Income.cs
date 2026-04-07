using System.ComponentModel.DataAnnotations;

namespace AparmentProject.Models
{
    public class Income
    {
        // Gelir Tablosu
        public int Id { get; set; }
        [Required(ErrorMessage = "Lütfen bir gelir miktarı giriniz.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Gelir miktarı 0'dan büyük olmalıdır.")]
        public decimal Amount { get; set; } // Gelir miktarı
       // public string Source { get; set; } // Gelir kaynağı (Kira, bağış vb.)
        public DateTime Date { get; set; }
      
        public string Description { get; set; }


        // Navigation
      
        public int? CategoryId { get; set; }
        public IncomeCategory? Category { get; set; }
    }
}
