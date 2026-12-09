# Conventions de nommage et de style — Projet E-Commerce Multi-Entrepôts

Ce document fixe les règles d'écriture du code pour **tous les fichiers** du projet.
Il suit les conventions officielles Microsoft pour C#.

## 1. Langue

- Les **identifiants** (classes, méthodes, variables…) sont écrits en **français**, **sans accents** ni caractères spéciaux : `Entrepot`, `Commande`, `MontantTotal`.
- Les mots-clés et suffixes techniques restent en **anglais** : `Async`, `Exception`, `Service`, `Repository`.
- Les **commentaires** et les messages affichés à l'utilisateur sont en français (accents autorisés).

## 2. Les trois styles d'écriture

| Style | Écriture | Utilisé pour |
| --- | --- | --- |
| **PascalCase** | `ChiffreAffaires` | Classes, records, structs, enums, interfaces, méthodes, propriétés, constantes, namespaces |
| **camelCase** | `chiffreAffaires` | Variables locales, paramètres de méthode |
| **_camelCase** | `_chiffreAffaires` | Champs privés (`private`) |

## 3. Règles par élément

| Élément | Règle | Exemple |
| --- | --- | --- |
| Namespace | PascalCase, `Projet.Dossier` | `ECommerce.Services` |
| Classe | PascalCase, **nom** au singulier | `Commande`, `Entrepot`, `Transporteur` |
| Record | PascalCase, nom | `ResultatCollecte` |
| Interface | `I` + PascalCase | `ISourceDonnees`, `IJournal` |
| Classe abstraite | PascalCase (suffixe `Base` si utile) | `SourceDonneesBase` |
| Enum | PascalCase, **singulier** | `StatutCommande` |
| Valeur d'enum | PascalCase | `StatutCommande.EnAttente`, `StatutCommande.Livree` |
| Méthode | PascalCase, commence par un **verbe** | `CalculerPanierMoyen()`, `ValiderCommande()` |
| Méthode asynchrone | Verbe + suffixe **`Async`**, retourne `Task` / `Task<T>` | `RecupererCommandesAsync()` |
| Propriété | PascalCase, nom | `MontantTotal`, `DateCommande` |
| Propriété booléenne | Préfixe `Est`, `A`, `Peut` | `EstEnRupture`, `AStockSuffisant` |
| Constante | PascalCase | `const int DelaiMaxMs = 5000;` |
| Champ privé | `_camelCase` | `private readonly IJournal _journal;` |
| Champ `static readonly` | PascalCase | `private static readonly Random Aleatoire = new();` |
| Variable locale | camelCase | `var commandesValides = ...;` |
| Paramètre | camelCase | `Filtrer(decimal montantMin, decimal montantMax)` |
| Collection | camelCase / PascalCase au **pluriel** | `commandes`, `List<Produit> Produits` |
| Exception personnalisée | PascalCase + suffixe **`Exception`**, hérite d'`Exception` | `StockInsuffisantException`, `SourceIndisponibleException` |
| Paramètre générique | `T` ou `T` + nom | `T`, `TResultat` |

## 4. Asynchrone et annulation

| Élément | Règle | Exemple |
| --- | --- | --- |
| Méthode async | Suffixe `Async`, jamais `async void` (sauf événement) | `public async Task<List<Commande>> ChargerAsync(...)` |
| Token d'annulation | Dernier paramètre, nommé `cancellationToken` (ou `ct`) | `ChargerAsync(string ville, CancellationToken cancellationToken)` |
| Source d'annulation | Variable `cts` ou nom explicite | `using var ctsTimeout = new CancellationTokenSource(...)` |
| Tâche non attendue | Préfixe `tache` | `var tacheProgression = AfficherProgressionAsync(ct);` |

## 5. LINQ

- Une **lambda** utilise un nom court mais lisible : `c => c.Montant` (`c` pour commande, `p` pour produit, `e` pour entrepôt, `g` pour un groupe).
- Une requête sur plusieurs lignes : **un opérateur par ligne**, aligné sous la variable.

```csharp
var chiffreAffairesParEntrepot = commandes
    .GroupBy(c => c.EntrepotId)
    .Select(g => new { EntrepotId = g.Key, Total = g.Sum(c => c.Montant) })
    .OrderByDescending(x => x.Total)
    .ToList(); // exécution immédiate si le résultat est réutilisé
```

- Un résultat réutilisé ou affiché plusieurs fois est **matérialisé** avec `ToList()` / `ToDictionary()`.

## 6. Fichiers et dossiers

- **Une classe publique = un fichier**, du même nom : `Commande.cs` contient `class Commande`.
- Dossiers en PascalCase, par responsabilité :

```text
ConsoleApp2/
├── Modeles/        // Commande, Produit, Entrepot, Transporteur, enums
├── Sources/        // Sources de données simulées (async)
├── Services/       // Collecte, analyses LINQ, validation
├── Exceptions/     // Exceptions personnalisées
├── Interface/      // Menu console, affichage
└── Program.cs
```

## 7. Mise en forme

- Accolades `{ }` sur **leur propre ligne** (style Allman, celui de Visual Studio).
- Indentation : **4 espaces**.
- Toujours des accolades, même pour un `if` d'une seule ligne.
- `var` quand le type est évident à droite (`var liste = new List<Commande>();`), type explicite sinon.
- Les modificateurs d'accès sont toujours écrits (`public`, `private`…).
- Pas de `catch` vide : chaque exception est journalisée ou traitée.

## 8. Ce qu'il faut éviter

| À éviter | Pourquoi | Préférer |
| --- | --- | --- |
| `int x`, `var tmp`, `data2` | Nom sans sens | `int quantiteCommandee` |
| `Commandes` pour une seule commande | Pluriel trompeur | `Commande` |
| `RecupererCommandes()` qui retourne une `Task` | Suffixe `Async` manquant | `RecupererCommandesAsync()` |
| Abréviations (`Cmd`, `Prd`, `Ent`) | Illisible | `Commande`, `Produit`, `Entrepot` |
| `catch (Exception) { }` | Erreur cachée | `catch (Exception ex) { journal.Erreur(ex.Message); }` |
