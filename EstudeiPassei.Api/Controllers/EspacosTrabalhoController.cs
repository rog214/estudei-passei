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
public class EspacosTrabalhoController : ApiControllerBase
{
    private readonly IEspacosTrabalhoService _espacosService;

    public EspacosTrabalhoController(IEspacosTrabalhoService espacosService)
    {
        _espacosService = espacosService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EspacoTrabalho>>> Listar()
    {
        var usuarioId = ObterUsuarioId();
        if (usuarioId == null) return Unauthorized();

        var resultado = await _espacosService.ListarAsync(usuarioId.Value);
        return resultado.Sucesso ? Ok(resultado.Dados) : ResponderFalha(resultado);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EspacoTrabalho>> ObterPorId(Guid id)
    {
        var usuarioId = ObterUsuarioId();
        if (usuarioId == null) return Unauthorized();

        var resultado = await _espacosService.ObterPorIdAsync(id, usuarioId.Value);
        return resultado.Sucesso ? Ok(resultado.Dados) : ResponderFalha(resultado);
    }

    [HttpPost]
    public async Task<ActionResult<EspacoTrabalho>> Criar(CriarEspacoDto dto)
    {
        var usuarioId = ObterUsuarioId();
        if (usuarioId == null) return Unauthorized();

        var resultado = await _espacosService.CriarAsync(dto, usuarioId.Value);
        if (!resultado.Sucesso)
            return ResponderFalha(resultado);

        return CreatedAtAction(nameof(ObterPorId), new { id = resultado.Dados!.Id }, resultado.Dados);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Excluir(Guid id)
    {
        var usuarioId = ObterUsuarioId();
        if (usuarioId == null) return Unauthorized();

        var resultado = await _espacosService.ExcluirAsync(id, usuarioId.Value);
        return resultado.Sucesso ? NoContent() : ResponderFalha(resultado);
    }
}
