using AparmentProject.Data;
using AparmentProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AparmentProject.Controllers
{
    public class AssetController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AssetController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // DEMİRBAŞ LİSTESİ
        public async Task<IActionResult> Index()
        {
            var assets = await _context.Assets.ToListAsync();
            return View(assets);
        }

        // YENİ DEMİRBAŞ EKLEME (GET)
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // YENİ DEMİRBAŞ EKLEME (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Asset model, IFormFile? imageFile)
        {
            // Resim zorunlu değilse ModelState'den ImageUrl'i muaf tutabiliriz
            ModelState.Remove("ImageUrl");

            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    model.ImageUrl = await UploadImage(imageFile);
                }

                _context.Assets.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Demirbaş kaydı başarıyla oluşturuldu.";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // DEMİRBAŞ DÜZENLEME (GET)
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var asset = await _context.Assets.FindAsync(id);
            if (asset == null) return NotFound();

            return View(asset);
        }

        // DEMİRBAŞ DÜZENLEME (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Asset model, IFormFile? imageFile)
        {
            if (id != model.Id) return BadRequest();

            ModelState.Remove("ImageUrl");

            if (ModelState.IsValid)
            {
                try
                {
                    // Eski resmi korumak için önce mevcut kaydı çekiyoruz
                    var existingAsset = await _context.Assets.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
                    if (existingAsset == null) return NotFound();

                    if (imageFile != null && imageFile.Length > 0)
                    {
                        // Yeni resim yüklendiyse eskisini silelim
                        DeleteOldImage(existingAsset.ImageUrl);
                        model.ImageUrl = await UploadImage(imageFile);
                    }
                    else
                    {
                        // Yeni resim yoksa eski URL'i koru
                        model.ImageUrl = existingAsset.ImageUrl;
                    }

                    _context.Update(model);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Demirbaş bilgileri güncellendi.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AssetExists(model.Id)) return NotFound();
                    throw;
                }
            }
            return View(model);
        }

        // DEMİRBAŞ SİLME (AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var asset = await _context.Assets.FindAsync(id);
            if (asset == null) return Json(new { success = false, message = "Kayıt bulunamadı." });

            try
            {
                // Fiziksel dosyayı temizle
                DeleteOldImage(asset.ImageUrl);

                _context.Assets.Remove(asset);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Demirbaş başarıyla silindi." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Silme işlemi sırasında bir hata oluştu." });
            }
        }

        // --- YARDIMCI METODLAR ---

        private async Task<string> UploadImage(IFormFile file)
        {
            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");

            // Klasör yoksa oluştur
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(file.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return "/uploads/" + uniqueFileName;
        }

        private void DeleteOldImage(string? imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl)) return;

            string fullPath = Path.Combine(_webHostEnvironment.WebRootPath, imageUrl.TrimStart('/'));
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }
        }

        private bool AssetExists(int id)
        {
            return _context.Assets.Any(e => e.Id == id);
        }
    }
}