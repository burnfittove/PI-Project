using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PI_Project.Models;
using PI_Project_domain.Entities;
using PI_Project_domain.Sorting;

namespace PI_Project.Controllers;

public class HomeController : Controller
{
    public IActionResult Index(string? sort)
    {
        // Ogledni oglasi s udaljenostima od Zagreba dok se ne spoji baza.
        GameListing[] listings =
        [
            new("Elden Ring", "PS5", "Split", 259, new DateOnly(2026, 12, 15)),
            new("Hades", "Switch", "Zagreb", 0, new DateOnly(2026, 12, 8)),
            new("Celeste", "Switch", "Dubrovnik", 390, new DateOnly(2026, 12, 14)),
            new("Forza Horizon 5", "Xbox", "Samobor", 21, new DateOnly(2026, 12, 11))
        ];

        IListingSortStrategy strategy = sort switch
        {
            "newest" => new NewestFirst(),
            "title" => new TitleAscending(),
            _ => new NearestFirst()
        };

        ViewData["Sort"] = sort;
        return View(strategy.Sort(listings));
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Register()
    {
        return View();
    }
    
    public IActionResult LogIn()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}