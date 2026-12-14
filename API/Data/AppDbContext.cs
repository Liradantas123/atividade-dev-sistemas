using ExoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Projeto> Projetos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Projeto>(entity =>
            {
                entity.ToTable("Projetos");

                entity.Property(p => p.Nome)
                    .HasColumnType("varchar(150)")
                    .IsRequired();

                entity.Property(p => p.Descricao)
                    .HasColumnType("varchar(500)");

                entity.Property(p => p.DataInicio)
                    .HasColumnType("date");

                entity.Property(p => p.DataFim)
                    .HasColumnType("date");

                entity.Property(p => p.Status)
                    .HasColumnType("varchar(30)")
                    .HasDefaultValue("Pendente")
                    .IsRequired();

                entity.HasOne<Usuario>()
                    .WithMany()
                    .HasForeignKey(p => p.UsuarioId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("Usuarios");

                entity.Property(u => u.Email)
                    .HasColumnType("varchar(150)")
                    .IsRequired();

                entity.HasIndex(u => u.Email)
                    .IsUnique();

                entity.Property(u => u.Senha)
                    .HasColumnType("varchar(150)")
                    .IsRequired();
            });
        }
    }
}