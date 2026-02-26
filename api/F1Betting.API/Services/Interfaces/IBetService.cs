using F1Betting.API.DTOs;

namespace F1Betting.API.Services.Interfaces;

public interface IBetService
{
    Task<BetResponse> PlaceBetAsync(int userId, PlaceBetRequest request);
    Task<IEnumerable<BetResponse>> GetUserBetsAsync(int userId, int? raceId = null);
    Task<BetSummaryResponse> GetUserSummaryAsync(int userId);
    Task SettleRaceBetsAsync(int raceId);
}
