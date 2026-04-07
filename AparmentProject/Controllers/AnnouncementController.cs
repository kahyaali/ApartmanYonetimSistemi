using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AparmentProject.Data;
using AparmentProject.Models;

namespace AparmentProject.Controllers
{
    public class AnnouncementController : Controller
    {
        private readonly AppDbContext _context;

        public AnnouncementController(AppDbContext context)
        {
            _context = context;
        }

        // DUYURU LİSTESİ (Yönetici Paneli)
        public async Task<IActionResult> Index()
        {
            // Veritabanı yükünü azaltmak için asenkron liste çekimi
            var announcements = await _context.Announcements
                .OrderByDescending(a => a.Date)
                .ToListAsync();

            return View(announcements);
        }

        // YENİ DUYURU (GET)
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Announcement model)
        {
            ModelState.Remove("Date");
            ModelState.Remove("Id");

            if (ModelState.IsValid)
            {
                model.Date = DateTime.Now;
                _context.Announcements.Add(model);
                await _context.SaveChangesAsync();

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true, message = "Duyuru başarıyla yayınlandı." });
                }

                return RedirectToAction("Index");
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = false, message = "Lütfen gerekli alanları doldurun." });
            }

            return View(model);
        }

        // DUYURU DÜZENLE (GET)
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var announcement = await _context.Announcements.FindAsync(id);
            if (announcement == null) return NotFound();

            return View(announcement);
        }

        // DUYURU DÜZENLE (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Announcement model)
        {
            if (id != model.Id) return BadRequest();

            // Sadece gerekli alanların kontrolü
            if (string.IsNullOrWhiteSpace(model.Title) || string.IsNullOrWhiteSpace(model.Content))
            {
                ModelState.AddModelError("", "Başlık ve İçerik alanları boş bırakılamaz.");
                return View(model);
            }

            try
            {
                // Mevcut kaydı bulup sadece değişen alanları güncellemek en güvenli yoldur
                var existingAnnouncement = await _context.Announcements.FindAsync(id);
                if (existingAnnouncement == null) return NotFound();

                existingAnnouncement.Title = model.Title;
                existingAnnouncement.Content = model.Content;
                // İhtiyaca göre tarihi güncelleme veya sabit bırakma kararı verilebilir
                // existingAnnouncement.Date = DateTime.Now; 

                _context.Update(existingAnnouncement);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Duyuru başarıyla güncellendi.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                ModelState.AddModelError("", "Güncelleme sırasında bir çakışma oluştu. Lütfen tekrar deneyiniz.");
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Beklenmedik bir hata oluştu: " + ex.Message);
                return View(model);
            }
        }

        // DUYURU SİL (POST - AJAX)
        [HttpPost]
      //  [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var announcement = await _context.Announcements.FindAsync(id);
            if (announcement == null)
            {
                return Json(new { success = false, message = "Silinecek duyuru kaydı bulunamadı." });
            }

            try
            {
                _context.Announcements.Remove(announcement);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Duyuru başarıyla sistemden kaldırıldı." });
            }
            catch
            {
                return Json(new { success = false, message = "Duyuru silinirken bir teknik hata oluştu." });
            }
        }
    }
}