namespace ECommerce.Log;

public class Journal
{
    private readonly List<string> _messages = new List<string>();
    private readonly object _verrou = new object();

    public void Information(string message)
    {
        Ajouter("INFO", message);
    }

    public void Avertissement(string message)
    {
        Ajouter("AVERTISSEMENT", message);
    }

    public void Erreur(string message)
    {
        Ajouter("ERREUR", message);
    }

    public List<string> ObtenirMessages()
    {
        lock (_verrou)
        {
            return new List<string>(_messages);
        }
    }

    private void Ajouter(string niveau, string message)
    {
        lock (_verrou)
        {
            _messages.Add($"{DateTime.Now:HH:mm:ss.fff} [{niveau}] {message}");
        }
    }
}
