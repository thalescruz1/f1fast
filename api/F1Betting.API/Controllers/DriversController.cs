using F1Betting.API.DTOs;
using F1Betting.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace F1Betting.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DriversController : ControllerBase
{
    private readonly IDriverService _driverService;

    public DriversController(IDriverService driverService) => _driverService = driverService;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DriverResponse>>> GetAll()
    {
        var drivers = await _driverService.GetAllAsync();
        return Ok(drivers);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DriverResponse>> GetById(int id)
    {
        var driver = await _driverService.GetByIdAsync(id);
        if (driver is null) return NotFound();
        return Ok(driver);
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<DriverResponse>> Create(CreateDriverRequest request)
    {
        var driver = await _driverService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = driver.Id }, driver);
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<ActionResult<DriverResponse>> Update(int id, UpdateDriverRequest request)
    {
        var driver = await _driverService.UpdateAsync(id, request);
        return Ok(driver);
    }
}
