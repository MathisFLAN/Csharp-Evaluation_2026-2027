namespace ECommerce.Modeles;

public class Stock
{
    public int EntrepotId { get; }
    public int ProduitId { get; }

    public int Quantite { get; set; }

    public Stock(int entrepotId, int produitId, int quantite)
    {
        EntrepotId = entrepotId;
        ProduitId = produitId;
        Quantite = quantite;
    }
}
