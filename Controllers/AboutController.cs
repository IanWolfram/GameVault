using GameVault.Models;
using Microsoft.AspNetCore.Mvc;

namespace GameVault.Controllers;

public class AboutController : Controller
{
    // Team info for the "About Us" page. Edit these entries with your own details.
    private static readonly TeamMember[] Team =
    {
        new TeamMember
        {
            Name = "Team Member 1",
            Role = "Database & Entity Framework",
            Bio = "Set up the SQL Server database, EF Core models, seed data and migrations.",
            FavoriteGame = "The Witcher 3: Wild Hunt",
            Contributions = new[] { "EF Core models and DbContext", "Migrations and seed data", "Docker SQL Server setup" },
        },
        new TeamMember
        {
            Name = "Team Member 2",
            Role = "Pages, controllers & styling",
            Bio = "Built the controllers, Razor views and Bootstrap styling for the site.",
            FavoriteGame = "Hades",
            Contributions = new[] { "Games, Genres and Developers pages", "About pages and navigation", "Bootstrap theme" },
        },
    };

    public IActionResult Index()
    {
        return View(Team);
    }
}
