using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KurumIciGorev.Data;

namespace KurumIciGorev.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var gecikenGorevler = _db.Gorevler
                .Include(g => g.AtananPersonel)
                .ThenInclude(p => p.Departman)
                .Where(g => g.SonTeslimTarihi < DateTime.Now && g.Durum != "Tamamlandi")
                .ToList();

            var istatistik = new
            {
                ToplamGorev = _db.Gorevler.Count(),
                Tamamlanan = _db.Gorevler.Count(g => g.Durum == "Tamamlandi"),
                DevamEden = _db.Gorevler.Count(g => g.Durum == "Yapiliyor"),
                Geciken = gecikenGorevler.Count,
                PersonelSayisi = _db.Personeller.Count()
            };

            ViewBag.Istatistik = istatistik;
            return View(gecikenGorevler);
        }
    }
}
