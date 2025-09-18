using Lab1.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Demo: Create instances and test the ToString() methods
Console.WriteLine("=== Testing ToString() Methods ===");
Console.WriteLine();

// Create an instance of Book
var book = new Book("The Great Gatsby", 15.99m, 50, "F. Scott Fitzgerald");
Console.WriteLine("Book instance created:");
Console.WriteLine(book.ToString());
Console.WriteLine();

// Test Book methods and show ToString() after changes
book.OrderCopies(20);  // Order 20 more copies
Console.WriteLine("After ordering copies:");
Console.WriteLine(book.ToString());
Console.WriteLine();

book.SellCopy();       // Sell one copy
Console.WriteLine("After selling one copy:");
Console.WriteLine(book.ToString());
Console.WriteLine();

// Create an instance of Magazine
var magazine = new Magazine("National Geographic", 8.50m, 25, 100, 145);
Console.WriteLine("Magazine instance created:");
Console.WriteLine(magazine.ToString());
Console.WriteLine();

// Test Magazine methods and show ToString() after changes
magazine.AdjustQty(15);   // Adjust quantity by 15
Console.WriteLine("After adjusting quantity (+15):");
Console.WriteLine(magazine.ToString());
Console.WriteLine();

magazine.RecNewIssue();   // Record a new issue
Console.WriteLine("After recording new issue:");
Console.WriteLine(magazine.ToString());
Console.WriteLine();

magazine.AdjustQty(-5);   // Reduce quantity by 5
Console.WriteLine("After adjusting quantity (-5):");
Console.WriteLine(magazine.ToString());
Console.WriteLine();

// Demonstrate polymorphism with ToString()
Console.WriteLine("=== Polymorphism Demo ===");
Publication[] publications = { book, magazine };
for (int i = 0; i < publications.Length; i++)
{
    Console.WriteLine($"Publication {i + 1}: {publications[i].ToString()}");
}

Console.WriteLine();
Console.WriteLine("=== Demo Complete ===");
Console.WriteLine();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
