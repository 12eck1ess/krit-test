using Krit_Web_Application.Data;
using Krit_Web_Application.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;

//test edited

//eiei 2.0

namespace Krit_Web_Application.Controllers
{
    public class KritController : Controller
    {
        private readonly ApplicationDBContext _db;

        public KritController(ApplicationDBContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {

            //var d1 = new Krit();
            //d1.Id = 001;
            //d1.Date = DateTime.Now;
            //d1.Content = "test";
            ////d1.Content = string.Empty;

            //var d2 = new Krit();
            //d2.Id = 002;
            //d2.Date = DateTime.Now;
            //d2.Content = "ฝึกเขียนโค๊ด";

            //List<Krit> contents = new List<Krit>();
            //contents.Add(d1);
            //contents.Add(d2);
            //return View(contents);

            IEnumerable <Krit> allDiary = _db.Krits;
            return View(allDiary);
        }

        public IActionResult About() 
        {
            return View();
        }

        public IActionResult Diary()
        {
            

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Diary(Krit obj)
        {
            _db.Krits.Add(obj);
            
            _db.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0) 
            {
                return NotFound();
            }

            var obj = _db.Krits.Find(id);
            if (obj == null) 
            {
                return NotFound();
            }

            _db.Krits.Remove(obj);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Summarize()
        {
            return View();
        }

    }
}
