using Microsoft.EntityFrameworkCore;
using ProjetoGS.ApiService.Models;

namespace ProjetoGS.ApiService.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<CategoriaImpacto> CategoriasImpacto => Set<CategoriaImpacto>();
    public DbSet<Tecnologia> Tecnologias => Set<Tecnologia>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Usuario>(e =>
        {
            e.ToTable("Usuarios");
            e.Property(u => u.Nome).HasMaxLength(100).IsRequired();
            e.Property(u => u.Email).HasMaxLength(150).IsRequired();
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.SenhaHash).HasMaxLength(255).IsRequired();
            e.Property(u => u.Perfil).HasMaxLength(50).IsRequired();
            e.Property(u => u.CriadoEm).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        mb.Entity<CategoriaImpacto>(e =>
        {
            e.ToTable("CategoriasImpacto");
            e.Property(c => c.Nome).HasMaxLength(100).IsRequired();
            e.Property(c => c.Descricao).HasMaxLength(255);
            e.Property(c => c.Icone).HasMaxLength(50);
        });

        mb.Entity<Tecnologia>(e =>
        {
            e.ToTable("Tecnologias");
            e.Property(t => t.Nome).HasMaxLength(150).IsRequired();
            e.Property(t => t.Descricao).HasColumnType("text").IsRequired();
            e.Property(t => t.MissaoEspacialRelacionada).HasMaxLength(150);
            e.Property(t => t.ImagemUrl).HasMaxLength(255);
            e.Property(t => t.CriadoEm).HasDefaultValueSql("CURRENT_TIMESTAMP");

            e.HasOne(t => t.CategoriaImpacto)
             .WithMany(c => c.Tecnologias)
             .HasForeignKey(t => t.CategoriaImpactoId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(t => t.CriadoPorUsuario)
             .WithMany(u => u.Tecnologias)
             .HasForeignKey(t => t.CriadoPorUsuarioId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
