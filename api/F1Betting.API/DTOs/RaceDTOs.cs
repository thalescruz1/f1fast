using F1Betting.API.Models;

namespace F1Betting.API.DTOs;

public record RaceResponse(
    int Id,
    string Name,
    string Circuit,
    string Country,
    string? FlagUrl,
    DateTime RaceDate,
    DateTime BettingDeadline,
    RaceStatus Status,
    int Season,
    int Round,
    List<RaceDriverResponse> Drivers
);

public record RaceDriverResponse(
    int DriverId,
    string DriverName,
    string TeamName,
    string Nationality,
    int Number,
    string? PhotoUrl,
    decimal Odds,
    int? FinishPosition
);

public record CreateRaceRequest(
    string Name,
    string Circuit,
    string Country,
    string? FlagUrl,
    DateTime RaceDate,
    DateTime BettingDeadline,
    int Season,
    int Round
);

public record UpdateRaceStatusRequest(RaceStatus Status);

public record SetRaceResultRequest(int WinnerDriverId);
