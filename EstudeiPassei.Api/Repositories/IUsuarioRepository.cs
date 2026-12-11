using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EstudeiPassei.Api.Domain.Entities;

namespace EstudeiPassei.Api.Repositories;

public interface IUsuarioRepository
{
    Task<bool> EmailExisteAsync(string emailNormalizado);
    Task<Usuario?> ObterPorEmailAsync(string emailNormalizado);
    Task AdicionarUsuarioAsync(Usuario usuario);
    Task AdicionarRefreshTokenAsync(RefreshToken refreshToken);
    Task<RefreshToken?> ObterRefreshTokenPorHashAsync(string tokenHash);
    Task<RefreshToken?> ObterRefreshTokenComUsuarioPorHashAsync(string tokenHash);
    Task<List<RefreshToken>> ListarRefreshTokensAtivosAsync(Guid usuarioId);
    Task SalvarAlteracoesAsync();
}
