using Microsoft.AspNetCore.Authorization;
using McQueenMotors.Application.DTOs;
using McQueenMotors.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace McQueenMotors.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet]
    public async Task<ActionResult<DashboardDto>> GetDashboard()
    {
        var dashboard = await _dashboardService.GetDashboardAsync();

        return Ok(dashboard);
    }
}