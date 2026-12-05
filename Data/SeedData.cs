using GameVault.Models;

namespace GameVault.Data;

/// <summary>Test data for the hobby database. Used by HasData() so migrations create and fill the tables.</summary>
public static class SeedData
{
    public static readonly Genre[] Genres =
    {
        new Genre { Id = 1, Name = "Action-Adventure" },
        new Genre { Id = 2, Name = "RPG" },
        new Genre { Id = 3, Name = "Shooter" },
        new Genre { Id = 4, Name = "Sandbox" },
        new Genre { Id = 5, Name = "Strategy" },
        new Genre { Id = 6, Name = "Platformer" },
        new Genre { Id = 7, Name = "Puzzle" },
        new Genre { Id = 8, Name = "Roguelike" },
        new Genre { Id = 9, Name = "Racing" },
    };

    public static readonly Developer[] Developers =
    {
        new Developer { Id = 1, Name = "Nintendo", Country = "Japan", FoundedYear = 1889 },
        new Developer { Id = 2, Name = "Mojang Studios", Country = "Sweden", FoundedYear = 2009 },
        new Developer { Id = 3, Name = "CD Projekt Red", Country = "Poland", FoundedYear = 2002 },
        new Developer { Id = 4, Name = "FromSoftware", Country = "Japan", FoundedYear = 1986 },
        new Developer { Id = 5, Name = "Valve", Country = "United States", FoundedYear = 1996 },
        new Developer { Id = 6, Name = "Rockstar Games", Country = "United States", FoundedYear = 1998 },
        new Developer { Id = 7, Name = "Riot Games", Country = "United States", FoundedYear = 2006 },
        new Developer { Id = 8, Name = "Bethesda Game Studios", Country = "United States", FoundedYear = 2001 },
        new Developer { Id = 9, Name = "Supergiant Games", Country = "United States", FoundedYear = 2009 },
        new Developer { Id = 10, Name = "Maddy Makes Games", Country = "Canada", FoundedYear = 2015 },
        new Developer { Id = 11, Name = "Firaxis Games", Country = "United States", FoundedYear = 1996 },
    };

    public static readonly Platform[] Platforms =
    {
        new Platform { Id = 1, Name = "PC", Manufacturer = "Various" },
        new Platform { Id = 2, Name = "Nintendo Switch", Manufacturer = "Nintendo" },
        new Platform { Id = 3, Name = "PC (VR)", Manufacturer = "Various" },
        new Platform { Id = 4, Name = "PlayStation 5", Manufacturer = "Sony" },
        new Platform { Id = 5, Name = "Xbox Series X|S", Manufacturer = "Microsoft" },
    };

    public static readonly Game[] Games =
    {
        new Game { Id = 1, Title = "The Legend of Zelda: Breath of the Wild", ReleaseYear = 2017, PlatformId = 2, MyRating = 10, GenreId = 1, DeveloperId = 1, Description = "Open-air adventure where you can climb almost anything and tackle the world in nearly any order." },
        new Game { Id = 2, Title = "Minecraft", ReleaseYear = 2011, PlatformId = 1, MyRating = 9, GenreId = 4, DeveloperId = 2, Description = "A sandbox of endless creativity: mine, craft, build and survive in a procedurally generated world." },
        new Game { Id = 3, Title = "The Witcher 3: Wild Hunt", ReleaseYear = 2015, PlatformId = 1, MyRating = 10, GenreId = 2, DeveloperId = 3, Description = "Story-driven open-world RPG following monster hunter Geralt of Rivia." },
        new Game { Id = 4, Title = "Elden Ring", ReleaseYear = 2022, PlatformId = 1, MyRating = 9, GenreId = 2, DeveloperId = 4, Description = "Challenging open-world action RPG set in the Lands Between." },
        new Game { Id = 5, Title = "Portal 2", ReleaseYear = 2011, PlatformId = 1, MyRating = 10, GenreId = 7, DeveloperId = 5, Description = "First-person puzzle game built around the portal gun, with sharp humor and clever level design." },
        new Game { Id = 6, Title = "Counter-Strike 2", ReleaseYear = 2023, PlatformId = 1, MyRating = 8, GenreId = 3, DeveloperId = 5, Description = "Competitive tactical shooter built on teamwork, economy and precise aim." },
        new Game { Id = 7, Title = "Red Dead Redemption 2", ReleaseYear = 2018, PlatformId = 1, MyRating = 9, GenreId = 1, DeveloperId = 6, Description = "Western epic with a richly detailed open world and a cinematic story." },
        new Game { Id = 8, Title = "Half-Life: Alyx", ReleaseYear = 2020, PlatformId = 3, MyRating = 9, GenreId = 3, DeveloperId = 5, Description = "Virtual-reality return to the Half-Life universe, praised for immersive interaction." },
        new Game { Id = 9, Title = "Super Mario Odyssey", ReleaseYear = 2017, PlatformId = 2, MyRating = 9, GenreId = 6, DeveloperId = 1, Description = "Globe-trotting 3D platformer featuring Mario and his sentient hat, Cappy." },
        new Game { Id = 10, Title = "The Elder Scrolls V: Skyrim", ReleaseYear = 2011, PlatformId = 1, MyRating = 9, GenreId = 2, DeveloperId = 8, Description = "Open-world fantasy RPG with dragons, deep mod support and near-endless exploration." },
        new Game { Id = 11, Title = "Grand Theft Auto V", ReleaseYear = 2013, PlatformId = 1, MyRating = 8, GenreId = 1, DeveloperId = 6, Description = "Open-world crime game following three protagonists in the city of Los Santos." },
        new Game { Id = 12, Title = "League of Legends", ReleaseYear = 2009, PlatformId = 1, MyRating = 7, GenreId = 5, DeveloperId = 7, Description = "Team-based MOBA where two teams of five battle to destroy the opposing Nexus." },
        new Game { Id = 13, Title = "Hades", ReleaseYear = 2020, PlatformId = 2, MyRating = 10, GenreId = 8, DeveloperId = 9, Description = "Fast, stylish roguelike dungeon crawler about escaping the Greek underworld." },
        new Game { Id = 14, Title = "Celeste", ReleaseYear = 2018, PlatformId = 2, MyRating = 9, GenreId = 6, DeveloperId = 10, Description = "Precision platformer about climbing a mountain, with a heartfelt story about anxiety." },
        new Game { Id = 15, Title = "Sid Meier's Civilization VI", ReleaseYear = 2016, PlatformId = 1, MyRating = 8, GenreId = 5, DeveloperId = 11, Description = "Turn-based strategy game: build an empire to stand the test of time." },
        new Game { Id = 16, Title = "Elden Ring: Shadow of the Erdtree", ReleaseYear = 2024, PlatformId = 4, MyRating = 9, GenreId = 2, DeveloperId = 4, Description = "Large expansion to Elden Ring set in the Land of Shadow." },
        new Game { Id = 17, Title = "Mario Kart 8 Deluxe", ReleaseYear = 2017, PlatformId = 2, MyRating = 8, GenreId = 9, DeveloperId = 1, Description = "Kart racer with tight controls, great tracks and couch multiplayer." },
        new Game { Id = 18, Title = "Starfield", ReleaseYear = 2023, PlatformId = 5, MyRating = 7, GenreId = 2, DeveloperId = 8, Description = "Space-faring RPG with hundreds of planets to explore." },
    };
}
