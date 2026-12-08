using GerenciamentoDeTarefasApi.DTOs;
using GerenciamentoDeTarefasApi.Helpers;
using GerenciamentoDeTarefasApi.Models;
using Microsoft.EntityFrameworkCore;
using DB = GerenciamentoDeTarefasApi.Data.Context;

namespace GerenciamentoDeTarefasApi.Services.UsuarioService
{
  public class UsuarioService : IUsuarioInterface
  {
    private readonly DB _context;
    private readonly IConfiguration _configuration;

    public UsuarioService(DB context, IConfiguration configuration)
    {
      _context = context;
      _configuration = configuration;
    }


    public async Task<ServiceResponse<List<UsuarioResponse>>> CriarUsuario(Usuario novoUsuario)
    {
      ServiceResponse<List<UsuarioResponse>> serviceResponse =
          new ServiceResponse<List<UsuarioResponse>>();

      try
      {
        if (novoUsuario == null)
        {
          serviceResponse.Dados = null;
          serviceResponse.Mensagem = "Informar Dados!";
          serviceResponse.Sucesso = false;

          return serviceResponse;
        }

        byte[] salt;
        novoUsuario.Senha = SenhaHelper.GerarHash(novoUsuario.Senha, out salt);
        novoUsuario.Salt = salt;
        novoUsuario.DataCadastro = DateTime.Now;

        _context.Add(novoUsuario);
        await _context.SaveChangesAsync();

        var usuarios = await _context.Usuarios.ToListAsync();

        serviceResponse.Dados = usuarios
            .Select(ConverterParaResponse)
            .ToList();

        serviceResponse.Mensagem =
            $"Novo Usuário adicionado a tabela de usuário com Id: {novoUsuario.Id}";
      }
      catch (Exception ex)
      {
        serviceResponse.Mensagem = ex.Message;
        serviceResponse.Sucesso = false;
      }

      return serviceResponse;
    }



    public async Task<ServiceResponse<List<UsuarioResponse>>> DeletarUsuario(int id)
    {
      ServiceResponse<List<UsuarioResponse>> serviceResponse =
          new ServiceResponse<List<UsuarioResponse>>();

      try
      {
        Usuario usuario = await _context.Usuarios
            .FirstOrDefaultAsync(x => x.Id == id);

        if (usuario == null)
        {
          serviceResponse.Dados = null;
          serviceResponse.Mensagem =
              $"Nenhum usuario encontrado na tabela usuarios com Id: {id}";
          serviceResponse.Sucesso = false;

          return serviceResponse;
        }

        _context.Remove(usuario);
        await _context.SaveChangesAsync();

        var usuarios = await _context.Usuarios.ToListAsync();

        serviceResponse.Dados = usuarios
            .Select(ConverterParaResponse)
            .ToList();

        serviceResponse.Mensagem = $"Deletado usuario com Id: {id}";
      }
      catch (Exception ex)
      {
        serviceResponse.Mensagem = ex.Message;
        serviceResponse.Sucesso = false;
      }

      return serviceResponse;
    }



    public async Task<ServiceResponse<List<UsuarioResponse>>> EditarUsuario(Usuario usuarioEditado)
    {
      ServiceResponse<List<UsuarioResponse>> serviceResponse =
          new ServiceResponse<List<UsuarioResponse>>();

      try
      {
        Usuario usuario = await _context.Usuarios
            .FirstOrDefaultAsync(x => x.Id == usuarioEditado.Id);

        if (usuario == null)
        {
          serviceResponse.Dados = null;
          serviceResponse.Mensagem =
              $"Nenhum usuario encontrado na tabela usuarios com Id: {usuarioEditado.Id}";
          serviceResponse.Sucesso = false;

          return serviceResponse;
        }

        usuario.Nome = usuarioEditado.Nome;
        usuario.Email = usuarioEditado.Email;
        usuario.DataAtualizado = DateTime.Now;

        await _context.SaveChangesAsync();

        var usuarios = await _context.Usuarios.ToListAsync();

        serviceResponse.Dados = usuarios
            .Select(ConverterParaResponse)
            .ToList();

        serviceResponse.Mensagem = "Usuario atualizado com sucesso!";
      }
      catch (Exception ex)
      {
        serviceResponse.Mensagem = ex.Message;
        serviceResponse.Sucesso = false;
      }

      return serviceResponse;
    }



    public async Task<ServiceResponse<UsuarioResponse>> ObterUsuarioPorId(int id)
    {
      ServiceResponse<UsuarioResponse> serviceResponse =
          new ServiceResponse<UsuarioResponse>();

      try
      {
        Usuario usuario = await _context.Usuarios
            .FirstOrDefaultAsync(x => x.Id == id);

        if (usuario == null)
        {
          serviceResponse.Dados = null;
          serviceResponse.Mensagem =
              $"Nenhum usuario encontrado na tabela usuarios com Id: {id}";
          serviceResponse.Sucesso = false;
        }
        else
        {
          serviceResponse.Dados = ConverterParaResponse(usuario);
          serviceResponse.Mensagem = "Usuario encontrado!";
        }
      }
      catch (Exception ex)
      {
        serviceResponse.Mensagem = ex.Message;
        serviceResponse.Sucesso = false;
      }

      return serviceResponse;
    }



    public async Task<ServiceResponse<List<UsuarioResponse>>> ObterUsuarios()
    {
      ServiceResponse<List<UsuarioResponse>> serviceResponse =
          new ServiceResponse<List<UsuarioResponse>>();

      try
      {
        var usuarios = await _context.Usuarios
            .Include(x => x.Tarefas)
            .ToListAsync();

        serviceResponse.Dados = usuarios
            .Select(ConverterParaResponse)
            .ToList();

        serviceResponse.Mensagem =
            $"Registros encontrados: {serviceResponse.Dados.Count}";
      }
      catch (Exception ex)
      {
        serviceResponse.Mensagem = ex.Message;
        serviceResponse.Sucesso = false;
      }

      return serviceResponse;
    }


    public async Task<ServiceResponse<string>> Login(Login usuarioLogin)
    {
      ServiceResponse<string> serviceResponse = new ServiceResponse<string>();

      try
      {
        var usuario = await _context.Usuarios.FirstOrDefaultAsync(x => x.Email == usuarioLogin.Email);

        if (usuario == null)
        {
          serviceResponse.Dados = null;
          serviceResponse.Mensagem = $"Nenhum usuário encontrado.";
          serviceResponse.Sucesso = false;

          return serviceResponse;
        }

        bool Senhavalida = SenhaHelper.Verificar(usuarioLogin.Senha, usuario.Senha, usuario.Salt);
        if (!Senhavalida)
        {
          serviceResponse.Sucesso = false;
          serviceResponse.Mensagem = "Email ou senha inválidos";

          return serviceResponse;
        }

        string token = TokenService.GerarToken(usuario, _configuration);

        serviceResponse.Dados = token;
        serviceResponse.Mensagem = "Login realizado com sucesso.";

      }
      catch (Exception ex)
      {
        serviceResponse.Mensagem = ex.Message;
        serviceResponse.Sucesso = false;
      }

      return serviceResponse; 
    }

    #region Private Methods

    private UsuarioResponse ConverterParaResponse(Usuario usuario)
    {
      return new UsuarioResponse
      {
        Id = usuario.Id,
        Nome = usuario.Nome,
        Email = usuario.Email,
        DataCadastro = usuario.DataCadastro,
        DataAtualizado = usuario.DataAtualizado
      };
    }
    #endregion
  }
}
