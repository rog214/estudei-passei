using System;

namespace EstudeiPassei.Api.DTOs;

public class CriarPaginaDto
{
    public string Titulo { get; set; } = string.Empty;
    public string Conteudo { get; set; } = string.Empty;
    public Guid EspacoTrabalhoId { get; set; }
}
