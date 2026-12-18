using Stationnement.Core.Modeles;
using Stationnement.Prototype.Navigation;
using Stationnement.Prototype.Ui;

namespace Stationnement.Prototype.Ecrans;

public sealed class EcranAuthentification : EcranPrototype
{
    public override string Titre => "Authentification";
    public override string Fil => "Accueil  /  Gestionnaire  /  Authentification";
    public override string Contexte => "Gestionnaire";
    public override string Indice => "Compte initial : isabelle.morin@stationnement.exemple / Stationnement1";

    public EcranAuthentification()
    {
        var courriel = UiKit.Zone("adresse@stationnement.exemple", "isabelle.morin@stationnement.exemple");
        var motDePasse = UiKit.Zone("Mot de passe", secret: true);
        var erreur = UiKit.ErrorLine();

        Content = UiKit.Page(640,
            UiKit.Titre("Connexion du gestionnaire"),
            UiKit.Lead("Le courriel et le mot de passe sont vérifiés auprès du compte enregistré."),
            UiKit.Carte(new StackPanel
            {
                Spacing = 14,
                Children =
                {
                    UiKit.Champ("Adresse courriel", courriel),
                    UiKit.Champ("Mot de passe", motDePasse)
                }
            }),
            erreur,
            UiKit.Actions(UiKit.Bouton("Connexion", "primary", async () =>
            {
                var resultat = ApplicationServices.Gestion.Authentifier(courriel.Text ?? "", motDePasse.Text ?? "");
                if (!resultat.Ok || resultat.Valeur == null)
                {
                    erreur.Text = resultat.Message;
                    erreur.IsVisible = true;
                    await Navigateur.Courant.Avertir("Échec de connexion", resultat.Message);
                    return;
                }

                ApplicationServices.Session = resultat.Valeur;
                erreur.IsVisible = false;
                await Navigateur.Courant.Avertir("Connexion réussie", $"Session ouverte pour {resultat.Valeur.Nom}.");
                Navigateur.Courant.Aller(new EcranMenuGestion());
            })));
    }
}

public sealed class EcranMenuGestion : EcranPrototype
{
    public override string Titre => "Gestion du stationnement";
    public override string Fil => "Accueil  /  Gestionnaire";
    public override string Contexte => "Session ouverte";
    public override string Indice => "État, tarifs et statistiques s'appuient sur les opérations enregistrées.";

    public EcranMenuGestion()
    {
        var session = ApplicationServices.Session;
        Content = UiKit.Page(880,
            UiKit.Titre($"Bonjour, {session?.Nom ?? "gestionnaire"}"),
            UiKit.Fiche(
                ("Matricule", session?.Matricule ?? ""),
                ("Courriel", session?.Courriel ?? ""),
                ("Téléphone", session?.Telephone ?? ""),
                ("Adresse", session?.Adresse ?? ""),
                ("Session ouverte", session == null ? "" : Affichage.Quand(session.Connexion))),
            GrilleActions(),
            UiKit.Actions(UiKit.Bouton("Déconnexion", "secondary", async () =>
            {
                var nom = ApplicationServices.Session?.Nom ?? "le gestionnaire";
                ApplicationServices.Session = null;
                await Navigateur.Courant.Avertir("Session fermée", $"Déconnexion de {nom}.");
                Navigateur.Courant.Accueil();
            })));
    }

    static Control GrilleActions()
    {
        var grille = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("*,*"),
            RowDefinitions = new RowDefinitions("Auto,Auto")
        };
        Poser(grille, 0, 0, "État du stationnement", "Places occupées, places libres et tarifs en vigueur.", () => Navigateur.Courant.Aller(new EcranEtat()));
        Poser(grille, 1, 0, "Modifier les tarifs", "Tarif horaire et plafond, en semaine et en fin de semaine.", () => Navigateur.Courant.Aller(new EcranTarifs()));
        Poser(grille, 0, 1, "États statistiques", "Vues quotidienne, hebdomadaire et mensuelle.", () => Navigateur.Courant.Aller(new EcranChoixStats()));
        return grille;
    }

    static void Poser(Grid grille, int colonne, int ligne, string titre, string texte, Action clic)
    {
        var carte = UiKit.Carte(new StackPanel
        {
            Spacing = 10,
            Children =
            {
                new TextBlock { Text = titre, FontSize = 18, FontWeight = FontWeight.SemiBold, Foreground = UiKit.Teal, TextWrapping = TextWrapping.Wrap },
                new TextBlock { Text = texte, FontSize = 14, Foreground = UiKit.Secondaire, TextWrapping = TextWrapping.Wrap, MinHeight = 44 },
                UiKit.Bouton("Ouvrir", "primary", clic)
            }
        });
        carte.Margin = new Thickness(7);
        Grid.SetColumn(carte, colonne);
        Grid.SetRow(carte, ligne);
        grille.Children.Add(carte);
    }
}

