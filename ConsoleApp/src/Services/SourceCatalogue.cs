using ECommerce.Modeles;

namespace ECommerce.Services;

public class SourceCatalogue : SourceDonneesBase
{
    public SourceCatalogue(SimulateurReseau simulateur, int delaiMs, ModePanne panne)
        : base("Catalogue", simulateur, delaiMs, panne)
    {
    }

    public async Task<List<Produit>> ChargerAsync(CancellationToken cancellationToken)
    {
        await SimulerAppelAsync(cancellationToken);
        return DonneesTest.CreerProduits();
    }
}
