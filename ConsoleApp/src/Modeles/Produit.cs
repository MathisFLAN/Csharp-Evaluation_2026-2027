namespace ECommerce.Modeles;

public class Produit
{
    public int Id { get; }
    public string Nom { get; }
    public string Categorie { get; }
    public decimal PrixVente { get; }
    public decimal PrixAchat { get; }

    public Produit(int id, string nom, string categorie, decimal prixVente, decimal prixAchat)
    {
        Id = id;
        Nom = nom;
        Categorie = categorie;
        PrixVente = prixVente;
        PrixAchat = prixAchat;
    }
}
