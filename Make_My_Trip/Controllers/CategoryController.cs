using Make_My_Trip.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Make_My_Trip.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        private readonly ProductDBContext _context;

        public CategoryController(ProductDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var cat = _context.Categories.ToList();
            return View(cat);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Category category)
        {
            _context.Categories.Add(category);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            Category cat = _context.Categories.FirstOrDefault(c => c.Id == id);
            return View(cat);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Category cat = _context.Categories.FirstOrDefault(c => c.Id == id);
            return View(cat);
        }

        [HttpPost]
        public IActionResult Edit(Category category)
        {
            _context.Entry(category).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            return View();
        }

        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DeleteConfirm(int id)
        {
            return View();
        }
    }
}
