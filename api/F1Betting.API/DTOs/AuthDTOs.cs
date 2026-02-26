namespace F1Betting.API.DTOs;

public record RegisterRequest(
    string Username,
    string Email,
    string Password
);

public record LoginRequest(
    string Email,
    string Password
);

public record AuthResponse(
    string Token,
    string Username,
    string Email,
    decimal Balance,
    DateTime ExpiresAt
);

public record UserProfileResponse(
    int Id,
    string Username,
    string Email,
    decimal Balance,
    DateTime CreatedAt
);
