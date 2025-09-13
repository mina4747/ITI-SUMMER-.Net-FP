using Microsoft.AspNetCore.Mvc;
using FP.Models;
namespace FP.Controllers
{
    public class CategoryController : Controller
    {

        MyContext db = new MyContext();
        public IActionResult Index()
        {
            var Items = db.categories.ToList(); 
            return View(Items);
        }

        public IActionResult Details(int id)
        {
            var Item = db.categories.Find(id);
            return View(Item);
        }

        public IActionResult Delete(int id) {
            var Item = db.categories.Find(id);
            if (Item != null) 
            {
                db.categories.Remove(Item);
                db.SaveChanges();
            }
            return RedirectToAction("Index");       
        }

        public IActionResult Create(int id) {

            var Item = db.categories.Find(id);
            return View(Item);
        }

        [HttpPost]
        public IActionResult Create(Category c)
        {
            if (c != null && ModelState.IsValid)
            {
                db.categories.Add(c);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
            
        }


        public IActionResult Edit(int id)
        {
            var item = db.categories.Find(id);
            return View(item);
        }

        [HttpPost]
        public IActionResult Edit(Category c)
        {
            if (ModelState.IsValid && c!=null)
            {
                db.categories.Update(c);
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

   
    
    }
}
