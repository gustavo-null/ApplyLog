using Microsoft.EntityFrameworkCore;
using ApplyLog.API.Modelos;
namespace ApplyLog.API.Dados;

public class ApplyLogContexto: DbContext
{
    public ApplyLogContexto(DbContextOptions<ApplyLogContexto> opcoes)
        : base(opcoes)
    {
        
    }
    public DbSet<Empresa> Empresas {get; set; }
    public DbSet<Candidatura> Candidaturas {get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Candidatura>()
        .HasOne(c => c.Empresa)
        .WithMany(e => e.Candidaturas)
        .HasForeignKey(c => c.EmpresaId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}