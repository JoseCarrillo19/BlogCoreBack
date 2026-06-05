using BlogCoreBack.Api.Authorization;
using BlogCoreBack.Application.Interfaces.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogCoreBack.Api.Controllers.Admin;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = PolicyNames.ContentManagement)]
public class DashboardController(IDashboardService dashboardService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetResumen()
    {
        var data = await dashboardService.ObtenerResumenAsync();
        return Ok(data);
    }
}
