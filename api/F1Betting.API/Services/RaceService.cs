using F1Betting.API.Data;
using F1Betting.API.DTOs;
using F1Betting.API.Models;
using F1Betting.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace F1Betting.API.Services;

public class RaceService : IRaceService
{
    private readonly AppDbContext _context;

    public RaceService(AppDbContext context) => _context = context;

    public async Task<IEnumerable<RaceResponse>> GetAllAsync(int? season = null, RaceStatus? status = null)
    {
        var query = _context.Races
            .Include(r => r.RaceDrivers)
                .ThenInclude(rd => rd.Driver)
            .AsQueryable();

        if (season.HasValue) query = query.Where(r => r.Season == season.Value);
        if (status.HasValue) query = query.Where(r => r.Status == status.Value);

        var races = await query.OrderBy(r => r.RaceDate).ToListAsync();
        return races.Select(MapToResponse);
    }

    public async Task<RaceResponse?> GetByIdAsync(int id)
    {
        var race = await _context.Races
            .Include(r => r.RaceDrivers)
                .ThenInclude(rd => rd.Driver)
            .FirstOrDefaultAsync(r => r.Id == id);

        return race is null ? null : MapToResponse(race);
    }

    public async Task<RaceResponse> CreateAsync(CreateRaceRequest request)
    {
        var race = new Race
        {
            Name = request.Name,
            Circuit = request.Circuit,
            Country = request.Country,
            FlagUrl = request.FlagUrl,
            RaceDate = request.RaceDate,
            BettingDeadline = request.BettingDeadline,
            Season = request.Season,
            Round = request.Round,
            Status = RaceStatus.Upcoming
        };

        _context.Races.Add(race);
        await _context.SaveChangesAsync();

        return MapToResponse(race);
    }

    public async Task UpdateStatusAsync(int id, UpdateRaceStatusRequest request)
    {
        var race = await _context.Races.FindAsync(id)
            ?? throw new KeyNotFoundException("Corrida não encontrada.");

        race.Status = request.Status;
        await _context.SaveChangesAsync();
    }

    public async Task SetResultAsync(int id, SetRaceResultRequest request)
    {
        var race = await _context.Races.FindAsync(id)
            ?? throw new KeyNotFoundException("Corrida não encontrada.");

        race.WinnerDriverId = request.WinnerDriverId;
        race.Status = RaceStatus.Finished;
        await _context.SaveChangesAsync();
    }

    public async Task AddDriverToRaceAsync(int raceId, int driverId, decimal odds)
    {
        var exists = await _context.RaceDrivers
            .AnyAsync(rd => rd.RaceId == raceId && rd.DriverId == driverId);

        if (exists) throw new InvalidOperationException("Piloto já adicionado a essa corrida.");

        _context.RaceDrivers.Add(new RaceDriver
        {
            RaceId = raceId,
            DriverId = driverId,
            Odds = odds
        });

        await _context.SaveChangesAsync();
    }

    private static RaceResponse MapToResponse(Race race) => new(
        race.Id, race.Name, race.Circuit, race.Country, race.FlagUrl,
        race.RaceDate, race.BettingDeadline, race.Status, race.Season, race.Round,
        race.RaceDrivers.Select(rd => new RaceDriverResponse(
            rd.DriverId, rd.Driver.Name, rd.Driver.TeamName,
            rd.Driver.Nationality, rd.Driver.Number, rd.Driver.PhotoUrl,
            rd.Odds, rd.FinishPosition
        )).ToList()
    );
}
