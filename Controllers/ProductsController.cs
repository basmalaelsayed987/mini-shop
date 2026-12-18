
using Microsoft.AspNetCore.Mvc;
using Shop.Models;

namespace Shop.Controllers
{
    public class ProductsController : Controller
    {
        private static List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 30000, Category = "Electronics", Description = "A powerful laptop for work and study." },
            new Product { Id = 2, Name = "Phone", Price = 4580, Category = "Electronics", Description = "A smartphone with a great camera." },
            new Product { Id = 3, Name = "Headphones", Price = 1500, Category = "Accessories", Description = "Comfortable headphones with clear sound." },
            new Product { Id = 4, Name = "Watch", Price = 2500, Category = "Accessories", Description = "A stylish watch for everyday use." },
            new Product { Id = 5, Name = "Keyboard", Price =1000 , Category = "Electronics", Description = "A comfortable keyboard for typing." }
        };

      
public IActionResult Index(string searchString, string category)
{
    var filteredProducts = products.AsEnumerable();

    if (!string.IsNullOrEmpty(searchString))
    {
        filteredProducts = filteredProducts.Where(p =>
            p.Name.Contains(searchString, StringComparison.OrdinalIgnoreCase));
    }

    if (!string.IsNullOrEmpty(category))
    {
        filteredProducts = filteredProducts.Where(p =>
            p.Category == category);
    }

    return View(filteredProducts.ToList());
}


        public IActionResult Details(int id)
        {
            var product = products.Find(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}
