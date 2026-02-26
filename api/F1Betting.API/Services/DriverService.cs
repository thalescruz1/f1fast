using F1Betting.API.Data;
using F1Betting.API.DTOs;
using F1Betting.API.Models;
using F1Betting.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace F1Betting.API.Services;

public class DriverService : IDriverService
{
    private readonly AppDbContext _context;

    public DriverService(AppDbContext context) => _context = context;

    public async Task<IEnumerable<DriverResponse>> GetAllAsync()
    {
        var drivers = await _context.Drivers
            .Where(d => d.IsActive)
            .OrderBy(d => d.Number)
            .ToListAsync();

        return drivers.Select(MapToResponse);
    }

    public async Task<DriverResponse?> GetByIdAsync(int id)
    {
        var driver = await _context.Drivers.FindAsync(id);
        return driver is null ? null : MapToResponse(driver);
    }

    public async Task<DriverResponse> CreateAsync(CreateDriverRequest request)
    {
        var driver = new Driver
        {
            Name = request.Name,
            Nationality = request.Nationality,
            Number = request.Number,
            TeamName = request.TeamName,
            PhotoUrl = request.PhotoUrl
        };

        _context.Drivers.Add(driver);
        await _context.SaveChangesAsync();

        return MapToResponse(driver);
    }

    public async Task<DriverResponse> UpdateAsync(int id, UpdateDriverRequest request)
    {
        var driver = await _context.Drivers.FindAsync(id)
            ?? throw new KeyNotFoundException("Piloto não encontrado.");

        driver.Name = request.Name;
        driver.Nationality = request.Nationality;
        driver.Number = request.Number;
        driver.TeamName = request.TeamName;
        driver.PhotoUrl = request.PhotoUrl;

        await _context.SaveChangesAsync();
        return MapToResponse(driver);
    }

    private static DriverResponse MapToResponse(Driver d) =>
        new(d.Id, d.Name, d.Nationality, d.Number, d.TeamName, d.PhotoUrl);
}
