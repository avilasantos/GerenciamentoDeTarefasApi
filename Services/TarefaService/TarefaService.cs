using GerenciamentoDeTarefasApi.Models;
using Microsoft.EntityFrameworkCore;
using DB = GerenciamentoDeTarefasApi.Data.Context;

namespace GerenciamentoDeTarefasApi.Services.TarefaService
{
  public class TarefaService : ITarefaInterface
  {
    private readonly DB _context;
    private readonly UsuarioService.UsuarioLogadoService _usuarioLogado;

    public TarefaService(DB context, UsuarioService.UsuarioLogadoService usuarioLogado)
    {
      _context = context;
      _usuarioLogado = usuarioLogado;
    }

    public async Task<ServiceResponse<List<Tarefa>>> CriarTarefa(Tarefa novaTarefa)
    {
      var response = new ServiceResponse<List<Tarefa>>();
      try
      {
        if (novaTarefa == null)
        {
          response.Dados = null;
          response.Mensagem = "Informar dados da tarefa!";
          response.Sucesso = false;
          return response;
        }

        int usuarioId = _usuarioLogado.ObterUsuarioId();
        novaTarefa.CriadaEm = DateTime.Now;
        novaTarefa.Usuario = null;
        novaTarefa.UsuarioId = usuarioId;

        _context.Tarefas.Add(novaTarefa);
        await _context.SaveChangesAsync();

        response.Dados = await _context.Tarefas
            .Where(t => t.UsuarioId == usuarioId)
            .ToListAsync();
        response.Mensagem = "Tarefa criada com sucesso!";
      }
      catch (Exception ex)
      {
        response.Mensagem = ex.Message;
        response.Sucesso = false;
      }
      return response;
    }

    public async Task<ServiceResponse<List<Tarefa>>> DeletarTarefa(int id)
    {
      var response = new ServiceResponse<List<Tarefa>>();
      try
      {
        int usuarioId = _usuarioLogado.ObterUsuarioId();
        Tarefa? tarefa = await _context.Tarefas
            .FirstOrDefaultAsync(t => t.Id == id && t.UsuarioId == usuarioId);

        if (tarefa == null)
        {
          response.Dados = null;
          response.Mensagem = $"Nenhuma tarefa encontrada com Id: {id}";
          response.Sucesso = false;
          return response;
        }

        _context.Tarefas.Remove(tarefa);
        await _context.SaveChangesAsync();

        response.Dados = await _context.Tarefas
            .Where(t => t.UsuarioId == usuarioId)
            .ToListAsync();
        response.Mensagem = $"Tarefa deletada com Id: {id}";
      }
      catch (Exception ex)
      {
        response.Mensagem = ex.Message;
        response.Sucesso = false;
      }
      return response;
    }

    public async Task<ServiceResponse<List<Tarefa>>> EditarTarefa(Tarefa tarefaEditada)
    {
      var response = new ServiceResponse<List<Tarefa>>();
      try
      {
        int usuarioId = _usuarioLogado.ObterUsuarioId();
        if (tarefaEditada == null)
        {
          response.Dados = null;
          response.Mensagem = "Informar dados da tarefa!";
          response.Sucesso = false;
          return response;
        }

        Tarefa? tarefa = await _context.Tarefas
            .FirstOrDefaultAsync(t => t.Id == tarefaEditada.Id && t.UsuarioId == usuarioId);

        if (tarefa == null)
        {
          response.Dados = null;
          response.Mensagem = $"Nenhuma tarefa encontrada com Id: {tarefaEditada.Id}";
          response.Sucesso = false;
          return response;
        }

        tarefa.Titulo = tarefaEditada.Titulo;
        tarefa.Descricao = tarefaEditada.Descricao;
        tarefa.StatusTarefa = tarefaEditada.StatusTarefa;
        tarefa.IniciadaEm = tarefaEditada.IniciadaEm;
        tarefa.FinalizadaEm = tarefaEditada.FinalizadaEm;

        await _context.SaveChangesAsync();
        response.Dados = await _context.Tarefas
            .Where(t => t.UsuarioId == usuarioId)
            .ToListAsync();
        response.Mensagem = "Tarefa editada com sucesso!";
      }
      catch (Exception ex)
      {
        response.Mensagem = ex.Message;
        response.Sucesso = false;
      }
      return response;
    }

    public async Task<ServiceResponse<Tarefa>> ObterTarefaPorId(int id)
    {
      var response = new ServiceResponse<Tarefa>();
      try
      {
        int usuarioId = _usuarioLogado.ObterUsuarioId();
        Tarefa? tarefa = await _context.Tarefas
            .FirstOrDefaultAsync(t => t.Id == id && t.UsuarioId == usuarioId);

        if (tarefa == null)
        {
          response.Dados = null;
          response.Mensagem = $"Nenhuma tarefa encontrada com Id: {id}";
          response.Sucesso = false;
        }
        else
        {
          response.Dados = tarefa;
          response.Mensagem = "Tarefa encontrada!";
        }
      }
      catch (Exception ex)
      {
        response.Mensagem = ex.Message;
        response.Sucesso = false;
      }
      return response;
    }

    public async Task<ServiceResponse<List<Tarefa>>> ObterTarefas()
    {
      var response = new ServiceResponse<List<Tarefa>>();
      try
      {
        int usuarioId = _usuarioLogado.ObterUsuarioId();
        response.Dados = await _context.Tarefas
            .Where(t => t.UsuarioId == usuarioId)
            .ToListAsync();
        response.Mensagem = $"Registros encontrados: {response.Dados.Count}";
      }
      catch (Exception ex)
      {
        response.Mensagem = ex.Message;
        response.Sucesso = false;
      }
      return response;
    }
  }
}
