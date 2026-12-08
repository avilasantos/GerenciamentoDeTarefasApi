using GerenciamentoDeTarefasApi.Models;
using GerenciamentoDeTarefasApi.DTOs;

namespace GerenciamentoDeTarefasApi.Services.UsuarioService
{
  public interface IUsuarioInterface
  {
    Task<ServiceResponse<List<UsuarioResponse>>> CriarUsuario(Usuario novoUsuario);
    Task<ServiceResponse<List<UsuarioResponse>>> ObterUsuarios();
    Task<ServiceResponse<UsuarioResponse>> ObterUsuarioPorId(int id);
    Task<ServiceResponse<List<UsuarioResponse>>> EditarUsuario(Usuario usuario);
    Task<ServiceResponse<List<UsuarioResponse>>> DeletarUsuario(int id);
    Task<ServiceResponse<string>> Login(Login login);
  }
}