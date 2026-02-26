using F1Betting.API.Models;

namespace F1Betting.API.DTOs;

public record PlaceBetRequest(
    int RaceId,
    int DriverId,
    BetType Type,
    decimal Amount
);

public record BetResponse(
    int Id,
    int RaceId,
    string RaceName,
    int DriverId,
    string DriverName,
    BetType Type,
    decimal Amount,
    decimal Odds,
    decimal PotentialPayout,
    BetStatus Status,
    DateTime PlacedAt,
    DateTime? SettledAt
);

public record BetSummaryResponse(
    int TotalBets,
    int WonBets,
    int LostBets,
    int PendingBets,
    decimal TotalWagered,
    decimal TotalWon,
    decimal NetProfit
);
