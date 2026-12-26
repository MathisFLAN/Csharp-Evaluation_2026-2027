namespace ECommerce.Modeles;

public class Transporteur
{
    public int Id { get; }
    public string Nom { get; }
    public decimal TarifBase { get; }
    public int DelaiLivraisonJours { get; }

    public Transporteur(int id, string nom, decimal tarifBase, int delaiLivraisonJours)
    {
        Id = id;
        Nom = nom;
        TarifBase = tarifBase;
        DelaiLivraisonJours = delaiLivraisonJours;
    }
}
