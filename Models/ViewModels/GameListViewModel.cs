using Microsoft.AspNetCore.Mvc.Rendering;

namespace GameVault.Models.ViewModels;

public class GameListViewModel
{
    public List<Game> Games { get; set; } = new();
    public int? GenreId { get; set; }
    public int? PlatformId { get; set; }
    public string? Search { get; set; }
    public string Sort { get; set; } = "rating";
    public SelectList? Genres { get; set; }
    public SelectList? Platforms { get; set; }
}
