using Stationnement.Core.Modeles;

namespace Stationnement.Core.Interfaces;

public interface IGestionStationnement
{
    Resultat<SessionGestionnaire> Authentifier(string courriel, string motDePasse);
    EtatParc ConsulterEtat();
    Resultat<EtatParc> ModifierTarifs(decimal heureSemaine, decimal heureFinSemaine, decimal plafondSemaine, decimal plafondFinSemaine);
    EtatStatistique ConsulterStatistiques(PeriodeStatistique periode);
}
