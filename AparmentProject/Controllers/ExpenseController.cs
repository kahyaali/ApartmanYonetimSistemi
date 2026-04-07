using AparmentProject.Data;
using AparmentProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AparmentProject.Controllers
{
    public class ExpenseController : Controller
    {
        private readonly AppDbContext _context;

        public ExpenseController(AppDbContext context)
        {
            _context = context;
        }

        // GİDER LİSTESİ
        public async Task<IActionResult> Index()
        {
            // Liste çekimini asenkron yaparak performansı artırıyoruz
            var expenses = await _context.Expenses
                .OrderByDescending(e => e.Date) // En güncel gider en üstte
                .ToListAsync();

            return View(expenses);
        }

        // YENİ GİDER EKLEME (GET)
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // YENİ GİDER EKLEME (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Expense model)
        {
            if (ModelState.IsValid)
            {
                _context.Expenses.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Gider kaydı başarıyla oluşturuldu.";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GİDER DÜZENLEME (GET)
        [HttpGet]
        public async Task<IActionResult> EditExpense(int? id)
        {
            if (id == null) return NotFound();

            var expense = await _context.Expenses.FindAsync(id);
            if (expense == null) return NotFound();

            return View(expense);
        }

        // GİDER DÜZENLEME (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditExpense(int id, Expense model)
        {
            if (id != model.Id) return BadRequest();

            if (ModelState.IsValid)
            {
                try
                {
                    var existingExpense = await _context.Expenses.FindAsync(id);
                    if (existingExpense == null) return NotFound();

                    // EKSİK OLAN CompanyEmail BURAYA EKLENDİ
                    existingExpense.CompanyEmail = model.CompanyEmail;

                    existingExpense.CompanyName = model.CompanyName;
                    existingExpense.ContactName = model.ContactName;
                    existingExpense.CompanyAddress = model.CompanyAddress;
                    existingExpense.CompanyPhone = model.CompanyPhone;
                    existingExpense.WorkType = model.WorkType;
                    existingExpense.Amount = model.Amount;
                    existingExpense.Date = model.Date;
                    existingExpense.Description = model.Description;

                    _context.Update(existingExpense);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Gider bilgileri başarıyla güncellendi.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ExpenseExists(model.Id)) return NotFound();
                    throw;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Güncelleme sırasında bir hata oluştu: " + ex.Message);
                }
            }
            return View(model);
        }

        // GİDER SİLME (AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteExpense(int id)
        {
            var expense = await _context.Expenses.FindAsync(id);
            if (expense == null)
                return Json(new { success = false, message = "Silinecek gider kaydı bulunamadı." });

            try
            {
                _context.Expenses.Remove(expense);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Gider kaydı sistemden başarıyla silindi." });
            }
            catch
            {
                return Json(new { success = false, message = "İşlem sırasında teknik bir hata oluştu." });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteMultipleExpenses(List<int> ids)
        {
            if (ids == null || !ids.Any())
                return Json(new { success = false, message = "Silinecek kayıt seçilmedi." });

            try
            {
                var selectedExpenses = await _context.Expenses
                    .Where(e => ids.Contains(e.Id))
                    .ToListAsync();

                _context.Expenses.RemoveRange(selectedExpenses);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = $"{selectedExpenses.Count} adet kayıt başarıyla silindi." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }

        // Yardımcı Metod: Kayıt kontrolü
        private bool ExpenseExists(int id)
        {
            return _context.Expenses.Any(e => e.Id == id);
        }
    }
}