using ECommerce.Modeles;

namespace ECommerce.Services;

public abstract class SourceDonneesBase
{
    private readonly SimulateurReseau _simulateur;
    private readonly int _delaiMs;
    private readonly ModePanne _panne;

    public string Nom { get; }

    protected SourceDonneesBase(string nom, SimulateurReseau simulateur, int delaiMs, ModePanne panne)
    {
        Nom = nom;
        _simulateur = simulateur;
        _delaiMs = delaiMs;
        _panne = panne;
    }

    protected async Task SimulerAppelAsync(CancellationToken cancellationToken)
    {
        await _simulateur.SimulerAppelAsync(Nom, _delaiMs, _panne, cancellationToken);
    }
}
