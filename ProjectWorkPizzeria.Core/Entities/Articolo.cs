namespace ProjectWorkPizzeria.Core.Entities;

public class Articolo
{
    public int Id { get; set; }
    public string Nome { get; set; } = null!;
    public decimal Prezzo_Base { get; set; }
    public string Tipo { get; set; } = null!;
    public string Sotto_Tipo { get; set; } = null!;

    public ICollection<Articolo_Ingrediente> ArticoloIngredienti { get; set; } = [];
    public ICollection<Riga_Ordine> RigheOrdine { get; set; } = [];
}
