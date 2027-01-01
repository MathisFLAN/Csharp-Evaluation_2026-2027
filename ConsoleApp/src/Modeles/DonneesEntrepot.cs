namespace ECommerce.Modeles;

public class DonneesEntrepot
{
    public Entrepot Entrepot { get; }
    public List<Commande> Commandes { get; }
    public List<Stock> Stocks { get; }

    public DonneesEntrepot(Entrepot entrepot, List<Commande> commandes, List<Stock> stocks)
    {
        Entrepot = entrepot;
        Commandes = commandes;
        Stocks = stocks;
    }
}
