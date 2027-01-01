using ECommerce.Modeles;

namespace ECommerce.Services;

public class SourceEntrepot : SourceDonneesBase
{
    private readonly Entrepot _entrepot;
    private readonly List<Commande> _commandes;
    private readonly List<Stock> _stocks;

    public SourceEntrepot(Entrepot entrepot, List<Commande> commandes, List<Stock> stocks, SimulateurReseau simulateur, int delaiMs, ModePanne panne)
        : base(entrepot.Nom, simulateur, delaiMs, panne)
    {
        _entrepot = entrepot;
        _commandes = commandes;
        _stocks = stocks;
    }

    public async Task<DonneesEntrepot> ChargerAsync(CancellationToken cancellationToken)
    {
        await SimulerAppelAsync(cancellationToken);
        return new DonneesEntrepot(_entrepot, _commandes, _stocks);
    }
}
