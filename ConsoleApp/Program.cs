using ECommerce.Log;
using ECommerce.Modeles;
using ECommerce.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Journal journal = new Journal();
CollecteurDonnees collecteur = new CollecteurDonnees(journal);
JeuSources sources = new JeuSources(false);

Console.WriteLine("Chargement des données...");
ResultatCollecte resultat = await collecteur.CollecterAsync(sources, CancellationToken.None);

List<Produit> produits = resultat.Produits;
List<Transporteur> transporteurs = resultat.Transporteurs;
List<Entrepot> entrepots = resultat.Entrepots
    .Select(d => d.Entrepot)
    .ToList();
List<Stock> stocks = resultat.Entrepots
    .SelectMany(d => d.Stocks)
    .ToList();
List<Commande> commandes = resultat.Entrepots
    .SelectMany(d => d.Commandes)
    .OrderBy(c => c.Id)
    .ToList();

Console.WriteLine("=== Résumé ===");
Console.WriteLine($"Entrepôts : {entrepots.Count}");
Console.WriteLine($"Produits : {produits.Count}");
Console.WriteLine($"Transporteurs : {transporteurs.Count}");
Console.WriteLine($"Lignes de stock : {stocks.Count}");
Console.WriteLine($"Commandes : {commandes.Count}");

AfficherCommandes("=== Toutes les commandes ===", commandes);

Console.WriteLine();
Console.WriteLine("=== Cas d'erreur ===");

AfficherCommandes("Produit inconnu",
    commandes.Where(c => !produits.Any(p => p.Id == c.ProduitId)).ToList());

AfficherCommandes("Entrepôt inconnu",
    commandes.Where(c => !entrepots.Any(e => e.Id == c.EntrepotId)).ToList());

AfficherCommandes("Transporteur inconnu",
    commandes.Where(c => !transporteurs.Any(t => t.Id == c.TransporteurId)).ToList());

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

List<Stock> stocksHorsCatalogue = stocks
    .Where(s => !produits.Any(p => p.Id == s.ProduitId))
    .ToList();

Console.WriteLine();
Console.WriteLine("Stock d'un produit hors catalogue");
foreach (Stock stock in stocksHorsCatalogue)
{
    Console.WriteLine($"  entrepôt {stock.EntrepotId} | produit {stock.ProduitId} | quantité {stock.Quantite}");
}

Console.WriteLine();
Console.WriteLine("=== Journal ===");
foreach (string message in journal.ObtenirMessages())
{
    Console.WriteLine(message);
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
