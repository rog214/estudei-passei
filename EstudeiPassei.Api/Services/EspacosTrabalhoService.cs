using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EstudeiPassei.Api.Domain;
using EstudeiPassei.Api.Domain.Entities;
using EstudeiPassei.Api.DTOs;
using EstudeiPassei.Api.Repositories;

namespace EstudeiPassei.Api.Services;

public class EspacosTrabalhoService : IEspacosTrabalhoService
{
    private readonly IEspacosTrabalhoRepository _espacosRepository;

    public EspacosTrabalhoService(IEspacosTrabalhoRepository espacosRepository)
    {
        _espacosRepository = espacosRepository;
    }

    public async Task<Resultado<IEnumerable<EspacoTrabalho>>> ListarAsync(Guid usuarioId)
    {
        var espacos = await _espacosRepository.ListarPorUsuarioAsync(usuarioId);
        return Resultado<IEnumerable<EspacoTrabalho>>.Ok(espacos);
    }

    public async Task<Resultado<EspacoTrabalho>> ObterPorIdAsync(Guid id, Guid usuarioId)
    {
        var espaco = await _espacosRepository.ObterPorIdAsync(id, usuarioId, incluirPaginas: true);
        if (espaco == null)
            return Resultado<EspacoTrabalho>.Falha("Espaço de trabalho não encontrado.", 404);

        return Resultado<EspacoTrabalho>.Ok(espaco);
    }

    public async Task<Resultado<EspacoTrabalho>> CriarAsync(CriarEspacoDto dto, Guid usuarioId)
    {
        var espaco = new EspacoTrabalho
        {
            Nome = dto.Nome.Trim(),
            Descricao = dto.Descricao?.Trim() ?? string.Empty,
            ProprietarioId = usuarioId
        };

        await _espacosRepository.AdicionarAsync(espaco);
        await _espacosRepository.SalvarAlteracoesAsync();

        return Resultado<EspacoTrabalho>.Ok(espaco);
    }

    public async Task<Resultado> ExcluirAsync(Guid id, Guid usuarioId)
    {
        var espaco = await _espacosRepository.ObterPorIdAsync(id, usuarioId);
        if (espaco == null)
            return Resultado.Falha("Espaço não encontrado.", 404);

        _espacosRepository.Remover(espaco);
        await _espacosRepository.SalvarAlteracoesAsync();

        return Resultado.Ok();
    }
}
