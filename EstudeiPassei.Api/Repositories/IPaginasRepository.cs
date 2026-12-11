using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EstudeiPassei.Api.Domain.Entities;

namespace EstudeiPassei.Api.Repositories;

public interface IPaginasRepository
{
    Task<List<Pagina>> ListarPorEspacoAsync(Guid espacoId);
    Task<Pagina?> ObterPorIdComEspacoAsync(Guid id);
    Task AdicionarAsync(Pagina pagina);
    void Remover(Pagina pagina);
    Task SalvarAlteracoesAsync();
}
