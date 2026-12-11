using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EstudeiPassei.Api.Data;
using EstudeiPassei.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EstudeiPassei.Api.Repositories;

public class DashboardRepository : IDashboardRepository
{
    private readonly ApplicationDbContext _contexto;

    public DashboardRepository(ApplicationDbContext contexto)
    {
        _contexto = contexto;
    }

    public Task<List<EspacoTrabalho>> ListarEspacosCompletosAsync(Guid usuarioId) =>
        _contexto.EspacosTrabalho
            .AsNoTracking()
            .Where(e => e.ProprietarioId == usuarioId)
            .OrderBy(e => e.DataCriacao)
            .Include(e => e.Paginas)
                .ThenInclude(p => p.CartoesMemoria)
            .ToListAsync();

    public Task<List<Tarefa>> ListarTarefasPorEspacosAsync(IReadOnlyCollection<Guid> espacoIds)
    {
        if (espacoIds.Count == 0)
            return Task.FromResult(new List<Tarefa>());

        return _contexto.Tarefas
            .AsNoTracking()
            .Where(t => espacoIds.Contains(t.EspacoTrabalhoId))
            .OrderBy(t => t.DataCriacao)
            .ToListAsync();
    }

    public async Task SubstituirEspacosUsuarioAsync(
        Guid usuarioId,
        List<EspacoTrabalho> novosEspacos,
        List<Tarefa> novasTarefas)
    {
        await using var transacao = await _contexto.Database.BeginTransactionAsync();

        var existentes = await _contexto.EspacosTrabalho
            .Where(e => e.ProprietarioId == usuarioId)
            .ToListAsync();

        if (existentes.Count > 0)
        {
            _contexto.EspacosTrabalho.RemoveRange(existentes);
            await _contexto.SaveChangesAsync();
        }

        if (novosEspacos.Count > 0)
        {
            _contexto.EspacosTrabalho.AddRange(novosEspacos);
        }

        if (novasTarefas.Count > 0)
        {
            _contexto.Tarefas.AddRange(novasTarefas);
        }

        await _contexto.SaveChangesAsync();
        await transacao.CommitAsync();
    }
}
