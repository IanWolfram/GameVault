using GameVault.Data;
using GameVault.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GameVault.Controllers;

public class GamesController : Controller
{
    private readonly GameVaultContext _context;

    public GamesController(GameVaultContext context)
    {
        _context = context;
    }

    // GET: /Games?genreId=2&platformId=1&search=ring&sort=rating
    public async Task<IActionResult> Index(int? genreId, int? platformId, string? search, string? sort)
    {
        var query = _context.Games
            .Include(g => g.Genre)
            .Include(g => g.Developer)
            .Include(g => g.Platform)
            .AsNoTracking()
            .AsQueryable();

        if (genreId.HasValue)
            query = query.Where(g => g.GenreId == genreId);
        if (platformId.HasValue)
            query = query.Where(g => g.PlatformId == platformId);
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(g => g.Title.Contains(search));

        query = sort switch
        {
            "title" => query.OrderBy(g => g.Title),
            "year" => query.OrderByDescending(g => g.ReleaseYear).ThenBy(g => g.Title),
            _ => query.OrderByDescending(g => g.MyRating).ThenBy(g => g.Title),
        };

        var model = new GameListViewModel
        {
            Games = await query.ToListAsync(),
            GenreId = genreId,
            PlatformId = platformId,
            Search = search,
            Sort = sort ?? "rating",
            Genres = new SelectList(await _context.Genres.OrderBy(x => x.Name).ToListAsync(), "Id", "Name", genreId),
            Platforms = new SelectList(await _context.Platforms.OrderBy(x => x.Name).ToListAsync(), "Id", "Name", platformId),
        };
        return View(model);
    }

    // GET: /Games/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var game = await _context.Games
            .Include(g => g.Genre)
            .Include(g => g.Developer)
            .Include(g => g.Platform)
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == id);

        if (game == null) return NotFound();
        return View(game);
    }
}
