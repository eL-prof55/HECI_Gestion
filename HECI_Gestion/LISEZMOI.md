# HECI Gestion

Application de bureau WPF (.NET 10) de gestion scolaire : étudiants, inscriptions, notes, paiements.

## Structure

| Projet | Rôle |
| --- | --- |
| `HECI_Gestion.Domain` | Entités, règles métier, objets valeur (aucune dépendance) |
| `HECI_Gestion.Application` | Services applicatifs, interfaces des dépôts, autorisations |
| `HECI_Gestion.Infrastructure` | EF Core + SQLite, scripts SQL, sécurité, PDF, sauvegardes |
| `HECI_Gestion.Presentation` | Interface WPF (`Views/`, `Themes/Theme.xaml`, `Commun/`) |
| `*.Tests` | Tests xUnit : Domain (unitaires), Application (doublures en mémoire), Infrastructure (intégration SQLite réelle) |

## Base de données

- Fichier : `C:\ProgramData\HECI Gestion\Database\ecole.db`
- Le schéma vient **uniquement** des scripts `HECI_Gestion.Infrastructure/Migrations/*.sql`, intégrés à la DLL.
- Ne jamais modifier un script déjà appliqué : ajouter un nouveau fichier `0009_Description.sql`.
- Aucune instruction `PRAGMA` dans un script (elles sont exécutées par `MigrationService`).

## Premier démarrage

Logos : `HECI_Gestion.Presentation/Ressources/Images` (application) et `HECI_Gestion.Infrastructure/Pdf/Ressources` (relevé PDF).

Compte initial : `admin` / `admin123`. Le changement de mot de passe est exigé à la première connexion.

## Commandes

```
dotnet build HECI_Gestion.slnx
dotnet test HECI_Gestion.slnx
```

## Droits selon le cahier des charges V3.2

| Action | Administrateur | Secrétaire |
|---|---|---|
| Créer et modifier un étudiant (fiche → « Modifier ») | Oui | Oui |
| Changer le statut d'une inscription (avec motif journalisé) | Oui | Oui |
| Créer, activer et clôturer une année scolaire | Oui | Oui |
| Déverrouiller une année clôturée | Oui | Non |
| Annuler un paiement | Oui | Non |

Un compte est bloqué après 3 échecs de connexion.

## Impayés et soldes

Menu FINANCES → « Impayés et soldes ». Filtres combinables : année, Panthéon, filière, niveau
et situation (impayés, non payé, partiel, complet, tous). Un double-clic ouvre la fiche de l'étudiant.

Le montant attendu est enregistré dans l'inscription au moment où elle est créée
(colonne `MontantAttendu`, migration 0009) : modifier un tarif ensuite ne change pas
ce que doivent les étudiants déjà inscrits. Pour les inscriptions plus anciennes,
le tarif en vigueur sert de valeur de repli. Sans tarif, la ligne affiche « Tarif non défini ».

Le bouton « Exporter Excel » enregistre un fichier `.xlsx` qui contient **toute** la liste filtrée
(pas seulement la page affichée), avec les filtres utilisés, la date d'export et une ligne de totaux.
Le fichier est produit sans bibliothèque externe (`Infrastructure/Excel/ClasseurExcel.cs`). Il est
prévu pour s'imprimer sur une page A4 en paysage, et le texte n'y est jamais interprété comme une formule.

## Import d'étudiants depuis Excel

Liste des étudiants → « Importer Excel ». Trois étapes :

1. « Télécharger le modèle » : un classeur avec les bons titres de colonnes.
2. « Choisir le fichier Excel » : le fichier est lu et chaque ligne est contrôlée, **sans rien enregistrer**.
   L'aperçu indique pour chaque ligne « Prêt à importer » ou la raison du refus
   (nom manquant, sexe invalide, date illisible, matricule en double dans le fichier ou déjà existant).
3. « Importer » : seules les lignes prêtes sont créées, avec exactement les mêmes règles et le même journal
   d'audit qu'une création à la main.

Colonnes obligatoires : Matricule, Nom, Prénoms, Sexe. Les colonnes peuvent être dans n'importe quel ordre,
avec ou sans accents ; le titre peut être précédé de quelques lignes. Sexe accepte M, F, Masculin, Féminin,
Homme, Femme. La date peut être une vraie date Excel ou un texte JJ/MM/AAAA. Limites : 2 000 étudiants
et 10 Mo par fichier, format .xlsx uniquement. Le lecteur refuse les fichiers XML piégés (entités externes)
et les archives anormalement grosses une fois décompressées.

## Pagination

Les listes des étudiants et des impayés affichent 25 lignes par page (`Pagination.TailleDePageParDefaut`).
Pour les étudiants, la base ne renvoie que la page demandée (`RechercherParPageAsync` : un comptage
puis une requête avec `Skip`/`Take`). Une nouvelle recherche revient à la page 1.

## Créer l'installateur (Inno Setup)

Prérequis sur le PC de développement : SDK .NET 10 et Inno Setup 6.3 ou plus récent (7 conseillé).

1. Double-cliquer sur `Installeur\Construire_installateur.bat`. Il publie l'application
   (`Properties\PublishProfiles\Windows64.pubxml` : Windows 64 bits, .NET inclus) puis compile
   `Installeur\HECI_Gestion.iss`.
2. Récupérer `Installeur\Sortie\Installation_HECI_Gestion_1.0.0.exe` et le lancer sur le poste de l'école.
   Rien d'autre à installer : .NET est fourni avec l'application.

L'application s'installe dans `Program Files\HECI Gestion`. Les données (base, sauvegardes, photos, journaux)
restent dans `C:\ProgramData\HECI Gestion`, modifiables par tous les comptes du poste et **conservées**
à la désinstallation et lors des mises à jour.

Nouvelle version : changer `<Version>` dans `HECI_Gestion.Presentation.csproj` et `VersionApplication`
dans le script `.iss`, puis relancer le `.bat`. Ne jamais modifier `AppId` : c'est lui qui permet
à la nouvelle version de remplacer l'ancienne.

L'icône (`Ressources\Icones\HeciGestion.ico`, de 16 à 256 px) est utilisée pour l'exécutable,
les fenêtres, les raccourcis et l'installateur.
