using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EstudeiPassei.Api.Domain.Entities;

namespace EstudeiPassei.Api.Repositories;

public interface IDashboardRepository
{
    Task<List<EspacoTrabalho>> ListarEspacosCompletosAsync(Guid usuarioId);
    Task<List<Tarefa>> ListarTarefasPorEspacosAsync(IReadOnlyCollection<Guid> espacoIds);
    Task SubstituirEspacosUsuarioAsync(Guid usuarioId, List<EspacoTrabalho> novosEspacos, List<Tarefa> novasTarefas);
}
