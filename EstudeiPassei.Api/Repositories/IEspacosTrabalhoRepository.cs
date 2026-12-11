using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EstudeiPassei.Api.Domain.Entities;

namespace EstudeiPassei.Api.Repositories;

public interface IEspacosTrabalhoRepository
{
    Task<List<EspacoTrabalho>> ListarPorUsuarioAsync(Guid usuarioId);
    Task<EspacoTrabalho?> ObterPorIdAsync(Guid id, Guid usuarioId);
    Task<EspacoTrabalho?> ObterPorIdComPaginasAsync(Guid id, Guid usuarioId);
    Task<bool> PertenceAoUsuarioAsync(Guid espacoId, Guid usuarioId);
    Task AdicionarAsync(EspacoTrabalho espaco);
    void Remover(EspacoTrabalho espaco);
    Task SalvarAlteracoesAsync();
}
