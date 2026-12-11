using System.Collections.Generic;

namespace EstudeiPassei.Api.DTOs;

public class DashboardEspacoDto
{
    public long Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string AbaAtiva { get; set; } = "tarefas";
    public string Anotacoes { get; set; } = string.Empty;
    public List<DashboardTarefaDto> Tarefas { get; set; } = new();
    public List<DashboardFlashcardDto> Flashcards { get; set; } = new();
}

public class DashboardTarefaDto
{
    public long Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public bool Concluida { get; set; }
    public string? Anotacoes { get; set; }
}

public class DashboardFlashcardDto
{
    public long Id { get; set; }
    public string Frente { get; set; } = string.Empty;
    public string Verso { get; set; } = string.Empty;
    public int Pontuacao { get; set; }
    public long ProximaRevisao { get; set; }
}
