using ECommerce.Log;
using ECommerce.Modeles;
using ECommerce.Services;

const int DelaiMaxMs = 5000;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Journal journal = new Journal();
List<Produit> produits = new List<Produit>();
List<Transporteur> transporteurs = new List<Transporteur>();
List<Entrepot> entrepots = new List<Entrepot>();
List<Stock> stocks = new List<Stock>();
List<Commande> commandes = new List<Commande>();
bool sontDonneesChargees = false;

string? choix = "";
while (choix != "0" && choix != null)
{
    AfficherMenu();
    choix = Console.ReadLine();

    switch (choix)
    {
        case "1":
            await SynchroniserAsync(false);
            break;
        case "2":
            await SynchroniserAsync(true);
            break;
        case "3":
            if (VerifierDonneesChargees())
            {
                AfficherResume();
                AfficherCommandes("=== Toutes les commandes ===", commandes);
            }
            break;
        case "4":
            if (VerifierDonneesChargees())
            {
                AfficherCasErreur();
            }
            break;
        case "5":
            AfficherJournal();
            break;
        case "0":
        case null:
            Console.WriteLine("Au revoir.");
            break;
        default:
            Console.WriteLine("Choix invalide, entrez un chiffre du menu.");
            break;
    }
}

void AfficherMenu()
{
    Console.WriteLine();
    Console.WriteLine("=== Menu ===");
    Console.WriteLine("1. Synchroniser les données");
    Console.WriteLine("2. Synchroniser avec des pannes simulées");
    Console.WriteLine("3. Afficher les commandes");
    Console.WriteLine("4. Afficher les cas d'erreur");
    Console.WriteLine("5. Afficher le journal");
    Console.WriteLine("0. Quitter");
    Console.Write("Votre choix : ");
}

bool VerifierDonneesChargees()
{
    if (!sontDonneesChargees)
    {
        Console.WriteLine("Aucune donnée chargée : lancez d'abord une synchronisation (choix 1 ou 2).");
    }

    return sontDonneesChargees;
}

async Task SynchroniserAsync(bool avecPannes)
{
    CollecteurDonnees collecteur = new CollecteurDonnees(journal);
    JeuSources sources = new JeuSources(avecPannes);
    bool estAnnuleParUtilisateur = false;

    using CancellationTokenSource cts = new CancellationTokenSource(DelaiMaxMs);
    Task<ResultatCollecte> tacheCollecte = collecteur.CollecterAsync(sources, cts.Token);

    while (!tacheCollecte.IsCompleted)
    {
        AfficherProgression(collecteur);

        if (EstEchapAppuyee())
        {
            estAnnuleParUtilisateur = true;
            cts.Cancel();
        }

        await Task.Delay(100);
    }

    ResultatCollecte resultat = await tacheCollecte;
    AfficherProgression(collecteur);
    Console.WriteLine();

    bool estInterrompue = collecteur.NombreSourcesInterrompues > 0;

    if (estInterrompue && estAnnuleParUtilisateur)
    {
        journal.Avertissement("Synchronisation annulée par l'utilisateur.");
        Console.WriteLine("Synchronisation annulée, les données précédentes sont conservées.");
        return;
    }

    if (estInterrompue)
    {
        journal.Avertissement($"Délai maximum de {DelaiMaxMs} ms dépassé.");
        Console.WriteLine("Délai maximum dépassé, les données reçues à temps sont conservées.");
    }
    else
    {
        Console.WriteLine("Synchronisation terminée.");
    }

    if (collecteur.NombreSourcesEnErreur > 0)
    {
        Console.WriteLine($"Sources en erreur : {collecteur.NombreSourcesEnErreur} (voir le journal).");
    }

    EnregistrerResultat(resultat);
    AfficherResume();
}

void AfficherProgression(CollecteurDonnees collecteur)
{
    Console.Write($"\rChargement : {collecteur.NombreSourcesTerminees}/{collecteur.NombreSources} sources terminées (Échap pour annuler)");
}

bool EstEchapAppuyee()
{
    if (Console.IsInputRedirected || !Console.KeyAvailable)
    {
        return false;
    }

    return Console.ReadKey(true).Key == ConsoleKey.Escape;
}

