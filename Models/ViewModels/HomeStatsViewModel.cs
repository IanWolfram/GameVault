namespace GameVault.Models.ViewModels;

public class HomeStatsViewModel
{
    public int GameCount { get; set; }
    public int GenreCount { get; set; }
    public int DeveloperCount { get; set; }
    public double AverageRating { get; set; }
    public List<Game> TopGames { get; set; } = new();
}
