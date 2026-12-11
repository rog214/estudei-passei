namespace EstudeiPassei.Api.Domain.Entities;

public class Pagina
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Titulo { get; set; } = string.Empty;
    public string Conteudo { get; set; } = string.Empty; 
    public Guid EspacoTrabalhoId { get; set; }
    public EspacoTrabalho EspacoTrabalho { get; set; } = null!;
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    public DateTime DataAtualizacao { get; set; } = DateTime.UtcNow;

    public ICollection<Tarefa> Tarefas { get; set; } = new List<Tarefa>();
    public ICollection<CartaoMemoria> CartoesMemoria { get; set; } = new List<CartaoMemoria>();
}
