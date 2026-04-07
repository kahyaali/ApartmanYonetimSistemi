using AparmentProject.Data;
using AparmentProject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AparmentProject.Services
{
    public class DuesAutomationService : BackgroundService
    {
        private readonly IServiceProvider _services;

        public DuesAutomationService(IServiceProvider services)
        {
            _services = services;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.Now;

                // Her ayın 1'inde, gece saat 01:00'de borçlandırma yap
                    if (now.Day == 1 && now.Hour == 1) // ay bazlı
                   // if (now.Day == 3 && now.Hour == 15 && now.Minute == 45) // gün saat dakika bazlı
                    {
                    using (var scope = _services.CreateScope())
                    {
                        var _context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                        // Sadece aktif olan sakinleri çek (Modelindeki IsActive alanını kullandık)
                        var residents = await _context.Residents
                            .Where(r => r.IsActive)
                            .ToListAsync();

                        foreach (var res in residents)
                        {
                            // Bu ay için zaten borç eklenmiş mi kontrol et
                            string monthlyDesc = $"{now.ToString("MMMM yyyy")} Aidat Borcu";
                            bool exists = await _context.Dues.AnyAsync(d => d.ResidentId == res.Id && d.Description == monthlyDesc);

                            if (!exists)
                            {
                                _context.Dues.Add(new Dues
                                {
                                    ResidentId = res.Id,                             
                                    ResidentFullName = res.FullName,
                                    TotalAmount = 5000, // Toplam aidat tutarı bilgisini giriyoruz
                                    PaidAmount = 0,
                                    Description = monthlyDesc,
                                    DueDate = new DateTime(now.Year, now.Month, 20), // Ayın 20'si son gün
                                    PaymentDate = null
                                });
                            }
                        }
                        await _context.SaveChangesAsync();
                    }
                }

                // Saatte bir kontrol et ki günü/saati kaçırmasın
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken); // saat bazlı kontrol
               // await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken); // Dakika bazlı kontrol
            }
        }
    }
}