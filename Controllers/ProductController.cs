using FP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace FP.Controllers
{
    public class ProductController : Controller
    {
        MyContext db = new MyContext();
        public IActionResult Products()
        {
           var  Goods = db.products.Include(e=>e.Category).ToList();
            Console.WriteLine(Goods);
            return View(Goods);
        }

        public IActionResult Delete( int id) {
            var deleted = db.products.FirstOrDefault(e => e.ProductId == id);
            if (deleted != null)
            {
                db.products.Remove(deleted);
                db.SaveChanges();
            }

            return RedirectToAction("Products");
        }


        public IActionResult Edit(int id) {
            var edited = db.products.FirstOrDefault(e => e.ProductId == id);
            if (edited != null)
            {
                ViewBag.Categories = new SelectList(db.categories.ToList(), "CategoryId", "Name");
                return View(edited);
            }
            return RedirectToAction("Products");
        }


        [HttpPost]  
        public IActionResult Edit(Product p) {


            ModelState.Remove("Category");
            if (!ModelState.IsValid || p == null)
            {
                ViewBag.Categories = new SelectList(db.categories.ToList(), "CategoryId", "Name");
                return View(p);
            }
            db.products.Update(p);
            db.SaveChanges();

            return RedirectToAction("Products");

        }

        public IActionResult Create() {
            ViewBag.Categories = new SelectList(db.categories.ToList(), "CategoryId", "Name");
            return View();
        }


        [HttpPost]
        public IActionResult Create(Product p) {

            ModelState.Remove("Category");
            if (!ModelState.IsValid || p ==null)
            {
                ViewBag.Categories = new SelectList(db.categories.ToList(), "CategoryId", "Name");
                return View(p);
            }
            db.products.Add(p);
            db.SaveChanges();
            return RedirectToAction("Products");
        }

        public IActionResult Details(int id ) {
         
            var item = db.products.Include(e => e.Category).FirstOrDefault(e => e.ProductId == id);
            return View(item);

        }



    }
}
