using System.Security.Claims;
using F1Betting.API.DTOs;
using F1Betting.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace F1Betting.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class BetsController : ControllerBase
{
    private readonly IBetService _betService;

    public BetsController(IBetService betService) => _betService = betService;

    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    public async Task<ActionResult<BetResponse>> PlaceBet(PlaceBetRequest request)
    {
        var bet = await _betService.PlaceBetAsync(UserId, request);
        return Ok(bet);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BetResponse>>> GetMyBets([FromQuery] int? raceId)
    {
        var bets = await _betService.GetUserBetsAsync(UserId, raceId);
        return Ok(bets);
    }

    [HttpGet("summary")]
    public async Task<ActionResult<BetSummaryResponse>> GetSummary()
    {
        var summary = await _betService.GetUserSummaryAsync(UserId);
        return Ok(summary);
    }

    [HttpPost("settle/{raceId}")]
    public async Task<IActionResult> SettleRaceBets(int raceId)
    {
        await _betService.SettleRaceBetsAsync(raceId);
        return NoContent();
    }
}
