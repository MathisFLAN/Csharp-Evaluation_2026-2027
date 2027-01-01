namespace ECommerce.Services;

public class SourceIndisponibleException : SourceException
{
    public SourceIndisponibleException(string nomSource)
        : base($"La source « {nomSource} » est indisponible.")
    {
    }
}
