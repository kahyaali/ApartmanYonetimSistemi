using AparmentProject.Data;
using AparmentProject.Models;
using AparmentProject.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AparmentProject.Controllers
{
    public class ResidentController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;
        private readonly GeminiService _geminiService;

        public ResidentController(AppDbContext context, IEmailService emailService, GeminiService geminiService)
        {
            _context = context;
            _emailService = emailService;
            _geminiService = geminiService;
        }

        // Kanka sürekli aynı sorguyu yazmamak için yardımcı bir metod ekledim
        private int? GetResidentId() => HttpContext.Session.GetInt32("ResidentId");

        public async Task<IActionResult> Index(int? year, int? month)
        {
            var residentId = GetResidentId();
            if (residentId == null) return RedirectToAction("Login", "Account");

            // Varsayılan: Mevcut yıl, ay 0 (Tümü)
            int selectedYear = year ?? DateTime.Now.Year;
            int selectedMonth = month ?? 0;

            var query = _context.Dues.Where(x => x.ResidentId == residentId && x.DuesYear == selectedYear);

            if (selectedMonth > 0)
            {
                query = query.Where(x => x.DuesMonth == selectedMonth);
            }

            var model = await query.OrderByDescending(x => x.DuesYear)
                                   .ThenByDescending(x => x.DuesMonth)
                                   .ToListAsync();

            // Filtreleme için mevcut yılları çekelim
            ViewBag.Years = await _context.Dues
                .Where(x => x.ResidentId == residentId)
                .Select(x => x.DuesYear).Distinct()
                .OrderByDescending(x => x).ToListAsync();

            ViewBag.SelectedYear = selectedYear;
            ViewBag.SelectedMonth = selectedMonth;

            return View(model);
        }

        // Ödemelerim
        public async Task<IActionResult> Payments(int? year, int? month)
        {
            var residentId = GetResidentId();
            if (residentId == null) return RedirectToAction("Login", "Account");

            // 1. Filtre değerlerini belirle (Yıl boşsa şimdiki yıl, Ay boşsa 0 yani "Tümü")
            int selectedYear = year ?? DateTime.Now.Year;
            int selectedMonth = month ?? 0;

            // 2. Sorguyu Başlat (Sadece ResidentId ve Yıl zorunlu olsun)
            var query = _context.Dues.Where(d => d.ResidentId == residentId && d.DuesYear == selectedYear);

            // 3. Eğer spesifik bir ay seçildiyse (0 değilse) filtreye ekle
            if (selectedMonth > 0)
            {
                query = query.Where(d => d.DuesMonth == selectedMonth);
            }

            // 4. Verileri çek (Önce Borçlar, sonra Ödemeler gelecek şekilde ID veya Date sırası)
            var filteredRecords = await query
                .OrderByDescending(x => x.DuesMonth) // Ayları büyükten küçüğe diz (Nisan, Mart...)
                .ThenBy(x => x.Id)                  // Aynı ay içinde önce ana borç (küçük ID), sonra ödemeler gelsin
                .ToListAsync();

            // 5. Grupla (View IEnumerable<IGrouping<...>> beklediği için GroupBy kullanıyoruz)
            var groupedData = filteredRecords
                .GroupBy(x => new { x.DuesYear, x.DuesMonth })
                .ToList();

            // 6. View için gerekli veriler
            // Yıl listesini veritabanındaki mevcut yıllardan çekmek daha mantıklı olur
            ViewBag.Years = await _context.Dues
                .Where(x => x.ResidentId == residentId)
                .Select(x => x.DuesYear)
                .Distinct()
                .OrderByDescending(x => x)
                .ToListAsync();

            // Eğer hiç kayıt yoksa boş liste yerine en azından son 3 yılı ekle (UI bozulmasın)
            if (ViewBag.Years.Count == 0) ViewBag.Years = new List<int> { DateTime.Now.Year };

            ViewBag.SelectedYear = selectedYear;
            ViewBag.SelectedMonth = selectedMonth;

            return View(groupedData);
        }

        public async Task<IActionResult> Announcements(int page = 1)
        {
            int pageSize = 5; // Her sayfada 5 duyuru

            var query = _context.Announcements
                .OrderByDescending(a => a.Date);

            var totalItems = await query.CountAsync();
            var announcements = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            return View(announcements);
        }

        public async Task<IActionResult> MyTickets(int page = 1)
        {
            var residentId = HttpContext.Session.GetInt32("ResidentId");
            if (residentId == null) return RedirectToAction("Login", "Account");

           
            var tickets = _context.Tickets
                .Where(t => t.ResidentId == residentId)
                .OrderByDescending(t => t.CreatedDate)
                .ToList();

            // Sayfalama için veriyi gönderiyoruz
            return View(tickets);
        }


        [HttpGet]
        public async Task<IActionResult> CreateTicket()
        {
            // Giriş yapan kullanıcının ID'sini kontrol et
            var residentId = HttpContext.Session.GetInt32("ResidentId");
            if (residentId == null) return RedirectToAction("Login", "Account");

            // Formu boş gönderiyoruz, kullanıcı sadece Başlık ve Açıklama girecek
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTicket(Ticket model)
        {
            var residentId = HttpContext.Session.GetInt32("ResidentId");
            if (residentId == null) return Json(new { success = false, message = "Oturum süresi dolmuş." });

            var resident = await _context.Residents.FindAsync(residentId);
            if (resident != null)
            {
                model.ResidentId = resident.Id;
                model.ResidentEmail = resident.Email;
                model.ResidentFullName = resident.FullName;
                model.CreatedDate = DateTime.Now;
                model.Status = 0;
            }

            ModelState.Remove("ResidentEmail");
            ModelState.Remove("ResidentFullName");
            ModelState.Remove("Resident");

            if (ModelState.IsValid)
            {
                _context.Tickets.Add(model);
                await _context.SaveChangesAsync();
                // Sayfa yönlendirmek yerine JSON dönüyoruz
                return Json(new { success = true, message = "Arıza bildiriminiz başarıyla kaydedildi." });
            }

            return Json(new { success = false, message = "Lütfen formdaki eksikleri tamamlayın." });
        }

        [HttpGet]
        public async Task<IActionResult> EditTicket(int id)
        {
            var residentId = HttpContext.Session.GetInt32("ResidentId");
            if (residentId == null) return RedirectToAction("Login", "Account");

            var ticket = await _context.Tickets.FindAsync(id);

            // Güvenlik ve sahiplik kontrolü
            if (ticket == null || ticket.ResidentId != residentId) return NotFound();

            // Sadece beklemedeki biletler düzenlenebilir
            if (ticket.Status != 0)
            {
                TempData["Error"] = "Sadece beklemedeki arıza kayıtlarını düzenleyebilirsiniz.";
                return RedirectToAction(nameof(MyTickets));
            }

            return View(ticket); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditTicket(Ticket model)
        {
            var residentId = HttpContext.Session.GetInt32("ResidentId");
            if (residentId == null) return RedirectToAction("Login", "Account");

            // Veritabanındaki orijinal kaydı takip ederek çek
            var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == model.Id && t.ResidentId == residentId);

            if (ticket == null) return NotFound();

            if (ticket.Status != 0)
            {
                TempData["Error"] = "İşleme alınmış kayıtlar güncellenemez.";
                return RedirectToAction(nameof(MyTickets));
            }

            // Sadece izin verilen alanları güncelle
            ticket.Title = model.Title;
            ticket.Description = model.Description;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Kayıt başarıyla güncellendi.";
            return RedirectToAction(nameof(MyTickets));
        }

        public async Task<IActionResult> DeleteTicket(int id)
        {
            // 1. Session'dan kullanıcıyı kontrol et (Güvenlik için)
            var residentId = HttpContext.Session.GetInt32("ResidentId");
            if (residentId == null) return RedirectToAction("Login", "Account");

            // 2. Silinecek bileti bul
            var ticket = await _context.Tickets.FindAsync(id);

            // 3. Bilet varsa ve bu kullanıcıya aitse sil (Başkası başkasının biletini silemesin)
            if (ticket != null && ticket.ResidentId == residentId)
            {
                _context.Tickets.Remove(ticket);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Arıza bildirimi başarıyla silindi.";
            }
            else
            {
                TempData["Error"] = "Bilet bulunamadı veya silme yetkiniz yok.";
            }

            return RedirectToAction(nameof(MyTickets));
        }

        [HttpPost]
        public async Task<IActionResult> ProcessPayment(int dueId, string cardNumber, string expiry, string cvv)
        {
            var residentId = GetResidentId();
            var due = await _context.Dues.FirstOrDefaultAsync(d => d.Id == dueId && d.ResidentId == residentId);

            if (due == null) return Json(new { success = false, message = "Geçersiz işlem!" });

            // Simülasyon: Ödemeyi tamamla
            due.PaidAmount = due.TotalAmount;
            due.PaymentDate = DateTime.Now;

            await _context.SaveChangesAsync();
            TempData["Success"] = "Ödeme başarıyla alındı!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> PayDueAjax(int id, string amount)
        {
            var residentId = GetResidentId();
            if (residentId == null)
                return Json(new { success = false, message = "Oturum süresi dolmuş!" });

            // JS'den gelen "500.00" formatını güvenli bir şekilde decimal'e parse et
            if (!decimal.TryParse(amount, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal odenenMiktar))
            {
                return Json(new { success = false, message = "Geçersiz ödeme tutarı!" });
            }

            // Ana borç kaydını çek (Bilgileri kopyalamak için)
            var anaBorc = await _context.Dues.FirstOrDefaultAsync(d => d.Id == id && d.ResidentId == residentId);

            if (anaBorc == null)
                return Json(new { success = false, message = "Borç kaydı bulunamadı!" });

            try
            {
                // YENİ BİR ÖDEME SATIRI OLUŞTURUYORUZ
                var yeniOdemeKaydi = new Dues
                {
                    ResidentId = anaBorc.ResidentId,
                    ResidentFullName = anaBorc.ResidentFullName, 
                    Description = anaBorc.Description + " Ödemesi",
                    TotalAmount = 0,               
                    PaidAmount = odenenMiktar,      
                    PaymentDate = DateTime.Now,    

                    // Ay bazlı gruplama için bu tarihleri ana borçla aynı yapıyoruz
                    DuesMonth = anaBorc.DuesMonth,
                    DuesYear = anaBorc.DuesYear,
                    DueDate = anaBorc.DueDate
                };

                // Veritabanına ekle
                _context.Dues.Add(yeniOdemeKaydi);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Ödeme başarıyla kaydedildi!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Sistem Hatası: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> AskAiResident(string userQuestion)
        {
            var residentId = GetResidentId();
            if (residentId == null)
                return Json(new { success = false, reply = "Oturum süreniz dolmuş. Lütfen tekrar giriş yapınız." });

            // Sakin ve borç bilgilerini çekiyoruz
            var resident = await _context.Residents.FindAsync(residentId);
            var dues = await _context.Dues.Where(d => d.ResidentId == residentId).ToListAsync();

            if (resident == null)
                return Json(new { success = false, reply = "Sistemde kayıtlı kullanıcı bilginiz bulunamadı." });

            // Finansal özet hesaplamaları
            var totalDebt = dues.Sum(d => d.TotalAmount - d.PaidAmount);
            var lastPayment = dues.Where(d => d.PaidAmount > 0)
                                  .OrderByDescending(d => d.PaymentDate)
                                  .FirstOrDefault();

            // AI'ya verdiğimiz talimatı kurumsal bir dille güncelledikticket dedim login sayfasına
            string prompt = $@"
        Sen profesyonel bir apartman yönetim dijital asistanısın. 
        Sakin Bilgileri: {resident.FullName}, Daire No: {resident.ApartmentNumber}.
        Mevcut Finansal Durum:
        - Toplam Ödenmemiş Borç: {totalDebt:N2} TL
        - Son Yapılan Ödeme Tarihi: {(lastPayment != null ? lastPayment.PaymentDate?.ToString("dd.MM.yyyy") : "Kayıt bulunmamaktadır.")}
        
        Sakin tarafından sorulan soru: '{userQuestion}'
        
        Lütfen yukarıdaki verilere dayanarak; nazik, profesyonel ve çözüm odaklı bir cevap ver. 
        Eğer borç bilgisi soruluyorsa net tutarı belirt. Yanıtın kısa ve öz olsun.";

            try
            {
                var reply = await _geminiService.SoruSorAsync(prompt);
                return Json(new { success = true, reply = reply });
            }
            catch
            {
                // Hata durumunda kullanıcıya verilen mesajı da profesyonelleştirdik
                return Json(new { success = false, reply = "Şu an bağlantı kurulamıyor. Lütfen daha sonra tekrar deneyiniz veya yönetime danışınız." });
            }
        }
    }
}