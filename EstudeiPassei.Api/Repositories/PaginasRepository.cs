using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EstudeiPassei.Api.Data;
using EstudeiPassei.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EstudeiPassei.Api.Repositories;

public class PaginasRepository : IPaginasRepository
{
    private readonly ApplicationDbContext _contexto;

    public PaginasRepository(ApplicationDbContext contexto)
    {
        _contexto = contexto;
    }

    public Task<List<Pagina>> ListarPorEspacoAsync(Guid espacoId) =>
        _contexto.Paginas
            .AsNoTracking()
            .Where(p => p.EspacoTrabalhoId == espacoId)
            .ToListAsync();

    public Task<Pagina?> ObterPorIdComEspacoAsync(Guid id) =>
        _contexto.Paginas
            .Include(p => p.EspacoTrabalho)
            .FirstOrDefaultAsync(p => p.Id == id);

    public Task AdicionarAsync(Pagina pagina)
    {
        _contexto.Paginas.Add(pagina);
        return Task.CompletedTask;
    }

    public void Remover(Pagina pagina) => _contexto.Paginas.Remove(pagina);

    public Task SalvarAlteracoesAsync() => _contexto.SaveChangesAsync();
}
