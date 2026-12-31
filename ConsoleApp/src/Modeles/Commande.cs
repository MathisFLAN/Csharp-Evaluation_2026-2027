namespace ECommerce.Modeles;

public class Commande
{
    public int Id { get; }
    public DateTime DateCommande { get; }
    public int EntrepotId { get; }
    public int ProduitId { get; }
    public int TransporteurId { get; }
    public int Quantite { get; }

    public StatutCommande Statut { get; set; }

    public Commande(int id, DateTime dateCommande, int entrepotId, int produitId,
        int transporteurId, int quantite, StatutCommande statut)
    {
        Id = id;
        DateCommande = dateCommande;
        EntrepotId = entrepotId;
        ProduitId = produitId;
        TransporteurId = transporteurId;
        Quantite = quantite;
        Statut = statut;
    }
}
