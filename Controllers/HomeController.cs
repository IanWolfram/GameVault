using System.Diagnostics;
using GameVault.Data;
using GameVault.Models;
using GameVault.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameVault.Controllers;

public class HomeController : Controller
{
    private readonly GameVaultContext _context;

    // GameVaultContext is registered in Program.cs and injected here by the DI container.
    public HomeController(GameVaultContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var model = new HomeStatsViewModel
        {
            GameCount = await _context.Games.CountAsync(),
            GenreCount = await _context.Genres.CountAsync(),
            DeveloperCount = await _context.Developers.CountAsync(),
            AverageRating = await _context.Games.AnyAsync()
                ? await _context.Games.AverageAsync(g => g.MyRating)
                : 0,
            TopGames = await _context.Games
                .Include(g => g.Genre)
                .Include(g => g.Platform)
                .OrderByDescending(g => g.MyRating)
                .ThenBy(g => g.Title)
                .Take(3)
                .ToListAsync(),
        };
        return View(model);
    }

    // About the hobby itself
    public IActionResult Hobby()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
