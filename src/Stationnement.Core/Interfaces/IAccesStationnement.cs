using Stationnement.Core.Modeles;

namespace Stationnement.Core.Interfaces;

public interface IAccesStationnement
{
    EtatParc Etat();
    Resultat<TicketEmis> EntrerAvecTicket();
    Resultat<EntreeAbonnement> EntrerAvecCarte(string numeroCarte);
    Resultat<PassageConfirme> ConfirmerPassage(int sejourId, string sens);
    Resultat<MontantDu> LireTicket(string numeroTicket);
    Resultat<RecuPaiement> Payer(string numeroTicket, string numeroCarte, string mode);
    Resultat<SortieAbonnement> SortirAvecCarte(string numeroCarte);
}
