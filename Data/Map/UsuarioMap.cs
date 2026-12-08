using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using GerenciamentoDeTarefasApi.Models;

namespace GerenciamentoDeTarefasApi.Data.Map
{
  public class UsuarioMap : IEntityTypeConfiguration<Usuario>
  {
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
      builder.ToTable("Usuario");

      builder.Ignore(u => u.Token);

      builder.Property(u => u.Id)
             .HasColumnName("Id");

      builder.Property(u => u.Nome)
             .HasColumnName("Nome")
             .HasColumnType("varchar")
             .HasMaxLength(100)
             .IsRequired()
             .IsUnicode(true);

      builder.Property(u => u.Email)
             .HasColumnName("Email")
             .HasColumnType("varchar")
             .HasMaxLength(150)
             .IsRequired()
             .IsUnicode(false);

      builder.HasIndex(u => u.Email)
             .IsUnique();

      builder.Property(u => u.Senha)
             .HasColumnName("Senha")
             .HasColumnType("varchar")
             .HasMaxLength(255)
             .IsRequired();

      builder.Property(u => u.Salt)
             .HasColumnName("Salt")
             .HasColumnType("varbinary")
             .HasMaxLength(16)
             .IsRequired(false);

      builder.Property(u => u.DataCadastro)
             .HasColumnName("DataCadastro")
             .HasColumnType("datetime2")
             .IsRequired();

      builder.Property(u => u.DataAtualizado)
             .HasColumnName("DataAtualizado")
             .HasColumnType("datetime2")
             .IsRequired(false);

      builder.HasMany(u => u.Tarefas)
             .WithOne(t => t.Usuario)
             .HasForeignKey(t => t.UsuarioId)
             .IsRequired()
             .OnDelete(DeleteBehavior.Cascade);
    }
  }
}
