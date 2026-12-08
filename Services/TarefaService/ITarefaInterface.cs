using GerenciamentoDeTarefasApi.Models;

namespace GerenciamentoDeTarefasApi.Services.TarefaService
{
  public interface ITarefaInterface
  {
    Task<ServiceResponse<List<Tarefa>>> CriarTarefa(Tarefa novaTarefa);
    Task<ServiceResponse<List<Tarefa>>> ObterTarefas();
    Task<ServiceResponse<Tarefa>> ObterTarefaPorId(int id);
    Task<ServiceResponse<List<Tarefa>>> EditarTarefa(Tarefa tarefa);
    Task<ServiceResponse<List<Tarefa>>> DeletarTarefa(int id);
  }
}
