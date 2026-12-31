using ECommerce.Modeles;

Console.OutputEncoding = System.Text.Encoding.UTF8;

List<Entrepot> entrepots = DonneesTest.CreerEntrepots();
List<Produit> produits = DonneesTest.CreerProduits();
List<Transporteur> transporteurs = DonneesTest.CreerTransporteurs();
List<Stock> stocks = DonneesTest.CreerStocks();
List<Commande> commandes = DonneesTest.CreerCommandes();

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
