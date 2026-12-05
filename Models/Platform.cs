using System.ComponentModel.DataAnnotations;

namespace GameVault.Models;

public class Platform
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Name { get; set; } = string.Empty;

    [StringLength(60)]
    public string? Manufacturer { get; set; }

    public ICollection<Game> Games { get; set; } = new List<Game>();
}
