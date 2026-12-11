using System.Threading.Tasks;
using EstudeiPassei.Api.Domain;
using EstudeiPassei.Api.DTOs;

namespace EstudeiPassei.Api.Services;

public record AuthSessaoResultado(AuthResposta Resposta, string RefreshToken);

public interface IAuthService
{
    Task<Resultado<AuthSessaoResultado>> RegistrarAsync(RegistroRequisicao requisicao);
    Task<Resultado<AuthSessaoResultado>> LoginAsync(LoginRequisicao requisicao);
    Task<Resultado<AuthSessaoResultado>> RenovarSessaoAsync(string? refreshToken);
    Task RevogarSessaoAsync(string? refreshToken);
    Task<Resultado> TrocarSenhaAsync(string emailUsuarioLogado, TrocarSenhaRequisicao requisicao);
    Task<Resultado> EsqueciSenhaAsync(EsqueciSenhaRequisicao requisicao);
    Task<Resultado> RedefinirSenhaAsync(RedefinirSenhaRequisicao requisicao);
}
