namespace ECommerce.Modeles;

public class ResultatCollecte
{
    public List<DonneesEntrepot> Entrepots { get; }
    public List<Produit> Produits { get; }
    public List<Transporteur> Transporteurs { get; }
    public bool EstCatalogueDisponible { get; }

    public ResultatCollecte(List<DonneesEntrepot> entrepots, List<Produit> produits, List<Transporteur> transporteurs, bool estCatalogueDisponible)
    {
        Entrepots = entrepots;
        Produits = produits;
        Transporteurs = transporteurs;
        EstCatalogueDisponible = estCatalogueDisponible;
    }
}
