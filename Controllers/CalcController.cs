using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers;

public class CalcController : Controller
{
    public IActionResult Add(double a, double b) => Show(a, b, "+", a + b);

    public IActionResult Sub(double a, double b) => Show(a, b, "−", a - b);

    public IActionResult Mul(double a, double b) => Show(a, b, "×", a * b);

    public IActionResult Div(double a, double b)
    {
        if (b == 0)
        {
            ViewData["Error"] = "Không thể chia cho 0. Vui lòng nhập b khác 0.";
            return Show(a, b, "÷", null);
        }
        return Show(a, b, "÷", a / b);
    }

    private IActionResult Show(double a, double b, string op, double? result)
    {
        ViewData["A"] = a;
        ViewData["B"] = b;
        ViewData["Op"] = op;
        ViewData["Result"] = result;
        return View("Result");
    }
}