using Avalonia.Headless;
using Avalonia.Threading;
using Stationnement.Prototype.Ecrans;
using Stationnement.Prototype.Navigation;
using Stationnement.Prototype.Ui;

namespace Stationnement.Prototype;

static class Capturer
{
    public static void Executer(string dossier)
    {
        Directory.CreateDirectory(dossier);
        var fenetre = new MainWindow();
        fenetre.Show();
        Dispatcher.UIThread.RunJobs();

        void Page(string nom, params EcranPrototype[] pile)
        {
            Navigateur.Courant.AllerVers(pile);
            Dispatcher.UIThread.RunJobs();
            fenetre.UpdateLayout();
            var image = fenetre.CaptureRenderedFrame()
                ?? throw new InvalidOperationException($"Rendu vide pour {nom}.");
            image.Save(Path.Combine(dossier, nom + ".png"));
            Console.WriteLine(nom + ".png");
        }

        Page("01-accueil", new EcranAccueil());
        Page("02-borne-entree", new EcranAccueil(), new EcranBorneEntree());
        Page("03-borne-entree-complet", new EcranAccueil(), new EcranBorneEntree(complet: true));
        Page("04-ticket-emis", new EcranAccueil(), new EcranBorneEntree(), new EcranTicketEmis());
        Page("05-lecture-carte-entree", new EcranAccueil(), new EcranBorneEntree(), new EcranLectureCarteEntree());
        Page("06-abonnement-entree", new EcranAccueil(), new EcranBorneEntree(), new EcranLectureCarteEntree(), new EcranAbonnementEntree());
        Page("07-passage-entree", new EcranAccueil(), new EcranPassage("entrée", Demo.BarriereEntree, Demo.Vehicules + 1));
        Page("08-carte-refusee-entree", new EcranAccueil(), Messages.CarteRefusee("entrée"));

        Page("09-borne-sortie", new EcranAccueil(), new EcranBorneSortie());
        Page("10-ticket-lu", new EcranAccueil(), new EcranBorneSortie(), new EcranTicketLu());
        Page("11-montant", new EcranAccueil(), new EcranBorneSortie(), new EcranTicketLu(), new EcranMontant());
        Page("12-paiement", new EcranAccueil(), new EcranBorneSortie(), new EcranPaiement());
        Page("13-recu", new EcranAccueil(), new EcranBorneSortie(), new EcranRecu("1234 5678 9012 4242", "Camille Bergeron", "03/28"));
        Page("14-passage-sortie", new EcranAccueil(), new EcranPassage("sortie", Demo.BarriereSortie, Demo.Vehicules - 1));
        Page("15-lecture-carte-sortie", new EcranAccueil(), new EcranBorneSortie(), new EcranLectureCarteSortie());
        Page("16-abonnement-sortie", new EcranAccueil(), new EcranBorneSortie(), new EcranAbonnementSortie());
        Page("17-carte-refusee-sortie", new EcranAccueil(), Messages.CarteRefusee("sortie"));
        Page("18-ticket-invalide", new EcranAccueil(), Messages.TicketInvalide());
        Page("19-paiement-refuse", new EcranAccueil(), Messages.PaiementRefuse());

        Page("20-authentification", new EcranAccueil(), new EcranAuthentification());
        Page("21-menu-gestion", new EcranAccueil(), new EcranMenuGestion());
        Page("22-etat", new EcranAccueil(), new EcranMenuGestion(), new EcranEtat());
        Page("23-tarifs", new EcranAccueil(), new EcranMenuGestion(), new EcranTarifs());
        Page("24-choix-stats", new EcranAccueil(), new EcranMenuGestion(), new EcranChoixStats());
        Page("25-stats-jour", new EcranAccueil(), new EcranMenuGestion(), new EcranStats("jour"));
        Page("26-stats-semaine", new EcranAccueil(), new EcranMenuGestion(), new EcranStats("semaine"));
        Page("27-stats-mois", new EcranAccueil(), new EcranMenuGestion(), new EcranStats("mois"));

        fenetre.Close();
    }
}
