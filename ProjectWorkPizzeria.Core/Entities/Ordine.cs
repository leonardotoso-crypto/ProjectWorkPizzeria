namespace ProjectWorkPizzeria.Core.Entities;

public class Ordine
{
    public int Id { get; set; }
    public int Tavolo_Id { get; set; }
    public int Coperti {  get; set; }
    public DateTime Data_Ora_Apertura { get; set; }
    public DateTime? Data_Ora_Chiusura { get; set; }
    public string Stato { get; set; } = null!;
    public bool Pronto_Per_Cucina { get; set; }
    public decimal Totale { get; set; }

    public Tavolo Tavolo { get; set; } = null!;
    public ICollection<Riga_Ordine> RigheOrdine { get; set; } = [];
}
