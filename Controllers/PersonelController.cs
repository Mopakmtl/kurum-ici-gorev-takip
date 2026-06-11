using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KurumIciGorev.Data;
using KurumIciGorev.Models;

namespace KurumIciGorev.Controllers
{
    public class PersonelController : Controller
    {
        private readonly AppDbContext _db;

        public PersonelController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var list = _db.Personeller
                .Include(p => p.Departman)
                .Include(p => p.AtananGorevler)
                .ToList();
            return View(list);
        }

        public IActionResult Create()
        {
            ViewBag.Departmanlar = _db.Departmanlar.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Personel p)
        {
            if (_db.Personeller.Any(x => x.Email == p.Email))
            {
                ModelState.AddModelError("Email", "Bu email zaten kayitli");
                ViewBag.Departmanlar = _db.Departmanlar.ToList();
                return View(p);
            }

            _db.Personeller.Add(p);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var p = _db.Personeller.Find(id);
            if (p == null) return NotFound();
            ViewBag.Departmanlar = _db.Departmanlar.ToList();
            return View(p);
        }

        [HttpPost]
        public IActionResult Edit(Personel p)
        {
            _db.Personeller.Update(p);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var p = _db.Personeller.Find(id);
            if (p != null)
            {
                _db.Personeller.Remove(p);
                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string sifre)
        {
            var p = _db.Personeller.FirstOrDefault(x => x.Email == email && x.Sifre == sifre);
            if (p == null)
            {
                ViewBag.Error = "Hatali email veya sifre";
                return View();
            }

            HttpContext.Session.SetInt32("personelId", p.Id);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
