namespace ECommerce.Services;

public class StockInsuffisantException : Exception
{
    public int QuantiteDemandee { get; }
    public int QuantiteDisponible { get; }

    public StockInsuffisantException(int quantiteDemandee, int quantiteDisponible)
        : base($"Stock insuffisant : {quantiteDemandee} demandé(s), {quantiteDisponible} disponible(s).")
    {
        QuantiteDemandee = quantiteDemandee;
        QuantiteDisponible = quantiteDisponible;
    }
}
