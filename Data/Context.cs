using GerenciamentoDeTarefasApi.Data;
using GerenciamentoDeTarefasApi.Data.Map;
using GerenciamentoDeTarefasApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GerenciamentoDeTarefasApi.Data
{
  public class Context : DbContext
  {
    public Context(DbContextOptions<Context> options) : base(options) { }

    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Tarefa> Tarefas { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      base.OnModelCreating(modelBuilder);

      modelBuilder.ApplyConfiguration(new UsuarioMap());
      modelBuilder.ApplyConfiguration(new TarefaMap());
    }
  }
}
