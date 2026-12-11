namespace EstudeiPassei.Api.Domain.Entities;

public class EspacoTrabalho
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public Guid ProprietarioId { get; set; }
    public Usuario Proprietario { get; set; } = null!;
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public ICollection<Pagina> Paginas { get; set; } = new List<Pagina>();
}
