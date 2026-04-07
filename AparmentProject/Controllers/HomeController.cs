using AparmentProject.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace AparmentProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // ANA SAYFA
        public IActionResult Index()
        {
            return View();
        }

        // GİZLİLİK POLİTİKASI
        public IActionResult Privacy()
        {
            return View();
        }

        // 404 - SAYFA BULUNAMADI
        // Geçersiz bir URL üzerinden gelen istekleri karşılar.
        public IActionResult NotFoundPage()
        {
            return View();
        }

        // 403 - YETKİSİZ ERİŞİM
        // Kullanıcının erişim izni olmayan (Admin vb.) alanlara girmeye çalışması durumunda tetiklenir.
        public IActionResult AccessDenied()
        {
            return View();
        }

        // --- GLOBAL HATA YÖNETİMİ ---

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int? statusCode = null)
        {
            // HTTP durum kodlarına göre yönlendirme yapısı
            if (statusCode.HasValue)
            {
                if (statusCode == 404)
                {
                    return RedirectToAction(nameof(NotFoundPage));
                }

                if (statusCode == 403)
                {
                    return RedirectToAction(nameof(AccessDenied));
                }
            }

            // Beklenmedik sistem hataları için varsayılan hata görünümü
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}