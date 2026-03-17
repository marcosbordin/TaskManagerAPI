namespace TaskManagerAPI.Domain.Entities;

public class Projeto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public ICollection<Tarefa> Tarefas { get; set; } = new List<Tarefa>();
}
