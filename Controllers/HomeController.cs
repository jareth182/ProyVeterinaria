using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Veterinaria.Models;

namespace Veterinaria.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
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

    public IActionResult RegistroMascota()
    {
        return View();
    }   

    public IActionResult Productos()
    {
        var listaProductos = new List<Producto>
        {
            new Producto { Id = 1, Nombre = "Collar Antipulgas Seresto", Descripcion = "Protección duradera por 8 meses.", Precio = 85.50m },
            new Producto { Id = 2, Nombre = "Comida para Perro - Royal Canin", Descripcion = "Alimento balanceado para razas pequeñas.", Precio = 55.00m },
            new Producto { Id = 3, Nombre = "Arena para Gato Tidy Cats", Descripcion = "Aglutinante y con control de olores.", Precio = 42.00m }
        };

        return View(listaProductos);
    }

}
