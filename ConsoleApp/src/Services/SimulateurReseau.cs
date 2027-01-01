using ECommerce.Modeles;

namespace ECommerce.Services;

public class SimulateurReseau
{
    public async Task SimulerAppelAsync(string nomSource, int delaiMs, ModePanne panne, CancellationToken cancellationToken)
    {
        await Task.Delay(delaiMs, cancellationToken);

        if (panne == ModePanne.Indisponible)
        {
            throw new SourceIndisponibleException(nomSource);
        }

        if (panne == ModePanne.Corrompue)
        {
            throw new DonneesCorrompuesException(nomSource);
        }
    }
}
