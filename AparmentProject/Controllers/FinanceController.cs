using AparmentProject.Data;
using AparmentProject.Models;
using AparmentProject.Validation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AparmentProject.Controllers
{
    public class FinanceController : Controller
    {
        private readonly AppDbContext _context;

        public FinanceController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index() => View();

        // GİDERLER LİSTESİ
        public async Task<IActionResult> ExpenseList()
        {
            // HATA DÜZELTİLDİ: Incomes yerine Expenses tablosu çekiliyor
            var expenses = await _context.Expenses
                .OrderByDescending(x => x.Date)
                .ToListAsync();
            return View(expenses);
        }

        // GELİRLER LİSTESİ
        public async Task<IActionResult> IncomeList()
        {
            var incomes = await _context.Incomes
                .Include(x => x.Category)
                .OrderByDescending(x => x.Date)
                .ToListAsync();

            return View(incomes);
        }

        // GİDER İŞLEMLERİ
        [HttpGet]
        public IActionResult CreateExpense() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateExpense(Expense model)
        {
            if (ModelState.IsValid)
            {
                _context.Expenses.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Gider kaydı başarıyla sisteme işlendi.";
                return RedirectToAction(nameof(ExpenseList));
            }
            return View(model);
        }

        // GELİR İŞLEMLERİ
        [HttpGet]
        public async Task<IActionResult> CreateIncome()
        {
            // Sadece aktif kategorileri listeleyerek veri tutarlılığını sağlıyoruz
            ViewBag.Categories = await _context.IncomeCategories
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateIncome(Income model)
        {
            // FluentValidation entegrasyonu ve manuel hata temizliği
            ModelState.Clear();
            var validator = new IncomeValidator();
            var result = validator.Validate(model);

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }

            ModelState.Remove("Category");

            if (ModelState.IsValid)
            {
                _context.Incomes.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Gelir kaydı başarıyla oluşturuldu.";
                return RedirectToAction(nameof(IncomeList));
            }

            ViewBag.Categories = await _context.IncomeCategories
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .ToListAsync();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> EditIncome(int id)
        {
            var income = await _context.Incomes.FindAsync(id);
            if (income == null) return NotFound();

            ViewBag.Categories = await _context.IncomeCategories.OrderBy(x => x.Name).ToListAsync();
            return View(income);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditIncome(int id, Income model)
        {
            if (id != model.Id) return BadRequest();

            ModelState.Remove("Category");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(model);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Gelir bilgileri güncellendi.";
                    return RedirectToAction(nameof(IncomeList));
                }
                catch (DbUpdateConcurrencyException)
                {
                    return NotFound();
                }
            }

            ViewBag.Categories = await _context.IncomeCategories.OrderBy(x => x.Name).ToListAsync();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteIncome(int id)
        {
            var income = await _context.Incomes.FindAsync(id);
            if (income == null) return Json(new { success = false, message = "Kayıt bulunamadı." });

            _context.Incomes.Remove(income);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Gelir kaydı silindi." });
        }

        // KATEGORİ YÖNETİMİ
        public async Task<IActionResult> CategoryList()
        {
            var categories = await _context.IncomeCategories.ToListAsync();
            return View(categories);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory(IncomeCategory model)
        {
            if (ModelState.IsValid)
            {
                _context.IncomeCategories.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(CategoryList));
            }
            return View(nameof(CategoryList), await _context.IncomeCategories.ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.IncomeCategories.FindAsync(id);
            if (category == null) return Json(new { success = false, message = "Kategori bulunamadı." });

            // İlişkisel veri kontrolü: Kategoriye bağlı gelir varsa sildirme!
            var hasIncomes = await _context.Incomes.AnyAsync(x => x.CategoryId == id);

            if (hasIncomes)
            {
                return Json(new
                {
                    success = false,
                    message = "Bu kategoriye ait mevcut kayıtlar var. Silmek yerine pasif hale getirebilirsiniz."
                });
            }

            _context.IncomeCategories.Remove(category);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Kategori başarıyla kaldırıldı." });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleCategoryStatus(int id)
        {
            var category = await _context.IncomeCategories.FindAsync(id);
            if (category == null) return Json(new { success = false, message = "Kategori bulunamadı." });

            category.IsActive = !category.IsActive;
            await _context.SaveChangesAsync();

            string durum = category.IsActive ? "Aktif" : "Pasif";
            return Json(new { success = true, message = $"Kategori durumu {durum} olarak güncellendi." });
        }
    }
}