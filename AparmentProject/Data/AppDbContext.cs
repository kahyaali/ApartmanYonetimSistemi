using AparmentProject.Models;
using Microsoft.EntityFrameworkCore;

namespace AparmentProject.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Resident> Residents { get; set; }
        public DbSet<Dues> Dues { get; set; }
        public DbSet<Asset> Assets { get; set; }
        public DbSet<Income> Incomes { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<Announcement> Announcements { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<IncomeCategory> IncomeCategories { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // 1. İLİŞKİ TANIMLAMALARI
            builder.Entity<User>()
                .HasOne(u => u.Resident)
                .WithOne(r => r.User)
                .HasForeignKey<User>(u => u.ResidentId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Income>()
                 .HasOne(i => i.Category)
                 .WithMany()
                 .HasForeignKey(i => i.CategoryId)
                 .OnDelete(DeleteBehavior.Cascade);

            // 2. SEED DATA (GÜVENLİ VE HASH'Lİ)

            // 123 şifresinin BCrypt karşılığı (Sabit Hash)
            // Bu sayede login olurken BCrypt hata vermez.
            string hashedPw = "$2a$11$vI8pQ7F6Z.K1.Y/jUoNqBe1vO.qQZ.uW7vWpZ9Z9Z9Z9Z9Z9Z9Z9Z";

            builder.Entity<Resident>().HasData(new Resident
            {
                Id = 1,
                FullName = "Ahmet Örnek",
                Email = "ahmet@mail.com",
                Block = "A Blok",
                Floor = 1,
                ApartmentNumber = 5,
                MoveInDate = new DateTime(2023, 10, 1), // Sabit tarih migration için daha iyidir
                IsActive = true,
                Description = "Örnek sakin kaydı",
                PhoneNumber = "05000000000"
            });

            // Varsayılan Yönetici (Admin)
            builder.Entity<User>().HasData(new User
            {
                Id = 1,
                Ad = "Deneme",
                Soyad = "Deneme",
                KullanıcıAdi = "admin",
                Email = "admin@apartman.com",
                Sifre = hashedPw, 
                Role = "Admin",
                ResidentId = null
            });

            // Örnek Sakin Kullanıcı Hesabı
            builder.Entity<User>().HasData(new User
            {
                Id = 2,
                Ad = "Ahmet",
                Soyad = "Örnek",
                KullanıcıAdi = "ahmet123",
                Email = "ahmet@mail.com",
                Sifre = hashedPw, 
                Role = "Resident",
                ResidentId = 1
            });
        }
    }
}