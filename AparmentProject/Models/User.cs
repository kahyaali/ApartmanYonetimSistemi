using System.ComponentModel.DataAnnotations;

namespace AparmentProject.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string KullanıcıAdi { get; set; }
        public string Email { get; set; }
        public string Sifre { get; set; }
        public string Role { get; set; } = "Resident";

        // Navigation
        public int? ResidentId { get; set; }
        public virtual Resident Resident { get; set; }
    }
}
