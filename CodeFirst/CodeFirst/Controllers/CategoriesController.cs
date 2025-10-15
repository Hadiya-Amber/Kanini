using CodeFirst.Models;
using Microsoft.AspNetCore.Mvc;

namespace CodeFirst.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly ProductContext _context;
        public CategoriesController(ProductContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            IEnumerable<Models.Category> lstcategories = _context.Categories.ToList();

            return View(lstcategories);
        }
        public IActionResult Details(int id)
        {
            Models.Category category = _context.Categories.FirstOrDefault(c => c.CategoryId == id);

            return View(category);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Models.Category cat)
        {
            _context.Categories.Add(cat);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Models.Category category = _context.Categories.FirstOrDefault(c => c.CategoryId == id);
            return View(category);
        }

        [HttpPost]
        public IActionResult Edit(int id,Models.Category newcat)
        {
            Models.Category editcategory = _context.Categories.FirstOrDefault(c=>c.CategoryId == id);
            editcategory.CategoryName = newcat.CategoryName;
            _context.SaveChanges();
            //return View(editcategory);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            Models.Category category = _context.Categories.FirstOrDefault(c => c.CategoryId == id);
            return View(category);
        }
        [HttpPost]
        public IActionResult Delete(int id, Models.Category cate)
        {
            _context.Categories.Remove(cate);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

    }
    }
