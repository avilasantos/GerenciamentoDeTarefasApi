namespace GerenciamentoDeTarefasApi.Models
{
  public class Tarefa
  {
    public int Id { get; set; }
    public required string Titulo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public StatusTarefa StatusTarefa { get; set; } = StatusTarefa.Aguardando;
    public DateTime CriadaEm { get; set; } = DateTime.Now;
    public DateTime? IniciadaEm { get; set; }
    public DateTime? FinalizadaEm { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }


  }
}