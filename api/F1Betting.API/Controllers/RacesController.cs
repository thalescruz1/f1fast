using F1Betting.API.DTOs;
using F1Betting.API.Models;
using F1Betting.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace F1Betting.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RacesController : ControllerBase
{
    private readonly IRaceService _raceService;

    public RacesController(IRaceService raceService) => _raceService = raceService;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RaceResponse>>> GetAll(
        [FromQuery] int? season,
        [FromQuery] RaceStatus? status)
    {
        var races = await _raceService.GetAllAsync(season, status);
        return Ok(races);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RaceResponse>> GetById(int id)
    {
        var race = await _raceService.GetByIdAsync(id);
        if (race is null) return NotFound();
        return Ok(race);
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<RaceResponse>> Create(CreateRaceRequest request)
    {
        var race = await _raceService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = race.Id }, race);
    }

    [Authorize]
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, UpdateRaceStatusRequest request)
    {
        await _raceService.UpdateStatusAsync(id, request);
        return NoContent();
    }

    [Authorize]
    [HttpPost("{id}/result")]
    public async Task<IActionResult> SetResult(int id, SetRaceResultRequest request)
    {
        await _raceService.SetResultAsync(id, request);
        return NoContent();
    }

    [Authorize]
    [HttpPost("{raceId}/drivers/{driverId}")]
    public async Task<IActionResult> AddDriver(int raceId, int driverId, [FromQuery] decimal odds)
    {
        await _raceService.AddDriverToRaceAsync(raceId, driverId, odds);
        return NoContent();
    }
}
