namespace GerenciamentoDeTarefasApi.Models
{
  public class Usuario
  {
    public int Id { get; set; }
    public string? Token { get; set; }
    public required string Nome { get; set; } = string.Empty;
    public required string Email { get; set; } = string.Empty;
    public required string Senha { get; set; } = string.Empty;
    public byte[] Salt { get; set; } = Array.Empty<byte>();


    public DateTime DataCadastro { get; set; }
    public DateTime? DataAtualizado { get; set; }

    public List<Tarefa> Tarefas { get; set; } = new List<Tarefa>();
  }
}
