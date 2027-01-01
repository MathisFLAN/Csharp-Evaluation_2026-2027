using ECommerce.Modeles;

namespace ECommerce.Services;

public class JeuSources
{
    public SourceCatalogue Catalogue { get; }
    public SourceTransporteurs Transporteurs { get; }
    public List<SourceEntrepot> Entrepots { get; }

    public JeuSources(bool avecPannes)
    {
        SimulateurReseau simulateur = new SimulateurReseau();
        ModePanne panneBordeaux = ModePanne.Aucune;
        ModePanne panneTransporteurs = ModePanne.Aucune;
        int delaiLilleMs = 1500;

        if (avecPannes)
        {
            panneBordeaux = ModePanne.Indisponible;
            panneTransporteurs = ModePanne.Corrompue;
            delaiLilleMs = 8000;
        }

        Catalogue = new SourceCatalogue(simulateur, 400, ModePanne.Aucune);
        Transporteurs = new SourceTransporteurs(simulateur, 600, panneTransporteurs);
        Entrepots = new List<SourceEntrepot>
        {
            CreerSourceEntrepot("Paris", simulateur, 800, ModePanne.Aucune),
            CreerSourceEntrepot("Lyon", simulateur, 1000, ModePanne.Aucune),
            CreerSourceEntrepot("Bordeaux", simulateur, 1200, panneBordeaux),
            CreerSourceEntrepot("Lille", simulateur, delaiLilleMs, ModePanne.Aucune)
        };
    }

    private static SourceEntrepot CreerSourceEntrepot(string ville, SimulateurReseau simulateur, int delaiMs, ModePanne panne)
    {
        List<Entrepot> entrepots = DonneesTest.CreerEntrepots();
        List<Commande> toutesLesCommandes = DonneesTest.CreerCommandes();
        Entrepot entrepot = entrepots.First(e => e.Ville == ville);

        List<Commande> commandes = toutesLesCommandes
            .Where(c => c.EntrepotId == entrepot.Id)
            .ToList();

        if (ville == "Paris")
        {
            List<Commande> commandesSansEntrepot = toutesLesCommandes
                .Where(c => !entrepots.Any(e => e.Id == c.EntrepotId))
                .ToList();
            commandes.AddRange(commandesSansEntrepot);
        }

        List<Stock> stocks = DonneesTest.CreerStocks()
            .Where(s => s.EntrepotId == entrepot.Id)
            .ToList();

        return new SourceEntrepot(entrepot, commandes, stocks, simulateur, delaiMs, panne);
    }
}
