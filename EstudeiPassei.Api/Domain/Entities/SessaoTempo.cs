namespace EstudeiPassei.Api.Domain.Entities;

public class SessaoTempo
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime HoraInicio { get; set; } = DateTime.UtcNow;
    public DateTime? HoraFim { get; set; }
    public int DuracaoMinutos { get; set; } 

    public Guid TarefaId { get; set; }
    public Tarefa Tarefa { get; set; } = null!;
}
