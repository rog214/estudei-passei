namespace EstudeiPassei.Api.Data;

using EstudeiPassei.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Usuario> Usuarios { get; set; } = null!;
    public DbSet<EspacoTrabalho> EspacosTrabalho { get; set; } = null!;
    public DbSet<Pagina> Paginas { get; set; } = null!;
    public DbSet<Tarefa> Tarefas { get; set; } = null!;
    public DbSet<SessaoTempo> SessoesTempo { get; set; } = null!;
    public DbSet<CartaoMemoria> CartoesMemoria { get; set; } = null!;
    public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<EspacoTrabalho>()
            .HasOne(w => w.Proprietario)
            .WithMany(u => u.EspacosTrabalho)
            .HasForeignKey(w => w.ProprietarioId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Pagina>()
            .HasOne(p => p.EspacoTrabalho)
            .WithMany(w => w.Paginas)
            .HasForeignKey(p => p.EspacoTrabalhoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Tarefa>()
            .HasOne(t => t.EspacoTrabalho)
            .WithMany()
            .HasForeignKey(t => t.EspacoTrabalhoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Tarefa>()
            .HasOne(t => t.Pagina)
            .WithMany(p => p.Tarefas)
            .HasForeignKey(t => t.PaginaId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<SessaoTempo>()
            .HasOne(ts => ts.Tarefa)
            .WithMany(t => t.SessoesTempo)
            .HasForeignKey(ts => ts.TarefaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<CartaoMemoria>()
            .HasOne(f => f.Pagina)
            .WithMany(p => p.CartoesMemoria)
            .HasForeignKey(f => f.PaginaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<RefreshToken>()
            .HasOne(rt => rt.Usuario)
            .WithMany()
            .HasForeignKey(rt => rt.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<RefreshToken>()
            .HasIndex(rt => rt.TokenHash)
            .IsUnique();
    }
}
