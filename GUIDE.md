# Guide d'exécution — simulation des barrières

L'interface reste l'application Avalonia du prototype (pas Windows Forms). Le point de composition est `Program.Main`, qui appelle `Composition.Construire`.

## Versions

- .NET SDK 8
- Entity Framework Core 8.0.11
- Avalonia 11.2.5
- SQL Server 2019 ou plus récent, seulement si la variable `STATIONNEMENT_SQLSERVER` est définie
- Sans cette variable, l'application utilise SQLite. Le fichier est conservé dans le dossier local `Stationnement/stationnement.db` (données d'application de l'utilisateur).

## Identifiants fictifs

| Rôle | Valeur |
| --- | --- |
| Gestionnaire | `isabelle.morin@stationnement.exemple` |
| Mot de passe | `Stationnement1` |
| Carte valide | `A-3391` (Camille Bergeron, jusqu'au 31 mars 2027) |
| Carte expirée | `A-0002` |
| Paiement refusé | numéro de carte se terminant par `0000` (au moins 12 chiffres) |
| Paiement accepté | tout autre numéro d'au moins 12 chiffres, par exemple `4242424242424242` |
| Mode | Débit ou Crédit |

Tarifs initiaux : 5 $ / h en semaine, 3 $ / h en fin de semaine, plafonds 20 $ et 15 $ par bloc de 24 h. Capacité : 100 places.

## Convention de tarification

Chaque heure commencée est due. Le tarif de l'heure est celui du jour (semaine ou samedi-dimanche) à l'instant où l'heure commence. Ces quatre montants sont copiés sur le séjour à l'entrée : un changement de tarif ne modifie pas un séjour déjà commencé.

Les heures sont regroupées par blocs de 24 h à partir de l'entrée. Le plafond du bloc est celui du type de jour au début du bloc. Au-delà de 24 h, un nouveau bloc recommence.

## Avant l'installation complète (Windows)

Ces étapes préparent la machine. Elles précèdent la création de la base et le lancement de l'application. Sans SQL Server, l'application démarre quand même avec SQLite : les points 3 à 5 ne sont alors pas nécessaires.

1. Installer le [.NET SDK 8](https://dotnet.microsoft.com/download/dotnet/8.0). Vérifier avec `dotnet --version` (une version 8.x).
2. Installer [SQL Server 2019 Developer](https://www.microsoft.com/sql-server/sql-server-downloads) (ou une édition plus récente) en mode authentification mixte, et noter le mot de passe du compte `sa`.
3. Installer [SQL Server Management Studio](https://learn.microsoft.com/sql/ssms/download-sql-server-management-studio-ssms) pour exécuter les scripts.
4. Dans SSMS, se connecter à `localhost` avec l'authentification SQL Server (`sa`), puis créer la base et charger le schéma (section suivante).
5. Définir la variable d'environnement pour la session PowerShell, avant `dotnet run` :

```powershell
$env:STATIONNEMENT_SQLSERVER = "Server=localhost;Database=Stationnement;User Id=sa;Password=VotreMotDePasse;TrustServerCertificate=True"
```

Pour la conserver après redémarrage : Paramètres Windows, Système, À propos, Paramètres système avancés, Variables d'environnement, puis une variable utilisateur du même nom.

Authentification Windows à la place de `sa` :

```powershell
$env:STATIONNEMENT_SQLSERVER = "Server=localhost;Database=Stationnement;Integrated Security=True;TrustServerCertificate=True"
```

## SQL Server

```sql
CREATE DATABASE Stationnement;
```

Exécuter ensuite `sql/01_creation.sql` puis `sql/02_initialisation.sql` dans cette base.

Sous Linux ou macOS, la même chaîne se pose ainsi :

```bash
export STATIONNEMENT_SQLSERVER="Server=localhost;Database=Stationnement;User Id=sa;Password=VotreMotDePasse;TrustServerCertificate=True"
```

Si les tables existent déjà et sont vides de parc, l'application réinsère les données initiales au lancement (`Initialiseur`). `EnsureCreated` ne recrée pas une base SQL Server déjà créée par les scripts.

## Lancer l'application

```bash
dotnet run --project src/Stationnement.Prototype
```

## Tests

```bash
dotnet test src/Stationnement.Tests
```

Les tests unitaires couvrent le calcul du tarif, le refus puis l'acceptation d'un paiement, la carte expirée et la capacité. Le test de persistance ouvre un fichier SQLite, enregistre un ticket, puis le relit avec un nouveau contexte.

## Parcours de simulation

1. Borne d'entrée, prendre un ticket, noter le numéro, faire passer le véhicule.
2. Borne de sortie, saisir ce numéro, payer avec une carte `...0000` (refus, barrière baissée), puis avec `4242424242424242` (reçu, barrière levée), faire passer le véhicule.
3. Entrée avec `A-3391`, passage, sortie avec la même carte, passage.
4. Entrée avec `A-0002` : refus.
5. Gestionnaire : connexion, état (présents + libres = 100), modification des tarifs, statistiques de la période. Le chiffre d'affaires du jour correspond aux paiements acceptés de la simulation.
