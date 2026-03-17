namespace TaskManagerAPI.Domain.Entities;

public class Tarefa
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public bool Concluida { get; set; }
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    public int ProjetoId { get; set; }

    public Projeto Projeto { get; set; } = null!;
}
