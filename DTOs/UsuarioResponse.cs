
namespace GerenciamentoDeTarefasApi.DTOs
{
  public class UsuarioResponse
  {
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime DataCadastro { get; set; }
    public DateTime? DataAtualizado { get; set; }
  }
}
