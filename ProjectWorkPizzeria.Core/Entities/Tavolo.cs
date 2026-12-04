namespace ProjectWorkPizzeria.Core.Entities;

public class Tavolo
{
    public int Id { get; set; }
    public int Numero { get; set; }
    public int Posti {  get; set; }
    public string Stato { get; set; } = null!;

    public ICollection<Ordine> Ordini { get; set; } = [];
}
