using ECommerce.Modeles;

namespace ECommerce.Services;

public class SourceTransporteurs : SourceDonneesBase
{
    public SourceTransporteurs(SimulateurReseau simulateur, int delaiMs, ModePanne panne)
        : base("Transporteurs", simulateur, delaiMs, panne)
    {
    }

    public async Task<List<Transporteur>> ChargerAsync(CancellationToken cancellationToken)
    {
        await SimulerAppelAsync(cancellationToken);
        return DonneesTest.CreerTransporteurs();
    }
}
