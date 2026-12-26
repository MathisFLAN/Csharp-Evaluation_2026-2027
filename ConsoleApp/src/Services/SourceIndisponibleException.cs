namespace ECommerce.Services;

public class SourceIndisponibleException : Exception
{
    public SourceIndisponibleException(string nomSource)
        : base($"La source « {nomSource} » est indisponible.")
    {
    }
}
