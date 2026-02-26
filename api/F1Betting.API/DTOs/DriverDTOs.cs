namespace F1Betting.API.DTOs;

public record DriverResponse(
    int Id,
    string Name,
    string Nationality,
    int Number,
    string TeamName,
    string? PhotoUrl
);

public record CreateDriverRequest(
    string Name,
    string Nationality,
    int Number,
    string TeamName,
    string? PhotoUrl
);

public record UpdateDriverRequest(
    string Name,
    string Nationality,
    int Number,
    string TeamName,
    string? PhotoUrl
);
