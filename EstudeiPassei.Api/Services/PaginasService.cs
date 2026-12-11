using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EstudeiPassei.Api.Domain;
using EstudeiPassei.Api.Domain.Entities;
using EstudeiPassei.Api.DTOs;
using EstudeiPassei.Api.Repositories;

namespace EstudeiPassei.Api.Services;

public class PaginasService : IPaginasService
{
    private readonly IPaginasRepository _paginasRepository;
    private readonly IEspacosTrabalhoRepository _espacosRepository;

    public PaginasService(
        IPaginasRepository paginasRepository,
        IEspacosTrabalhoRepository espacosRepository)
    {
        _paginasRepository = paginasRepository;
        _espacosRepository = espacosRepository;
    }

    private async Task<Resultado<Pagina>> ObterPaginaAutorizadaAsync(Guid id, Guid usuarioId)
    {
        var pagina = await _paginasRepository.ObterPorIdComEspacoAsync(id);

        if (pagina == null)
            return Resultado<Pagina>.Falha("Página não encontrada.", 404);

        if (pagina.EspacoTrabalho.ProprietarioId != usuarioId)
            return Resultado<Pagina>.Falha("Acesso negado.", 403);

        return Resultado<Pagina>.Ok(pagina);
    }

    public async Task<Resultado<IEnumerable<Pagina>>> ListarPorEspacoAsync(Guid espacoId, Guid usuarioId)
    {
        if (!await _espacosRepository.PertenceAoUsuarioAsync(espacoId, usuarioId))
            return Resultado<IEnumerable<Pagina>>.Falha("Você não tem acesso a este espaço de trabalho.", 403);

        var paginas = await _paginasRepository.ListarPorEspacoAsync(espacoId);
        return Resultado<IEnumerable<Pagina>>.Ok(paginas);
    }

    public Task<Resultado<Pagina>> ObterPorIdAsync(Guid id, Guid usuarioId) =>
        ObterPaginaAutorizadaAsync(id, usuarioId);

    public async Task<Resultado<Pagina>> CriarAsync(CriarPaginaDto dto, Guid usuarioId)
    {
        if (!await _espacosRepository.PertenceAoUsuarioAsync(dto.EspacoTrabalhoId, usuarioId))
            return Resultado<Pagina>.Falha("Acesso negado.", 403);

        var pagina = new Pagina
        {
            Titulo = dto.Titulo,
            Conteudo = dto.Conteudo,
            EspacoTrabalhoId = dto.EspacoTrabalhoId
        };

        await _paginasRepository.AdicionarAsync(pagina);
        await _paginasRepository.SalvarAlteracoesAsync();

        return Resultado<Pagina>.Ok(pagina);
    }

    public async Task<Resultado> AtualizarAsync(Guid id, AtualizarPaginaDto dto, Guid usuarioId)
    {
        var busca = await ObterPaginaAutorizadaAsync(id, usuarioId);
        if (!busca.Sucesso)
            return Resultado.Falha(busca.MensagemErro!, busca.CodigoStatus);

        busca.Dados!.Titulo = dto.Titulo;
        busca.Dados.Conteudo = dto.Conteudo;
        busca.Dados.DataAtualizacao = DateTime.UtcNow;

        await _paginasRepository.SalvarAlteracoesAsync();
        return Resultado.Ok();
    }

    public async Task<Resultado> ExcluirAsync(Guid id, Guid usuarioId)
    {
        var busca = await ObterPaginaAutorizadaAsync(id, usuarioId);
        if (!busca.Sucesso)
            return Resultado.Falha(busca.MensagemErro!, busca.CodigoStatus);

        _paginasRepository.Remover(busca.Dados!);
        await _paginasRepository.SalvarAlteracoesAsync();
        return Resultado.Ok();
    }
}
