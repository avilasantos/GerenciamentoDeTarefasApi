using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using GerenciamentoDeTarefasApi.Models;

namespace GerenciamentoDeTarefasApi.Data.Map
{
  public class TarefaMap : IEntityTypeConfiguration<Tarefa>
  {
    public void Configure(EntityTypeBuilder<Tarefa> builder)
    {
      builder.ToTable("Tarefa");

      builder.Property(t => t.Id)
             .HasColumnName("Id");

      builder.Property(t => t.Titulo)
             .HasColumnName("Titulo")
             .HasColumnType("varchar")
             .HasMaxLength(200)
             .IsRequired()
             .IsUnicode(true);

      builder.Property(t => t.Descricao)
             .HasColumnName("Descricao")
             .HasColumnType("varchar")
             .HasMaxLength(1000)
             .IsUnicode(true);

      builder.Property(t => t.StatusTarefa)
             .HasColumnName("StatusTarefa")
             .HasConversion<string>()
             .IsRequired();

      builder.Property(t => t.CriadaEm)
             .HasColumnName("CriadaEm")
             .HasColumnType("datetime2")
             .HasDefaultValueSql("GETUTCDATE()")
             .IsRequired();

      builder.Property(t => t.IniciadaEm)
             .HasColumnName("IniciadaEm")
             .HasColumnType("datetime2")
             .IsRequired(false);

      builder.Property(t => t.FinalizadaEm)
             .HasColumnName("FinalizadaEm")
             .HasColumnType("datetime2")
             .IsRequired(false);

      builder.HasOne(t => t.Usuario)
             .WithMany(u => u.Tarefas)
             .HasForeignKey(t => t.UsuarioId)
             .IsRequired()
             .OnDelete(DeleteBehavior.Cascade);
    }
  }
}
