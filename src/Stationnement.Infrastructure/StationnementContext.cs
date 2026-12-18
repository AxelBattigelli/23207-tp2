using Microsoft.EntityFrameworkCore;
using Stationnement.Core.Entities;

namespace Stationnement.Infrastructure;

public class StationnementContext : DbContext
{
    public StationnementContext(DbContextOptions<StationnementContext> options) : base(options)
    {
    }

    public DbSet<ParcStationnement> Parcs => Set<ParcStationnement>();
    public DbSet<Sejour> Sejours => Set<Sejour>();
    public DbSet<Abonnement> Abonnements => Set<Abonnement>();
    public DbSet<Gestionnaire> Gestionnaires => Set<Gestionnaire>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ParcStationnement>(e =>
        {
            e.ToTable("Parcs");
            e.Property(p => p.Numero).HasMaxLength(20).IsRequired();
            e.Property(p => p.Nom).HasMaxLength(120).IsRequired();
            e.Property(p => p.TarifHoraireSemaine).HasPrecision(8, 2);
            e.Property(p => p.TarifHoraireFinSemaine).HasPrecision(8, 2);
            e.Property(p => p.PlafondSemaine).HasPrecision(8, 2);
            e.Property(p => p.PlafondFinSemaine).HasPrecision(8, 2);
        });

        modelBuilder.Entity<Sejour>(e =>
        {
            e.ToTable("Sejours");
            e.Property(s => s.NumeroTicket).HasMaxLength(40);
            e.HasIndex(s => s.NumeroTicket).IsUnique();
            e.Property(s => s.TarifHoraireSemaine).HasPrecision(8, 2);
            e.Property(s => s.TarifHoraireFinSemaine).HasPrecision(8, 2);
            e.Property(s => s.PlafondSemaine).HasPrecision(8, 2);
            e.Property(s => s.PlafondFinSemaine).HasPrecision(8, 2);
            e.Property(s => s.MontantPaye).HasPrecision(8, 2);
            e.Property(s => s.ModePaiement).HasMaxLength(20);
            e.Property(s => s.NumeroRecu).HasMaxLength(40);
            e.Property(s => s.CarteMasquee).HasMaxLength(20);
        });

        modelBuilder.Entity<Abonnement>(e =>
        {
            e.ToTable("Abonnements");
            e.Property(a => a.NumeroCarte).HasMaxLength(20).IsRequired();
            e.HasIndex(a => a.NumeroCarte).IsUnique();
            e.Property(a => a.Titulaire).HasMaxLength(120).IsRequired();
        });

        modelBuilder.Entity<Gestionnaire>(e =>
        {
            e.ToTable("Gestionnaires");
            e.Property(g => g.Courriel).HasMaxLength(120).IsRequired();
            e.HasIndex(g => g.Courriel).IsUnique();
            e.Property(g => g.MotDePasse).HasMaxLength(80).IsRequired();
        });
    }
}
