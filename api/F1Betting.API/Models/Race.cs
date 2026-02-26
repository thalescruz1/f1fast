namespace F1Betting.API.Models;

public enum RaceStatus
{
    Upcoming,
    BettingOpen,
    BettingClosed,
    InProgress,
    Finished,
    Cancelled
}

public class Race
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Circuit { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string? FlagUrl { get; set; }
    public DateTime RaceDate { get; set; }
    public DateTime BettingDeadline { get; set; }
    public RaceStatus Status { get; set; } = RaceStatus.Upcoming;
    public int? WinnerDriverId { get; set; }
    public Driver? WinnerDriver { get; set; }
    public int Season { get; set; }
    public int Round { get; set; }

    public ICollection<RaceDriver> RaceDrivers { get; set; } = new List<RaceDriver>();
    public ICollection<Bet> Bets { get; set; } = new List<Bet>();
}
