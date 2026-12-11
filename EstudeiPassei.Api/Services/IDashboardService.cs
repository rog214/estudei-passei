using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EstudeiPassei.Api.DTOs;

namespace EstudeiPassei.Api.Services;

public interface IDashboardService
{
    Task<List<DashboardEspacoDto>> ObterEspacosAsync(Guid usuarioId);
    Task<int> SalvarEspacosAsync(Guid usuarioId, List<DashboardEspacoDto>? espacosDto);
}
