namespace ProjectWorkPizzeria.Core.Common.Results;

public record InvalidResult(IDictionary<string, string[]> Failures)
{
    // Costruttore comodo per un singolo errore
    public InvalidResult(string campo, string messaggio)
        : this(new Dictionary<string, string[]> { [campo] = [messaggio] })
    {
    }
}
