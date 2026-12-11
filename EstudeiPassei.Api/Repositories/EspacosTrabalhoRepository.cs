using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EstudeiPassei.Api.Data;
using EstudeiPassei.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EstudeiPassei.Api.Repositories;

public class EspacosTrabalhoRepository : IEspacosTrabalhoRepository
{
    private readonly ApplicationDbContext _contexto;

    public EspacosTrabalhoRepository(ApplicationDbContext contexto)
    {
        _contexto = contexto;
    }

    public Task<List<EspacoTrabalho>> ListarPorUsuarioAsync(Guid usuarioId) =>
        _contexto.EspacosTrabalho
            .AsNoTracking()
            .Where(e => e.ProprietarioId == usuarioId)
            .OrderBy(e => e.DataCriacao)
            .ToListAsync();

    public Task<EspacoTrabalho?> ObterPorIdAsync(Guid id, Guid usuarioId, bool incluirPaginas = false)
    {
        IQueryable<EspacoTrabalho> consulta = _contexto.EspacosTrabalho;
        if (incluirPaginas)
        {
            consulta = consulta.Include(e => e.Paginas);
        }

        return consulta.FirstOrDefaultAsync(e => e.Id == id && e.ProprietarioId == usuarioId);
    }

    public Task<bool> PertenceAoUsuarioAsync(Guid espacoId, Guid usuarioId) =>
        _contexto.EspacosTrabalho.AnyAsync(e => e.Id == espacoId && e.ProprietarioId == usuarioId);

    public Task AdicionarAsync(EspacoTrabalho espaco)
    {
        _contexto.EspacosTrabalho.Add(espaco);
        return Task.CompletedTask;
    }

    public void Remover(EspacoTrabalho espaco) => _contexto.EspacosTrabalho.Remove(espaco);

    public Task SalvarAlteracoesAsync() => _contexto.SaveChangesAsync();
}
