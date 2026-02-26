using F1Betting.API.DTOs;

namespace F1Betting.API.Services.Interfaces;

public interface IDriverService
{
    Task<IEnumerable<DriverResponse>> GetAllAsync();
    Task<DriverResponse?> GetByIdAsync(int id);
    Task<DriverResponse> CreateAsync(CreateDriverRequest request);
    Task<DriverResponse> UpdateAsync(int id, UpdateDriverRequest request);
}
