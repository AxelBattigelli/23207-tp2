using Stationnement.Core.Modeles;
using Stationnement.Prototype.Navigation;
using Stationnement.Prototype.Ui;

namespace Stationnement.Prototype.Ecrans;

public sealed class EcranBorneEntree : EcranPrototype
{
    public override string Titre => "Borne d'entrée";
    public override string Fil => "Accueil  /  Entrée";
    public override string Contexte => "Borne " + Demo.BorneEntree;
    public override string Indice => "Cas « Entrer ». Le ticket et la carte sont refusés lorsque 100 véhicules sont présents.";

    public EcranBorneEntree()
    {
        var etat = ApplicationServices.Acces.Etat();
        var ticket = UiKit.Bouton("Prendre un ticket", "primary", () =>
        {
            var resultat = ApplicationServices.Acces.EntrerAvecTicket();
            if (!resultat.Ok || resultat.Valeur == null)
            {
                Navigateur.Courant.Aller(Messages.Refus("Entrée refusée", "Accueil  /  Entrée", "Borne " + Demo.BorneEntree, resultat.Message, true));
                return;
            }
            Navigateur.Courant.Aller(new EcranTicketEmis(resultat.Valeur));
        });
        var carte = UiKit.Bouton("Présenter une carte d'abonnement", "secondary", () => Navigateur.Courant.Aller(new EcranLectureCarteEntree()));
        ticket.IsEnabled = !etat.Complet;
        carte.IsEnabled = !etat.Complet;

        var contenu = new List<Control>
        {
            UiKit.Titre("Entrer dans le stationnement"),
            UiKit.Lead($"Borne {Demo.BorneEntree}, barrière {Demo.BarriereEntree}. {etat.Presents} véhicules présents, {etat.Libres} places libres sur {etat.Capacite}.")
        };
        contenu.Add(etat.Complet
            ? UiKit.Bandeau("Stationnement complet. Le bouton ticket et le lecteur de carte sont inactifs. La barrière reste baissée.", "erreur")
            : UiKit.Bandeau("Des places sont libres. Choisissez un ticket ou une carte d'abonnement.", "succes"));
        contenu.Add(UiKit.Actions(ticket, carte));
        Content = UiKit.Page(760, contenu.ToArray());
    }
}

public sealed class EcranTicketEmis : EcranPrototype
{
    public override string Titre => "Ticket émis";
    public override string Fil => "Accueil  /  Entrée  /  Ticket";
    public override string Contexte => "Borne " + Demo.BorneEntree;
    public override string Indice => "Le numéro est unique et porte la date d'entrée. L'occupation change au passage.";

    public EcranTicketEmis(TicketEmis ticket)
    {
        Content = UiKit.Page(760,
            UiKit.Titre("Ticket imprimé"),
            UiKit.Lead("La barrière est levée. Le compteur n'augmente qu'au passage du véhicule."),
            UiKit.Ticket("TICKET D'ENTRÉE",
                ("Numéro", ticket.Numero),
                ("Entrée", Affichage.Quand(ticket.Entree)),
                ("Stationnement", ticket.NomParc),
                ("Borne", Demo.BorneEntree)),
            UiKit.Bandeau($"Barrière {Demo.BarriereEntree} levée. Avancez.", "succes"),
            UiKit.Actions(UiKit.Bouton("Le véhicule passe", "primary", () =>
            {
                var passage = ApplicationServices.Acces.ConfirmerPassage(ticket.SejourId, "entrée");
                Navigateur.Courant.Aller(new EcranPassage("entrée", Demo.BarriereEntree, passage.Valeur));
            })));
    }
}

public sealed class EcranLectureCarteEntree : EcranPrototype
{
    public override string Titre => "Carte d'abonnement";
    public override string Fil => "Accueil  /  Entrée  /  Carte";
    public override string Contexte => "Borne " + Demo.BorneEntree;
    public override string Indice => "Carte de démonstration A-3391. La carte A-0002 est expirée.";

