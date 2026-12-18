using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Stationnement.Core.Entities;
using Stationnement.Infrastructure;
using Stationnement.Infrastructure.Repositories;

namespace Stationnement.Tests;

public class PersistanceTests
{
    [Fact]
    public void UnSejourSurvitAuNouveauContexte()
    {
        var chemin = Path.Combine(Path.GetTempPath(), "stationnement-test-" + Guid.NewGuid().ToString("N") + ".db");
        try
        {
            var options = new DbContextOptionsBuilder<StationnementContext>()
                .UseSqlite("Data Source=" + chemin + ";Pooling=False")
                .Options;
            int id;
            using (var contexte = new StationnementContext(options))
            {
                Initialiseur.Preparer(contexte);
                var sejours = new EfRepository<Sejour>(contexte);
                var parc = new EfRepository<ParcStationnement>(contexte).ListAll().Single();
                id = sejours.Add(Sejour.NouveauTicket(parc, new DateTime(2026, 12, 7, 10, 0, 0), "T-TEST-1")).Id;
            }

            using var relu = new StationnementContext(options);
            var retrouve = new EfRepository<Sejour>(relu).GetById(id);
            Assert.NotNull(retrouve);
            Assert.Equal("T-TEST-1", retrouve!.NumeroTicket);
            Assert.Equal(5m, retrouve.TarifHoraireSemaine);
            Assert.Equal(100, new EfRepository<ParcStationnement>(relu).ListAll().Single().Capacite);
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            if (File.Exists(chemin))
                File.Delete(chemin);
        }
    }
}
