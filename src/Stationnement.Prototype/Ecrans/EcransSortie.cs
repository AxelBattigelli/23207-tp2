using Stationnement.Core.Modeles;
using Stationnement.Prototype.Navigation;
using Stationnement.Prototype.Ui;

namespace Stationnement.Prototype.Ecrans;

public sealed class EcranBorneSortie : EcranPrototype
{
    public override string Titre => "Borne de sortie";
    public override string Fil => "Accueil  /  Sortie";
    public override string Contexte => "Borne " + Demo.BorneSortie;
    public override string Indice => "Cas « Sortir » : ticket à payer ou carte d'abonnement.";

    public EcranBorneSortie()
    {
        Content = UiKit.Page(760,
            UiKit.Titre("Sortir du stationnement"),
            UiKit.Lead($"Borne {Demo.BorneSortie}, barrière {Demo.BarriereSortie}. Insérez le ticket ou présentez la carte."),
            UiKit.Bandeau("La barrière est baissée tant que le titre d'accès n'est pas accepté.", "info"),
            UiKit.Actions(
                UiKit.Bouton("Insérer un ticket", "primary", () => Navigateur.Courant.Aller(new EcranTicketLu())),
                UiKit.Bouton("Présenter une carte d'abonnement", "secondary", () => Navigateur.Courant.Aller(new EcranLectureCarteSortie()))));
    }
}

public sealed class EcranTicketLu : EcranPrototype
{
    public override string Titre => "Ticket lu";
    public override string Fil => "Accueil  /  Sortie  /  Ticket";
    public override string Contexte => "Borne " + Demo.BorneSortie;
    public override string Indice => "Saisissez le numéro imprimé à l'entrée.";

    public EcranTicketLu()
    {
        var numero = UiKit.Zone("Numéro du ticket");
        var erreur = UiKit.ErrorLine();
        Content = UiKit.Page(760,
            UiKit.Titre("Ticket inséré"),
            UiKit.Champ("Numéro du ticket", numero),
            erreur,
            UiKit.Actions(UiKit.Bouton("Lire le ticket", "primary", () =>
            {
                var resultat = ApplicationServices.Acces.LireTicket(numero.Text ?? "");
                if (!resultat.Ok || resultat.Valeur == null)
                {
                    erreur.Text = resultat.Message;
                    erreur.IsVisible = true;
                    return;
                }
                Navigateur.Courant.Aller(new EcranMontant(resultat.Valeur));
            })));
    }
}

public sealed class EcranMontant : EcranPrototype
{
    public override string Titre => "Montant à payer";
    public override string Fil => "Accueil  /  Sortie  /  Ticket  /  Montant";
    public override string Contexte => "Borne " + Demo.BorneSortie;
    public override string Indice => "Toute heure commencée est due. Le plafond s'applique par bloc de 24 h, avec la grille figée à l'entrée.";

    public EcranMontant(MontantDu montant)
    {
        Content = UiKit.Page(760,
            UiKit.Titre("Montant dû"),
            UiKit.Lead("Les heures qui commencent en semaine et en fin de semaine utilisent chacune le tarif correspondant, conservé au moment de l'entrée."),
            UiKit.Fiche(
                ("Ticket", montant.Numero),
                ("Entrée", Affichage.Quand(montant.Entree)),
                ("Calcul", Affichage.Quand(montant.Calcul)),
                ("Durée", montant.Duree),
                ("Tarif horaire, semaine", Affichage.Argent(montant.TarifHoraireSemaine)),
                ("Tarif horaire, fin de semaine", Affichage.Argent(montant.TarifHoraireFinSemaine)),
                ("Plafond 24 h, semaine", Affichage.Argent(montant.PlafondSemaine)),
                ("Plafond 24 h, fin de semaine", Affichage.Argent(montant.PlafondFinSemaine)),
                ("Montant à payer", Affichage.Argent(montant.Montant))),
            UiKit.Actions(UiKit.Bouton("Payer", "primary", () => Navigateur.Courant.Aller(new EcranPaiement(montant)))));
    }
}

