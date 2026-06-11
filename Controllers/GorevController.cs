using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KurumIciGorev.Data;
using KurumIciGorev.Models;

namespace KurumIciGorev.Controllers
{
    public class GorevController : Controller
    {
        private readonly AppDbContext _db;

        public GorevController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index(string durum, int? personelId)
        {
            var query = _db.Gorevler
                .Include(g => g.AtayanPersonel)
                .Include(g => g.AtananPersonel)
                .AsQueryable();

            if (!string.IsNullOrEmpty(durum))
                query = query.Where(g => g.Durum == durum);

            if (personelId.HasValue)
                query = query.Where(g => g.AtananPersonelId == personelId);

            ViewBag.Durumlar = new[] { "Yapilacak", "Yapiliyor", "Tamamlandi" };
            ViewBag.Personeller = _db.Personeller.ToList();
            ViewBag.SeciliDurum = durum;
            ViewBag.SeciliPersonel = personelId;

            return View(query.OrderByDescending(g => g.OlusturmaTarihi).ToList());
        }

        public IActionResult Create()
        {
            ViewBag.Personeller = _db.Personeller.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Gorev g)
        {
            var personelId = HttpContext.Session.GetInt32("personelId");
            if (personelId == null) return RedirectToAction("Login", "Personel");

            g.AtayanPersonelId = personelId.Value;
            g.OlusturmaTarihi = DateTime.Now;
            g.Durum = "Yapilacak";

            _db.Gorevler.Add(g);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var g = _db.Gorevler.Find(id);
            if (g == null) return NotFound();
            ViewBag.Personeller = _db.Personeller.ToList();
            return View(g);
        }

        [HttpPost]
        public IActionResult Edit(Gorev g)
        {
            _db.Gorevler.Update(g);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var g = _db.Gorevler.Find(id);
            if (g != null)
            {
                _db.Gorevler.Remove(g);
                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DurumGuncelle(int id, string durum)
        {
            var g = _db.Gorevler.Find(id);
            if (g != null)
            {
                g.Durum = durum;
                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
