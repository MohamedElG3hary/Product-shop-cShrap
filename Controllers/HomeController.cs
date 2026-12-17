using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MyMvcProject.Models;

namespace MyMvcProject.Controllers;

public class HomeController : Controller
{

    private readonly List<Product> products = new List<Product>
{
    new Product
    {
        Id = 1,
        Name = "Laptop",
        Price = 25000f,
        Category = "Electronics",
        Description = "A powerful laptop suitable for programming, studying, and everyday tasks."
    },
    new Product
    {
        Id = 2,
        Name = "Mouse",
        Price = 500f,
        Category = "Accessories",
        Description = "An ergonomic wireless mouse designed for comfortable daily use."
    },
    new Product
    {
        Id = 3,
        Name = "Keyboard",
        Price = 1200f,
        Category = "Accessories",
        Description = "A mechanical keyboard offering a comfortable typing experience."
    },
    new Product
    {
        Id = 4,
        Name = "Monitor",
        Price = 8000f,
        Category = "Electronics",
        Description = "A high-quality monitor suitable for work, gaming, and entertainment."
    }
};
public IActionResult Index(string search, string category)
{
    var result = products;

    if (!string.IsNullOrEmpty(search))
    {
        result = result
            .Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    if (!string.IsNullOrEmpty(category))
    {
        result = result
            .Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    ViewBag.Categories = products
        .Select(p => p.Category)
        .Distinct()
        .ToList();
    ViewBag.SelectedCategory = category;

    return View(result);
}

    public IActionResult Details(int id)
    {
        var product = products.FirstOrDefault(p => p.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

   
    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
