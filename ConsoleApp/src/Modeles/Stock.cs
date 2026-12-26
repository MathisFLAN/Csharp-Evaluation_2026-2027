namespace ECommerce.Modeles;

// Quantité d'un produit dans un entrepôt
public class Stock
{
    public int EntrepotId { get; }
    public int ProduitId { get; }

    // 0 = rupture, négatif = stock incohérent
    public int Quantite { get; set; }

    public Stock(int entrepotId, int produitId, int quantite)
    {
        EntrepotId = entrepotId;
        ProduitId = produitId;
        Quantite = quantite;
    }
}
