namespace ECommerce.Services;

public class DonneesCorrompuesException : Exception
{
    public DonneesCorrompuesException(string nomSource)
        : base($"Les données de la source « {nomSource} » sont corrompues.")
    {
    }
}
