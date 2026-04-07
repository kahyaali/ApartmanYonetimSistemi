using AparmentProject.Data;
using AparmentProject.Models;
using AparmentProject.Models.ViewModels;
using AparmentProject.Services;
using BCrypt.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace AparmentProject.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;
        private readonly GeminiService _geminiService;

        public AdminController(AppDbContext context, IEmailService emailService, GeminiService geminiService)
        {
            _context = context;
            _emailService = emailService;
            _geminiService = geminiService;
        }

        private IActionResult CheckAuth()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(role)) return RedirectToAction("Login", "Account");
            if (role != "Admin") return RedirectToAction("AccessDenied", "Home");
            return null;
        }

        private bool IsAdmin() => HttpContext.Session.GetString("UserRole") == "Admin";

       

        public async Task<IActionResult> Index()
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            // --- 1. Finansal veriler ---
            var totalPaidDues = await _context.Dues
                .Where(d => d.PaidAmount > 0)
                .SumAsync(d => (decimal?)d.PaidAmount) ?? 0;

            var totalOtherIncome = await _context.Incomes.SumAsync(i => (decimal?)i.Amount) ?? 0;
            var totalExpenses = await _context.Expenses.SumAsync(e => (decimal?)e.Amount) ?? 0;

            decimal netCash = (totalPaidDues + totalOtherIncome) - totalExpenses;
            var totalDebtsCreated = await _context.Dues.SumAsync(d => (decimal?)d.TotalAmount) ?? 0;
            decimal totalPending = totalDebtsCreated - totalPaidDues;

            ViewBag.TotalCollected = totalPaidDues + totalOtherIncome;
            ViewBag.TotalExpenses = totalExpenses;
            ViewBag.NetCash = netCash;
            ViewBag.TotalPending = totalPending;

            // --- 2. İstatistikler ---
            ViewBag.TotalResidents = await _context.Residents.CountAsync();
            ViewBag.PendingTickets = await _context.Tickets.CountAsync(t => t.Status == 0);
            ViewBag.RecentAnnouncements = await _context.Announcements
                .OrderByDescending(a => a.Date)
                .Take(5)
                .ToListAsync();

            // --- 3. AI Analizi ---
            string aiJsonResponse;
            try
            {
                // Metod, NetCash ve TotalPending değerlerini alıyor
                aiJsonResponse = await GetAiFinanceAdvice(netCash, totalPending);

                // Gelen JSON geçerli mi kontrol et, değilse fallback
                try
                {
                    var doc = JsonDocument.Parse(aiJsonResponse);
                }
                catch
                {
                    aiJsonResponse = "{\"problem\": \"AI yanıtı geçersiz formatta.\", \"actions\": [\"Lütfen daha sonra tekrar deneyin\"]}";
                }
            }
            catch
            {
                aiJsonResponse = "{\"problem\": \"Finansal analiz şu an gerçekleştirilemiyor.\", \"actions\": [\"Lütfen sayfayı yenileyiniz.\"]}";
            }

            // --- 4. ViewBag'e güvenli JSON olarak ata ---
            ViewBag.AiAnalysis = aiJsonResponse;

            return View();
        }

        public async Task<IActionResult> ResidentList()
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var residents = await _context.Residents
                                          .OrderBy(r => r.Block)
                                          .ThenBy(r => r.ApartmentNumber)
                                          .ToListAsync();
            return View(residents);
        }

        [HttpGet]
        public IActionResult CreateResident()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateResident(Resident model)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                try
                {
                    // 1. Sakini Kaydet (Önce bunu yapmalıyız ki ID oluşsun)
                    _context.Residents.Add(model);
                    await _context.SaveChangesAsync();

                    // 2. İsim Ayırma
                    var nameParts = model.FullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    string ad = nameParts.Length > 1 ? string.Join(" ", nameParts.Take(nameParts.Length - 1)) : model.FullName;
                    string soyad = nameParts.Length > 1 ? nameParts.Last() : "";

                    // 3. Kullanıcı Hesabı Oluştur (Yeni ResidentId ile bağla!)
                    var newUser = new User
                    {
                        Ad = ad,
                        Soyad = soyad,
                        Email = model.Email,
                        KullanıcıAdi = model.Email.Split('@')[0],
                        Sifre = BCrypt.Net.BCrypt.HashPassword("123456"),
                        Role = "Resident",
                        ResidentId = model.Id // KRİTİK BAĞLANTI BURASI KANKA
                    };

                    _context.Users.Add(newUser);
                    await _context.SaveChangesAsync();

                    // 4. Mail Gönderimi
                    string subject = "Apartman Yönetim Sistemine Hoş Geldiniz! 🏢";
                    string body = $@"<h2>Merhaba {ad},</h2><p>Giriş Bilgileriniz:<br>Kullanıcı: {newUser.KullanıcıAdi}<br>Şifre: 123456</p>";

                    try { await _emailService.SendEmailAsync(model.Email, subject, body); }
                    catch { TempData["Warning"] = "Kayıt yapıldı ama mail gitmedi."; }

                    TempData["Success"] = "Kayıt başarıyla tamamlandı.";
                    return RedirectToAction("ResidentList");
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Hata: " + ex.Message;
                }
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> EditResident(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var resident = await _context.Residents.FindAsync(id);
            if (resident == null) return NotFound();
            return View(resident);
        }

        [HttpPost]
        public async Task<IActionResult> EditResident(Resident model)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(model);

                    // Bağlı kullanıcıyı ResidentId üzerinden bul (E-posta değişmiş olabilir, ID değişmez!)
                    var userAccount = await _context.Users.FirstOrDefaultAsync(u => u.ResidentId == model.Id);
                    if (userAccount != null)
                    {
                        var nameParts = model.FullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        userAccount.Ad = nameParts.Length > 1 ? string.Join(" ", nameParts.Take(nameParts.Length - 1)) : model.FullName;
                        userAccount.Soyad = nameParts.Length > 1 ? nameParts.Last() : "";
                        userAccount.Email = model.Email;
                        _context.Update(userAccount);
                    }

                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Bilgiler güncellendi.";
                    return RedirectToAction("ResidentList");
                }
                catch (Exception ex) { TempData["Error"] = "Hata: " + ex.Message; }
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteResident(int id)
        {
            if (!IsAdmin()) return Json(new { success = false, message = "Yetkisiz!" });

            var resident = await _context.Residents.FindAsync(id);
            if (resident != null)
            {
                // ResidentId üzerinden kullanıcıyı bul ve sil
                var userAccount = await _context.Users.FirstOrDefaultAsync(u => u.ResidentId == id);
                if (userAccount != null) _context.Users.Remove(userAccount);

                _context.Residents.Remove(resident);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Sakin ve hesap silindi." });
            }
            return Json(new { success = false, message = "Kayıt bulunamadı." });
        }

        // --- Aidat Listesi ---

        public async Task<IActionResult> DuesList(int? year, int? month, int? residentId)
        {
            if (CheckAuth() != null) return CheckAuth();

            // 1. Filtre değerlerini belirle (Boşsa güncel tarih)
            int filterYear = year ?? DateTime.Now.Year;
            int filterMonth = month ?? 0; // Varsayılan olarak 0 (Tüm Aylar) yaptık

            // 2. Sakinleri dropdown için çek (SelectListItem olarak)
            ViewBag.Residents = await _context.Residents
                .OrderBy(r => r.FullName)
                .Select(r => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = r.Id.ToString(),
                    Text = r.FullName
                })
                .ToListAsync();

            // 3. Sorguyu başlat
            var query = _context.Dues.Include(d => d.Resident).AsQueryable();

            // 4. Yıl filtresi (Her zaman uygulanır)
            query = query.Where(x => x.DuesYear == filterYear);

            // 5. Ay filtresi (Eğer 0'dan büyükse seçili ayı getir, yoksa tüm yılı getir)
            if (filterMonth > 0)
            {
                query = query.Where(x => x.DuesMonth == filterMonth);
            }

            // 6. Sakin filtresi (Eğer bir sakin seçildiyse)
            if (residentId.HasValue)
            {
                query = query.Where(x => x.ResidentId == residentId.Value);
            }

            var dues = await query
                .OrderBy(d => d.DueDate)
                .ThenBy(d => d.Id)
                .ToListAsync();

            // 7. View'a geri gönderilecek değerler
            ViewBag.SelectedYear = filterYear;
            ViewBag.SelectedMonth = filterMonth;
            ViewBag.SelectedResidentId = residentId;

            return View(dues);
        }

        [HttpGet]
        public IActionResult GetResidentDuesDetail(int residentId)
        {
            var history = _context.Dues
                .Where(d => d.ResidentId == residentId)
                .OrderByDescending(d => d.DuesYear)
                .ThenByDescending(d => d.DuesMonth)
                .ThenBy(d => d.Id)
                .ToList();

            return PartialView("_ResidentDuesDetailPartial", history);
        }

        [HttpGet]
        public async Task<IActionResult> CreateDues(int? residentId)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            ViewBag.Residents = await _context.Residents.ToListAsync();
            var model = new Dues { DueDate = DateTime.Now.AddDays(15) };
            if (residentId.HasValue) model.ResidentId = residentId.Value;
            return View(model);
        }

        // --- YENİ AİDAT TANIMLAMA (Borç Oluşturma) ---
        [HttpPost]
        public async Task<IActionResult> CreateDues(Dues model)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var resident = await _context.Residents.FindAsync(model.ResidentId);
            if (resident != null) model.ResidentFullName = resident.FullName;

            // Kanka burada 'PaidAmount' 0 olmalı çünkü bu sadece borç tanımı
            model.PaidAmount = 0;
            model.PaymentDate = null;
            // Açıklama kısmına "Mart 2026 Aidat Borcu" gibi bir şey yazarsın

            _context.Dues.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("DuesList");
        }

        // --- AİDAT ÖDEME İŞLEMİ (Borçtan Düşme/Ödeme Kaydı) ---
        [HttpPost]
        public async Task<IActionResult> PayDues(int parentId, decimal payAmount, string description)
        {
            if (!IsAdmin()) return Json(new { success = false });

            var parentDue = await _context.Dues.FindAsync(parentId);
            if (parentDue == null) return Json(new { success = false, message = "Borç kaydı bulunamadı." });

            var paymentEntry = new Dues
            {
                ResidentId = parentDue.ResidentId,
                ResidentFullName = parentDue.ResidentFullName,
                TotalAmount = 0,
                PaidAmount = payAmount,

                // KRİTİK: Ana borcun ay ve yılını buraya kopyalıyoruz
                DuesMonth = parentDue.DuesMonth,
                DuesYear = parentDue.DuesYear,

                PaymentDate = DateTime.Now,
                DueDate = parentDue.DueDate,
                Description = string.IsNullOrEmpty(description) ? $"{parentDue.Description} için ödeme" : description
            };

            _context.Dues.Add(paymentEntry);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Ödeme işlendi." });
        }

        [HttpPost]
        public async Task<IActionResult> GenerateMonthlyDues(string amount, string description)
        {
            if (!IsAdmin()) return Json(new { success = false, message = "Yetkiniz yok!" });

            // 1. Tutar Çevirme (Nokta/Virgül Sorunu Çözümü)
            if (!decimal.TryParse(amount.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal parsedAmount) || parsedAmount <= 0)
            {
                return Json(new { success = false, message = "Lütfen geçerli bir tutar giriniz!" });
            }

            // 2. Sakinleri Getir
            var residents = await _context.Residents.ToListAsync();
            if (!residents.Any()) return Json(new { success = false, message = "Aidat yansıtılacak sakin bulunamadı!" });

            try
            {
                foreach (var r in residents)
                {
                    _context.Dues.Add(new Dues
                    {
                        ResidentId = r.Id,
                        ResidentFullName = r.FullName,
                        TotalAmount = parsedAmount,
                        PaidAmount = 0,
                        // Modelindeki eksik alanları dolduruyoruz:
                        DuesMonth = DateTime.Now.Month,
                        DuesYear = DateTime.Now.Year,
                        DueDate = DateTime.Now.AddDays(15),
                        Description = $"{DateTime.Now:MMMM yyyy} - {description}"
                        // Status otomatik hesaplandığı için buraya yazmıyoruz!
                    });
                }

                await _context.SaveChangesAsync();
                return Json(new { success = true, message = $"{residents.Count} daireye aidat başarıyla yansıtıldı." });
            }
            catch (Exception ex)
            {
                // Hata varsa mesajını görelim
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }

        // --- Arıza / Ticket İşlemleri ---

        public IActionResult TicketList()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            return View(_context.Tickets.OrderByDescending(t => t.CreatedDate).ToList());
        }

        [HttpPost]
        public async Task<IActionResult> UpdateTicketStatus(int id, int status, string adminNote)
        {
            if (!IsAdmin()) return Json(new { success = false });
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket != null)
            {
                ticket.Status = status;
                ticket.AdminNote = adminNote;
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        // --- Kasa / Finans İşlemleri ---

        public IActionResult GetKasaDetay()
        {
            var now = DateTime.Now;

            var dues = _context.Dues
                .Where(d => d.PaidAmount > 0 && d.PaymentDate != null && d.PaymentDate <= now)
                .Select(d => new FinanceHistoryViewModel
                {
                    Tip = "Aidat Tahsilatı",
                    Tanim = d.ResidentFullName,
                    Tutar = d.PaidAmount,
                    Tarih = d.PaymentDate.Value
                }).ToList();

            var other = _context.Incomes
                .Include(i => i.Category)
                .Where(i => i.Date <= now)
                .Select(i => new FinanceHistoryViewModel
                {
                    Tip = i.Category.Name ?? "Diğer Gelir",
                    Tanim = i.Description,
                    Tutar = i.Amount,
                    Tarih = i.Date
                }).ToList();

            var hepsi = dues.Concat(other)
                .OrderByDescending(x => x.Tarih)
                .Take(15)
                .ToList();

            return PartialView("_KasaDetayPartial", hepsi);
        }




        public async Task<string> GetAiFinanceAdvice(decimal netCash, decimal totalPending)
        {
            var prompt = $@"
Sen bir apartman yöneticisisin. Aşağıdaki finansal verileri analiz et ve kısa bir problem bildirimi ile 2-3 öneri üret.
Yanıtı **mutlaka JSON formatında** ver. JSON şablonunu doldur:

Veriler:
- Nakit: {netCash} TL
- Bekleyen alacak: {totalPending} TL

JSON formatı:
{{
  ""problem"": ""Buraya kısa analiz yazısı"",
  ""actions"": [
    ""Öneri 1"",
    ""Öneri 2"",
    ""Öneri 3""
  ]
}}
";

            try
            {
                var aiResponse = await _geminiService.SoruSorAsync(prompt);

                // Eğer AI kota dolu, model geçici kullanılamıyor veya boş/düzensiz JSON dönüyorsa fallback kullan
                if (string.IsNullOrWhiteSpace(aiResponse) ||
                    aiResponse.Contains("Tüm modeller geçici olarak kullanılamıyor") ||
                    aiResponse.Contains("RESOURCE_EXHAUSTED") ||
                    aiResponse == "{}")
                {
                    return LocalFinanceAnalysis(netCash, totalPending);
                }

                // AI JSON geçerli mi kontrol et
                try
                {
                    using var doc = JsonDocument.Parse(aiResponse);
                    if (!doc.RootElement.TryGetProperty("problem", out _) ||
                        !doc.RootElement.TryGetProperty("actions", out _))
                    {
                        // Eksik alan varsa fallback
                        return LocalFinanceAnalysis(netCash, totalPending);
                    }
                }
                catch
                {
                    // Parse edilemezse fallback
                    return LocalFinanceAnalysis(netCash, totalPending);
                }

                // AI başarılı ve JSON geçerli
                return aiResponse;
            }
            catch
            {
                // AI tamamen erişilemezse fallback
                return LocalFinanceAnalysis(netCash, totalPending);
            }
        }

        // Yerel C# fallback analiz
        private string LocalFinanceAnalysis(decimal netCash, decimal totalPending)
        {
            string problem = "";
            List<string> actions = new List<string>();

            if (netCash < 0)
            {
                problem = $"⚠️ KRİTİK: Nakit akışı NEGATİF ({netCash:C2})! Acil önlem alınmalıdır.";
                actions.Add("Aidat takibi derhal başlatılmalıdır");
                actions.Add("Gereksiz giderler durdurulmalıdır");
                actions.Add("Acil tahsilat için sakinlerle iletişime geçilmelidir");
            }
            else if (totalPending > 10000)
            {
                problem = $"⚠️ YÜKSEK RİSK: Bekleyen alacak {totalPending:C2} TL seviyesine ulaşmıştır.";
                actions.Add("Tüm sakinlere aidat hatırlatma maili gönderilmelidir");
                actions.Add("Ödeme planı oluşturulması sağlanmalıdır");
                actions.Add("Hukuki süreç değerlendirilmelidir");
            }
            else if (netCash < 5000)
            {
                problem = $"⚠️ DİKKAT: Nakit seviyesi kritik eşik olan 5.000 TL'nin altına düşmüştür ({netCash:C2}).";
                actions.Add("Tahsilatlar hızlandırılmalıdır");
                actions.Add("Acil olmayan giderler ertelenmelidir");
                actions.Add("Nakit akış raporu haftalık alınmalıdır");
            }
            else if (totalPending > 5000)
            {
                problem = $"ℹ️ BİLGİ: Bekleyen alacak {totalPending:C2} TL ile orta seviye risk oluşturmaktadır.";
                actions.Add("Aylık aidat hatırlatmaları yapılmalıdır");
                actions.Add("Gecikme faizleri uygulanmalıdır");
                actions.Add("Borçlu sakinlerle görüşme sağlanmalıdır");
            }
            else
            {
                problem = $"✅ İYİ: Finansal durum dengeli görünmektedir. (Nakit: {netCash:C2}, Alacak: {totalPending:C2})";
                actions.Add("Düzenli finansal takip yapılmalıdır");
                actions.Add("Giderler kontrol altında tutulmalıdır");
                actions.Add("Yatırım planlaması değerlendirilmelidir");
            }

            var response = new { problem = problem, actions = actions };
            return JsonSerializer.Serialize(response);
        }

        // Gider Detay
        public IActionResult GetGiderDetay()
        {
            // Anonim nesne yapmıyoruz, direkt Expense listesi gönderiyoruz
            var giderler = _context.Expenses
                .OrderByDescending(e => e.Date)
                .Take(15)
                .ToList();

            // Kasa için olanı değil, gider için olan partial'ı çağırıyoruz
            return PartialView("_GiderDetayPartial", giderler);
        }

        // --- Aidat Silme ve Güncelleme Metodları ---

        [HttpGet]
        public async Task<IActionResult> EditDues(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var due = await _context.Dues.FindAsync(id);
            if (due == null) return NotFound();

            // KANKA DİKKAT: Buradaki "due.TotalAmount = mainDebt.TotalAmount" kısmını sildik.
            // Çünkü ödeme satırının TotalAmount değeri 0 kalmalı. 
            // Eğer bunu 3500 yaparsan sistem onu yeni bir borç sanıyor.

            ViewBag.Residents = await _context.Residents.ToListAsync();
            return View(due);
        }

        [HttpPost]
        public async Task<IActionResult> EditDues(Dues model)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var existingDue = await _context.Dues.FindAsync(model.Id);
            if (existingDue == null) return NotFound();

            if (ModelState.IsValid)
            {
                // KRİTİK DÜZELTME: 
                // Eğer bu bir ödeme satırıysa (yani veritabanında TotalAmount zaten 0 ise), 
                // sakın TotalAmount'ı değiştirme! 0 kalsın.
                if (existingDue.TotalAmount > 0)
                {
                    existingDue.TotalAmount = model.TotalAmount;
                }
                // Ödeme satırıysa sadece ödenen miktarı ve açıklamayı güncelle

                existingDue.PaidAmount = model.PaidAmount;
                existingDue.Description = model.Description;
                existingDue.DueDate = model.DueDate;

                // Tarih bilgilerini koru
                if (model.DuesMonth > 0) existingDue.DuesMonth = model.DuesMonth;
                if (model.DuesYear > 0) existingDue.DuesYear = model.DuesYear;

                await _context.SaveChangesAsync();
                TempData["Success"] = "Kayıt başarıyla güncellendi.";
                return RedirectToAction("DuesList");
            }
            ViewBag.Residents = await _context.Residents.ToListAsync();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteDues(int id)
        {
            if (!IsAdmin()) return Json(new { success = false });

            // 1. Silinecek kaydı bul
            var due = await _context.Dues.FindAsync(id);

            if (due == null)
            {
                return Json(new { success = false, message = "Kayıt zaten bulunamadı." });
            }

            try
            {
                // 2. Veritabanından fiziksel olarak kaldır
                _context.Dues.Remove(due);

                // 3. Değişiklikleri kaydet (BURASI KRİTİK!)
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Kayıt başarıyla silindi." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Silme işlemi sırasında bir hata oluştu." });
            }
        }

        [HttpPost]
        public async Task<IActionResult> BulkDeleteDues([FromBody] List<int> ids)
        {
            if (!IsAdmin()) return Json(new { success = false });
            if (ids == null || !ids.Any()) return Json(new { success = false, message = "Seçili kayıt yok." });

            var duesToDelete = await _context.Dues.Where(d => ids.Contains(d.Id)).ToListAsync();
            _context.Dues.RemoveRange(duesToDelete);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = $"{duesToDelete.Count} adet kayıt silindi." });
        }


        // Mali rapor
        public async Task<IActionResult> FinancialReport()
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            // 1. Gelirleri (Diğer Gelirler) Çek
            var incomes = await _context.Incomes
                .Include(i => i.Category)
                .Select(i => new { Source = i.Description, Amount = i.Amount })
                .ToListAsync();

            // 2. Aidat Tahsilatlarını (Ödenmiş olanlar) Çek
            var paidDues = await _context.Dues
                .Where(d => d.PaidAmount > 0)
                .ToListAsync();

            // 3. Giderleri Çek
            var expenses = await _context.Expenses.ToListAsync();

            // 4. Toplam Hesaplamaları
            decimal totalIn = incomes.Sum(i => i.Amount) + paidDues.Sum(d => d.PaidAmount);
            decimal totalOut = expenses.Sum(e => e.Amount);

            // 5. View'ın @model dynamic yapısına uygun paketleme
            var model = new
            {
                Incomes = incomes,
                Dues = paidDues,
                Expenses = expenses,
                TotalIn = totalIn,
                TotalOut = totalOut
            };

            return View(model);
        }
    }
}