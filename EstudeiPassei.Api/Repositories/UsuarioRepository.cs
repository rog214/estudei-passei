using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EstudeiPassei.Api.Data;
using EstudeiPassei.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EstudeiPassei.Api.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly ApplicationDbContext _contexto;

    public UsuarioRepository(ApplicationDbContext contexto)
    {
        _contexto = contexto;
    }

    public Task<bool> EmailExisteAsync(string emailNormalizado) =>
        _contexto.Usuarios.AnyAsync(u => u.Email.ToLower() == emailNormalizado);

    public Task<Usuario?> ObterPorEmailAsync(string emailNormalizado) =>
        _contexto.Usuarios.FirstOrDefaultAsync(u => u.Email.ToLower() == emailNormalizado);

    public Task AdicionarUsuarioAsync(Usuario usuario)
    {
        _contexto.Usuarios.Add(usuario);
        return Task.CompletedTask;
    }

    public Task AdicionarRefreshTokenAsync(RefreshToken refreshToken)
    {
        _contexto.RefreshTokens.Add(refreshToken);
        return Task.CompletedTask;
    }

    public Task<RefreshToken?> ObterRefreshTokenPorHashAsync(string tokenHash) =>
        _contexto.RefreshTokens.FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);

    public Task<RefreshToken?> ObterRefreshTokenComUsuarioPorHashAsync(string tokenHash) =>
        _contexto.RefreshTokens
            .Include(rt => rt.Usuario)
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);

    public Task<List<RefreshToken>> ListarRefreshTokensAtivosAsync(Guid usuarioId) =>
        _contexto.RefreshTokens
            .Where(rt => rt.UsuarioId == usuarioId && rt.RevogadoEm == null)
            .ToListAsync();

    public Task SalvarAlteracoesAsync() => _contexto.SaveChangesAsync();
}
