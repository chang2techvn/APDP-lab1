using System.Diagnostics;
using Lab1.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            // Create an instance of Book
            var book = new Book("The Great Gatsby", 15.99m, 50, "F. Scott Fitzgerald");
            
            // Create an instance of Magazine
            var magazine = new Magazine("National Geographic", 8.50m, 25, 100, 145);
            
            // Log initial state using ToString()
            _logger.LogInformation("=== Initial State ===");
            _logger.LogInformation(book.ToString());
            _logger.LogInformation(magazine.ToString());
            
            // Call methods on Book instance
            book.OrderCopies(20);  // Order 20 more copies
            book.SellCopy();       // Sell one copy
            
            // Call methods on Magazine instance
            magazine.AdjustQty(15);   // Adjust quantity by 15
            magazine.RecNewIssue();   // Record a new issue
            magazine.AdjustQty(-5);   // Reduce quantity by 5
            
            // Log final state using ToString()
            _logger.LogInformation("=== Final State ===");
            _logger.LogInformation(book.ToString());
            _logger.LogInformation(magazine.ToString());
            
            // Demonstrate polymorphism
            _logger.LogInformation("=== Polymorphism Demo ===");
            Publication[] publications = { book, magazine };
            for (int i = 0; i < publications.Length; i++)
            {
                _logger.LogInformation($"Publication {i + 1}: {publications[i].ToString()}");
            }
            
            return View();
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
}
