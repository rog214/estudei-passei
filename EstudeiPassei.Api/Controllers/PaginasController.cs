using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EstudeiPassei.Api.Domain.Entities;
using EstudeiPassei.Api.DTOs;
using EstudeiPassei.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EstudeiPassei.Api.Controllers;

[Authorize]
[Route("api/[controller]")]
public class PaginasController : ApiControllerBase
{
    private readonly IPaginasService _paginasService;

    public PaginasController(IPaginasService paginasService)
    {
        _paginasService = paginasService;
    }

    [HttpGet("espaco/{espacoId}")]
    public async Task<ActionResult<IEnumerable<Pagina>>> ListarPorEspaco(Guid espacoId)
    {
        var usuarioId = ObterUsuarioId();
        if (usuarioId == null) return Unauthorized();

        var resultado = await _paginasService.ListarPorEspacoAsync(espacoId, usuarioId.Value);
        return resultado.Sucesso ? Ok(resultado.Dados) : ResponderFalha(resultado);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Pagina>> ObterPorId(Guid id)
    {
        var usuarioId = ObterUsuarioId();
        if (usuarioId == null) return Unauthorized();

        var resultado = await _paginasService.ObterPorIdAsync(id, usuarioId.Value);
        return resultado.Sucesso ? Ok(resultado.Dados) : ResponderFalha(resultado);
    }

    [HttpPost]
    public async Task<ActionResult<Pagina>> Criar(CriarPaginaDto dto)
    {
        var usuarioId = ObterUsuarioId();
        if (usuarioId == null) return Unauthorized();

        var resultado = await _paginasService.CriarAsync(dto, usuarioId.Value);
        if (!resultado.Sucesso)
            return ResponderFalha(resultado);

        return CreatedAtAction(nameof(ObterPorId), new { id = resultado.Dados!.Id }, resultado.Dados);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(Guid id, AtualizarPaginaDto dto)
    {
        var usuarioId = ObterUsuarioId();
        if (usuarioId == null) return Unauthorized();

        var resultado = await _paginasService.AtualizarAsync(id, dto, usuarioId.Value);
        return resultado.Sucesso ? NoContent() : ResponderFalha(resultado);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Excluir(Guid id)
    {
        var usuarioId = ObterUsuarioId();
        if (usuarioId == null) return Unauthorized();

        var resultado = await _paginasService.ExcluirAsync(id, usuarioId.Value);
        return resultado.Sucesso ? NoContent() : ResponderFalha(resultado);
    }
}
