using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EstudeiPassei.Api.Domain;
using EstudeiPassei.Api.Domain.Entities;
using EstudeiPassei.Api.DTOs;

namespace EstudeiPassei.Api.Services;

public interface IPaginasService
{
    Task<Resultado<IEnumerable<Pagina>>> ListarPorEspacoAsync(Guid espacoId, Guid usuarioId);
    Task<Resultado<Pagina>> ObterPorIdAsync(Guid id, Guid usuarioId);
    Task<Resultado<Pagina>> CriarAsync(CriarPaginaDto dto, Guid usuarioId);
    Task<Resultado> AtualizarAsync(Guid id, AtualizarPaginaDto dto, Guid usuarioId);
    Task<Resultado> ExcluirAsync(Guid id, Guid usuarioId);
}