public sealed class EcranPaiement : EcranPrototype
{
    public override string Titre => "Paiement";
    public override string Fil => "Accueil  /  Sortie  /  Paiement";
    public override string Contexte => "Borne " + Demo.BorneSortie;
    public override string Indice => "Le simulateur refuse les numéros se terminant par 0000. Un autre numéro d'au moins 12 chiffres est accepté.";

    public EcranPaiement(MontantDu montant)
    {
        var numero = UiKit.Zone("4242 4242 4242 4242");
        var mode = new ComboBox
        {
            ItemsSource = new[] { "Débit", "Crédit" },
            SelectedIndex = 0,
            HorizontalAlignment = HorizontalAlignment.Stretch
        };
        var erreur = UiKit.ErrorLine();

        Content = UiKit.Page(760,
            UiKit.Titre("Paiement par carte"),
            UiKit.Lead("Le terminal simule la lecture d'une carte de débit ou de crédit. Aucun réseau bancaire n'est contacté."),
            UiKit.Bandeau($"Montant à payer : {Affichage.Argent(montant.Montant)}. Un numéro se terminant par 0000 est refusé.", "attention"),
            UiKit.Carte(new StackPanel
            {
                Spacing = 14,
                Children =
                {
                    Libelle("Mode de paiement"),
                    mode,
                    UiKit.Champ("Numéro de carte", numero)
                }
            }),
            erreur,
            UiKit.Actions(UiKit.Bouton("Confirmer le paiement", "primary", () =>
            {
                var resultat = ApplicationServices.Acces.Payer(montant.Numero, numero.Text ?? "", mode.SelectedItem as string ?? "");
                if (!resultat.Ok || resultat.Valeur == null)
                {
                    Navigateur.Courant.Aller(Messages.PaiementRefuse(montant, resultat.Message));
                    return;
                }
                Navigateur.Courant.Aller(new EcranRecu(resultat.Valeur));
            })));
    }

    static TextBlock Libelle(string texte) => new()
    {
        Text = texte,
        FontSize = 13,
        FontWeight = FontWeight.SemiBold,
        Foreground = UiKit.Teal
    };
}

public sealed class EcranRecu : EcranPrototype
{
    public override string Titre => "Reçu";
    public override string Fil => "Accueil  /  Sortie  /  Paiement  /  Reçu";
    public override string Contexte => "Borne " + Demo.BorneSortie;
    public override string Indice => "Le ticket est invalidé. La barrière se lève, puis se baisse au passage.";

    public EcranRecu(RecuPaiement recu)
    {
        Content = UiKit.Page(760,
            UiKit.Titre("Reçu imprimé"),
            UiKit.Ticket("REÇU DE PAIEMENT",
                ("Reçu", recu.NumeroRecu),
                ("Ticket", recu.NumeroTicket),
                ("Montant", Affichage.Argent(recu.Montant)),
                ("Mode", recu.Mode),
                ("Carte", recu.CarteMasquee),
                ("Date", Affichage.Quand(recu.Date))),
            UiKit.Bandeau($"Paiement accepté. Barrière {Demo.BarriereSortie} levée.", "succes"),
            UiKit.Actions(UiKit.Bouton("Le véhicule passe", "primary", () =>
            {
                var passage = ApplicationServices.Acces.ConfirmerPassage(recu.SejourId, "sortie");
                Navigateur.Courant.Aller(new EcranPassage("sortie", Demo.BarriereSortie, passage.Valeur));
            })));
    }
}

public sealed class EcranLectureCarteSortie : EcranPrototype
{
    public override string Titre => "Carte d'abonnement";
    public override string Fil => "Accueil  /  Sortie  /  Carte";
    public override string Contexte => "Borne " + Demo.BorneSortie;
    public override string Indice => "La sortie exige une carte valide et une entrée déjà franchie.";

