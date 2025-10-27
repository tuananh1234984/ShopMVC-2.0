using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Web_Store.Data;
using Web_Store.Data.Models;
using Web_Store.Models;

namespace Web_Store.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDBContext _db;

        public ProductController(AppDBContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var products = _db.Products.AsNoTracking().ToList();
            return View(products);
        }

        public IActionResult Detail(int id)
        {
            var product = _db.Products.AsNoTracking().FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            var others = _db.Products.AsNoTracking()
                .Where(p => p.Id != id)
                .OrderBy(p => p.Id)
                .Take(3)
                .ToList();

            var vm = new ProductDetailViewModel
            {
                Product = product,
                Others = others
            };

            return View(vm);
        }
    }
}
