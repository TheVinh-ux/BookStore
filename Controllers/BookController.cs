using Microsoft.AspNetCore.Mvc;
using BookStore.Models;

namespace BookStore.Controllers;

public class BookController : Controller
{
    //Book
    public IActionResult Index()
    {
        ViewData["Books"] = new List<Book>
        {
            new() { Id = "S01", Title = "Lập trình C# căn bản", Author = "Nguyễn An", Price = 120000 },
            new() { Id = "S02", Title = "ASP.NET Core MVC", Author = "Trần Bình", Price = 150000 },
            new() { Id = "S03", Title = "SQL Server thực hành", Author = "Lê Chi", Price = 135000 },
            new() { Id = "S04", Title = "Thiết kế web", Author = "Phạm Dũng", Price = 99000 }
        };
        return View();
    }
}