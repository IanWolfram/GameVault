using GameVault.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameVault.Controllers;

public class GenresController : Controller
{
    private readonly GameVaultContext _context;

    public GenresController(GameVaultContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var genres = await _context.Genres
            .Include(x => x.Games)
            .AsNoTracking()
            .OrderByDescending(x => x.Games.Count)
            .ThenBy(x => x.Name)
            .ToListAsync();
        return View(genres);
    }
}
