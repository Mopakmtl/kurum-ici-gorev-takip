using Microsoft.AspNetCore.Mvc;
using KurumIciGorev.Data;
using KurumIciGorev.Models;

namespace KurumIciGorev.Controllers
{
    public class DepartmanController : Controller
    {
        private readonly AppDbContext _db;

        public DepartmanController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            return View(_db.Departmanlar.ToList());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Departman d)
        {
            _db.Departmanlar.Add(d);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var d = _db.Departmanlar.Find(id);
            if (d == null) return NotFound();
            return View(d);
        }

        [HttpPost]
        public IActionResult Edit(Departman d)
        {
            _db.Departmanlar.Update(d);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var d = _db.Departmanlar.Find(id);
            if (d != null)
            {
                _db.Departmanlar.Remove(d);
                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
