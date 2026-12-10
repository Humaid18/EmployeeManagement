using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers;

public class HomeController : Controller
{
    public IActionResult Error(int? code)
    {
        ViewData["Code"] = code;
        return View();
    }
}
