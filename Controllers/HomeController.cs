using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SozlukMVC.Models;

namespace SozlukMVC.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

}
