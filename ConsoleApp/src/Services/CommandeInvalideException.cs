namespace ECommerce.Services;

public class CommandeInvalideException : Exception
{
    public CommandeInvalideException(string message)
        : base(message)
    {
    }
}