    public EcranLectureCarteEntree()
    {
        var numero = UiKit.Zone("Numéro de carte", "A-3391");
        var erreur = UiKit.ErrorLine();
        Content = UiKit.Page(760,
            UiKit.Titre("Présentez la carte"),
            UiKit.Lead("Approchez la carte du lecteur de la borne d'entrée."),
            UiKit.Champ("Numéro de carte", numero),
            erreur,
            UiKit.Actions(UiKit.Bouton("Lire la carte", "primary", () =>
            {
                var resultat = ApplicationServices.Acces.EntrerAvecCarte(numero.Text ?? "");
                if (!resultat.Ok || resultat.Valeur == null)
                {
                    Navigateur.Courant.Aller(Messages.Refus("Carte refusée", "Accueil  /  Entrée  /  Carte refusée", "Borne " + Demo.BorneEntree, resultat.Message, true));
                    return;
                }
                Navigateur.Courant.Aller(new EcranAbonnementEntree(resultat.Valeur));
            })));
    }
}

public sealed class EcranAbonnementEntree : EcranPrototype
{
    public override string Titre => "Abonnement reconnu";
    public override string Fil => "Accueil  /  Entrée  /  Carte  /  Acceptée";
    public override string Contexte => "Borne " + Demo.BorneEntree;
    public override string Indice => "La carte est valide. Aucun ticket n'est émis.";

    public EcranAbonnementEntree(EntreeAbonnement entree)
    {
        Content = UiKit.Page(760,
            UiKit.Titre("Entrée avec abonnement"),
            UiKit.Ticket("CARTE D'ABONNEMENT",
                ("Numéro", entree.NumeroCarte),
                ("Titulaire", entree.Titulaire),
                ("Adresse", entree.Adresse),
                ("Cellulaire", entree.Cellulaire),
                ("Valide jusqu'au", entree.Expiration.ToString("d MMMM yyyy")),
                ("Entrée", Affichage.Quand(entree.Entree))),
            UiKit.Bandeau($"Barrière {Demo.BarriereEntree} levée. Avancez.", "succes"),
            UiKit.Actions(UiKit.Bouton("Le véhicule passe", "primary", () =>
            {
                var passage = ApplicationServices.Acces.ConfirmerPassage(entree.SejourId, "entrée");
                Navigateur.Courant.Aller(new EcranPassage("entrée", Demo.BarriereEntree, passage.Valeur));
            })));
    }
}

public sealed class EcranPassage : EcranPrototype
{
    readonly string _sens;

    public override string Titre => "Passage du véhicule";
    public override string Fil => "Accueil  /  Passage";
    public override string Contexte => _sens == "entrée" ? "Borne " + Demo.BorneEntree : "Borne " + Demo.BorneSortie;
    public override string Indice => "La barrière se baisse après le passage. L'occupation est mise à jour une seule fois.";

    public EcranPassage(string sens, string barriere, PassageConfirme? passage)
    {
        _sens = sens;
        var retour = sens == "entrée"
            ? UiKit.Bouton("Nouvelle entrée", "secondary", () => Navigateur.Courant.AllerVers(new EcranAccueil(), new EcranBorneEntree()))
            : UiKit.Bouton("Nouvelle sortie", "secondary", () => Navigateur.Courant.AllerVers(new EcranAccueil(), new EcranBorneSortie()));
        var compteur = passage == null ? "—" : $"{passage.Presents} / {passage.Capacite}";

        Content = UiKit.Page(760,
            UiKit.Titre(sens == "entrée" ? "Véhicule entré" : "Véhicule sorti"),
            UiKit.Bandeau($"Passage enregistré. Barrière {barriere} baissée.", "succes"),
            UiKit.Fiche(
                ("Stationnement", ApplicationServices.Acces.Etat().Nom),
                ("Véhicules présents", compteur),
                ("Places libres", passage == null ? "—" : (passage.Capacite - passage.Presents).ToString()),
                ("Barrière", "Baissée")),
            UiKit.Actions(
                UiKit.Bouton("Terminer", "primary", () => Navigateur.Courant.Accueil()),
                retour));
    }
}
