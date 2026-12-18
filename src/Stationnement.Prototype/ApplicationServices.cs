using Microsoft.Extensions.DependencyInjection;
using Stationnement.Core.Interfaces;
using Stationnement.Core.Modeles;
using Stationnement.Infrastructure;

namespace Stationnement.Prototype;

public static class ApplicationServices
{
    public static IAccesStationnement Acces { get; private set; } = null!;
    public static IGestionStationnement Gestion { get; private set; } = null!;
    public static SessionGestionnaire? Session { get; set; }

    public static void Installer()
    {
        var fournisseur = Composition.Construire();
        Acces = fournisseur.GetRequiredService<IAccesStationnement>();
        Gestion = fournisseur.GetRequiredService<IGestionStationnement>();
    }
}
