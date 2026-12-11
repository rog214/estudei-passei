using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using EstudeiPassei.Api.Domain;
using EstudeiPassei.Api.Domain.Entities;
using EstudeiPassei.Api.DTOs;
using EstudeiPassei.Api.Repositories;
using Microsoft.Extensions.Configuration;

namespace EstudeiPassei.Api.Services;

public class AuthService : IAuthService
{
    private const int DiasValidadeRefreshToken = 7;

    private static readonly Regex RegexEmail = new(
        @"^[^\s@]+@[^\s@]+\.[a-zA-Z]{2,}$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant
    );

    private readonly IUsuarioRepository _usuarioRepository;
    private readonly TokenService _tokenService;
    private readonly IEmailService _emailService;
    private readonly IConfiguration _configuracao;

    public AuthService(
        IUsuarioRepository usuarioRepository,
        TokenService tokenService,
        IEmailService emailService,
        IConfiguration configuracao)
    {
        _usuarioRepository = usuarioRepository;
        _tokenService = tokenService;
        _emailService = emailService;
        _configuracao = configuracao;
    }

    private async Task<AuthSessaoResultado> EmitirSessaoAsync(Usuario usuario)
    {
        var tokenAcesso = _tokenService.GerarToken(usuario);
        var refreshTokenBruto = _tokenService.GerarRefreshToken();

        var refreshEntidade = new RefreshToken
        {
            TokenHash = _tokenService.GerarHashToken(refreshTokenBruto),
            UsuarioId = usuario.Id,
            CriadoEm = DateTime.UtcNow,
            ExpiraEm = DateTime.UtcNow.AddDays(DiasValidadeRefreshToken)
        };

        await _usuarioRepository.AdicionarRefreshTokenAsync(refreshEntidade);
        await _usuarioRepository.SalvarAlteracoesAsync();

        var resposta = new AuthResposta
        {
            Token = tokenAcesso,
            Nome = usuario.Nome,
            Email = usuario.Email
        };

        return new AuthSessaoResultado(resposta, refreshTokenBruto);
    }

    private async Task RevogarTodosTokensUsuarioAsync(Guid usuarioId)
    {
        var ativos = await _usuarioRepository.ListarRefreshTokensAtivosAsync(usuarioId);
        if (ativos.Count == 0) return;

        var agora = DateTime.UtcNow;
        foreach (var rt in ativos)
        {
            rt.RevogadoEm = agora;
        }

        await _usuarioRepository.SalvarAlteracoesAsync();
    }

    private static string NormalizarEmail(string? email) =>
        email?.Trim().ToLowerInvariant() ?? string.Empty;

    public async Task<Resultado<AuthSessaoResultado>> RegistrarAsync(RegistroRequisicao requisicao)
    {
        var nome = requisicao.Nome?.Trim() ?? string.Empty;
        var email = NormalizarEmail(requisicao.Email);
        var senha = requisicao.Senha ?? string.Empty;

        if (string.IsNullOrWhiteSpace(nome))
            return Resultado<AuthSessaoResultado>.Falha("O nome é obrigatório.");

        if (!RegexEmail.IsMatch(email))
            return Resultado<AuthSessaoResultado>.Falha("Informe um e-mail válido (ex: nome@dominio.com).");

        if (senha.Length < 6)
            return Resultado<AuthSessaoResultado>.Falha("A senha deve ter pelo menos 6 caracteres.");

        if (await _usuarioRepository.EmailExisteAsync(email))
            return Resultado<AuthSessaoResultado>.Falha("E-mail já está em uso.");

        var usuario = new Usuario
        {
            Nome = nome,
            Email = email,
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(senha)
        };

        await _usuarioRepository.AdicionarUsuarioAsync(usuario);
        await _usuarioRepository.SalvarAlteracoesAsync();

        var sessao = await EmitirSessaoAsync(usuario);
        return Resultado<AuthSessaoResultado>.Ok(sessao);
    }

    public async Task<Resultado<AuthSessaoResultado>> LoginAsync(LoginRequisicao requisicao)
    {
        var email = NormalizarEmail(requisicao.Email);
        var usuario = await _usuarioRepository.ObterPorEmailAsync(email);

        if (usuario == null || string.IsNullOrEmpty(usuario.SenhaHash))
            return Resultado<AuthSessaoResultado>.Falha("Credenciais inválidas.", 401);

        try
        {
            if (!BCrypt.Net.BCrypt.Verify(requisicao.Senha, usuario.SenhaHash))
                return Resultado<AuthSessaoResultado>.Falha("Credenciais inválidas.", 401);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            return Resultado<AuthSessaoResultado>.Falha("Credenciais inválidas ou erro de segurança na conta.", 401);
        }

        var sessao = await EmitirSessaoAsync(usuario);
        return Resultado<AuthSessaoResultado>.Ok(sessao);
    }

