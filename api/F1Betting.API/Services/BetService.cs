using F1Betting.API.Data;
using F1Betting.API.DTOs;
using F1Betting.API.Models;
using F1Betting.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace F1Betting.API.Services;

public class BetService : IBetService
{
    private readonly AppDbContext _context;

    public BetService(AppDbContext context) => _context = context;

    public async Task<BetResponse> PlaceBetAsync(int userId, PlaceBetRequest request)
    {
        var user = await _context.Users.FindAsync(userId)
            ?? throw new KeyNotFoundException("Usuário não encontrado.");

        var race = await _context.Races.FindAsync(request.RaceId)
            ?? throw new KeyNotFoundException("Corrida não encontrada.");

        if (race.Status != RaceStatus.BettingOpen)
            throw new InvalidOperationException("As apostas para esta corrida não estão abertas.");

        if (DateTime.UtcNow > race.BettingDeadline)
            throw new InvalidOperationException("O prazo para apostas encerrou.");

        var raceDriver = await _context.RaceDrivers
            .FirstOrDefaultAsync(rd => rd.RaceId == request.RaceId && rd.DriverId == request.DriverId)
            ?? throw new KeyNotFoundException("Piloto não encontrado nesta corrida.");

        if (user.Balance < request.Amount)
            throw new InvalidOperationException("Saldo insuficiente.");

        var bet = new Bet
        {
            UserId = userId,
            RaceId = request.RaceId,
            DriverId = request.DriverId,
            Type = request.Type,
            Amount = request.Amount,
            Odds = raceDriver.Odds,
            PotentialPayout = request.Amount * raceDriver.Odds,
            Status = BetStatus.Pending
        };

        user.Balance -= request.Amount;
        _context.Bets.Add(bet);
        await _context.SaveChangesAsync();

        await _context.Entry(bet).Reference(b => b.Race).LoadAsync();
        await _context.Entry(bet).Reference(b => b.Driver).LoadAsync();

        return MapToResponse(bet);
    }

    public async Task<IEnumerable<BetResponse>> GetUserBetsAsync(int userId, int? raceId = null)
    {
        var query = _context.Bets
            .Include(b => b.Race)
            .Include(b => b.Driver)
            .Where(b => b.UserId == userId);

        if (raceId.HasValue) query = query.Where(b => b.RaceId == raceId.Value);

        var bets = await query.OrderByDescending(b => b.PlacedAt).ToListAsync();
        return bets.Select(MapToResponse);
    }

    public async Task<BetSummaryResponse> GetUserSummaryAsync(int userId)
    {
        var bets = await _context.Bets.Where(b => b.UserId == userId).ToListAsync();

        return new BetSummaryResponse(
            bets.Count,
            bets.Count(b => b.Status == BetStatus.Won),
            bets.Count(b => b.Status == BetStatus.Lost),
            bets.Count(b => b.Status == BetStatus.Pending),
            bets.Sum(b => b.Amount),
            bets.Where(b => b.Status == BetStatus.Won).Sum(b => b.PotentialPayout),
            bets.Where(b => b.Status == BetStatus.Won).Sum(b => b.PotentialPayout) - bets.Sum(b => b.Amount)
        );
    }

    public async Task SettleRaceBetsAsync(int raceId)
    {
        var race = await _context.Races.FindAsync(raceId)
            ?? throw new KeyNotFoundException("Corrida não encontrada.");

        if (race.WinnerDriverId is null)
            throw new InvalidOperationException("Resultado da corrida não definido.");

        var bets = await _context.Bets
            .Include(b => b.User)
            .Where(b => b.RaceId == raceId && b.Status == BetStatus.Pending)
            .ToListAsync();

        foreach (var bet in bets)
        {
            bool won = bet.Type == BetType.RaceWinner && bet.DriverId == race.WinnerDriverId;

            bet.Status = won ? BetStatus.Won : BetStatus.Lost;
            bet.SettledAt = DateTime.UtcNow;

            if (won) bet.User.Balance += bet.PotentialPayout;
        }

        await _context.SaveChangesAsync();
    }

    private static BetResponse MapToResponse(Bet b) => new(
        b.Id, b.RaceId, b.Race.Name, b.DriverId, b.Driver.Name,
        b.Type, b.Amount, b.Odds, b.PotentialPayout, b.Status, b.PlacedAt, b.SettledAt
    );
}
