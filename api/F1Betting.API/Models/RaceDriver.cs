namespace F1Betting.API.Models;

public class RaceDriver
{
    public int RaceId { get; set; }
    public Race Race { get; set; } = null!;

    public int DriverId { get; set; }
    public Driver Driver { get; set; } = null!;

    public decimal Odds { get; set; }
    public int? FinishPosition { get; set; }
}
