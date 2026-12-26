namespace ECommerce.Modeles;

public class Entrepot
{
    public int Id { get; }
    public string Nom { get; }
    public string Ville { get; }

    public Entrepot(int id, string nom, string ville)
    {
        Id = id;
        Nom = nom;
        Ville = ville;
    }
}