public sealed class EcranEtat : EcranPrototype
{
    public override string Titre => "État du stationnement";
    public override string Fil => "Accueil  /  Gestionnaire  /  État";
    public override string Contexte => "Session ouverte";
    public override string Indice => "Véhicules présents + places libres = capacité.";

    public EcranEtat()
    {
        var etat = ApplicationServices.Gestion.ConsulterEtat();
        Content = UiKit.Page(800,
            UiKit.Titre(etat.Nom),
            UiKit.Indicateurs(
                ("Véhicules présents", $"{etat.Presents} / {etat.Capacite}"),
                ("Places libres", etat.Libres.ToString()),
                ("Barrière d'entrée", etat.BarriereEntreeOuverte ? "Levée" : "Baissée"),
                ("Barrière de sortie", etat.BarriereSortieOuverte ? "Levée" : "Baissée")),
            UiKit.Fiche(
                ("Numéro", etat.Numero),
                ("Description", etat.Description),
                ("Adresse", etat.Adresse),
                ("Capacité", etat.Capacite.ToString()),
                ("Tarif horaire, semaine", Affichage.Argent(etat.TarifHoraireSemaine)),
                ("Tarif horaire, fin de semaine", Affichage.Argent(etat.TarifHoraireFinSemaine)),
                ("Plafond 24 h, semaine", Affichage.Argent(etat.PlafondSemaine)),
                ("Plafond 24 h, fin de semaine", Affichage.Argent(etat.PlafondFinSemaine)),
                ("Borne d'entrée", $"{Demo.BorneEntree} — en service"),
                ("Borne de sortie", $"{Demo.BorneSortie} — en service")));
    }
}

public sealed class EcranTarifs : EcranPrototype
{
    public override string Titre => "Modifier les tarifs";
    public override string Fil => "Accueil  /  Gestionnaire  /  Tarifs";
    public override string Contexte => "Session ouverte";
    public override string Indice => "Les nouveaux tarifs s'appliquent aux prochaines entrées seulement.";

    public EcranTarifs()
    {
        var etat = ApplicationServices.Gestion.ConsulterEtat();
        var heureSemaine = UiKit.Zone("0,00", Affichage.Argent(etat.TarifHoraireSemaine));
        var heureFin = UiKit.Zone("0,00", Affichage.Argent(etat.TarifHoraireFinSemaine));
        var maxSemaine = UiKit.Zone("0,00", Affichage.Argent(etat.PlafondSemaine));
        var maxFin = UiKit.Zone("0,00", Affichage.Argent(etat.PlafondFinSemaine));
        var erreur = UiKit.ErrorLine();

        Content = UiKit.Page(720,
            UiKit.Titre("Tarifs du stationnement"),
            UiKit.Lead($"Valeurs en vigueur pour {etat.Nom}. Un séjour déjà commencé conserve sa grille."),
            UiKit.Carte(new StackPanel
            {
                Spacing = 14,
                Children =
                {
                    UiKit.Champ("Tarif horaire, jour de semaine", heureSemaine),
                    UiKit.Champ("Tarif horaire, fin de semaine", heureFin),
                    UiKit.Champ("Plafond par 24 h, semaine", maxSemaine),
                    UiKit.Champ("Plafond par 24 h, fin de semaine", maxFin)
                }
            }),
            erreur,
            UiKit.Actions(UiKit.Bouton("Enregistrer les tarifs", "primary", async () =>
            {
                if (!Affichage.ArgentSaisi(heureSemaine.Text, out var hs)
                    || !Affichage.ArgentSaisi(heureFin.Text, out var hf)
                    || !Affichage.ArgentSaisi(maxSemaine.Text, out var ps)
                    || !Affichage.ArgentSaisi(maxFin.Text, out var pf))
                {
                    erreur.Text = "Indiquez quatre montants valides.";
                    erreur.IsVisible = true;
                    return;
                }

                var resultat = ApplicationServices.Gestion.ModifierTarifs(hs, hf, ps, pf);
                if (!resultat.Ok)
                {
                    erreur.Text = resultat.Message;
                    erreur.IsVisible = true;
                    return;
                }

                erreur.IsVisible = false;
                await Navigateur.Courant.Avertir("Tarifs enregistrés", resultat.Message);
            })));
    }
}

