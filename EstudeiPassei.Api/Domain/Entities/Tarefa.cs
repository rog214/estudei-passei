namespace EstudeiPassei.Api.Domain.Entities;

public class Tarefa
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public bool Concluida { get; set; } = false;
    
    public Guid? PaginaId { get; set; }
    public Pagina? Pagina { get; set; }

    public Guid EspacoTrabalhoId { get; set; }
    public EspacoTrabalho EspacoTrabalho { get; set; } = null!;

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public ICollection<SessaoTempo> SessoesTempo { get; set; } = new List<SessaoTempo>();
}
