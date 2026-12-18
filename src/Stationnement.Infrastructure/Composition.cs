using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Stationnement.Core.Entities;
using Stationnement.Core.Interfaces;
using Stationnement.Core.Services;
using Stationnement.Infrastructure.Paiement;
using Stationnement.Infrastructure.Repositories;
using Stationnement.SharedKernel.Interfaces;

namespace Stationnement.Infrastructure;

public static class Composition
{
    public static string CheminSqliteParDefaut()
    {
        var dossier = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Stationnement");
        Directory.CreateDirectory(dossier);
        return Path.Combine(dossier, "stationnement.db");
    }

    public static IServiceProvider Construire()
    {
        var services = new ServiceCollection();
        var sqlServer = Environment.GetEnvironmentVariable("STATIONNEMENT_SQLSERVER");
        services.AddDbContext<StationnementContext>(options =>
        {
            if (!string.IsNullOrWhiteSpace(sqlServer))
                options.UseSqlServer(sqlServer);
            else
                options.UseSqlite("Data Source=" + CheminSqliteParDefaut());
        }, ServiceLifetime.Singleton);

        services.AddSingleton(typeof(IRepository<>), typeof(EfRepository<>));
        services.AddSingleton(typeof(IAsyncRepository<>), typeof(EfRepository<>));
        services.AddSingleton<ISystemePaiement, SimulateurPaiement>();
        services.AddSingleton<IHorloge, HorlogeSysteme>();
        services.AddSingleton<IAccesStationnement, AccesStationnementService>();
        services.AddSingleton<IGestionStationnement, GestionStationnementService>();

        var fournisseur = services.BuildServiceProvider();
        Initialiseur.Preparer(fournisseur.GetRequiredService<StationnementContext>());
        return fournisseur;
    }
}