public sealed class EcranChoixStats : EcranPrototype
{
    public override string Titre => "États statistiques";
    public override string Fil => "Accueil  /  Gestionnaire  /  Statistiques";
    public override string Contexte => "Session ouverte";
    public override string Indice => "La fréquentation compte les tickets et les abonnements. Les recettes viennent des paiements acceptés.";

    public EcranChoixStats()
    {
        Content = UiKit.Page(760,
            UiKit.Titre("Choisir une période"),
            UiKit.Lead("Les trois vues lisent les séjours et les paiements de la période courante."),
            UiKit.Actions(
                UiKit.Bouton("État quotidien", "primary", () => Navigateur.Courant.Aller(new EcranStats(PeriodeStatistique.Jour))),
                UiKit.Bouton("État hebdomadaire", "secondary", () => Navigateur.Courant.Aller(new EcranStats(PeriodeStatistique.Semaine))),
                UiKit.Bouton("État mensuel", "secondary", () => Navigateur.Courant.Aller(new EcranStats(PeriodeStatistique.Mois)))));
    }
}

public sealed class EcranStats : EcranPrototype
{
    readonly PeriodeStatistique _periode;

    public override string Titre => _periode switch
    {
        PeriodeStatistique.Semaine => "Statistiques hebdomadaires",
        PeriodeStatistique.Mois => "Statistiques mensuelles",
        _ => "Statistiques quotidiennes"
    };

    public override string Fil => "Accueil  /  Gestionnaire  /  Statistiques  /  " + Titre;
    public override string Contexte => "Session ouverte";
    public override string Indice => "Recettes et répartition débit/crédit : paiements acceptés de la période.";

    public EcranStats(PeriodeStatistique periode)
    {
        _periode = periode;
        var etat = ApplicationServices.Gestion.ConsulterStatistiques(periode);
        var lignes = etat.Paiements.Count == 0
            ? new[] { new[] { "—", "—", "Aucun paiement accepté" } }
            : etat.Paiements.Select(p => new[] { Affichage.Quand(p.Date), p.Mode, Affichage.Argent(p.Montant) }).ToArray();

        Content = UiKit.Page(920,
            UiKit.Titre(Titre),
            UiKit.Lead(etat.LibellePeriode),
            UiKit.Indicateurs(
                ("Chiffre d'affaires", Affichage.Argent(etat.ChiffreAffaires)),
                ("Véhicules", (etat.VehiculesTicket + etat.VehiculesAbonnement).ToString()),
                ("Tickets", etat.VehiculesTicket.ToString()),
                ("Abonnements", etat.VehiculesAbonnement.ToString())),
            UiKit.Fiche(
                ("Débit", $"{etat.NombreDebit} paiement(s), {Affichage.Argent(etat.MontantDebit)}"),
                ("Crédit", $"{etat.NombreCredit} paiement(s), {Affichage.Argent(etat.MontantCredit)}")),
            UiKit.Tableau(new[] { "Date", "Mode", "Montant" }, lignes),
            AutresPeriodes());
    }

    static Control AutresPeriodes()
    {
        return new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            Children =
            {
                UiKit.Bouton("Quotidien", "quiet", () => Navigateur.Courant.Aller(new EcranStats(PeriodeStatistique.Jour))),
                UiKit.Bouton("Hebdomadaire", "quiet", () => Navigateur.Courant.Aller(new EcranStats(PeriodeStatistique.Semaine))),
                UiKit.Bouton("Mensuel", "quiet", () => Navigateur.Courant.Aller(new EcranStats(PeriodeStatistique.Mois)))
            }
        };
    }
}
