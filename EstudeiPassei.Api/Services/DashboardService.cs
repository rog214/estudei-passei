using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EstudeiPassei.Api.Domain.Entities;
using EstudeiPassei.Api.DTOs;
using EstudeiPassei.Api.Repositories;

namespace EstudeiPassei.Api.Services;

public class DashboardService : IDashboardService
{
    private readonly IDashboardRepository _dashboardRepository;

    public DashboardService(IDashboardRepository dashboardRepository)
    {
        _dashboardRepository = dashboardRepository;
    }

    public async Task<List<DashboardEspacoDto>> ObterEspacosAsync(Guid usuarioId)
    {
        var espacos = await _dashboardRepository.ListarEspacosCompletosAsync(usuarioId);
        if (espacos.Count == 0)
            return new List<DashboardEspacoDto>();

        var espacoIds = espacos.Select(e => e.Id).ToList();
        var tarefas = await _dashboardRepository.ListarTarefasPorEspacosAsync(espacoIds);

        var tarefasPorEspaco = tarefas
            .GroupBy(t => t.EspacoTrabalhoId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var idBase = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var resultado = new List<DashboardEspacoDto>(espacos.Count);

        for (var i = 0; i < espacos.Count; i++)
        {
            var espaco = espacos[i];
            var paginaPrincipal = espaco.Paginas.OrderBy(p => p.DataCriacao).FirstOrDefault();
            var tarefasEspaco = tarefasPorEspaco.TryGetValue(espaco.Id, out var listaTarefas)
                ? listaTarefas
                : new List<Tarefa>();
            var cartoesEspaco = paginaPrincipal?.CartoesMemoria.ToList() ?? new List<CartaoMemoria>();

            resultado.Add(new DashboardEspacoDto
            {
                Id = idBase + i + 1,
                Nome = espaco.Nome,
                AbaAtiva = NormalizarAba(espaco.Descricao),
                Anotacoes = paginaPrincipal?.Conteudo ?? string.Empty,
                Tarefas = tarefasEspaco.Select((t, idx) => new DashboardTarefaDto
                {
                    Id = idBase + (i + 1) * 10000L + idx + 1,
                    Titulo = t.Titulo,
                    Concluida = t.Concluida,
                    Anotacoes = string.IsNullOrEmpty(t.Descricao) ? null : t.Descricao
                }).ToList(),
                Flashcards = cartoesEspaco.Select((c, idx) => new DashboardFlashcardDto
                {
                    Id = idBase + (i + 1) * 100000L + idx + 1,
                    Frente = c.Frente,
                    Verso = c.Verso,
                    Pontuacao = c.Repeticoes,
                    ProximaRevisao = new DateTimeOffset(DateTime.SpecifyKind(c.ProximaRevisao, DateTimeKind.Utc))
                        .ToUnixTimeMilliseconds()
                }).ToList()
            });
        }

        return resultado;
    }

    public async Task<int> SalvarEspacosAsync(Guid usuarioId, List<DashboardEspacoDto>? espacosDto)
    {
        var lista = espacosDto ?? new List<DashboardEspacoDto>();
        var novosEspacos = new List<EspacoTrabalho>();
        var novasTarefas = new List<Tarefa>();
        var agora = DateTime.UtcNow;

        for (var i = 0; i < lista.Count; i++)
        {
            var dto = lista[i];
            var nome = (dto.Nome ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(nome)) continue;

            var espaco = new EspacoTrabalho
            {
                Id = Guid.NewGuid(),
                Nome = nome,
                Descricao = NormalizarAba(dto.AbaAtiva),
                ProprietarioId = usuarioId,
                DataCriacao = agora.AddMilliseconds(i)
            };

            var pagina = new Pagina
            {
                Id = Guid.NewGuid(),
                Titulo = "Principal",
                Conteudo = dto.Anotacoes ?? string.Empty,
                EspacoTrabalhoId = espaco.Id,
                DataCriacao = agora.AddMilliseconds(i),
                DataAtualizacao = agora
            };

            if (dto.Flashcards != null)
            {
                foreach (var fc in dto.Flashcards)
                {
                    if (string.IsNullOrWhiteSpace(fc.Frente) && string.IsNullOrWhiteSpace(fc.Verso))
                        continue;

                    pagina.CartoesMemoria.Add(new CartaoMemoria
                    {
                        Id = Guid.NewGuid(),
                        Frente = fc.Frente ?? string.Empty,
                        Verso = fc.Verso ?? string.Empty,
                        Repeticoes = Math.Max(0, fc.Pontuacao),
                        ProximaRevisao = ConverterTimestampUtc(fc.ProximaRevisao, agora),
                        PaginaId = pagina.Id
                    });
                }
            }

            espaco.Paginas.Add(pagina);
            novosEspacos.Add(espaco);

            if (dto.Tarefas != null)
            {
                for (var tIdx = 0; tIdx < dto.Tarefas.Count; tIdx++)
                {
                    var tarefa = dto.Tarefas[tIdx];
                    if (string.IsNullOrWhiteSpace(tarefa.Titulo)) continue;

                    novasTarefas.Add(new Tarefa
                    {
                        Id = Guid.NewGuid(),
                        Titulo = tarefa.Titulo.Trim(),
                        Descricao = tarefa.Anotacoes ?? string.Empty,
                        Concluida = tarefa.Concluida,
                        EspacoTrabalhoId = espaco.Id,
                        PaginaId = pagina.Id,
                        DataCriacao = agora.AddMilliseconds(i * 1000 + tIdx)
                    });
                }
            }
        }

        await _dashboardRepository.SubstituirEspacosUsuarioAsync(usuarioId, novosEspacos, novasTarefas);
        return novosEspacos.Count;
    }

    private static string NormalizarAba(string? aba) =>
        aba is "tarefas" or "anotacoes" or "flashcards" ? aba : "tarefas";

    private static DateTime ConverterTimestampUtc(long timestampMs, DateTime padrao)
    {
        if (timestampMs <= 0) return padrao;
        try
        {
            return DateTimeOffset.FromUnixTimeMilliseconds(timestampMs).UtcDateTime;
        }
        catch
        {
            return padrao;
        }
    }
}
