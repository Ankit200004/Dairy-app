using DairyApp.Data;
using DairyApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace DairyApp.Controllers
{
    public class DairyEntriesController : Controller
    {
        private readonly ApplicationDbContext _db;

        public DairyEntriesController(ApplicationDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            List<DairyEntry> objDairyEntryList = _db.DairyEntries.ToList();

            return View(objDairyEntryList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(DairyEntry obj)
        {
            //server side validation
            //if (obj != null && obj.Title.Length < 3)
            //{
            //    ModelState.AddModelError("Title", "Title is too Short!");
            //}
            //if (ModelState.IsValid)
            //{
            //    _db.DairyEntries.Add(obj);
            //    _db.SaveChanges();
            //    return RedirectToAction("Index");
            //}
            //return View(obj);


            _db.DairyEntries.Add(obj);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id==null || id==0)
            {
                return NotFound();
            }

            DairyEntry? dairyEntry = _db.DairyEntries.Find(id);

            if (dairyEntry  == null)
            {
                return NotFound();
            }

            return View(dairyEntry);
        }

        [HttpPost]
        public IActionResult Edit(DairyEntry obj)
        {
            //server side validation
            if (obj != null && obj.Title.Length < 3)
            {
                ModelState.AddModelError("Title", "Title is too Short!");
            }
            if (ModelState.IsValid)
            {
                _db.DairyEntries.Update(obj);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(obj);

        }

        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }

            DairyEntry? dairyEntry = _db.DairyEntries.Find(id);

            if (dairyEntry == null)
            {
                return NotFound();
            }

            return View(dairyEntry);
        }

        [HttpPost]
        public IActionResult Delete(DairyEntry obj)
        {
            
                _db.DairyEntries.Remove(obj);
                _db.SaveChanges();
                return RedirectToAction("Index");
        }
    }
}
