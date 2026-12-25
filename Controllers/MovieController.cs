using Microsoft.AspNetCore.Mvc;
using TP1.Models;
using TP1.ViewModels;

namespace TP1.Controllers;
[Route("Movie")]
public class MovieController : Controller
{
    private static readonly List<Customer> customers = new()
    {
        new Customer { Id = 1, Name = "Amal Ben Salah" },
        new Customer { Id = 2, Name = "Youssef Trabelsi" },
        new Customer { Id = 3, Name = "Sonia Marzouki" }
    };

    [HttpGet("")]
    public IActionResult Index()
    {
        List<Movie> movies =
        [
            new Movie { Id = 2, Name = "Movie 2" },
            new Movie { Id = 3, Name = "Movie 3" },
            new Movie { Id = 4, Name = "Movie 4" }
        ];
        return View(movies);
    }
    [HttpGet("Edit/{id:int}")]
    public IActionResult Edit(int id) => Content("Test Id " + id);
    [Route("released/{year:int:length(4)}/{month:int:range(1,12)}")]
    public IActionResult ByRelease(int year, int month)
        => Content($"Films sortis en {month}/{year}");
    

    [HttpGet("Details")]
    public IActionResult Details()
    {
        var vm = new MovieCustomerViewModel
        {
            Movie = new Movie { Id = 1, Name = "Inseption" },
            Customers = customers
        };
        return View(vm);
    }


    [HttpGet("CustomerDetails/{id:int}")]
    public IActionResult CustomerDetails(int id)
    {
        var customer = customers.FirstOrDefault(c => c.Id == id);
        return customer is null ? Content("Client introuvable" ) : Content(customer.Name ?? "");
    }
}