    public async Task<Resultado<AuthSessaoResultado>> RenovarSessaoAsync(string? refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return Resultado<AuthSessaoResultado>.Falha("Sessão expirada. Faça login novamente.", 401);

        var tokenHash = _tokenService.GerarHashToken(refreshToken);
        var existente = await _usuarioRepository.ObterRefreshTokenPorHashAsync(tokenHash, incluirUsuario: true);

        if (existente == null)
            return Resultado<AuthSessaoResultado>.Falha("Sessão inválida. Faça login novamente.", 401);

        if (existente.RevogadoEm != null)
        {
            await RevogarTodosTokensUsuarioAsync(existente.UsuarioId);
            return Resultado<AuthSessaoResultado>.Falha("Sessão encerrada por segurança. Faça login novamente.", 401);
        }

        if (existente.ExpiraEm <= DateTime.UtcNow)
        {
            existente.RevogadoEm = DateTime.UtcNow;
            await _usuarioRepository.SalvarAlteracoesAsync();
            return Resultado<AuthSessaoResultado>.Falha("Sessão expirada. Faça login novamente.", 401);
        }

        existente.RevogadoEm = DateTime.UtcNow;
        var novaSessao = await EmitirSessaoAsync(existente.Usuario);

        return Resultado<AuthSessaoResultado>.Ok(novaSessao);
    }

    public async Task RevogarSessaoAsync(string? refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken)) return;

        var tokenHash = _tokenService.GerarHashToken(refreshToken);
        var existente = await _usuarioRepository.ObterRefreshTokenPorHashAsync(tokenHash);

        if (existente != null && existente.RevogadoEm == null)
        {
            existente.RevogadoEm = DateTime.UtcNow;
            await _usuarioRepository.SalvarAlteracoesAsync();
        }
    }

    public async Task<Resultado> TrocarSenhaAsync(string emailUsuarioLogado, TrocarSenhaRequisicao requisicao)
    {
        var email = NormalizarEmail(emailUsuarioLogado);
        if (string.IsNullOrEmpty(email))
            return Resultado.Falha("Usuário não autenticado.", 401);

        if (string.IsNullOrEmpty(requisicao.NovaSenha) || requisicao.NovaSenha.Length < 6)
            return Resultado.Falha("A nova senha deve ter pelo menos 6 caracteres.");

        var usuario = await _usuarioRepository.ObterPorEmailAsync(email);
        if (usuario == null)
            return Resultado.Falha("Usuário não encontrado.", 404);

        try
        {
            if (!BCrypt.Net.BCrypt.Verify(requisicao.SenhaAtual, usuario.SenhaHash))
                return Resultado.Falha("A senha atual está incorreta.");
        }
        catch (BCrypt.Net.SaltParseException)
        {
            return Resultado.Falha("Não foi possível validar a senha atual. Use a recuperação de senha.");
        }

        usuario.SenhaHash = BCrypt.Net.BCrypt.HashPassword(requisicao.NovaSenha);
        await _usuarioRepository.SalvarAlteracoesAsync();
        await RevogarTodosTokensUsuarioAsync(usuario.Id);

        return Resultado.Ok();
    }

    public async Task<Resultado> EsqueciSenhaAsync(EsqueciSenhaRequisicao requisicao)
    {
        var email = NormalizarEmail(requisicao.Email);
        if (string.IsNullOrEmpty(email))
            return Resultado.Ok();

        var usuario = await _usuarioRepository.ObterPorEmailAsync(email);
        if (usuario == null)
            return Resultado.Ok();

        var tokenDeReset = Guid.NewGuid().ToString("N");
        usuario.ResetSenhaToken = tokenDeReset;
        usuario.ResetSenhaExpiracao = DateTime.UtcNow.AddHours(1);

        await _usuarioRepository.SalvarAlteracoesAsync();

        var baseUrl = (_configuracao["AppBaseUrl"] ?? "https://estudeipassei.runasp.net").TrimEnd('/');
        var linkRecuperacao = $"{baseUrl}/redefinir-senha?token={tokenDeReset}&email={Uri.EscapeDataString(usuario.Email)}";
        var corpoHtml = EmailTemplates.GerarTemplateRedefinicaoSenha(usuario.Nome, usuario.Email, linkRecuperacao, DateTime.UtcNow.Year);

        await _emailService.EnviarEmailAsync(usuario.Email, "Redefinição de Senha", corpoHtml);

        return Resultado.Ok();
    }

    public async Task<Resultado> RedefinirSenhaAsync(RedefinirSenhaRequisicao requisicao)
    {
        var email = NormalizarEmail(requisicao.Email);

        if (string.IsNullOrEmpty(requisicao.NovaSenha) || requisicao.NovaSenha.Length < 6)
            return Resultado.Falha("A nova senha deve ter pelo menos 6 caracteres.");

        var usuario = await _usuarioRepository.ObterPorEmailAsync(email);

        if (usuario == null ||
            string.IsNullOrEmpty(usuario.ResetSenhaToken) ||
            usuario.ResetSenhaToken != requisicao.Token ||
            usuario.ResetSenhaExpiracao == null ||
            usuario.ResetSenhaExpiracao < DateTime.UtcNow)
        {
            return Resultado.Falha("Token de recuperação inválido ou expirado. Solicite um novo.");
        }

        usuario.SenhaHash = BCrypt.Net.BCrypt.HashPassword(requisicao.NovaSenha);
        usuario.ResetSenhaToken = null;
        usuario.ResetSenhaExpiracao = null;

        await _usuarioRepository.SalvarAlteracoesAsync();
        await RevogarTodosTokensUsuarioAsync(usuario.Id);

        return Resultado.Ok();
    }
}
