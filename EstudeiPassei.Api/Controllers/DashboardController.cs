using System.Collections.Generic;
using System.Threading.Tasks;
using EstudeiPassei.Api.DTOs;
using EstudeiPassei.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EstudeiPassei.Api.Controllers;

[Authorize]
[Route("api/dashboard")]
public class DashboardController : ApiControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("espacos")]
    public async Task<ActionResult<List<DashboardEspacoDto>>> ObterEspacos()
    {
        var usuarioId = ObterUsuarioId();
        if (usuarioId == null) return Unauthorized();

        var espacos = await _dashboardService.ObterEspacosAsync(usuarioId.Value);
        return Ok(espacos);
    }

    [HttpPut("espacos")]
    public async Task<IActionResult> SalvarEspacos([FromBody] List<DashboardEspacoDto>? espacosDto)
    {
        var usuarioId = ObterUsuarioId();
        if (usuarioId == null) return Unauthorized();

        var quantidade = await _dashboardService.SalvarEspacosAsync(usuarioId.Value, espacosDto);
        return Ok(new { salvo = true, quantidade });
    }
}
