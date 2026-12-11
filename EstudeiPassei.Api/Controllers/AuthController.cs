using System;
using System.Threading.Tasks;
using EstudeiPassei.Api.DTOs;
using EstudeiPassei.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace EstudeiPassei.Api.Controllers;

[Route("api/[controller]")]
[EnableRateLimiting("auth")]
public class AuthController : ApiControllerBase
{
    private const string NomeCookieRefresh = "ep_refresh_token";
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    private CookieOptions CriarOpcoesCookie(bool comExpiracao = false)
    {
        var opcoes = new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Strict,
            Path = "/api/auth"
        };

        if (comExpiracao)
            opcoes.Expires = DateTimeOffset.UtcNow.AddDays(7);

        return opcoes;
    }

    private void DefinirCookieRefresh(string refreshToken) =>
        Response.Cookies.Append(NomeCookieRefresh, refreshToken, CriarOpcoesCookie(comExpiracao: true));

    private void RemoverCookieRefresh() =>
        Response.Cookies.Delete(NomeCookieRefresh, CriarOpcoesCookie());

    [HttpPost("registrar")]
    public async Task<ActionResult<AuthResposta>> Registrar(RegistroRequisicao requisicao)
    {
        var resultado = await _authService.RegistrarAsync(requisicao);
        if (!resultado.Sucesso || resultado.Dados == null)
            return ResponderFalha(resultado);

        DefinirCookieRefresh(resultado.Dados.RefreshToken);
        return Ok(resultado.Dados.Resposta);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResposta>> Login(LoginRequisicao requisicao)
    {
        var resultado = await _authService.LoginAsync(requisicao);
        if (!resultado.Sucesso || resultado.Dados == null)
            return ResponderFalha(resultado);

        DefinirCookieRefresh(resultado.Dados.RefreshToken);
        return Ok(resultado.Dados.Resposta);
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResposta>> Refresh()
    {
        var refreshToken = Request.Cookies[NomeCookieRefresh];
        var resultado = await _authService.RenovarSessaoAsync(refreshToken);

        if (!resultado.Sucesso || resultado.Dados == null)
        {
            RemoverCookieRefresh();
            return ResponderFalha(resultado);
        }

        DefinirCookieRefresh(resultado.Dados.RefreshToken);
        return Ok(resultado.Dados.Resposta);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var refreshToken = Request.Cookies[NomeCookieRefresh];
        await _authService.RevogarSessaoAsync(refreshToken);
        RemoverCookieRefresh();
        return Ok(new { mensagem = "Sessão encerrada com sucesso." });
    }

    [Authorize]
    [HttpPut("trocar-senha")]
    public async Task<IActionResult> TrocarSenha([FromBody] TrocarSenhaRequisicao requisicao)
    {
        var resultado = await _authService.TrocarSenhaAsync(ObterEmailUsuario(), requisicao);
        if (!resultado.Sucesso)
            return ResponderFalha(resultado);

        RemoverCookieRefresh();
        return Ok(new { mensagem = "Senha alterada com sucesso." });
    }

    [HttpPost("esqueci-senha")]
    public async Task<IActionResult> EsqueciSenha([FromBody] EsqueciSenhaRequisicao requisicao)
    {
        var resultado = await _authService.EsqueciSenhaAsync(requisicao);
        if (!resultado.Sucesso)
            return ResponderFalha(resultado);

        return Ok(new { mensagem = "Se o e-mail estiver cadastrado, as instruções serão enviadas em breve." });
    }

    [HttpPost("redefinir-senha")]
    public async Task<IActionResult> RedefinirSenha([FromBody] RedefinirSenhaRequisicao requisicao)
    {
        var resultado = await _authService.RedefinirSenhaAsync(requisicao);
        if (!resultado.Sucesso)
            return ResponderFalha(resultado);

        RemoverCookieRefresh();
        return Ok(new { mensagem = "Sua senha foi redefinida com sucesso." });
    }
}