    public EcranLectureCarteSortie()
    {
        var numero = UiKit.Zone("Numéro de carte", "A-3391");
        Content = UiKit.Page(760,
            UiKit.Titre("Présentez la carte"),
            UiKit.Lead("Le lecteur cherche l'entrée ouverte liée à l'abonnement."),
            UiKit.Champ("Numéro de carte", numero),
            UiKit.Actions(UiKit.Bouton("Lire la carte", "primary", () =>
            {
                var resultat = ApplicationServices.Acces.SortirAvecCarte(numero.Text ?? "");
                if (!resultat.Ok || resultat.Valeur == null)
                {
                    Navigateur.Courant.Aller(Messages.Refus("Carte refusée", "Accueil  /  Sortie  /  Carte refusée", "Borne " + Demo.BorneSortie, resultat.Message, false));
                    return;
                }
                Navigateur.Courant.Aller(new EcranAbonnementSortie(resultat.Valeur));
            })));
    }
}

public sealed class EcranAbonnementSortie : EcranPrototype
{
    public override string Titre => "Sortie avec abonnement";
    public override string Fil => "Accueil  /  Sortie  /  Carte  /  Acceptée";
    public override string Contexte => "Borne " + Demo.BorneSortie;
    public override string Indice => "Aucun paiement. L'occupation baisse au passage.";

    public EcranAbonnementSortie(SortieAbonnement sortie)
    {
        Content = UiKit.Page(760,
            UiKit.Titre("Abonnement reconnu"),
            UiKit.Fiche(
                ("Abonnement", sortie.NumeroCarte),
                ("Titulaire", sortie.Titulaire),
                ("Entrée", Affichage.Quand(sortie.Entree)),
                ("Sortie", Affichage.Quand(sortie.Sortie)),
                ("Montant dû", "0,00 $")),
            UiKit.Bandeau($"Barrière {Demo.BarriereSortie} levée. Avancez.", "succes"),
            UiKit.Actions(UiKit.Bouton("Le véhicule passe", "primary", () =>
            {
                var passage = ApplicationServices.Acces.ConfirmerPassage(sortie.SejourId, "sortie");
                Navigateur.Courant.Aller(new EcranPassage("sortie", Demo.BarriereSortie, passage.Valeur));
            })));
    }
}

public static class Messages
{
    public static EcranMessage Refus(string titre, string fil, string contexte, string message, bool entree) => new(
        titre, fil, contexte, titre, message, "erreur",
        ("Retour à la borne", "primary", () =>
            Navigateur.Courant.AllerVers(new EcranAccueil(), entree ? new EcranBorneEntree() : new EcranBorneSortie())));

    public static EcranMessage PaiementRefuse(MontantDu montant, string message) => new(
        "Paiement refusé",
        "Accueil  /  Sortie  /  Paiement refusé",
        "Borne " + Demo.BorneSortie,
        "Le simulateur refuse la carte",
        message,
        "erreur",
        ("Reprendre le paiement", "primary", () => Navigateur.Courant.Aller(new EcranPaiement(montant))),
        ("Annuler et revenir à la borne", "secondary", () => Navigateur.Courant.AllerVers(new EcranAccueil(), new EcranBorneSortie())));
}

public sealed class EcranMessage : EcranPrototype
{
    public override string Titre { get; }
    public override string Fil { get; }
    public override string Contexte { get; }

    public EcranMessage(
        string titre,
        string fil,
        string contexte,
        string entete,
        string corps,
        string ton,
        params (string Libelle, string Classe, Action Aller)[] actions)
    {
        Titre = titre;
        Fil = fil;
        Contexte = contexte;
        var boutons = actions.Select(action => UiKit.Bouton(action.Libelle, action.Classe, action.Aller)).ToArray();
        Content = UiKit.Page(760,
            UiKit.Titre(entete),
            UiKit.Bandeau(corps, ton),
            UiKit.Actions(boutons));
    }
}
