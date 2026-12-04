namespace ProjectWorkPizzeria.Core.Entities;

public class Riga_Ordine
{
    public int Id { get; set; }
    public int Ordine_Id { get; set; }
    public int Articolo_Id { get; set; }
    public decimal Prezzo_Unitario {  get; set; }
    public string Note { get; set; } = null!;

    public Ordine Ordine { get; set; } = null!;
    public Articolo Articolo { get; set; } = null!;
    public ICollection<Riga_Ordine_Ingrediente> RigaOrdineIngredienti { get; set; } = [];
}
