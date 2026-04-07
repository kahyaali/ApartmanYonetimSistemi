using System.ComponentModel.DataAnnotations;

namespace AparmentProject.Models
{
    public class Resident
    {

        // Bina sakinleri tablosu
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string? PhoneNumber { get; set; }

        [Display(Name = "Blok Adı")]
        public string Block { get; set; }

        [Display(Name = "Bulunduğu Kat")]
        public int Floor { get; set; }

        [Display(Name = "Kapı No")]
        public int ApartmentNumber { get; set; }

        public DateTime MoveInDate { get; set; } = DateTime.Now;
        public DateTime? MoveOutDate { get; set; }
        public bool IsActive { get; set; } = true;

        public string? Description { get; set; }

        public virtual User User { get; set; }
        public virtual ICollection<Dues> Dues { get; set; } = new List<Dues>();
    }
}
