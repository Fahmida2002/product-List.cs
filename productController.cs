using Microsoft.AspNetCore.Mvc;
using product_List.cs.Models;
using System.Collections.Generic;
using System.Linq;

namespace product_List.cs.Controllers
{
    public class ProductController : Controller
    {
        private readonly List<Product> products = new List<Product>()
        {
            new Product { Id = 1, Name = "Laptop", Price = 1200, Category = "Electronics" },
            new Product { Id = 2, Name = "Mouse", Price = 500, Category = "Electronics" },
            new Product { Id = 3, Name = "Phone", Price = 1500, Category = "Electronics" },
            new Product { Id = 4, Name = "Book", Price = 300, Category = "Education" }
        };

        // Product List page
        public IActionResult Index()
        {
            return View(products);
        }

        // Product Details page  ✅ 
        public IActionResult Details(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return Content("Product Not Found");
            }

            return View(product);
        }
    }
}
