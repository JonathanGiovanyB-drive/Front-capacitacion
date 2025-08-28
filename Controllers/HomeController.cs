using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FrontMVC.Models;
using FrontMVC.Utils;
using FrontMVC.Models.DTO;
using System.Drawing;

namespace FrontMVC.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IApiClient _apiClient;
    private readonly IConfiguration _configuration;

    public HomeController(ILogger<HomeController> logger, IApiClient apiClient, IConfiguration configuration)
    {
        _logger = logger;
        _apiClient = apiClient;
        _configuration = configuration;
    }

    public async Task<IActionResult> Index()
    {
         if (!User.Identity!.IsAuthenticated)
        {
            return RedirectToAction("Login", "Account");
        }
        var uri = _configuration["ApiUris:ProductosListar"];
        var productos = await _apiClient.GetAsync<List<ProductosDTO>>(uri!);
        return View(productos);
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
