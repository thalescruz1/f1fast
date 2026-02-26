namespace F1Betting.API.Models;

public class Driver
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Nationality { get; set; } = string.Empty;
    public int Number { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public string? PhotoUrl { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<RaceDriver> RaceDrivers { get; set; } = new List<RaceDriver>();
}
