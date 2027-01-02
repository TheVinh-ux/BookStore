using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers;

public class AboutController : Controller
{
    //About
    public IActionResult Index()
    {
        ViewData["FullName"] = "Nguyễn Thế Vinh";
        ViewData["ClassName"] = "KHMT K65";
        ViewData["StudentId"] = "243630617";
        ViewData["Goal"] = "Tự xây dựng được website bán sách hoàn chỉnh bằng ASP.NET Core MVC.";
        ViewData["Hobbies"] = new List<string>
        {
            "Lập trình web với ASP.NET Core",
            "Đọc sách công nghệ",
            "Chơi cầu lông cuối tuần",
            "Chơi game Hoyoverse"
        };
        return View();
    }
}