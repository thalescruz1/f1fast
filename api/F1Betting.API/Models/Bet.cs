namespace F1Betting.API.Models;

public enum BetStatus
{
    Pending,
    Won,
    Lost,
    Cancelled,
    Refunded
}

public enum BetType
{
    RaceWinner,
    PodiumFinish,
    TopFive,
    FastestLap,
    PolePosition
}

public class Bet
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int RaceId { get; set; }
    public Race Race { get; set; } = null!;
    public int DriverId { get; set; }
    public Driver Driver { get; set; } = null!;
    public BetType Type { get; set; }
    public decimal Amount { get; set; }
    public decimal Odds { get; set; }
    public decimal PotentialPayout { get; set; }
    public BetStatus Status { get; set; } = BetStatus.Pending;
    public DateTime PlacedAt { get; set; } = DateTime.UtcNow;
    public DateTime? SettledAt { get; set; }
}
