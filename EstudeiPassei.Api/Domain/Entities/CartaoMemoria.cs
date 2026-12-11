namespace EstudeiPassei.Api.Domain.Entities;

public class CartaoMemoria
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Frente { get; set; } = string.Empty;
    public string Verso { get; set; } = string.Empty;
    
    public DateTime ProximaRevisao { get; set; } = DateTime.UtcNow;
    public int FatorPausa { get; set; } = 250; 
    public int Repeticoes { get; set; } = 0;
    public int Intervalo { get; set; } = 0;

    public Guid PaginaId { get; set; }
    public Pagina Pagina { get; set; } = null!;
}
