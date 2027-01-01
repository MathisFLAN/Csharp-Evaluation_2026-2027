using ECommerce.Log;
using ECommerce.Modeles;

namespace ECommerce.Services;

public class CollecteurDonnees
{
    private readonly Journal _journal;
    private readonly List<Task> _taches = new List<Task>();
    private readonly object _verrou = new object();

    public int NombreSourcesEnErreur { get; private set; }
    public int NombreSourcesInterrompues { get; private set; }

    public int NombreSources
    {
        get { return _taches.Count; }
    }

    public int NombreSourcesTerminees
    {
        get { return _taches.Count(t => t.IsCompleted); }
    }

    public CollecteurDonnees(Journal journal)
    {
        _journal = journal;
    }

    public async Task<ResultatCollecte> CollecterAsync(JeuSources sources, CancellationToken cancellationToken)
    {
        Task<List<Produit>?> tacheCatalogue = ChargerCatalogueAsync(sources.Catalogue, cancellationToken);
        Task<List<Transporteur>> tacheTransporteurs = ChargerTransporteursAsync(sources.Transporteurs, cancellationToken);
        List<Task<DonneesEntrepot?>> tachesEntrepots = sources.Entrepots
            .Select(s => ChargerEntrepotAsync(s, cancellationToken))
            .ToList();

        _taches.Add(tacheCatalogue);
        _taches.Add(tacheTransporteurs);
        _taches.AddRange(tachesEntrepots);

        Task<DonneesEntrepot?[]> tacheTousEntrepots = Task.WhenAll(tachesEntrepots);

        await Task.WhenAll(tacheCatalogue, tacheTransporteurs, tacheTousEntrepots);

        List<Produit>? produits = await tacheCatalogue;
        List<Transporteur> transporteurs = await tacheTransporteurs;
        DonneesEntrepot?[] resultatsEntrepots = await tacheTousEntrepots;

        List<DonneesEntrepot> entrepots = new List<DonneesEntrepot>();
        foreach (DonneesEntrepot? donnees in resultatsEntrepots)
        {
            if (donnees != null)
            {
                entrepots.Add(donnees);
            }
        }

        if (produits == null)
        {
            return new ResultatCollecte(entrepots, new List<Produit>(), transporteurs, false);
        }

        return new ResultatCollecte(entrepots, produits, transporteurs, true);
    }

    private async Task<List<Produit>?> ChargerCatalogueAsync(SourceCatalogue source, CancellationToken cancellationToken)
    {
        try
        {
            List<Produit> produits = await source.ChargerAsync(cancellationToken);
            _journal.Information($"{source.Nom} : {produits.Count} produits chargés.");
            return produits;
        }
        catch (SourceException ex)
        {
            SignalerErreur(ex.Message);
            return null;
        }
        catch (OperationCanceledException)
        {
            SignalerInterruption(source.Nom);
            return null;
        }
    }

    private async Task<List<Transporteur>> ChargerTransporteursAsync(SourceTransporteurs source, CancellationToken cancellationToken)
    {
        try
        {
            List<Transporteur> transporteurs = await source.ChargerAsync(cancellationToken);
            _journal.Information($"{source.Nom} : {transporteurs.Count} transporteurs chargés.");
            return transporteurs;
        }
        catch (SourceException ex)
        {
            SignalerErreur(ex.Message);
            return new List<Transporteur>();
        }
        catch (OperationCanceledException)
        {
            SignalerInterruption(source.Nom);
            return new List<Transporteur>();
        }
    }

    private async Task<DonneesEntrepot?> ChargerEntrepotAsync(SourceEntrepot source, CancellationToken cancellationToken)
    {
        try
        {
            DonneesEntrepot donnees = await source.ChargerAsync(cancellationToken);
            _journal.Information($"{source.Nom} : {donnees.Commandes.Count} commandes et {donnees.Stocks.Count} stocks chargés.");
            return donnees;
        }
        catch (SourceException ex)
        {
            SignalerErreur(ex.Message);
            return null;
        }
        catch (OperationCanceledException)
        {
            SignalerInterruption(source.Nom);
            return null;
        }
    }

    private void SignalerErreur(string message)
    {
        _journal.Erreur(message);
        lock (_verrou)
        {
            NombreSourcesEnErreur++;
        }
    }

    private void SignalerInterruption(string nomSource)
    {
        _journal.Avertissement($"{nomSource} : chargement interrompu.");
        lock (_verrou)
        {
            NombreSourcesInterrompues++;
        }
    }
}