void EnregistrerResultat(ResultatCollecte resultat)
{
    sontDonneesChargees = true;
    produits = resultat.Produits;
    transporteurs = resultat.Transporteurs;
    entrepots = resultat.Entrepots
        .Select(d => d.Entrepot)
        .ToList();
    stocks = resultat.Entrepots
        .SelectMany(d => d.Stocks)
        .ToList();
    commandes = resultat.Entrepots
        .SelectMany(d => d.Commandes)
        .OrderBy(c => c.Id)
        .ToList();
}

void AfficherResume()
{
    Console.WriteLine();
    Console.WriteLine("=== Résumé ===");
    Console.WriteLine($"Entrepôts : {entrepots.Count}");
    Console.WriteLine($"Produits : {produits.Count}");
    Console.WriteLine($"Transporteurs : {transporteurs.Count}");
    Console.WriteLine($"Lignes de stock : {stocks.Count}");
    Console.WriteLine($"Commandes : {commandes.Count}");
}

void AfficherCasErreur()
{
    Console.WriteLine();
    Console.WriteLine("=== Cas d'erreur ===");

    if (produits.Count == 0)
    {
        Console.WriteLine("Catalogue non chargé : produits non vérifiés.");
    }
    else
    {
        AfficherCommandes("Produit inconnu",
            commandes.Where(c => !produits.Any(p => p.Id == c.ProduitId)).ToList());
        AfficherStocksHorsCatalogue();
    }

    if (transporteurs.Count == 0)
    {
        Console.WriteLine();
        Console.WriteLine("Transporteurs non chargés : transporteurs non vérifiés.");
    }
    else
    {
        AfficherCommandes("Transporteur inconnu",
            commandes.Where(c => !transporteurs.Any(t => t.Id == c.TransporteurId)).ToList());
    }

    AfficherCommandes("Entrepôt inconnu",
        commandes.Where(c => !entrepots.Any(e => e.Id == c.EntrepotId)).ToList());

    AfficherCommandes("Quantité invalide (0 ou négative)",
        commandes.Where(c => c.Quantite <= 0).ToList());

    List<Commande> commandesATraiter = commandes
        .Where(c => c.Statut == StatutCommande.EnAttente && c.Quantite > 0)
        .ToList();

    AfficherCommandes("Produit en rupture (stock à 0)",
        commandesATraiter.Where(c => TrouverQuantiteEnStock(c) == 0).ToList());

    AfficherCommandes("Quantité supérieure au stock",
        commandesATraiter.Where(c => TrouverQuantiteEnStock(c) > 0 && c.Quantite > TrouverQuantiteEnStock(c)).ToList());

    AfficherCommandes("Stock incohérent (négatif)",
        commandesATraiter.Where(c => TrouverQuantiteEnStock(c) < 0).ToList());
}

void AfficherStocksHorsCatalogue()
{
    List<Stock> stocksHorsCatalogue = stocks
        .Where(s => !produits.Any(p => p.Id == s.ProduitId))
        .ToList();

    Console.WriteLine();
    Console.WriteLine("Stock d'un produit hors catalogue");
    foreach (Stock stock in stocksHorsCatalogue)
    {
        Console.WriteLine($"  entrepôt {stock.EntrepotId} | produit {stock.ProduitId} | quantité {stock.Quantite}");
    }
}

void AfficherJournal()
{
    Console.WriteLine();
    Console.WriteLine("=== Journal ===");
    foreach (string message in journal.ObtenirMessages())
    {
        Console.WriteLine(message);
    }
}

void AfficherCommandes(string titre, List<Commande> commandesAAfficher)
{
    Console.WriteLine();
    Console.WriteLine(titre);
    foreach (Commande commande in commandesAAfficher)
    {
        Console.WriteLine($"  {commande.Id} | {commande.DateCommande:dd/MM/yyyy} | entrepôt {commande.EntrepotId} | produit {commande.ProduitId} | quantité {commande.Quantite} | {commande.Statut}");
    }
}

int? TrouverQuantiteEnStock(Commande commande)
{
    Stock? stock = stocks.FirstOrDefault(s => s.EntrepotId == commande.EntrepotId && s.ProduitId == commande.ProduitId);
    return stock?.Quantite;
}
