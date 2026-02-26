using F1Betting.API.DTOs;
using F1Betting.API.Models;

namespace F1Betting.API.Services.Interfaces;

public interface IRaceService
{
    Task<IEnumerable<RaceResponse>> GetAllAsync(int? season = null, RaceStatus? status = null);
    Task<RaceResponse?> GetByIdAsync(int id);
    Task<RaceResponse> CreateAsync(CreateRaceRequest request);
    Task UpdateStatusAsync(int id, UpdateRaceStatusRequest request);
    Task SetResultAsync(int id, SetRaceResultRequest request);
    Task AddDriverToRaceAsync(int raceId, int driverId, decimal odds);
}
