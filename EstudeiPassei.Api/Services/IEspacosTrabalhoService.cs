using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EstudeiPassei.Api.Domain;
using EstudeiPassei.Api.Domain.Entities;
using EstudeiPassei.Api.DTOs;

namespace EstudeiPassei.Api.Services;

public interface IEspacosTrabalhoService
{
    Task<Resultado<IEnumerable<EspacoTrabalho>>> ListarAsync(Guid usuarioId);
    Task<Resultado<EspacoTrabalho>> ObterPorIdAsync(Guid id, Guid usuarioId);
    Task<Resultado<EspacoTrabalho>> CriarAsync(CriarEspacoDto dto, Guid usuarioId);
    Task<Resultado> ExcluirAsync(Guid id, Guid usuarioId);
}
