namespace ECommerce.Services;

public class DonneesCorrompuesException : SourceException
{
    public DonneesCorrompuesException(string nomSource)
        : base($"Les données de la source « {nomSource} » sont corrompues.")
    {
    }
}
